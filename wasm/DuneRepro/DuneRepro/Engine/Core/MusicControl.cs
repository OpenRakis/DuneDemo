using System;

namespace DuneRepro.Engine.Core;

/// <summary>
/// The 017E-side music control block: owns the DS:0x5FE0..0x5FE8 music
/// state slots, probes whether sound is enabled, pumps music events into
/// the 209E AdLib/OPL2 player segment, and runs the (dead-in-practice)
/// player watchdog.
///
/// Every method here is one function of the target, named by what it
/// performs; the target address is in each comment. The player entries
/// themselves (209E:02BA status query, 209E:02C8 status pump, 209E:035C
/// tick — reached through the DS far-pointer table at 0x44B8/0x44BC/0x44C0)
/// live in the 209E segment and are modelled here as hooks until that
/// segment is ported.
///
/// Data slots owned (DS = 0x0D48):
///   0x5FE0 previous music event byte   — written only at 017E:8482
///   0x5FE1 last recorded status byte   — zeroed at 017E:8499, stored at 017E:8443
///   0x5FE2 music mode flag byte        — BSS-initialised 0; the cfg graph has
///                                         ZERO writers, so it stays 0 forever
///                                         and the 017E:8382 watchdog is dead code
///                                         by graph proof (live-verified: 0).
///   0x5FE8 watchdog timestamp word
///   0x43F0 watchdog cursor word        — EXE image initialises it to 0x43DC
///                                         (the table head); never written at
///                                         runtime because the watchdog gate
///                                         ([5FE2]==0) short-circuits first.
///   0x43DC..0x43EF permutation table   — 10-byte pattern x2, EXE initial data:
///                                         09 06 08 01 04 03 07 05 02 FF, twice.
///   0x5FDC/0x5FDE music buffer far ptr — null until the EMS manager maps the
///                                         page frame (017E:B763 sets it to
///                                         4000:[B6B7]) or 017E:845D heap-allocates
///                                         0x9C50 bytes through 017E:BA52.
/// </summary>
public sealed class MusicControl
{
    private readonly PitTimerChain _chain;
    private readonly DemoRandom _random;

    // DS:0x5FE0 — previous music event byte (017E:8482: pop AX; mov [5FE0],AL).
    private byte _previousMusicEvent;

    // DS:0x5FE1 — last recorded status byte (017E:8499 zeroes it on every
    // bridge call; 017E:8443 stores the pumped event into it).
    private byte _recordedStatus;

    // DS:0x5FE2 — music mode flag. No writer exists anywhere in the cfg
    // graph; live value 0 after hours of execution. Read at 017E:8382
    // (watchdog gate), 017E:83B1 (test bit 1), 017E:8443 (bit 0 to the
    // player). The field is deliberately never assigned: BSS-initialised
    // 0 with zero graph writers means it stays 0 forever.
#pragma warning disable CS0649 // field never assigned — graph proves no writers
    private byte _modeFlag;
#pragma warning restore CS0649

    // DS:0x5FE8 — watchdog timestamp (engine-clock low word, seeded by
    // 017E:8397, cleared by 017E:8454).
    private ushort _watchdogTimestamp;

    // DS:0x43F0 — watchdog cursor into the permutation table. EXE image
    // value 0x43DC; the walk never leaves [0x43DC,0x43E5] because the FF
    // sentinel at 0x43E5 resets it before it can reach the second pattern.
    private ushort _watchdogCursor = 0x43DC;

    // DS:0x43DC..0x43EF — the 20-byte permutation table (EXE initial
    // data, file offset 0x1027C): the 10-byte pattern 09 06 08 01 04 03
    // 07 05 02 FF appears twice. Only the first copy is ever walked (the
    // FF at 0x43E5 resets the cursor before the second copy is reached).
    private readonly byte[] _permutationTable =
    {
        0x09, 0x06, 0x08, 0x01, 0x04, 0x03, 0x07, 0x05, 0x02, 0xFF,
        0x09, 0x06, 0x08, 0x01, 0x04, 0x03, 0x07, 0x05, 0x02, 0xFF,
    };

    // DS:0x5FDC (segment) / 0x5FDE (offset) — the music buffer far
    // pointer. Null models the un-set state; the EMS manager path
    // (017E:B763) maps it to 4000:[B6B7] and 017E:845D heap-allocates
    // 0x9C50 bytes through 017E:BA52 when it is null.
    private byte[]? _musicBuffer;

    // --- hooks for the 209E player segment entries (final step) -----------

