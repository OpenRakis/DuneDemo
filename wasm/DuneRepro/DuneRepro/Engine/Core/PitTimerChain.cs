// Native model of the demo's PIT-driven timing chain: the INT 08 handler at
// 017E:B8DF, its gated per-tick music call at 017E:B92C, and the loop
// countdown tail at 017E:B947.
//
// How the target produces its heartbeat (all verified against the live cfg
// graph):
//   * PIT channel 0, mode 3, divisor 5957 (hard-coded by 017E:B272 at boot)
//     raises INT 8 at 1193182/5957 Hz ~= 200.3 Hz. The browser port drives
//     Tick() from the host clock at the same rate.
//   * The demo installs its own INT 8 handler (live IVT[8] = 017E:B8DF) by
//     a self-patching hook trick: the hook list at DS:0x3E81 pairs each
//     interrupt number with a 4-byte "slot" inside the demo's own code — for
//     INT 8 the slot is the operand of the `jmp far` instruction at 017E:
//     B94E, whose EXE-image bytes (EA DF B8 00 00) pre-fill it with the
//     handler's own address (segment field 0000 in the image, relocated at
//     load). 017E:B2CE swaps slot <-> IVT entry, so after boot the slot
//     holds the displaced original handler (live: F000:0006) and the
//     patched `jmp far` chains to it. The port has no IVT, so the chain
//     collapses; only the handler's own state changes are observable.
//   * Handler 017E:B8DF, per interrupt:
//       - pause gate: `cmp byte [54BA],0; jg B91E` — while the gate byte
//         (DS:0x54BA) is positive, the engine-clock section is skipped. The
//         INT 09 handler increments it on Ctrl+C (scancode 0x2E with the
//         Ctrl-held table slot DS:0x54E1 set, 017E:B9E6) and no code
//         anywhere in the graph ever decrements it, so in the target the
//         first Ctrl+C press pauses the engine clock permanently; mirrored
//         exactly (see IncrementPauseGate).
//       - engine clock: 32-bit counter, low word DS:0x54BF, high word
//         DS:0x54C1, `inc word [54BF]; jne; inc word [54C1]`. ~20 functions
//         consume the low word as the demo's master clock — the timer wheel
//         dispatcher (017E:A542) among them.
//       - beat countdown: DS:0x51E4, gated by two bytes that no code in the
//         graph writes: DS:0x00D3 (data image 0xFF) and DS:0x53BA (data
//         image 0x00 — both live-verified). The 0x00D3 gate (`js` when < 0)
//         is permanently closed in the target, so the whole beat section is
//         dead code in practice; reproduced exactly and documented as such.
//       - per-tick music call: 017E:B92C, gated by the NOS option bit
//         (0x1000 of the options word at DS:0x3EBF): `call far DS:[44C0]`.
//         DS:0x44C0 holds 209E:010C — one of six 3-byte near-JMP stubs at
//         the head of the music player segment (209E:0100-0111) forwarding
//         into the 9-voice module player. Return values land in DS:0x5FE3
//         (AL), DS:0x5FE4 (BX), DS:0x5FE6 (CX).
//       - loop countdown: signed byte DS:0x54B7, decremented every tick
//         (even while paused); on going negative it is reloaded with 10
//         (0x0A — the EXE-image immediate at 017E:B94B) and the handler
//         chains to the displaced original INT 8 handler (017E:B947). In
//         the target that original handler is the emulated machine's timer
//         tick; nothing the demo reads depends on it (the slot is
//         write-only in the whole graph), so the chain collapses in the
//         port. The countdown therefore fires its tail every 11 ticks.
//       - EOI (`out 0x20`) and the register pops collapse: the port has no
//         PIC and no interrupt frame.
using System;

namespace DuneRepro.Engine.Core;

/// <summary>
/// Result of one per-tick call into the music player segment (017E:B92C →
/// far call DS:0x44C0 → 209E:010C stub). Field names are neutral until the
/// music tranche proves their meaning; the DS slots they land in are:
/// Status = DS:0x5FE3 (AL), Value1 = DS:0x5FE4 (BX), Value2 = DS:0x5FE6
/// (CX).
/// </summary>
/// <param name="Status">AL returned by the music player (DS:0x5FE3).</param>
/// <param name="Value1">BX returned by the music player (DS:0x5FE4).</param>
/// <param name="Value2">CX returned by the music player (DS:0x5FE6).</param>
public readonly record struct MusicTickResult(byte Status, ushort Value1, ushort Value2);

/// <summary>
/// The demo's PIT-driven timing chain: engine clock (DS:0x54BF/0x54C1),
/// beat countdown (DS:0x51E4 chain), pause gate (DS:0x54BA), loop countdown
/// (DS:0x54B7), and the NOS-gated per-tick music call.
/// </summary>
public sealed class PitTimerChain
{
    /// <summary>
    /// INT 8 rate: PIT channel 0 mode 3, divisor 5957 (017E:B272) against
    /// the 1193182 Hz clock base — 200.299... Hz.
    /// </summary>
    public const double TicksPerSecond = 1193182.0 / 5957.0;

