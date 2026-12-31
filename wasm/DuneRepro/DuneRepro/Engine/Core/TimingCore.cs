// Native model of the demo's input / pacing / timing core. Every member below
// is a literal transcription of a region of the 017E code segment, verified
// block-by-block against the live Spice86 cfg graph (cfg_full.json):
//
//   017E:A989  Esc consumption          -> ConsumeEsc()
//   017E:A983  last-key slot clear      -> ClearLastKeyScancode()
//   017E:A91D  Esc-seen carry reader    -> EscapeSeen
//   017E:A88D  activity check (the heart)-> ActivityCheck()
//   017E:A806  joystick port poll        -> JoystickPoll()
//   017E:A92D  music-BUSY gate          -> PaceWhileMusicBusy()
//   017E:A924  music-IDLE gate          -> PaceWhileMusicIdle()
//   017E:A937  busy pacing loop         -> BusyPacingLoop()
//   017E:A8F2  idle pacing loop          -> IdlePacingLoop()
//   017E:A90D  shared pacing exit path  -> ExitPacingPath()
//   017E:AE77/AE8A register trampoline -> absorbed (see below)
//
// The 8086 flag machine (CF/SF/ZF produced by cmp/test and consumed by
// jcc) is modelled as explicit bool returns: every method documents which
// flag the target's callers would observe.
using System;

namespace DuneRepro.Engine.Core;

/// <summary>
/// Input consumption, joystick polling and the two music-paced waiting loops.
/// </summary>
public sealed class TimingCore
{
    private readonly PitTimerChain _chain;
    private readonly KeyboardHandler _keyboard;
    private readonly Scheduler _scheduler;
    private readonly DemoRandom _random;

    // DS:0x552C — "Esc seen" latch (017E:A98F/A995 write it, 017E:A91D reads
    // it to produce the pacing gates' carry flag). Only ever 0 or 1.
    private byte _escSeen;

    // DS:0x0000 — RNG #2 output word (017E:A8CA stores AX here on every
    // activity check that reaches 017E:A8C5; scene scripts consume it).
    private ushort _randomOutputWord;

    // DS:0x3977 — gate byte. Initialized data in the EXE image (live value
    // 0x0801 => byte 0x3977 = 0x01); the cfg graph shows SEVEN readers
    // (017E:A910, A8D9, 2A67, 9849, 9BA4, 2B55, 2BD5 — all `cmp byte
    // [3977],0`) and ZERO writers, so in the live demo it is permanently
    // non-zero and both gated hooks (A214 / ADDC) are permanently skipped.
    // Default 1 reproduces that closed-gate behaviour.
    private byte _gateByte3977 = 1;

    // Browser cooperative chunking (plan step 3): pacing-loop resumption state.
    // Only ever set by the WalkYieldException catch in the browser path;
    // desktop never touches these fields.
    private bool _busyLoopPending;
    private ushort _busyLoopClockAtHead;
    private bool _idleLoopPending;
    private ushort _idleLoopClockAtHead;
    private ushort _idleLoopBudget;

    // Diagnostics: last pacing-gate entry (stall analysis).
    private volatile string _pacingDiag = "-";
    public string PacingDiag => _pacingDiag;
    private int _busyIters;

    public TimingCore(PitTimerChain chain, KeyboardHandler keyboard, Scheduler scheduler, DemoRandom random)
    {
        _chain = chain;
        _keyboard = keyboard;
        _scheduler = scheduler;
        _random = random;
    }

    // ---- hooks (all default null = no-op, which is observably identical to
    // the live demo for every hook except JoystickStatusRead) ----------------

    /// <summary>
    /// 017E:A8A0 `mov AX,3; int 0x33` — the demo calls the INT 33h
    /// multiplexer with AX=3 on every activity check whose NoSound option is
    /// clear. In the target the vector points at F000:00E7, a Spice86
    /// callback trap provided by the EMULATOR (not demo code); it has no
    /// observable effect on demo state. A null hook (the default) is the
    /// faithful model.
    /// </summary>
    public Action<int>? Int33Handler { get; set; }