    /// <summary>DS far pointer 0x44BC -&gt; 209E:02BA. Polled by
    /// <see cref="MusicBridge"/>; returns the player's status byte in AL.</summary>
    public Func<byte>? PlayerStatusQuery { get; set; }

    /// <summary>DS far pointer 0x44B8 -&gt; 209E:02C8. Called by
    /// <see cref="StatusPump"/> with the mode bit (AL = [5FE2] &amp; 1)
    /// and the music buffer in ES:SI; returns the new status byte in AL.</summary>
    public Func<byte, byte>? PlayerStatusPumpHook { get; set; }

    /// <summary>DS far pointer 0x44C0 -&gt; 209E:035C. The per-timer-tick
    /// music call made from the INT 08 handler (017E:B933), gated by the
    /// NOS option; returns status/value1/value2 (AL/BX/CX) which
    /// PitTimerChain stores to DS:0x5FE3/0x5FE4/0x5FE6.</summary>
    public Func<MusicTickResult>? PlayerTick { get; set; }

    /// <summary>017E:BA15 — the music event interpreter, called with
    /// SI = event + 0x44 (it indexes the word table at DS:0x42A7).
    /// BA15 itself is ported as HeapManager.LoadResourceEntry, but this seam
    /// stays null on purpose: empirically (MCP oracle) the target's 8472
    /// caller fires exactly once per process lifetime (DS:0x5FE0 = 0x5FE1 = 4;
    /// 0 hits across full demo loops), and the wired one-shot
    /// LoadResourceEntry(0x44) stalls the walk gate — the model's DS:0x54B6
    /// heap cursor is unseeded (0), so Cmp8(0x44, 0) → CF=0 → the B55D seam →
    /// BB58 ReadFileRetry spins on Int21Open(null). The target's one-shot
    /// completes because its [54B6] = 0x4E (CF=1 → BBCE tail, no file I/O).
    /// Wiring prerequisite: live heap-state seeding (resource-loading tranche).
    /// Steady-state BA15 calls come only from the FetchSetElement path with
    /// resource-path ids (0x02..0x42; 0x41/0x42 index the DS:0x4323+ region
    /// past the seeded 62-entry directory — also resource-tranche work).</summary>
    public Action<int>? MusicEventInterpreter { get; set; }

    /// <summary>017E:BA52 — the demo's heap allocator, tail-called by
    /// <see cref="EnsureMusicBuffer"/> with CX = 0x9C50 when the music
    /// buffer is not yet mapped. BA52 itself is ported as
    /// HeapManager.PublishHeapTop (publishes the heap-top far pair
    /// {ES:[54AC],ES:[54AE]} to ES:DI, advances [54AE] by the paragraph
    /// count (CX+15)&gt;&gt;4, limit-checks against [54B0] → BB32). This seam
    /// stays null on purpose: empirically (MCP oracle breakpoint watch, 10 min
    /// across 2+ full demo loops) neither 845D nor BA52 is ever called in the
    /// live demo — the music buffer arrives through the EMS manager instead
    /// (017E:B763 maps DS:0x5FDC/0x5FDE to the EMS page frame; oracle shows
    /// [5FDC]=0x4000, [5FDE]=0xE000 → linear 0xE4000). The seam's
    /// Func&lt;int,byte[]&gt; shape also does not match the target's
    /// register-driven semantics (a tail-jmp allocator writing ES:DI and
    /// bumping the heap top, not a size→buffer factory), so wiring it would
    /// misrepresent the target's call graph. The default zeroed-array path in
    /// <see cref="EnsureMusicBuffer"/> is likewise never exercised (no
    /// callers).</summary>
    public Func<int, byte[]>? BufferAllocator { get; set; }

    // --- observed state (DS slots, read-only views) -----------------------

    /// <summary>DS:0x5FE0 — previous music event byte.</summary>
    public byte PreviousMusicEvent => _previousMusicEvent;

    /// <summary>DS:0x5FE1 — last recorded status byte.</summary>
    public byte RecordedStatus => _recordedStatus;

    /// <summary>DS:0x5FE2 — music mode flag (always 0 in the live demo:
    /// the cfg graph contains no writer).</summary>
    public byte ModeFlag => _modeFlag;

    /// <summary>DS:0x5FE8 — watchdog timestamp word.</summary>
    public ushort WatchdogTimestamp => _watchdogTimestamp;

    /// <summary>DS:0x43F0 — watchdog cursor word.</summary>
    public ushort WatchdogCursor => _watchdogCursor;

    /// <summary>DS:0x5FDC/0x5FDE — music buffer (null = far pointer null).</summary>
    public byte[]? MusicBuffer => _musicBuffer;