    // Beat-section gates: DS:0x00D3 and DS:0x53BA. No code in the entire
    // graph writes either byte; their values come from the EXE data image
    // (0x00D3 = 0xFF, 0x53BA = 0x00 — live-verified). Modelled as DS memory
    // slots (readonly fields) so the dead beat path stays faithful: 0x00D3
    // < 0 closes the gate permanently, exactly as in the target.
    private readonly sbyte _beatGateD3;   // DS:0x00D3
    private readonly sbyte _beatGate53Ba; // DS:0x53BA

    // --- DS workspace slots owned by the chain ---------------------------
    private ushort _engineClockLow;  // DS:0x54BF — master clock, low word
    private ushort _engineClockHigh; // DS:0x54C1 — master clock, high word
    private sbyte _pauseGate;        // DS:0x54BA — Ctrl+C pause gate
    private ushort _beatCountdown;   // DS:0x51E4 — beat countdown (dead path)
    private ushort _beatReload;      // DS:0x143E — beat reload interval
    private ushort _beatCounter;     // DS:0x00CF — beat counter
    private byte _beatExtra;         // DS:0x51E6 — beat extra byte
    private byte _loopCountdown;     // DS:0x54B7 — loop countdown (signed)

    // Music-tick results (DS:0x5FE3/0x5FE4/0x5FE6) — written only when the
    // NOS gate is open and a hook is installed.
    private byte _musicStatus;
    private ushort _musicValue1;
    private ushort _musicValue2;

    /// <summary>
    /// The demo's option word (DS:0x3EBF). Only the NOS bit gates this chain
    /// (017E:B92C); the rest belongs to other subsystems and is kept here so
    /// the gate test reads the same word the target tests.
    /// </summary>
    public DemoOptions Options { get; set; }

    /// <summary>
    /// Per-tick music player hook — replaces `call far DS:[44C0]` (the
    /// 209E:010C stub table). Null until the music tranche installs it; a
    /// null hook simply performs no call, exactly as the NOS gate does when
    /// set.
    /// </summary>
    public Func<MusicTickResult>? MusicTickHook { get; set; }

    /// <summary>Master engine clock, low word (DS:0x54BF) — what the timer
    /// wheel dispatcher (017E:A542) and ~20 other functions consume.</summary>
    public ushort EngineClockLow => _engineClockLow;

    /// <summary>Master engine clock, high word (DS:0x54C1).</summary>
    public ushort EngineClockHigh => _engineClockHigh;

    /// <summary>Master engine clock as one 32-bit value (low | high&lt;&lt;16).</summary>
    public uint EngineClock => (uint)(_engineClockLow | (_engineClockHigh << 16));

    /// <summary>Pause gate byte (DS:0x54BA): positive value skips the
    /// engine-clock section of every interrupt. Set by Ctrl+C (017E:B9E6).</summary>
    public sbyte PauseGate => _pauseGate;

    /// <summary>Beat countdown (DS:0x51E4) — frozen in the target (gate
    /// closed by DS:0x00D3 = 0xFF).</summary>
    public ushort BeatCountdown => _beatCountdown;

    /// <summary>Beat reload interval (DS:0x143E) — 12000 in the target
    /// (data image; no code writes it).</summary>
    public ushort BeatReloadInterval => _beatReload;

    /// <summary>Beat counter (DS:0x00CF) — also written by scene setup
    /// (017E:0BBB stores 13, 017E:099E stores 2).</summary>
    public ushort BeatCounter => _beatCounter;

    /// <summary>Beat extra byte (DS:0x51E6) — incremented only by the dead
    /// beat path; no reader exists in the graph.</summary>
    public byte BeatExtra => _beatExtra;

    /// <summary>Loop countdown byte (DS:0x54B7) — decremented every
    /// interrupt, reloaded with 10 (0x0A) when it goes negative; write-only
    /// in the whole graph (no reader exists).</summary>
    public byte LoopCountdown => _loopCountdown;

    /// <summary>Music-tick status byte (DS:0x5FE3). Written by the music
    /// bridge routines (017E:8499 polls the 209E player, 017E:842D pumps
    /// status changes) — the only in-graph writers.</summary>
    public byte MusicStatus => _musicStatus;

    /// <summary>Writes the music-tick status byte (DS:0x5FE3). Used by
    /// MusicGlue's bridge/pump routines, the only in-graph writers of the
    /// slot (017E:8499 and 017E:842D).</summary>
    internal void SetMusicStatus(byte value) => _musicStatus = value;

    /// <summary>Music-tick value 1 (DS:0x5FE4).</summary>
    public ushort MusicValue1 => _musicValue1;

    /// <summary>Music-tick value 2 (DS:0x5FE6).</summary>
    public ushort MusicValue2 => _musicValue2;