    /// <summary>
    /// Contract for the two pacing loops' "wait for the engine clock to
    /// advance" spins (017E:A97A and 017E:A900): advance the engine until
    /// its low clock word differs from <paramref name="observedClock"/>.
    /// A real 8086 spins forever if nothing ever advances the clock; the
    /// port treats a null hook (or a hook that cannot advance) as "proceed
    /// anyway" — a documented deviation that keeps the demo running instead
    /// of hanging (no exceptions at all).
    /// </summary>
    public Action<ushort>? ClockWaitHook { get; set; }

    /// <summary>
    /// 017E:ADDC — called from the shared pacing exit path (017E:A917) only
    /// when the DS:0x3977 gate byte is zero. Live demo: gate closed, never
    /// called; hook stays null.
    /// </summary>
    public Action? AddcHook { get; set; }

    /// <summary>
    /// 017E:A214 (`push BX; push DX; xor BX,BX; xor DX,DX; call 017E:A117`)
    /// — called from the idle pacing loop entry (017E:A8E6) only when the
    /// DS:0x3977 gate byte is zero. Live demo: gate closed, never called.
    /// </summary>
    public Action? A214Hook { get; set; }

    /// <summary>
    /// Joystick status reads from port 0201h (017E:A813/A82F `in AL,DX`).
    /// Default returns 0xFF (both polled button bits set), which exhausts
    /// the 0x800-iteration accumulation loop and self-heals the Joy option —
    /// the same recovery the target performs when a real stick is held.
    /// </summary>
    public Func<byte>? JoystickStatusRead { get; set; }

    /// <summary>
    /// 017E:A80A `out DX,AL` to port 0201h — the stimulus write that starts
    /// a joystick axis-measurement cycle on real hardware. The written value
    /// is the caller's undefined AL; the port passes 0 and the hook may
    /// ignore it (Spice86's joystick emulation keys off the port address).
    /// </summary>
    public Action<byte>? JoystickStimulusWrite { get; set; }

    // ---- state readers ---------------------------------------------------

    /// <summary>DS:0x552C — set to 1 by <see cref="ConsumeEsc"/> when an
    /// Esc scancode was pending; read by the pacing gates' carry flag
    /// (017E:A91D `cmp byte [552C],1; cmc; ret`).</summary>
    public bool EscapeSeen => _escSeen == 1;

    /// <summary>DS:0x0000 — RNG #2 raw output word written by
    /// <see cref="ActivityCheck"/> (017E:A8CA).</summary>
    public ushort RandomOutputWord => _randomOutputWord;

    /// <summary>DS:0x3977 gate byte (see field comment).</summary>
    public byte GateByte3977
    {
        get => _gateByte3977;
        set => _gateByte3977 = value;
    }

    // ---- Esc / key consumption --------------------------------------------

    /// <summary>
    /// 017E:A989 — `[552C]=0; cmp byte [552B],1; jne ret; [552C]=1;
    /// jmp A983`. Consumes the last-key slot when it holds 1 (Esc) and
    /// records Esc-seen. Returns the target's ZF-from-cmp semantics: true
    /// iff the pre-clear last-key scancode was 1 (Esc pending). The main
    /// loop tests this at 017E:0750/07AF (`je 07CD` — reset the demo loop
    /// on Esc).
    /// </summary>
    public bool ConsumeEsc()
    {
        _escSeen = 0; // 017E:A98F: mov byte [552C],0
        bool escPending = _keyboard.LastKeyScancode == 1; // 017E:A991: cmp byte [552B],1
        if (escPending)
        {
            _escSeen = 1; // 017E:A995: mov byte [552C],1
            _keyboard.ClearLastKeyScancode(); // 017E:A997 -> A983: mov byte [552B],0
        }

        return escPending;
    }