    public MusicControl(PitTimerChain chain, DemoRandom random)
    {
        _chain = chain;
        _random = random;

        // The target's wiring is fixed: the INT 08 handler (017E:B92C)
        // calls far DS:[44C0] -> 209E:035C on every tick (when NOS is
        // clear) and stores AL/BX/CX to DS:0x5FE3/0x5FE4/0x5FE6.
        // PitTimerChain.InvokeMusicTick models exactly that call+store.
        _chain.MusicTickHook = MusicTick;
    }

    /// <summary>The 209E:035C per-tick call, transported through
    /// PitTimerChain's MusicTickHook. Un-ported player -&gt; all-zero tick.</summary>
    private MusicTickResult MusicTick() => PlayerTick?.Invoke() ?? default;

    // --- 017E:84A8 -----------------------------------------------------

    /// <summary>
    /// 017E:84A8 — the sound-enabled probe. Returns the target's carry
    /// flag: true = muted (the callers <c>jb</c> past their work).
    /// 017E:84A8: mov BL,[3EC0] — the HIGH byte of the options word;
    /// 017E:84AD: test BL,0x10 — bit 0x1000 of the word (NOS keyword);
    /// 017E:84B1: test BL,3 — bits 0x0300 of the word (AdLib / bit 9);
    /// 017E:84B6: clc (sound on) / 017E:84B8: stc (muted).
    /// </summary>
    public bool IsSoundMuted()
    {
        byte highByte = (byte)(((int)_chain.Options >> 8) & 0xFF);
        if ((highByte & 0x10) != 0)
        {
            // NOS keyword: sound effects and music off.
            return true;
        }

        if ((highByte & 0x03) != 0)
        {
            // A sound output is selected (AdLib = 0x0100, or bit 9).
            return false;
        }

        // No output selected.
        return true;
    }

    // --- 017E:8499 -----------------------------------------------------

    /// <summary>
    /// 017E:8499 — the music bridge. Zeroes DS:0x5FE1 (last recorded
    /// status), polls the player through far pointer 0x44BC -&gt;
    /// 209E:02BA, and stores the returned AL into DS:0x5FE3.
    ///
    /// 017E:8499: push AX (the caller's AX is preserved across the call);
    /// 017E:849B: mov byte [5FE1],0;
    /// 017E:84A0: call far [44BC];
    /// 017E:84A3: mov [5FE3],AL;
    /// 017E:84A7: pop AX; ret.
    ///
    /// The target restores the caller's AX, so its return value is
    /// architecturally "nothing"; the port returns the polled status for
    /// convenience — every in-graph caller (017E:0759 main loop,
    /// 017E:83C7, 017E:8472) ignores it.
    /// </summary>
    public byte MusicBridge()
    {
        // 017E:849B: mov byte [5FE1],0.
        _recordedStatus = 0;

        // 017E:84A0: call far DS:[44BC] -> 209E:02BA.
        byte status = PlayerStatusQuery?.Invoke() ?? (byte)0;

        // 017E:84A3: mov [5FE3],AL.
        _chain.SetMusicStatus(status);

        // 017E:84A7: pop AX — the caller's AX survives in the target;
        // nothing to restore in the port.
        return status;
    }

    // --- 017E:842D -----------------------------------------------------

    /// <summary>
    /// 017E:842D — the music status pump. Entry AL = the music event byte
    /// (the watchdog passes the permutation-table byte it just read;
    /// 017E:83C7 passes the constant 4).
    ///
    /// 017E:842D: xor AH,AH (dead — AH is masked away by 017E:8447's
    /// `and AX,1` regardless);
    /// 017E:8430: call 84A8; 017E:8432: jb 845C (ret) — muted: skip;
    /// 017E:8434: cmp AL,[5FE1]; je 845C — event == recorded status: skip;
    /// 017E:843A: cmp AL,[5FE0]; je 8443 — event == previous event: skip
    ///         the restart;
    /// 017E:8440: call 8472 — new event: restart the event stream;
    /// 017E:8443: mov [5FE1],AL; les SI,[5FDC]; mov AL,[5FE2]; and AX,1;
    ///         call far [44B8] -> 209E:02C8;
    /// 017E:8454: mov [5FE3],AL; xor AX,AX; mov [5FE8],AX.
    /// </summary>
    public void StatusPump(byte musicEvent)
    {
        // 017E:8432: jb 845C — sound muted: the pump does nothing.
        if (IsSoundMuted())
        {
            return;
        }

        // 017E:8434: cmp AL,[5FE1]; je 845C — the player already reports
        // this event as its recorded status.
        if (musicEvent == _recordedStatus)
        {
            return;
        }

        // 017E:843A: cmp AL,[5FE0]; je 8443 — same event as last time:
        // skip the restart.
        if (musicEvent != _previousMusicEvent)
        {
            // 017E:8440: call 8472.
            Restart(musicEvent);
        }

        // 017E:8443: mov [5FE1],AL.
        _recordedStatus = musicEvent;

        // 017E:8445: les SI,[5FDC] — ES:SI = the music buffer far pointer
        // (modelled as the _musicBuffer array; null until mapped).
        // 017E:8448: mov AL,[5FE2]; and AX,1 — the mode bit 0.
        byte modeBit = (byte)(_modeFlag & 1);

        // 017E:844B: call far DS:[44B8] -> 209E:02C8.
        byte status = PlayerStatusPumpHook?.Invoke(modeBit) ?? (byte)0;

        // 017E:8454: mov [5FE3],AL; xor AX,AX; mov [5FE8],AX.
        _chain.SetMusicStatus(status);
        _watchdogTimestamp = 0;
    }