    public PitTimerChain()
    {
        // Data-image initial values (live-verified): beat reload 12000, all
        // other chain slots start at zero (workspace BSS). The loop countdown
        // starts at 0: tick 1 takes it 0 -> FF (negative) -> reload 10, then
        // it counts 9..0 and reloads every 11 ticks thereafter.
        _beatReload = 12000; // DS:0x143E
        _beatGateD3 = -1;    // DS:0x00D3 — data image 0xFF; never written.
        _beatGate53Ba = 0;   // DS:0x53BA — data image 0x00; never written.
    }

    /// <summary>
    /// One INT 8 interrupt — the whole of 017E:B8DF. Call at
    /// <see cref="TicksPerSecond"/> Hz from the host clock.
    /// </summary>
    public void Tick()
    {
        // 017E:B8E4: cmp byte [54BA],0; jg 017E:B91E — the pause gate skips
        // the engine-clock section (clock, beat countdown, music call) but
        // NOT the loop countdown at 017E:B91E.
        if (_pauseGate <= 0)
        {
            // 017E:B8EF: inc word [54BF]; jne 017E:B8F9; inc word [54C1] —
            // 32-bit engine clock, low word first, high word on carry.
            _engineClockLow = (ushort)(_engineClockLow + 1);
            if (_engineClockLow == 0)
            {
                _engineClockHigh = (ushort)(_engineClockHigh + 1);
            }

            // 017E:B8F9: cmp byte [00D3],0; js 017E:B91B — gate byte is
            // 0xFF in the target's data image, so this branch is always
            // taken and the beat section below is dead code in practice.
            // 017E:B900: cmp byte [53BA],0; jne 017E:B91B — second gate.
            if (_beatGateD3 >= 0 && _beatGate53Ba == 0)
            {
                // 017E:B907: dec word [51E4]; jns 017E:B91B — signed
                // 16-bit countdown; reload fires only when it crosses below
                // zero (0 -> 0xFFFF as a signed word).
                _beatCountdown = (ushort)(_beatCountdown - 1);
                if ((short)_beatCountdown < 0)
                {
                    // 017E:B90D: mov AX,[143E]; mov [51E4],AX — reload.
                    _beatCountdown = _beatReload;
                    // 017E:B90F/017E:B911: inc word [00CF]; inc byte [51E6].
                    _beatCounter = (ushort)(_beatCounter + 1);
                    _beatExtra = (byte)(_beatExtra + 1);
                }
            }

            // 017E:B91B: call 017E:B92C — the per-tick music call.
            InvokeMusicTick();
        }

        // 017E:B91E: pop ES; dec byte [54B7]; js 017E:B947 — the loop
        // countdown runs every interrupt, paused or not.
        _loopCountdown = (byte)(_loopCountdown - 1);
        if ((sbyte)_loopCountdown < 0)
        {
            // 017E:B947: mov byte [54B7],0x0A (EXE image: C6 06 B7 54 0A);
            // pop DS; pop AX; jmp far [displaced original INT 8 handler].
            // The reload is modelled; the chain target (the machine's
            // original timer tick) collapses — nothing the demo reads
            // depends on it.
            _loopCountdown = 10;
        }

        // 017E:B925: pop DS; mov AL,0x20; out 0x20,AL; pop AX — EOI to the
        // 8259 PIC collapses in the port (no PIC).
    }

    /// <summary>
    /// 017E:B92C — the NOS-gated per-tick music call. `test byte [3EC0],
    /// 0x10` tests bit 0x1000 of the options word (the NOS keyword); when
    /// clear, `call far DS:[44C0]` enters the music player segment and the
    /// returned AL/BX/CX are stored to DS:0x5FE3/0x5FE4/0x5FE6.
    /// </summary>
    private void InvokeMusicTick()
    {
        // 017E:B92C: test byte [3EC0],0x10; jne ret — NOS set: no call.
        if (Options.HasFlag(DemoOptions.NoSoundEffects))
        {
            return;
        }

        // 017E:B92E/017E:B930: push BX; push CX; call far DS:[44C0].
        MusicTickResult? result = MusicTickHook?.Invoke();
        if (result is { } tick)
        {
            // Results stored after the call returns: AL -> DS:0x5FE3,
            // BX -> DS:0x5FE4, CX -> DS:0x5FE6.
            _musicStatus = tick.Status;
            _musicValue1 = tick.Value1;
            _musicValue2 = tick.Value2;
        }
    }

    /// <summary>
    /// 017E:B9E6 — the INT 09 handler's Ctrl+C path increments the pause
    /// gate (the handler also toggles the port-61 speaker/timer gate bits,
    /// which collapse in the port). The B9DF guard (`cmp byte [54BA],0;
    /// jne`) means only the first press ever increments: once the gate is
    /// non-zero the keyboard handler skips the increment, so in the target
    /// the gate stays pinned at 1 forever after the first Ctrl+C.
    /// </summary>
    public void IncrementPauseGate()
    {
        // 017E:B9E6: inc byte [54BA] — the target's `inc byte` wraps
        // 0x7F -> 0x80; modelled with wrapping byte math so the arithmetic
        // matches even though the B9DF guard makes the wrap unreachable.
        _pauseGate = (sbyte)((byte)_pauseGate + 1);
    }
}