    /// <summary>
    /// 017E:A88D — the activity check. Returns the target's carry flag:
    /// true (CF=1, 017E:A8D4 `stc`) iff a key is pending; false (CF=0)
    /// after the side-effect chain (INT 33h hook, joystick poll, RNG #2
    /// advance, scheduler pump) has run with no key pending.
    ///
    /// The A8A5 "dead chain" (xchg BX,SI; xor BX,SI; and BX,SI; and BL,7;
    /// jne) is architecturally dead: xor BX,SI zeroes BX, so `and BX,SI`
    /// and `and BL,7` leave 0 and the jne never fires — the target always
    /// falls through to A8B0. The port simply does not model it.
    /// </summary>
    public bool ActivityCheck()
    {
        if (ConsumeEsc())
        {
            return true; // 017E:A890: je A8D4 (ZF from A989's cmp) -> stc; ret
        }

        if (_keyboard.LastKeyScancode != 0)
        {
            return true; // 017E:A892: cmp byte [552B],0; jne A8D4 -> stc; ret
        }

        // 017E:A899: test byte [3EBF],0x10 — NoSound option set skips INT 33h.
        if ((_chain.Options & DemoOptions.NoSound) == 0)
        {
            Int33Handler?.Invoke(3); // 017E:A8A0: mov AX,3; int 0x33
        }

        // 017E:A8B0: test byte [3EBF],8 — Joy option set polls the stick.
        if ((_chain.Options & DemoOptions.Joy) != 0)
        {
            // 017E:A8B7: push DI; call A806. NOTE: the target's A8BB-A8C4
            // (the code after the call returns) is not present in the cfg
            // graph and never executes in the live demo (Joy is clear there);
            // the push DI has no matching pop on any observed path, an
            // apparent stack imbalance in the target itself. The port has no
            // stack, so nothing is corrupted — documented, not modelled.
            JoystickPoll();
        }

        // 017E:A8C5: push SI; push DI; call AFF2 (RNG #2) -> AX;
        // 017E:A8CA: mov [DS:0],AX; call A53F (scheduler pump).
        _randomOutputWord = _random.NextRaw(); // 017E:AFF2
        _scheduler.Pump(_chain.EngineClockLow); // 017E:A53F
        return false; // 017E:A8D0: clc; ret
    }

    // ---- joystick poll (017E:A806) ------------------------------------------

    /// <summary>
    /// 017E:A806 — literal transcription. Writes the stimulus port, then
    /// polls port 0201h up to 0x800 times while either polled button bit
    /// (bits 0 and 1 of the read) is set, accumulating CX += (read &amp; 1)
    /// and BX += ((read &gt;&gt; 1) &amp; 1) per iteration; when the bits
    /// read clear (017E:A813 `and AX,0x0101; je A82F`) or the count
    /// exhausts (017E:A82A `and byte [3EBF],0xF7` — the Joy option is
    /// cleared, self-healing), one final read is taken and the routine
    /// returns AX = (AH &lt;&lt; 8) | (~finalRead &amp; 0xFF), DX = CX.
    /// The target's callers discard the result (017E:A8B7 falls through);
    /// the tuple is returned for harness testability.
    /// </summary>
    public (ushort Ax, ushort Dx) JoystickPoll()
    {
        // 017E:A806: mov DX,0x201; pushf; cli; out DX,AL — the port write
        // and the flag push/pop have no managed analogue; the stimulus hook
        // models the hardware effect only.
        JoystickStimulusWrite?.Invoke(0);

        ushort cx = 0; // accumulation low half (target: CL with CH carry)
        ushort bx = 0; // accumulation high half (target: BL with BH carry)
        byte lastRead = 0;
        bool earlyExit = false;

        for (int i = 0; i < 0x800; i++)
        {
            // 017E:A813: in AL,DX
            byte read = JoystickStatusRead?.Invoke() ?? 0xFF;
            lastRead = read;
            byte lowBit = (byte)(read & 1);          // 017E:A81B: mov AH,AL... and AX,0x0101
            byte highBit = (byte)((read >> 1) & 1);  // AH = (read>>1) masked to bit 0
            if (lowBit == 0 && highBit == 0)
            {
                // 017E:A81D je -> A82F: both button bits clear, exit loop.
                earlyExit = true;
                break;
            }

            cx = (ushort)(cx + lowBit);  // 017E:A81D: add CL,AL; adc CH,0
            bx = (ushort)(bx + highBit); // 017E:A81F: add BL,AH; adc BH,0
        }

        if (!earlyExit)
        {
            // 017E:A82A: and byte [3EBF],0xF7 — the accumulation loop ran
            // its full 0x800 iterations (every read had a button bit set);
            // the target clears the Joy option so the demo self-heals.
            _chain.Options &= ~DemoOptions.Joy;
        }

        // 017E:A82F: in AL,DX — one final read (taken on both exit paths).
        byte finalRead = JoystickStatusRead?.Invoke() ?? 0xFF;
        // 017E:A831: mov DX,CX; not AL; ret — AX = (AH<<8) | ~AL where AH
        // is bit 1 of the last read taken inside the loop (0 on the early
        // exit path, where that read had bit 1 clear by definition);
        // DX = CX.
        ushort ax = (ushort)((((earlyExit ? 0 : (lastRead >> 1) & 1)) << 8) | ((byte)~finalRead));
        return (ax, cx);
    }

