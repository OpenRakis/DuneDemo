using DuneRepro.Engine.Core;

namespace DuneRepro.Engine.Music;

/// <summary>
/// Pattern-sequencer half of the 209E AdLib module player: the public entry
/// points the engine drives (Pump / QueryStatus / Tick / InstallMusic /
/// ReadPlayerStatus), the module relocate pass, the voice restart, the timer
/// tick and the per-advance sequencer walk.
///
/// Each method mirrors one region of the cfg graph (files/209e_graph.txt);
/// the target addresses are in the comments. Segment tags (DS/ES/CS) are
/// dissolved: the module image is indexed directly, the player workspace is
/// the named fields of this class.
/// </summary>
public sealed partial class AdlibModulePlayer
{
    // ------------------------------------------------------------------
    // 209E:02A8 (blocks 1008 -> 1115 -> 1120) — install the music driver
    // ------------------------------------------------------------------

    /// <summary>
    /// 209E:02A8 — the veneer entry the engine calls to start the music: three
    /// AdLib register writes (0x01&lt;-0x20 timer/control, 0xBD&lt;-0x00,
    /// 0x08&lt;-0x40), then falls into QueryStatus.
    /// </summary>
    public void InstallMusic()
    {
        WriteOplRegister(0x01, 0x20); // 02A8: mov AX,0x2001; call 08DC
        WriteOplRegister(0xBD, 0x00); // 02AD: mov AX,0x00BD; call 08DC
        WriteOplRegister(0x08, 0x40); // 02B2: mov AX,0x4008; call 08DC
        QueryStatus();                 // falls into 02BA
    }

    // ------------------------------------------------------------------
    // 209E:02BA (block 1125) / 209E:02C3 (block 1184) — status
    // ------------------------------------------------------------------

    /// <summary>
    /// 209E:02BA — clear the status byte, re-initialise all nine voice
    /// frequencies, and report the status (02C3 reads it back). Always 0 for
    /// this driver: nothing on this path ever sets the status byte non-zero
    /// after the clear (only the pump's tail at 02F5 does, and it is not on
    /// this path).
    ///
    /// Oracle-verified 2026-12-27 (MCP disassembly, runtime player segment
    /// 20A2:02BA): the clear/read use a CS SEGMENT OVERRIDE
    /// (`2E C6 06 97 01 00` = `mov byte ptr CS:[0x0197],0`), NOT a DS or
    /// [BX+0x197] form — the write always lands in the player's own segment
    /// regardless of the caller's DS, so the dissolved-field model below is
    /// exact. (The step2 plan's "write lands in engine memory via BX" premise
    /// was a mis-transcription; 017E:02BA is BSS zeros.)
    /// </summary>
    public byte QueryStatus()
    {
        _statusByte = 0;                    // 02BA: mov byte ptr CS:[0x0197],0 (2E-prefix)
        InitializeAllVoiceFrequencies();     // 02BD: call 07D3
        return _statusByte;                  // 02C3: mov AL,byte ptr CS:[0x0197]
    }

    /// <summary>209E:02C3 — read the player status byte (player-segment
    /// CS:0x197 in the target; a dissolved named field here).</summary>
    public byte ReadPlayerStatus() => _statusByte;

    /// <summary>DS:0x11C — current row word (song-position probe for lockstep
    /// comparison against the live oracle; the oracle exposes the same word at
    /// its runtime player segment 0x20A2:0x11C).</summary>
    public int RowWord => _rowWord;

    // ------------------------------------------------------------------
    // 209E:02C8 (blocks 6535 -> 6718 -> 7440) — the pump
    // ------------------------------------------------------------------