    // --- 017E:8472 -----------------------------------------------------

    /// <summary>
    /// 017E:8472 — restart the music event stream for a new event.
    /// The event byte (the target's entry AL, kept alive across the bridge
    /// call by 017E:8475's push AX / 017E:8482's pop AX) is threaded as
    /// the parameter instead of through the stack.
    ///
    /// 017E:8472: call 8499 (bridge — preserves the caller's AX = the
    ///         event byte through its own push/pop);
    /// 017E:8475: push AX (the event byte);
    /// 017E:8476: add AX,0x44; mov SI,AX — the interpreter's index key;
    /// 017E:8479: les DI,[5FDC] — the music buffer;
    /// 017E:847C: call 0xBA15 — the event interpreter (indexes the word
    ///         table at DS:0x42A7 by (event+0x44));
    /// 017E:8482: pop AX; mov [5FE0],AL — record the event as previous.
    /// </summary>
    private void Restart(byte musicEvent)
    {
        MusicBridge();

        // 017E:8476: add AX,0x44; mov SI,AX — the interpreter's index key.
        MusicEventInterpreter?.Invoke(musicEvent + 0x44);

        // 017E:8482: pop AX; mov [5FE0],AL.
        _previousMusicEvent = musicEvent;
    }

    // --- 017E:845D -----------------------------------------------------

    /// <summary>
    /// 017E:845D — ensure the music buffer exists.
    ///
    /// 017E:845D: call 84A8; 017E:8460: jb 845C (ret) — muted: skip;
    /// 017E:8462: mov DI,0x5FDC; mov AX,[DI]; or AX,[DI+2]; jne ret —
    ///         far pointer already set: skip;
    /// 017E:846C: mov CX,0x9C50; jmp 0xBA52 — heap-allocate 0x9C50 bytes.
    ///
    /// In the live demo the buffer instead arrives through the EMS manager:
    /// 017E:B763 sets DS:0x5FDC=0x4000 and DS:0x5FDE=[B6B7] (the EMS page
    /// frame). 017E:BA52 is not yet ported; the default model allocates a
    /// zeroed array of the requested size.
    /// </summary>
    public void EnsureMusicBuffer()
    {
        // 017E:8460: jb 845C — sound muted: no buffer.
        if (IsSoundMuted())
        {
            return;
        }

        // 017E:8462-017E:846A: far pointer non-null: nothing to do.
        if (_musicBuffer != null)
        {
            return;
        }

        // 017E:846C: mov CX,0x9C50; jmp 0xBA52.
        _musicBuffer = BufferAllocator?.Invoke(0x9C50) ?? new byte[0x9C50];
    }

    // --- 017E:8382 -----------------------------------------------------