    // ---- pacing gates -------------------------------------------------------

    /// <summary>
    /// 017E:A92D gate (`cmp byte [5FE3],0; jns A92B`). When the music
    /// status byte is busy (>= 0x80) the target runs the busy pacing loop
    /// (017E:A937) and returns CF = Esc-seen (017E:A91D); when idle it
    /// returns CF=0 (017E:A92B `clc`). Returns the target's CF as a bool;
    /// the main loop tests it with jb at 017E:0773/0792.
    /// </summary>
    public bool PaceWhileMusicBusy(ushort scriptWord)
    {
        // 017E:A92D: cmp byte [5FE3],0 — jns taken iff status < 0x80.
        if (_chain.MusicStatus >= 0x80)
        {
            BusyPacingLoop(scriptWord);
            return _escSeen == 1; // 017E:A91D: cmp [552C],1; cmc; ret
        }

        return false; // 017E:A92B: clc; ret
    }

    /// <summary>
    /// 017E:A924 gate (`cmp byte [5FE3],0; jns A8D6`) — the mirror of
    /// <see cref="PaceWhileMusicBusy"/>: when the music status is idle
    /// (&lt; 0x80) the target runs the idle pacing loop (017E:A8F2) and
    /// returns CF = Esc-seen; when busy it returns CF=0. The main loop
    /// tests it with jae at 017E:07C8.
    /// </summary>
    public bool PaceWhileMusicIdle(ushort waitSeed)
    {
        if (_chain.MusicStatus < 0x80)
        {
            IdlePacingLoop(waitSeed);
            return _escSeen == 1; // 017E:A91D
        }

        return false; // 017E:A92B: clc; ret
    }

    /// <summary>
    /// 017E:A8D6 — WaitForInputActivity: the set-manager tail reached from the
    /// 08AC/08E8 call sites. The target inlines A983 (clear last-key slot) at
    /// entry, runs the same idle pacing loop (017E:A8F2) as
    /// <see cref="PaceWhileMusicIdle"/>, and exits via A90D (which also
    /// clears the slot and runs the A214 activity hook). The final
    /// 017E:A91D `cmp byte [552C],1; cmc; ret` makes CF = Esc-seen, exactly
    /// like <see cref="PaceWhileMusicIdle"/>.
    ///
    /// The AE77/AE8A trampolines (split save/restore around the pacing body)
    /// are net-transparent for the register file and need no model state.
    /// </summary>
    public bool WaitForInputActivity(ushort waitSeed)
    {
        IdlePacingLoop(waitSeed);
        return _escSeen == 1; // 017E:A91D: cmp byte [552C],1; cmc; ret
    }

    /// <summary>
    /// DS:0x552B — the last-key scancode slot. AFA0's loop head tests it
    /// (`cmp byte [552B],0`) every iteration; a non-zero slot means a key
    /// arrived and the tail clears it (017E:A983) and returns CF=0.
    /// </summary>
    public byte LastKeySlot => _keyboard.LastKeyScancode;

    /// <summary>017E:A983 — `mov byte [552B],0; ret` (clear last-key slot).</summary>
    public void ClearLastKeySlot() => _keyboard.ClearLastKeyScancode();