    /// <summary>
    /// 209E:02C8 — the pump the engine calls with the mode bit (the target's
    /// AL at entry). The target normalises by pushing DS/CS and re-establishing
    /// DS=player, ES=module-tag; here the module is the <see cref="_module"/>
    /// array and the player state is the named fields, so the normalisation is
    /// automatic: the module cursor starts at 0 and every module read goes
    /// through the module image.
    ///
    /// Sequence: seed the event counter with the mode bit; record the module
    /// header base (always 2 — the nine per-voice event-stream pointers live at
    /// module offsets 0x02..0x12); record the instrument-table base (module word
    /// 0 = 0x621C); relocate + restart the voices; clear the backup count; run
    /// one sequencer advance; set the status byte to 0x80. Returns 0x80.
    /// </summary>
    public byte Pump(byte modeBit)
    {
        _eventCounterByte = modeBit;      // 02C8: mov byte ptr DS:[0x0198],AL
        _moduleCursor = 2;                 // 02CB: add SI,2 (SI normalised to 0 at entry)
        // DS:0x0112 = SI — the module header base (always 2; dissolved into
        // the constant: every ES:[BX+0x2A/0x2C/0x2E/0x30] read in this driver
        // resolves to module offset 0x2C/0x2E/0x30/0x32).
        _moduleCursor = 0;                 // 02D5: sub SI,2
        _moduleCursor = ModuleWordAt(0);  // 02D8: add SI,word ptr ES:[SI] — module word 0
        _instrumentTableBase = _moduleCursor; // 02DB: mov word ptr DS:[0x0116],SI
        RelocateAndRestartVoices();        // 02DE: call 02FC (which falls into 032D)

        _tickAccumulator = 0;              // 02EC: xor AX,AX; mov word ptr DS:[0x011A],AX
        _backupCountWord = 0;              // 02EF: mov word ptr DS:[0x0120],AX
        AdvanceSequencer();                 // 02EF: call 0388

        _statusByte = 0x80;                // 02F5: mov byte ptr DS:[0x0197],0x80
        return 0x80;                        // 02F5: AL=0x80; pop DS; ret far
    }

    // ------------------------------------------------------------------
    // 209E:02FC (blocks 6548 -> 6565 -> 6561 -> 6559 -> 6567) + 032D
    // ------------------------------------------------------------------

    /// <summary>
    /// 209E:02FC — relocate the nine per-voice event-stream pointers and restart
    /// the voices. The target's lds/lods/stos segment dance (push DS / pop ES)
    /// only ever moved between the player workspace and the module image; here
    /// the module words are read directly and the relocated pointers land in the
    /// voice records.
    ///
    /// The relocate pass reads the nine header words at module offsets
    /// 0x02..0x12 (the per-voice event-stream pointers): each non-zero word w
    /// becomes w+2 (the target adds BP=2, the header base, to every non-zero
    /// word; a zero word stores 0 — the je at 030E skips only the add).
    /// </summary>
    private void RelocateAndRestartVoices()
    {
        // 02FC: lds SI,[0112] — SI=2 (module header base), DS=module tag (dissolved)
        // 6548: mov BP,SI; mov DI,0x01BE; mov CX,9
        const int headerBase = 2;
        for (int voice = 0; voice < 9; voice++)
        {
            // 6565 (030B): lods AX,word ptr DS:[SI] — module header word
            int pointer = ModuleWordAt(headerBase + 2 * voice);

            // 6565: or AX,AX; je short 0x0312 — a zero pointer stores 0 (the
            // add is skipped); 6561 (0310): add AX,BP — otherwise pointer+2.
            if (pointer != 0)
            {
                pointer += headerBase;
            }

            // 6559 (0312): stos word ptr ES:[DI],AX — store into the voice's
            // relocated event-stream pointer (workspace 0x1BE+2v).
            _voices[voice].EventBase = pointer;
        }

        // 6567 (0315): DI=0x01D0, CL=9, AX=0x00FF, rep stos — nine words of
        // 0x00FF over workspace 0x1D0..0x1FF: every voice's last-instrument
        // byte (+0x36) becomes 0xFF and every pending-note byte (+0x37) 0.
        for (int voice = 0; voice < 9; voice++)
        {
            _voices[voice].LastInstrument = 0xFF;
            _voices[voice].PendingNote = 0;
        }

        // 6567: DI=0x01F4, CL=9, AX=0, rep stos — nine zero words over
        // workspace 0x1F4..0x205: every voice's vibrato counter (+0x5A) and
        // envelope-depth byte (+0x5B) become 0.
        for (int voice = 0; voice < 9; voice++)
        {
            _voices[voice].VibratoCounter = 0;
            _voices[voice].VibratoField5B = 0;
        }

        // 6567: pop DS; les SI,[0112] — SI=2, ES=module tag (dissolved);
        // falls through into 032D (RestartVoices).
        RestartVoices();
    }

    // ------------------------------------------------------------------
    // 209E:032D (blocks 18812 -> 6593 -> 6589 -> 6710 -> 6587 -> 6595)
    // ------------------------------------------------------------------