    /// <summary>
    /// 017E:8382 — the player watchdog, called first by every scheduler
    /// pump (017E:A53F).
    ///
    /// 017E:8382: cmp byte [5FE2],0; je ret — mode flag zero: skip. The
    ///         cfg graph contains NO writer of [5FE2], so in the live demo
    ///         this gate is always taken and the rest of the routine is
    ///         dead code by graph proof (live-verified: 0 after hours).
    /// 017E:8389: cmp byte [5FE3],0; js ret — music status negative: skip.
    /// 017E:8390: mov AX,[5FE8]; or AX,AX; jne 839D — timestamp seeded?
    /// 017E:8397: mov AX,[54BF]; mov [5FE8],AX — seed with the engine
    ///         clock low word; the seed call then computes elapsed 0 and
    ///         returns.
    /// 017E:839D: sub AX,[54BF]; neg AX; cmp AX,0xC8; jb ret — elapsed
    ///         &lt; 200 ticks: skip.
    /// 017E:83A8: mov SI,[43F0]; lods AL — read the byte at the cursor.
    ///         or AL,AL; jns 83C0 — byte &gt;= 0: keep the walked cursor.
    /// 017E:83B1: mov SI,0x43DC; lods AL — byte &lt; 0 (the FF sentinel):
    ///         restart at the table head and consume its first byte.
    ///         test byte [5FE2],2; je 83C0 — mode bit 1 clear: no RNG burn.
    /// 017E:83BC: call 835B — mode bit 1 set: burn one RNG#1 draw.
    /// 017E:83C0: mov [43F0],SI; jmp 842D — store the cursor and pump
    ///         the table byte as a music event.
    /// </summary>
    public void Watchdog()
    {
        // 017E:8382: cmp byte [5FE2],0; je ret.
        if (_modeFlag == 0)
        {
            return;
        }

        // 017E:8389: cmp byte [5FE3],0; js ret — signed test.
        if ((sbyte)_chain.MusicStatus < 0)
        {
            return;
        }

        // 017E:8390: mov AX,[5FE8]; or AX,AX; jne 839D.
        if (_watchdogTimestamp == 0)
        {
            // 017E:8397: mov AX,[54BF]; mov [5FE8],AX — seed; the elapsed
            // computation below then yields 0 and returns.
            _watchdogTimestamp = _chain.EngineClockLow;
        }

        // 017E:839D: sub AX,[54BF]; neg AX; cmp AX,0xC8; jb ret.
        ushort elapsed = (ushort)(_chain.EngineClockLow - _watchdogTimestamp);
        if (elapsed < 200)
        {
            return;
        }

        // 017E:83A8: mov SI,[43F0]; lods AL — the walk reads DS:[SI]; the
        // cursor only ever ranges over [0x43DC,0x43E5] (the FF sentinel at
        // 0x43E5 resets it before the second pattern copy), so the table
        // array is the complete model of what the walk can read.
        ushort cursor = _watchdogCursor;
        byte tableByte = ReadTableByte(cursor);
        cursor++; // lods advances SI.

        if ((sbyte)tableByte < 0)
        {
            // 017E:83B1: mov SI,0x43DC; lods AL — restart at the table
            // head and consume its first byte (0x09).
            cursor = 0x43DC;
            tableByte = ReadTableByte(cursor);
            cursor++;

            // 017E:83B5: test byte [5FE2],2; je 83C0.
            if ((_modeFlag & 2) != 0)
            {
                // 017E:83BC: call 835B.
                AdvanceRng1();
            }
        }

        // 017E:83C0: mov [43F0],SI; jmp 842D.
        _watchdogCursor = cursor;
        StatusPump(tableByte);
    }

    /// <summary>The lods read of the watchdog walk. Only [0x43DC,0x43E5]
    /// is reachable (the FF sentinel resets the cursor); anything else
    /// reads as zero (BSS model) — unreachable in practice.</summary>
    private byte ReadTableByte(ushort cursor)
    {
        int index = cursor - 0x43DC;
        if ((uint)index < (uint)_permutationTable.Length)
        {
            return _permutationTable[index];
        }

        return 0;
    }

    // --- 017E:835B -----------------------------------------------------

    /// <summary>
    /// 017E:835B — burn one RNG#1 draw, result discarded.
    ///
    /// 017E:835B: mov BP,0x43DC; mov CX,0x12; mov BX,8; call 0xB005.
    /// B005 ignores BP and CX (it pushes CX only to overwrite it with
    /// 0xFFFF), so the setup is dead and the call is a pure RNG#1 advance
    /// (state DS:0x5E47) with BX=8 as the range.
    /// </summary>
    public void AdvanceRng1()
    {
        // 017E:8364: the call's return value is discarded by every caller.
        _ = _random.NextRanged(8);
    }

    // --- 017E:83C7 -----------------------------------------------------

    /// <summary>
    /// 017E:83C7 — bridge, then pump the constant event 4.
    ///
    /// 017E:83C7: call 8499; 017E:83CA: mov AL,4; jmp 842D.
    /// Called by the script handler at 017E:084F (a script-region word
    /// reachable through the main loop's script dispatch).
    /// </summary>
    public void PumpEvent4()
    {
        MusicBridge();
        StatusPump(4);
    }
}