    // ---- the two pacing loops ------------------------------------------------

    /// <summary>
    /// 017E:A937 — busy pacing loop. Entry clears the last-key slot (the
    /// target inlines A983's body at A937). Each iteration recomputes the
    /// pacing threshold from the live music-tick words, exits when the
    /// script word is <= threshold (017E:A965 `jbe A90D`), runs an
    /// activity check, and spins until the engine clock advances past the
    /// value captured at the loop head (017E:A97A).
    ///
    /// The activity-check carry path (017E:A970) splits on the Esc-seen
    /// latch: Esc seen -> exit the loop; any other key pending -> clear
    /// the last-key slot (017E:A977) and keep spinning.
    /// </summary>
    private void BusyPacingLoop(ushort scriptWord)
    {
        // Browser cooperative chunking (plan step 3): the clock spin may throw
        // WalkYieldException when the host slice is exhausted; the spin position
        // (clockAtHead) is saved so the next pump tick resumes mid-gate. Desktop
        // never throws, so the desktop flow is unchanged.
        bool resumed = _busyLoopPending;
        _busyLoopPending = false;
        ushort clockAtHead = resumed ? _busyLoopClockAtHead : (ushort)0;
        if (!resumed)
        {
            _keyboard.ClearLastKeyScancode(); // 017E:A937 (inlined A983 body)
        }
        _pacingDiag = $"busy(word=0x{scriptWord:X4},thr=0x{ComputePacingThreshold():X4},it=0)";

        while (true)
        {
            if (!resumed)
            {
                // 017E:A941 loop head: push word [54BF] — the clock is captured
                // HERE, per iteration (the spin at A97A waits for THIS value).
                clockAtHead = _chain.EngineClockLow;
            }

            resumed = false;
            ushort threshold = ComputePacingThreshold();
            _busyIters++;
            _pacingDiag = $"busy(word=0x{scriptWord:X4},thr=0x{threshold:X4},it={_busyIters})";
            if (scriptWord <= threshold)
            {
                break; // 017E:A965: cmp BX,DX; jbe A90D
            }

            bool carry = ActivityCheck(); // 017E:A967: call A88D
            if (carry)
            {
                if (_escSeen == 1)
                {
                    break; // 017E:A970: jae A90D (Esc seen)
                }

                _keyboard.ClearLastKeyScancode(); // 017E:A977: call A983 — other key: clear and keep going
            }

            try
            {
                WaitForClockChange(clockAtHead); // 017E:A97A: cmp AX,[54BF]; je self
            }
            catch (WalkYieldException)
            {
                _busyLoopPending = true;
                _busyLoopClockAtHead = clockAtHead;
                throw;
            }
        }

        ExitPacingPath(); // 017E:A90D
    }