    /// <summary>
    /// 209E:032D — restart all nine voices: row=1, rows-remaining=0x60, and
    /// each voice's countdown set to 0xFFFF, its event cursor parked at the
    /// relocated pointer, and — for voices with a non-zero pointer — one event
    /// decoded from the stream (the 0797 kernel) with the countdown incremented
    /// afterwards (the inc-word at 0352 operates on the same word).
    /// </summary>
    private void RestartVoices()
    {
        _rowWord = 1;               // 032D: mov word ptr DS:[0x011C],1
        _rowsRemainingByte = 0x60; // 0333: mov word ptr DS:[0x011E],0x0060

        for (int voice = 0; voice < 9; voice++)
        {
            _currentVoice = voice;
            ref VoiceState state = ref _voices[voice];

            // 6593 (033F): mov SI,[DI+0x24] — the relocated pointer
            int eventBase = state.EventBase;

            // 6593: mov word ptr DS:[DI+0x12],SI — park the event cursor
            state.EventCursor = eventBase;

            // 6593: C7 05 FF FF — mov word ptr [DI],0xFFFF. In 16-bit ModRM,
            // mod=00 rm=101 is register-indirect [DI] (DirectEA absolute is
            // rm=110); DI = 0x19A + 2*voice, so [DI] is the voice's countdown
            // word directly.
            state.Countdown = 0xFFFF;

            // 6593: or SI,SI; je short 0x0356 — a zero pointer skips the decode
            if (eventBase == 0)
            {
                continue;
            }

            // 6589 (034D): mov AX,CX; call 0797 — decode one event. The
            // mov AX,CX / mov CX,AX pair around the call is load-bearing: the
            // kernel at 0797 preserves AX (push AX / pop AX) but CLOBBERS CX,
            // and CX holds the loop counter (mov CX,9) that drives `loop`. The
            // pair stashes the counter in AX across the call and restores it.
            // (In C# the managed for-loop is immune, so only the call remains.)
            //
            // 6593 (033F): mov SI,[DI+0x12] — the target RELOADS SI (the module
            // cursor model) from the voice record on every voice iteration, so
            // each voice's restart decode walks its own event stream. Park the
            // cursor accordingly before the kernel call.
            _moduleCursor = eventBase;
            DecodeEventCountdown();

            // 6710 (0352): inc word ptr DS:[DI] — the countdown word just
            // decoded is incremented.
            state.Countdown = (state.Countdown + 1) & 0xFFFF;
        }
    }

    // ------------------------------------------------------------------
    // 209E:035C (blocks 1672 -> 1681 -> 1687 -> 7514 -> 1679) — the tick
    // ------------------------------------------------------------------

    /// <summary>
    /// 209E:035C — the music tick the PIT timer chain drives at ~200.3 Hz.
    ///
    /// Gate: while the status byte is negative (0x80 after a pump), the gate
    /// byte — the HIGH byte of the 0x11A accumulator word — is decremented;
    /// the sequencer advance runs only while the decrement result is negative
    /// (SF=1). Each advance adds the module's tempo word to the accumulator,
    /// feeding the gate back, so it settles into a short cycle (~4 ticks for
    /// WORMINTR's 0x0409 word): advance ≈ 49.6 Hz, rows ≈ 0.52/s. The
    /// advance is one sequencer walk (0388).
    /// Returns (status, row, rows-remaining) for the engine's watchdog.
    /// </summary>
    public MusicTickResult Tick()
    {
        // 1672 (035C): mov AL,byte ptr DS:[0x0197]; or AL,AL; jns short 0x037E
        if ((_statusByte & 0x80) != 0)
        {
            // 1681 (0368): dec byte ptr DS:[0x011B]; jns short 0x037E — the
            // gate byte is the HIGH byte of the 0x11A accumulator word; the dec
            // touches only it (8-bit wrap 0x00 -> 0xFF) and the advance runs
            // only while the result is negative.
            int gate = ((_tickAccumulator >> 8) - 1) & 0xFF;
            _tickAccumulator = (ushort)((_tickAccumulator & 0x00FF) | (gate << 8));
            if ((gate & 0x80) != 0)
            {
                // 1687 (036E): push DX,SI,DI,BP,ES; call 0388 — one sequencer
                // advance. The register pushes are dissolved (the handler state
                // lives in named fields).
                AdvanceSequencer();
            }
        }

        // 1679 (037E): mov BX,[011C]; mov CX,[011E]; pop DS; ret far — the
        // engine records (status, row, rows-remaining).
        return new MusicTickResult(_statusByte, (ushort)_rowWord, (ushort)_rowsRemainingByte);
    }

    // ------------------------------------------------------------------
    // 209E:0388 (blocks 1695 -> 6738 -> 6757 -> ... -> 6747/6759/6770)
    // ------------------------------------------------------------------

    /// <summary>
    /// 209E:0388 — one sequencer advance: apply the row marker, walk the nine
    /// voices, decrement the row countdown, and roll the row counter when the
    /// pattern's rows are exhausted.
    ///
    /// The voice walk (blocks 6757/6743/6755/7207/6747/6741/6749/6765/12796)
    /// is a loop-fragment family in the graph: one LOOP instruction at 03CF
    /// (and its vibrato-path twin at 0409) drives it. Per voice:
    ///   - dec the countdown; non-zero -> the vibrato path may recompute pitch;
    ///   - zero -> the event path fetches control words until the voice's
    ///     countdown is non-zero again (the re-fetch loop at 7207);
    ///   - then advance to the next voice.
    /// </summary>
    private void AdvanceSequencer()
    {
        // 1695 (0388): les BX,[0112] — BX=Word0112=2 (module data offset),
        // ES=Word0114 (module segment); mov AX,ES:[BX+0x30] — the module's
        // tempo word at image offset 0x32 (0x0409 for WORMINTR); add word
        // ptr DS:[0x011A],AX — the accumulator's HIGH byte is the gate byte
        // 0x11B, so this add feeds the gate (AX>>8)+carry per advance,
        // pinning the advance rate at ~200.3/(AX>>8) Hz. Per-track: each
        // module's 0x32 word encodes its own tempo.
        _tickAccumulator = (ushort)(_tickAccumulator + ModuleWordAt(0x32));
        _currentVoice = 0;            // 0398: mov DI,0x019A
        ApplyRowMarker();             // 039B: call 040C

        // 6738 (039A): mov CX,9 — the nine-voice walk. The loop target is
        // 039D (6757), so this initialisation runs once.
        for (int voice = 0; voice < 9; voice++)
        {
            _currentVoice = voice;
            ref VoiceState state = ref _voices[voice];

            // 6757 (039D): dec word ptr DS:[DI] — the voice's countdown word.
            state.Countdown = (state.Countdown - 1) & 0xFFFF;

            if (state.Countdown != 0)
            {
                // 6741 (03DF): cmp byte ptr DS:[DI+0x5A],0; je short 0x03CA —
                // the vibrato path runs only while the envelope counter is
                // non-zero.
                if ((state.VibratoCounter & 0xFF) != 0)
                {
                    // 6749 (03E5): mov SI,[DI+0x12]; or SI,SI; je short 0x03CA
                    int cursor = state.EventCursor;
                    if (cursor != 0)
                    {
                        // 6765 (03EC): push CX,DI; dec byte ptr DS:[DI+0x5A]
                        state.VibratoCounter = (byte)(state.VibratoCounter - 1);

                        // 6765: mov AX,word ptr DS:[DI+0x6C]; add AL,AH;
                        // mov byte ptr DS:[DI+0x6C],AL — the phase accumulator
                        // adds its low and high bytes; only the low byte is
                        // written back (the high byte at +0x6D is instrument
                        // data owned by class 4).
                        int phaseWord = state.VibratoPhase | (state.Record6D << 8);
                        int phaseSum = (phaseWord & 0xFF) + ((phaseWord >> 8) & 0xFF);
                        state.VibratoPhase = phaseSum & 0xFF;

                        // 6765: mov DX,DI; sub DX,0x19A; shr DX,1; call 06A5 —
                        // recompute the voice's pitch (the entry AL the target
                        // carries into 06A5 is the phase sum).
                        ComputeVoicePitch(voice, phaseSum & 0xFF);
                    }
                }
                // 6747 (03CA): add DI,2; loop — next voice.
            }
            else
            {
                // 6743 (03A1): mov SI,[DI+0x12]; or SI,SI; je short 0x03CA —
                // a zero event cursor parks the voice (skip to next).
                while (true)
                {
                    int cursor = _voices[voice].EventCursor;
                    if (cursor == 0)
                    {
                        break; // 6747: next voice
                    }

                    // 6755 (03A8): push CX,DI; lods AX,word ptr ES:[SI] —
                    // fetch the control word and advance the module cursor past
                    // it (the lods is ES-prefixed: a module read).
                    int controlWord = ModuleWordAt(cursor);
                    _moduleCursor = (cursor + 2) & 0xFFFF;

                    // 6755: mov DX,DI; sub DX,0x19A; shr DX,1 — voice index;
                    // mov BX,AX; and BX,0x70; shr BX,1 x3 — BX=(W&0x70)>>3 =
                    // class*2, the byte offset into the dispatch word table.
                    // call near word ptr DS:[BX+0x122] — dispatch.
                    DispatchEvent(voice, controlWord);

                    // 7207 (03C3): pop DI,CX; cmp word ptr DS:[DI],0;
                    // je short 0x03A1 — re-fetch while the voice's countdown is
                    // still zero (data-driven: terminates because 0797 always
                    // consumes at least one payload byte, moving the cursor).
                    if (_voices[voice].Countdown != 0)
                    {
                        break; // 6747: next voice
                    }
                }
            }
        }

        // 6759 (03CF): dec byte ptr DS:[0x011E]; jne short 0x03DE — rows
        // remaining decrements each advance; the row counter rolls only when it
        // reaches zero.
        _rowsRemainingByte = (byte)(_rowsRemainingByte - 1);
        if (_rowsRemainingByte != 0)
        {
            return; // 6768 (03DE): ret
        }

        // 6770 (03D5): mov word ptr DS:[0x011E],0x60; inc word ptr DS:[0x011C]
        _rowsRemainingByte = 0x60;
        _rowWord = (_rowWord + 1) & 0xFFFF;
        // 6768 (03DE): ret
    }