    /// <summary>
    /// 017E:A8F2 — idle pacing loop. Entry clears the last-key slot
    /// (017E:A8DB) and conditionally calls 017E:A214 (017E:A8DE gate).
    /// The loop accumulates a 16-bit "budget" seeded with the caller's
    /// script word: each iteration captures the clock, runs an activity
    /// check (any pending key exits — 017E:A8FA `jb A90D`), spins until
    /// the clock advances, then adds the spin's negative delta to the
    /// budget; the loop continues while the addition carries (budget >=
    /// delta) and exits the moment a spin's delta exceeds the remaining
    /// budget (017E:A909 `add CX,AX; jb A8F2`).
    /// </summary>
    private void IdlePacingLoop(ushort waitSeed)
    {
        // Browser cooperative chunking (plan step 3): the clock spin may throw
        // WalkYieldException when the host slice is exhausted; the spin position
        // and budget are saved so the next pump tick resumes mid-gate. Desktop
        // never throws, so the desktop flow is unchanged.
        bool resumed = _idleLoopPending;
        _idleLoopPending = false;
        if (!resumed)
        {
            _keyboard.ClearLastKeyScancode(); // 017E:A8DB (inlined A983 body)

            // 017E:A8DE: cmp byte [3977],0; jne A8EC — A214 runs only when the
            // gate byte is zero (live demo: never).
            if (_gateByte3977 == 0)
            {
                A214Hook?.Invoke(); // 017E:A8E6: call A214
            }
        }

        ushort budget = resumed ? _idleLoopBudget : waitSeed; // 017E:A8EC: pop CX (the caller's script word)
        _pacingDiag = $"idle(seed=0x{waitSeed:X4},budget=0x{budget:X4})";

        while (true)
        {
            ushort clockAtHead;
            if (!resumed)
            {
                clockAtHead = _chain.EngineClockLow; // 017E:A8F2: push [54BF]
            }
            else
            {
                clockAtHead = _idleLoopClockAtHead;
            }

            if (ActivityCheck())
            {
                break; // 017E:A8FA: jb A90D — any pending key exits
            }

            try
            {
                WaitForClockChange(clockAtHead); // 017E:A900 spin: while clock == clockAtHead
            }
            catch (WalkYieldException)
            {
                _idleLoopPending = true;
                _idleLoopClockAtHead = clockAtHead;
                _idleLoopBudget = budget;
                throw;
            }

            resumed = false;

            // 017E:A909: add CX,AX — AX = (ushort)(clockAtHead - clock),
            // i.e. the negative of this spin's delta. CF=1 (loop) iff the
            // sum overflowed, i.e. iff budget >= delta.
            ushort negativeDelta = (ushort)(clockAtHead - _chain.EngineClockLow);
            int sum = budget + negativeDelta;
            budget = (ushort)sum;
            if (sum > 0xFFFF)
            {
                continue; // 017E:A909: jb A8F2 — budget still covers the spin
            }

            break; // budget exhausted -> fall through to A90D
        }

        ExitPacingPath(); // 017E:A90D
    }

    /// <summary>
    /// 017E:A90D — shared pacing exit path: clear the last-key slot
    /// (A90D `call A983`), conditionally call 017E:ADDC (A910 gate on the
    /// DS:0x3977 byte), then the AE8A trampoline + A91D carry reader —
    /// both absorbed by the managed convention (the gates return the
    /// Esc-seen bool directly).
    /// </summary>
    private void ExitPacingPath()
    {
        _keyboard.ClearLastKeyScancode(); // 017E:A90D
        if (_gateByte3977 == 0)
        {
            AddcHook?.Invoke(); // 017E:A917: call ADDC (017E:ADDC)
        }

        // 017E:A91A: call AE8A — the trampoline's six pushes/pops are net
        // register-neutral; its only leaked effect is the CF produced by
        // 017E:A91D, which the gate methods return as EscapeSeen.
    }

    /// <summary>
    /// 017E:A943-A965 — the busy loop's per-iteration threshold:
    /// `(([5FE4] &lt;&lt; 4) with 16-bit wrap) | ((((0x60 - [5FE6])) &amp; 0xFF) / 6 &amp; 0x0F)`.
    /// The `or DL,AL` at A965 touches only the low byte of DX; the quotient
    /// term is <= 0x0F and the shifted term's low nibble is always 0, so
    /// the OR is exact.
    /// </summary>
    private ushort ComputePacingThreshold()
    {
        // 017E:A943: mov AX,0x60; sub AX,[5FE6]; 017E:A947: xor AH,AH.
        byte quotient = (byte)(((0x60 - _chain.MusicValue2) & 0xFF) / 6); // 017E:A94B: div DL (DL=6)
        quotient &= 0x0F; // 017E:A950: and AL,0x0F

        // 017E:A952: mov DX,[5FE4]; four `shl DX,1` = 16-bit wrapped <<4.
        ushort shifted = (ushort)(_chain.MusicValue1 << 4);
        return (ushort)((shifted & 0xFF00) | ((shifted | quotient) & 0x00FF)); // 017E:A965: or DL,AL
    }

    /// <summary>
    /// The busy/idle loops' clock spin (017E:A97A / 017E:A900): wait until
    /// the engine's low clock word differs from <paramref name="observedClock"/>.
    /// </summary>
    private void WaitForClockChange(ushort observedClock)
    {
        ClockWaitHook?.Invoke(observedClock);
    }
}