    // ------------------------------------------------------------------
    // 209E:040C (blocks 1701 -> 1706 -> 1717 -> 1723; dead path 1704 -> 1714)
    // ------------------------------------------------------------------

    /// <summary>
    /// 209E:040C — apply the module's row marker. The driver compares the
    /// current row against module header words 0x2C/0x2E and, on a match at the
    /// pattern head (rows-remaining == 0x60), snapshots the live countdown +
    /// cursor words into the backup region (0x284..0x2A7) via an 18-word rep
    /// movs. For this module the backup count always ends 0, so the restore path
    /// (1704, backup -&gt; live) never fires — transcribed literally anyway.
    /// </summary>
    private void ApplyRowMarker()
    {
        // 1701 (040C): cmp word ptr DS:[0x0120],0; jne short 0x043E
        if (_backupCountWord != 0)
        {
            // 1704 (043E): mov AX,ES:[BX+0x2C] — module word 0x2E;
            // cmp AX,[011C]; jne ret — fires only on a row match.
            if (ModuleWordAt(0x2E) == _rowWord)
            {
                // 1714 (0448): dec word ptr DS:[0x0120]
                _backupCountWord = (_backupCountWord - 1) & 0xFFFF;

                // 1723's rep movs, mirrored: backup -> live (18 words).
                CopyBackupToLive();

                // AX=ES:[BX+0x2A] — module word 0x2C; mov [011C],AX
                _rowWord = ModuleWordAt(0x2C);
            }

            return;
        }

        // 1706 (0412): mov AX,ES:[BX+0x2A] — module word 0x2C;
        // cmp AX,[011C]; jne ret
        if (ModuleWordAt(0x2C) != _rowWord)
        {
            return;
        }

        // 1717 (0421): cmp word ptr DS:[0x011E],0x60; jne ret — pattern head only
        if (_rowsRemainingByte != 0x60)
        {
            return;
        }

        // 1723 (0427): push DI; push ES; mov SI,DI; add DI,0xEA; push DS;
        // pop ES; mov CX,0x12; rep movs — live -> backup (18 words: the nine
        // countdown words and nine event-cursor words).
        CopyLiveToBackup();

        // AX=ES:[BX+0x2E] — module word 0x30; dec AX; mov [0120],AX
        _backupCountWord = (ModuleWordAt(0x30) - 1) & 0xFFFF;
    }

    /// <summary>18-word rep movs, live -&gt; backup (040C path 1723).</summary>
    private void CopyLiveToBackup()
    {
        for (int voice = 0; voice < 9; voice++)
        {
            _backupCountdown[voice] = _voices[voice].Countdown;
            _backupEventCursor[voice] = _voices[voice].EventCursor;
        }
    }

    /// <summary>18-word rep movs, backup -&gt; live (040C dead path 1704).</summary>
    private void CopyBackupToLive()
    {
        for (int voice = 0; voice < 9; voice++)
        {
            _voices[voice].Countdown = _backupCountdown[voice];
            _voices[voice].EventCursor = _backupEventCursor[voice];
        }
    }
}