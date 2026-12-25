using System;

namespace DuneRepro.Engine.Music;

/// <summary>
/// Event-dispatch half of the 209E AdLib module player: the control-word
/// dispatch table (DS:0x122) and its eight class handlers, plus the shared
/// kernels the handlers call — the volume envelope (05F6), the voice-pitch
/// computer (06A5), the pitch finish (0783), SendVoiceRegisters (07E5) and
/// the note-frequency writer (0892).
///
/// Every routine is a literal transcription of the target: register-named
/// locals mirror AL/AH/CL/CH/BL/BH/DL/SI, masks make the 8-bit vs 16-bit
/// width of every operation explicit, and each line carries the target
/// offset it came from. The 16-bit addressing modes the target uses
/// (rm=101 -> [DI], rm=100 -> [SI]) are all standard ModRM encodings —
/// verified against NASM — nothing here is quirky.
///
/// Two facts about the kernel at 0797 (DecodeEventCountdown) shape the
/// handlers below: it begins with `push AX` and ends with `pop AX`, so the
/// caller's AX (= the dispatch control word W) survives every 0797 call.
/// That is what lets class 1 read W back after the envelope call and class
/// 6 feed W's high byte to the pitch computer.
/// </summary>
public sealed partial class AdlibModulePlayer
{
    /// <summary>Diagnostic toggle (DUNE_DIAG env): when set, DispatchEvent logs every control word. Temporary D7 scaffolding.</summary>
    private static readonly bool DiagEvents = Environment.GetEnvironmentVariable("DUNE_DIAG") != null;

    /// <summary>
    /// 209E:03B9 (fetch loop) — `mov BX,AX; and BX,0x70; shr BX,1` x3 gives
    /// BX=(W&amp;0x70)&gt;&gt;3 = class*2, then `call near word ptr DS:[BX+0x122]`.
    /// The dispatch table at 0x122 holds, per class:
    ///   0: 0511   1: 04E2   2: 0797   3: 0797
    ///   4: 0463   5: 055E   6: 06A0   7: 0525
    /// Classes 2 and 3 share the 0797 kernel (countdown decode only).
    /// </summary>
    private void DispatchEvent(int voice, int controlWord)
    {
        int w = controlWord & 0xFFFF;
        int wHi = (w >> 8) & 0xFF;
        _currentVoice = voice;
        if (DiagEvents) Console.Error.WriteLine($"EV class={(w & 0x70) >> 4} voice={voice} w={w:X4} wHi={wHi:X2}");
        switch ((w & 0x70) >> 4)
        {
            case 0: Class0NoteMatch(voice, wHi); break;
            case 1: Class1NoteOn(voice, w); break;
            case 2:
            case 3: DecodeEventCountdown(); break;
            case 4: Class4Instrument(voice, wHi); break;
            case 5: Class5Envelope(voice, wHi); break;
            case 6: Class6PitchDirect(voice, wHi); break;
            case 7: Class7Stop(voice); break;
        }
    }

    /// <summary>
    /// 209E:0463 — class 4: instrument change. Dedupes against the voice's
    /// last-instrument byte, caches the 40-byte instrument record's fields
    /// into the voice record, computes the two derived words, and pushes the
    /// record's operator parameters through SendVoiceRegisters.
    /// </summary>
    private void Class4Instrument(int voice, int wHi)
    {
        DecodeEventCountdown(); // 0463: call 0797 — preserves AX=W
        ref VoiceState state = ref _voices[voice];

        // 0466: cmp byte ptr DS:[DI+0x36],AH — dedupe: same instrument as last time?
        if ((state.LastInstrument & 0xFF) == (wHi & 0xFF))
        {
            return; // 0468: je 04E1 — ret
        }
        state.LastInstrument = wHi; // 046B: mov DS:[DI+0x36],AH

        // 046E: mov AL,0x28; 0470: mul AH — AX=0x28*wHi (8-bit MUL; rm=100 encodes AH)
        // 0472: les SI,[0116] — instrument table base; 0476: add SI,AX
        int rb = _instrumentTableBase + 0x28 * (wHi & 0xFF);

        // 0478: mov AX,ES:[SI+0x21]; mov DS:[DI+0x48],AX
        state.InstrumentRecord21 = ModuleWordAt(rb + 0x21);

        // 0480: mov AH,[SI+02]; mov AL,[SI+0F]; and AX,0x0303; ror AX,1 x2;
        //       or AH,[SI+17]; or AL,[SI+0A]; mov DS:[DI+0x90],AX
        int ax = (ModuleByteAt(rb + 0x02) << 8) | ModuleByteAt(rb + 0x0F);
        ax &= 0x0303;
        ax = Ror16(ax, 1); // 0484: ror AX,1 (D1 C8 — 16-bit)
        ax = Ror16(ax, 1); // 0486: ror AX,1
        int ah = ((ax >> 8) & 0xFF) | ModuleByteAt(rb + 0x17); // 0488: or AH,[SI+0x17]
        int al = (ax & 0xFF) | ModuleByteAt(rb + 0x0A);         // 048B: or AL,[SI+0x0A]
        state.ComputedField90 = (ah << 8) | al;                 // 048E: mov DS:[DI+0x90],AX

        // 0490: mov AX,ES:[SI+0x1E]; mov DS:[DI+0x7E],AX
        state.Record1E = ModuleWordAt(rb + 0x1E);

        // 0497: mov AX,ES:[SI+0x26]; mov DS:[DI+0xC6],AX
        state.RecordC6 = ModuleWordAt(rb + 0x26);

        // 049E: mov AL,[SI+0E]; not AL; ror AL,1 (D0 C8 — 8-bit); mov AH,[SI+04];
        //       shl AX,1 (D1 E0 — 16-bit); mov AL,[SI+20]; mov DS:[DI+0xB4],AX
        al = (~ModuleByteAt(rb + 0x0E)) & 0xFF; // 049E: mov AL,[SI+0x0E]; not AL
        al = Ror8(al, 1);                        // 04A5: ror AL,1 — 8-bit rotate
        ax = ((ModuleByteAt(rb + 0x04) << 8) | al) << 1 & 0xFFFF; // 04A7: mov AH,[SI+04]; 04AA: shl AX,1
        state.ComputedFieldB4 = ((ax >> 8) << 8) | ModuleByteAt(rb + 0x20); // 04AC: mov AL,[SI+0x20]; 04AF: mov DS:[DI+0xB4],AX

        // 04B1: mov AL,[SI+0x1B]; mov DS:[DI+0xD8],AX — one word write sets
        // RecordD8=M1B (low byte) and RecordD9=AH (high byte) in a single op.
        state.RecordD8 = ModuleByteAt(rb + 0x1B);
        state.RecordD9 = (ax >> 8) & 0xFF;

        // 04B9: mov AX,ES:[SI+0x23]; mov DS:[DI+0x6D],AH; mov AH,AL; xor AL,AL;
        //       mov DS:[DI+0x5A],AX — word write: +0x5A=0, +0x5B=M23
        int record23 = ModuleWordAt(rb + 0x23); // M23 | (M24<<8)
        state.Record6D = (record23 >> 8) & 0xFF; // 04BC: mov DS:[DI+0x6D],AH — M24
        state.VibratoCounter = 0;                  // 04C2: xor AL,AL; mov DS:[DI+0x5A],AX (low)
        state.VibratoField5B = record23 & 0xFF;    // 04C0: mov AH,AL — M23 lands at +0x5B (high)

        // 04CA: push DS; mov AX,ES; mov DS,AX; add SI,2; call 07E5; pop DS; ret
        SendVoiceRegisters(voice, rb + 2);
    }

    /// <summary>
    /// 209E:04E2 — class 1: note-on. Fetch the payload byte, decode the
    /// countdown kernel (which preserves AX, so AL still holds the payload
    /// byte), apply the volume envelope with AL=payload1, then the note-on
    /// bookkeeping: mute if a pending note is outstanding, otherwise store
    /// the pending note and write the note's frequency.
    /// </summary>
    private void Class1NoteOn(int voice, int controlWord)
    {
        int wHi = (controlWord >> 8) & 0xFF;

        // 04E2: lods AL,ES:[SI] — payload1
        int payload1 = ModuleByteAt(_moduleCursor);
        _moduleCursor = (_moduleCursor + 1) & 0xFFFF;

        DecodeEventCountdown(); // 04E4: call 0797 — preserves AX (push AX ... pop AX)

        // 04E7: push AX; 04E8: call 05F6 — AVE entry: AL=payLoad1, NOT W-lo.
        // 0797 preserves the caller's AX via push/pop, so the payload byte loaded
        // into AL at 04E2 (`lodsb al, es:[si]`) is what the envelope sees.
        // (An earlier transcription claimed W-lo here; that error produced the
        // D7 quantisation attractor {00,1E,3C} on OPL 0x40+slot.)
        ApplyVolumeEnvelope(voice, payload1);

        ref VoiceState state = ref _voices[voice];

        // 04EA: cmp byte ptr DS:[DI+0x37],0 — a pending note is outstanding?
        if ((state.PendingNote & 0xFF) != 0)
        {
            // 04ED: xor AX,AX; call 08C9 — mute: write frequency 0
            WriteVoiceFrequencyToOplRegisters(voice, 0);
        }

        // 04F2: pop AX — W restored; 04F3: mov AL,AH — AL=wHi
        // 04F5: add AL,[DI+0x49] — + record21 high byte; 04F8: xor AH,AH
        // 04FA: mov DS:[DI+0x37],AL — pending note
        int note = (wHi + ((state.InstrumentRecord21 >> 8) & 0xFF)) & 0xFF;
        state.PendingNote = note;

        // 04FD: sub AX,0x0048 — frequency word = (note-0x48)&0xFFFF
        int frequencyWord = (note - 0x48) & 0xFFFF;

        // 0500: mov CL,[DI+0x5B]; mov DS:[DI+0x5A],CL — vibrato counter <- field 5B
        state.VibratoCounter = state.VibratoField5B & 0xFF;

        // 0506: mov byte ptr DS:[DI+0x6C],0x40
        state.VibratoPhase = 0x40;

        WriteNoteFrequency(voice, frequencyWord); // 050B: jmp 0892
    }

    /// <summary>
    /// 209E:0511 — class 0: note-match continuation. Skip one payload byte,
    /// decode the countdown kernel (preserves AX=W), then compare the
    /// expected note against the voice's pending note: on a match the
    /// pending note is consumed and the stored frequency is re-written.
    /// </summary>
    private void Class0NoteMatch(int voice, int wHi)
    {
        _moduleCursor = (_moduleCursor + 1) & 0xFFFF; // 0511: inc SI
        DecodeEventCountdown();                        // 0512: call 0797 — preserves AX=W

        ref VoiceState state = ref _voices[voice];

        // 0515: add AH,[DI+0x49] — AH=wHi+record21 high byte (8-bit add)
        // 0518: cmp byte ptr DS:[DI+0x37],AH — pending note == expected note?
        int expected = state.PendingNote & 0xFF;
        int note = (wHi + ((state.InstrumentRecord21 >> 8) & 0xFF)) & 0xFF;
        if (expected == note)
        {
            state.PendingNote = 0;            // 051D: mov byte ptr DS:[DI+0x37],0
            WriteStoredVoiceFrequency(voice); // 0521: jmp 08C1
        }
        // else 0524: ret
    }

    /// <summary>
    /// 209E:0525 — class 7: voice stop. Force the voice's countdown to
    /// 0xFFFF and rewind its event cursor by two bytes; voice 0 additionally
    /// manages the pump's event-counter byte and restarts every voice when
    /// the counter wraps.
    /// </summary>
    private void Class7Stop(int voice)
    {
        ref VoiceState state = ref _voices[voice];

        // 0525: C7 05 FF FF — mov word ptr [DI],0xFFFF ([DI] = countdown word;
        // 16-bit mod=00 rm=101 is register-indirect, DirectEA is rm=110)
        state.Countdown = 0xFFFF;

        // 0529: 80 6D 12 02 — sub byte ptr [DI+0x12],2 — event cursor low byte
        // -= 2 (8-bit wrap; the high byte is untouched)
        state.EventCursor = (state.EventCursor & 0xFF00) | (((state.EventCursor & 0xFF) - 2) & 0xFF);

        // 052D: or DX,DX; jne 054C — voices 1-8 stop here
        if (voice != 0)
        {
            return;
        }

        // 0531: dec byte ptr DS:[0x0198] — the pump's event counter
        _eventCounterByte = (byte)(_eventCounterByte - 1);

        if (_eventCounterByte == 0)
        {
            // 0533: je 054D — the full-restart block. Reachable only when the
            // pump seeds the counter with 1 (mode bit); with a 0 seed the
            // counter oscillates 0 -> 0xFF -> 0 and this branch never fires.
            // The target's `push CS` / `ret`-pops-CS stack anomaly here is an
            // 8086 artifact with no observable effect in the port; the
            // observable effects are: all nine countdown words := 0xFFFF,
            // then a call to 02BA (QueryStatus).
            for (int v = 0; v < 9; v++)
            {
                _voices[v].Countdown = 0xFFFF; // 054D-0557: mov CX,9; rep stosw
            }
            QueryStatus(); // 055A: call 02BA — clears the status byte, re-initialises frequencies
            return;         // 055D: ret (the target's ret pops the pushed CS — latent, see above)
        }

        // 0537: jns 053D — skip the increment while the counter stays positive
        if ((_eventCounterByte & 0x80) != 0)
        {
            _eventCounterByte = (byte)(_eventCounterByte + 1); // 0539: inc (wraps 0xFF -> 0)
        }

        RestartVoices(); // 053D: call 032D

        // 0540: C4 1E 12 01 — les BX,DS:[0x112]; 0544: BF 9A 01 — mov DI,0x19A;
        // 0547: E8 C2 FE — call 040C (ApplyRowMarker). Dissolved: the far pointer
        // read is implicit in ModuleWordAt, and DI serves only as the rep-movs
        // source base (both ApplyRowMarker paths push/pop DI, so it survives).
        ApplyRowMarker();

        // 054A: FF 0D — dec word ptr [DI]: voice 0's countdown steps one further
        // back after the row-marker apply (054C: ret follows).
        _voices[0].Countdown = (_voices[0].Countdown - 1) & 0xFFFF;
    }

    /// <summary>
    /// 209E:055E — class 5: three gated envelope sub-dances. Each is
    /// selected by a gate byte (RecordC6 lo, RecordC6 hi, RecordD8 lo);
    /// the polarity dance below picks the operand by the gate's sign, and
    /// each dance blends and writes one OPL register.
    /// </summary>
    private void Class5Envelope(int voice, int wHi)
    {
        DecodeEventCountdown(); // 055E: call 0797 — preserves AX=W

        ref VoiceState state = ref _voices[voice];

        // 0561: mov AL,0x80; sub AL,AH — AL=0x80-wHi; 0566: xchg AL,AH
        int al = wHi & 0xFF;          // AL=wHi (the operand source when JNS taken)
        int ah = (0x80 - al) & 0xFF; // AH=0x80-wHi (the operand source when JNS falls through)

        // 0567: mov BX,DS:[DI+0xA2]; 056B: mov CX,DS:[DI+0xC6]
        int bl = state.RecordA2 & 0xFF;
        int bh = (state.RecordA2 >> 8) & 0xFF;
        int cl = state.RecordC6 & 0xFF;          // sub1 gate
        int ch = (state.RecordC6 >> 8) & 0xFF;  // sub2 gate

        // sub1 (0573): gated on RecordC6 low byte != 0 (056F: or CL,CL; 0571: je 059D)
        if (cl != 0)
        {
            int shifted = PolarityShift(al, ah, cl, 4);
            // 0580: mov AH,BL; and AH,0x3F; sub AH,AL; jae keeps; else xor AH,AH
            int blend = (bl & 0x3F) - shifted;
            if (blend < 0) blend = 0; // 0589: jae 058B keeps; else clamp low
            // 058B: and BL,0xC0; or AH,BL — BL's mutation is unobservable (class 5 never stores BX)
            blend |= bl & 0xC0;
            // 0590: mov SI,0x16E; add SI,DX; lods AL,[SI]; add AL,0x40; call 08DC
            WriteOplRegister(0x40 + _operatorSlotLow[voice], blend);
        }

        // sub2 (059D): gated on RecordC6 high byte != 0
        if (ch != 0)
        {
            int shifted = PolarityShift(al, ah, ch, 4);
            // 05AA: mov AH,BH; and AH,0x3F; sub AH,AL; jae keeps; else xor AH,AH
            int blend = (bh & 0x3F) - shifted;
            if (blend < 0) blend = 0;
            // 05B3: and BH,0xC0; or AH,BH
            blend |= bh & 0xC0;
            // 05B8: mov SI,0x177; add SI,DX; lods AL,[SI]; add AL,0x40; call 08DC
            WriteOplRegister(0x40 + _operatorSlotHigh[voice], blend);
        }

        // sub3 (05CA): gated on RecordD8 (low byte of the word at DS:[DI+0xD8])
        int cl3 = state.RecordD8 & 0xFF;
        int ch3 = state.RecordD9 & 0xFF;
        if (cl3 != 0)
        {
            int shifted = PolarityShift(al, ah, cl3, 6);
            shifted &= 0xFE; // 05E1: and AL,0xFE
            int value = (shifted + ch3) & 0xFF; // 05E3: add AL,CH — CH=RecordD9 (mutable)
            if (value > 0x0F)
            {
                value = ((value & 0x0F) | 0x0E) & 0xFF; // 05E7: jbe keeps; else and AL,0x0F; or AL,0x0E
            }
            // 05EB: mov AH,AL; mov AL,DL; add AL,0xC0; call 08DC — writes (0xC0+voice)
            WriteOplRegister(0xC0 + voice, value);
        }
    }

    /// <summary>
    /// 209E:05F6 — ApplyVolumeEnvelope. Entered from class 1 with
    /// AL=payload1 (the event's first payload byte, preserved through
    /// DecodeEventCountdown's push/pop). Three gated sub-dances over
    /// Record1E / ComputedFieldB4; the tail stores the mutated BX back into
    /// RecordA2 and may write RecordD9. The polarity dance is the same rule
    /// as class 5's, but the operand polarity is opposite: here
    /// AL=0x80-payload1 and AH=payload1.
    /// </summary>
    private void ApplyVolumeEnvelope(int voice, int alIn)
    {
        ref VoiceState state = ref _voices[voice];

        // 05F6: mov AH,AL — AH=payload1; 05F9: mov AL,0x80; sub AL,AH — AL=0x80-payload1
        int ah = alIn & 0xFF;
        int al = (0x80 - ah) & 0xFF;

        // 05FC: mov BX,DS:[DI+0x90]; 0600: mov CX,DS:[DI+0x7E]
        int bl = state.ComputedField90 & 0xFF;
        int bh = (state.ComputedField90 >> 8) & 0xFF;
        int cl = state.Record1E & 0xFF;          // sub1 gate
        int ch = (state.Record1E >> 8) & 0xFF;  // sub2 gate

        // sub1 (0607): gated on Record1E low byte != 0 (0602: or CL,CL; 0604: je 0636)
        if (cl != 0)
        {
            int shifted = PolarityShift(al, ah, cl, 4);
            // 0615: mov AH,BL; and AH,0x3F; add AH,AL; cmp AH,0x3F; jbe keeps; else mov AH,0x3F
            int blend = (bl & 0x3F) + shifted;
            if (blend > 0x3F) blend = 0x3F; // clamp high
            // 0623: and BL,0xC0; or BL,AH — BL's mutation IS observable: the tail
            // store at 0668 writes BX into RecordA2.
            bl = (bl & 0xC0) | blend;
            // 0628: mov AH,BL; mov SI,0x16E; add SI,DX; lods AL,[SI]; add AL,0x40; call 08DC
            WriteOplRegister(0x40 + _operatorSlotLow[voice], bl);
        }

        // sub2 (0636): gated on Record1E high byte != 0
        if (ch != 0)
        {
            int shifted = PolarityShift(al, ah, ch, 4);
            // 0644: mov AH,BH; and AH,0x3F; add AH,AL; cmp AH,0x3F; jbe keeps; else mov AH,0x3F
            int blend = (bh & 0x3F) + shifted;
            if (blend > 0x3F) blend = 0x3F;
            // 0655: and BH,0xC0; or BH,AH — BH's mutation is observable via the tail store
            bh = (bh & 0xC0) | blend;
            // 065A: mov AH,BH; mov SI,0x177; add SI,DX; lods AL,[SI]; add AL,0x40; call 08DC
            WriteOplRegister(0x40 + _operatorSlotHigh[voice], bh);
        }

        // Tail 0668: mov DS:[DI+0xA2],BX — RecordA2 := mutated BX
        state.RecordA2 = (bh << 8) | bl;

        // 066B: mov CX,DS:[DI+0xB4] — ComputedFieldB4; 066E: or CL,CL; 0670: jne 0679
        int b4 = state.ComputedFieldB4 & 0xFFFF;
        int b4Lo = b4 & 0xFF;
        int b4Hi = (b4 >> 8) & 0xFF;
        if (b4Lo != 0)
        {
            // sub3 (0679): gated on ComputedFieldB4 low byte
            int shifted = PolarityShift(al, ah, b4Lo, 6);
            shifted &= 0xFE; // 0681: and AL,0xFE
            // 0683: add AL,CH — CH=(ComputedFieldB4>>8)&0xFF: IMMUTABLE (B4 is only
            // written by class 4); unlike class 5's sub3, CH here is NOT RecordD9.
            int value = (shifted + b4Hi) & 0xFF;
            if (value > 0x0F)
            {
                value = ((value & 0x0F) | 0x0E) & 0xFF; // 0687: jbe keeps; else and AL,0x0F; or AL,0x0E
            }
            // 068B: mov AH,AL; mov DS:[DI+0xD9],AL — RecordD9 := value
            state.RecordD9 = value;
            // 0692: mov AL,DL; add AL,0xC0; call 08DC — writes (0xC0+voice)
            WriteOplRegister(0xC0 + voice, value);
        }
        else
        {
            // 0674: mov DS:[DI+0xD9],CH — RecordD9 := (ComputedFieldB4>>8)&0xFF
            state.RecordD9 = b4Hi;
        }
    }

    /// <summary>
    /// 209E:06A0 — class 6: direct pitch. AL:=wHi, decode the countdown
    /// kernel (preserves AX=W), then fall into the pitch computer with
    /// S=wHi.
    /// </summary>
    private void Class6PitchDirect(int voice, int wHi)
    {
        DecodeEventCountdown();        // 06A2: call 0797 — preserves AX=W
        ComputeVoicePitch(voice, wHi); // 06A0: mov AL,AH — S=wHi falls into 06A5
    }

    /// <summary>
    /// 209E:06A5 — ComputeVoicePitch. Maps the pending note (P) and the
    /// incoming S byte through one of four sub-paths (A1/A2 when the
    /// instrument's record21 low byte is 0, B1/B2 otherwise; S&lt;0x40 picks
    /// the first of each pair, S&gt;=0x40 the second) to a 12-note frequency,
    /// combines it with an XLAT-table value, stores the voice's
    /// stored-frequency word and writes the OPL frequency pair.
    /// </summary>
    private void ComputeVoicePitch(int voice, int s)
    {
        ref VoiceState state = ref _voices[voice];

        // 06A5: mov CL,[DI+0x37] — PendingNote; 06A8: xor CH,CH; 06AA: jcxz 069F
        int p = state.PendingNote & 0xFF;
        if (p == 0)
        {
            return; // the jcxz target 069F is AVE's final ret byte — shared return
        }

        // 06AC: mov AH,CH (CH=0 -> AH=0, so AX=S); 06AE: xchg CX,AX — AX=P, CX=S
        // 06B1: sub AL,0x18 (on P); mov BH,0x0C; div BH
        int pMinus = (p - 0x18) & 0xFF;
        int q = pMinus / 12; // AL — quotient in [0,21]
        int r = pMinus % 12; // AH — remainder in [0,11]

        // 06B4: xchg CX,AX — CH=R, CL=Q
        // 06B7: cmp byte ptr DS:[DI+0x48],0; jne 071B — path select
        bool pathB = (state.InstrumentRecord21 & 0xFF) != 0;
        bool sHigh = s >= 0x40; // 06BC / 071B: sub AX,0x40; jae

        int ch = r;    // CH — accumulated pitch index
        int cl = q;    // CL — quotient; ends up OR'd into the flag byte at 0783

        if (!pathB)
        {
            if (!sHigh)
            {
                // A1 (06C1): neg AX — V=0x40-S in [1,0x40]; ror AX,1 x5
                int ax = (0x40 - s) & 0xFF;
                for (int i = 0; i < 5; i++) ax = Ror16(ax, 1);
                int alVal = ax & 0xFF;   // V>>5, in {0,1,2}
                int ahVal = (ax >> 8) & 0xFF; // ((V&0x1F)<<3)
                // 06C6: sub CH,AL; jae 06DA keeps; else borrow fix-up
                if (ch < alVal)
                {
                    ch = (ch + 0x0C - alVal) & 0xFF; // add CH,0x0C after the wrap
                    cl = (cl - 1) & 0xFF;             // dec CL
                    if ((cl & 0x80) != 0) { ch = 0; cl = 0; } // jns keeps; else xor CX,CX
                }
                else
                {
                    ch -= alVal;
                }
                // Tail 06DA: mov AL,CH; mov BX,0x180; xlat — T=table[0x180+CH_adj]
                int t = ReadWorkspaceByte(0x180 + ch);
                // 06DF: mul AH — AX=T*AH; 06E1: mov AL,AH — AL=product high
                // 06E3: xchg AL,CH; 06E5: xor AH,AH; add AX,AX — AX=2*CH_adj
                // 06EB: mov AX,[SI+0x144] — noteFreq word; 06EF: sub AL,CH; sbb AH,0
                int noteFreq = ReadWorkspaceWord(0x144 + 2 * ch);
                int freq = (noteFreq - ((t * ahVal) >> 8 & 0xFF)) & 0xFFFF;
                FinishPitch(voice, cl, freq);
            }
            else
            {
                // A2 (06F8): inc AX — W=S-0x3F in [1,0xC0]; ror AX,1 x5
                int ax = (s - 0x3F) & 0xFFFF;
                for (int i = 0; i < 5; i++) ax = Ror16(ax, 1);
                int alVal = ax & 0xFF;          // (W>>5)&7, in [0,6]
                int ahVal = (ax >> 8) & 0xFF;  // ((W&0x1F)<<3)
                // 06FD: add CH,AL; 06FF: cmp CH,0x0C; jb keeps; else {sub CH,0x0C; inc CL}
                ch = (ch + alVal) & 0xFF;
                if (ch >= 0x0C)
                {
                    ch -= 0x0C;
                    cl = (cl + 1) & 0xFF;
                }
                // Tail 070F: mov AL,CH; mov BX,0x181; xlat — T=table[0x181+CH_adj]
                int t = ReadWorkspaceByte(0x181 + ch);
                // 0714: mul AH; 0716: mov AL,AH — AL=product high; jmp 0772
                // 0772 shared tail: xchg AL,CH; xor AH,AH; add AX,AX; noteFreq read;
                // ADD AL,CH; ADC AH,0 — the ADD path (A1/B1 use the SUB path)
                int noteFreq = ReadWorkspaceWord(0x144 + 2 * ch);
                int freq = (noteFreq + ((t * ahVal) >> 8 & 0xFF)) & 0xFFFF;
                FinishPitch(voice, cl, freq);
            }
        }
        else
        {
            if (!sHigh)
            {
                // B1 (0720): neg AX — V=0x40-S; mov BH,5; div BH — Q2=V/5, R2=V%5
                int v = (0x40 - s) & 0xFF;
                int q2 = v / 5; // AL, in [0,12]
                int r2 = v % 5; // AH, in [0,4]
                // 0728: sub CH,AL; jae keeps; else borrow fix-up (same shape as A1)
                if (ch < q2)
                {
                    ch = (ch + 0x0C - q2) & 0xFF;
                    cl = (cl - 1) & 0xFF;
                    if ((cl & 0x80) != 0) { ch = 0; cl = 0; }
                }
                else
                {
                    ch -= q2;
                }
                // Tail 0733: mov AL,AH — AL=R2; mov BX,0x18D; cmp CH,6;
                // jb -> xlat@0x18D+R2; else add BX,5 -> xlat@0x192+R2
                int t = (ch < 6) ? ReadWorkspaceByte(0x18D + r2) : ReadWorkspaceByte(0x192 + r2);
                // 0740: xchg AL,CH; xor AH,AH; add AX,AX; noteFreq read;
                // sub AL,CH; sbb AH,0 — the SUB path
                int noteFreq = ReadWorkspaceWord(0x144 + 2 * ch);
                int freq = (noteFreq - t) & 0xFFFF;
                FinishPitch(voice, cl, freq);
            }
            else
            {
                // B2 (0754): mov BH,5; div BH on AX=S-0x40 — Q2 in [0,38], R2 in [0,4]
                int q2 = (s - 0x40) / 5; // AL
                int r2 = (s - 0x40) % 5; // AH
                // 075D: add CH,AL — CH=R+Q2 in [0,49]; cmp CH,0x0C; jb keeps; else fix
                ch = (ch + q2) & 0xFF;
                if (ch >= 0x0C)
                {
                    ch -= 0x0C;
                    cl = (cl + 1) & 0xFF;
                }
                // Tail 0764: mov AL,AH — AL=R2; same XLAT base select as B1;
                // falls into 0772 — the ADD path
                int t = (ch < 6) ? ReadWorkspaceByte(0x18D + r2) : ReadWorkspaceByte(0x192 + r2);
                int noteFreq = ReadWorkspaceWord(0x144 + 2 * ch);
                int freq = (noteFreq + t) & 0xFFFF;
                FinishPitch(voice, cl, freq);
            }
        }
    }

    /// <summary>
    /// 209E:0783 — the shared pitch finish: CL=(CL&lt;&lt;2)&amp;0xFF OR'd into the
    /// frequency's flag byte, the word stored to the voice's stored-frequency
    /// slot, and the OPL frequency pair written. B2 falls through; A1/A2/B1
    /// jump here.
    /// </summary>
    private void FinishPitch(int voice, int cl, int freqWord)
    {
        int freqHi = (freqWord >> 8) & 0xFF;
        int freqLo = freqWord & 0xFF;
        // 0783: shl CL,1; shl CL,1; or AH,CL — CL=(CL<<2)&0xFF into the flag byte
        int flag = (freqHi | ((cl << 2) & 0xFF)) & 0xFF;
        // 078E: mov SI,DX; add SI,SI; mov DS:[SI+0x15C],AX
        _storedVoiceFrequency[voice] = (flag << 8) | freqLo;
        // 0794: or AH,0x20; jmp 08C9
        WriteVoiceFrequencyToOplRegisters(voice, ((flag | 0x20) << 8) | freqLo);
    }

    /// <summary>
    /// 209E:07E5 — SendVoiceRegisters. Pushes one voice's 40-byte
    /// instrument record through the OPL in two mirrored passes: pass 1
    /// writes the key-on/frequency-register group for the voice's low
    /// operator slot plus write1 (the 0xC0 group), pass 2 (entered at 07F3
    /// with DH/DL exchanged and SI advanced by 0x0D) repeats writes 2-6 for
    /// the high slot. The write2..write6 code at 0816-0890 is shared by
    /// both passes — executed twice, once per slot.
    /// </summary>
    private void SendVoiceRegisters(int voice, int recBase)
    {
        // 07E5: add DX,DX; mov BX,DX; mov DX,CS:[BX+0x132]; shr BX,1
        int pair = _operatorRegisterPairs[voice] & 0xFFFF; // (slotHigh<<8)|slotLow
        int dl = pair & 0xFF;         // DL — slotLow in pass 1
        int dh = (pair >> 8) & 0xFF;  // DH — slotHigh in pass 1
        int bl = voice & 0xFF;          // BL=voice
        int si = recBase;               // SI — record base (pass 1: rb+2)

        // write1 (07FD): register 0xC0+voice, value=((M04<<1)&0x0F)|(~M0E&1).
        // The 07FD chain (mov AH,[SI+0x0C]; shr AX,1; mov AH,[SI+0x02]; not AL;
        // shl AX,1; and AH,0x0F) feeds the vestigial ES-tag low byte through
        // `not AL`, but it is unobservable: `and AH,0x0F` masks it and AL is
        // overwritten with the register index. Model the surviving AH.
        {
            int m0E = ModuleByteAt(si + 0x0C);
            int m04 = ModuleByteAt(si + 0x02);
            int value = ((m04 << 1) & 0x0F) | ((~m0E) & 1);
            WriteOplRegister(0xC0 + bl, value); // 080C: mov AL,0xC0; add AL,BL; call 08DC
        }

        // writes 2-6 (0816-0890): shared code, executed per pass.
        // Pass 1: DL=slotLow, si=recBase. Pass 2: DL=slotHigh, si=recBase+0x0D.
        for (int pass = 0; pass < 2; pass++)
        {
            if (pass == 1)
            {
                // 07F3: xchg DH,DL; mov AH,[SI+0x1B]; add SI,0x0D; jmp 0816
                (dl, dh) = (dh, dl);
                si += 0x0D;
            }

            // write2 (0816): and AH,3 — register 0xE0+DL. The value SOURCE
            // differs per pass: pass 1 falls through 0813 (mov AH,[SI+0x1A])
            // with SI=recBase, but pass 2 is entered at 07F3, which preloads
            // AH=M[SI+0x1B] with SI=recBase BEFORE `add SI,0x0D`, then jumps
            // to 0816 — skipping 0813 entirely. So pass 2's write2 value is
            // M[recBase+0x1B]&3, NOT M[recBase+0x27]&3 (the naive si+0x1A).
            {
                int value = (pass == 1 ? ModuleByteAt(recBase + 0x1B) : ModuleByteAt(si + 0x1A)) & 3;
                WriteOplRegister(0xE0 + dl, value);
            }

            // write3 (0820): mov AH,[SI+8]; mov AL,[SI]; shl AH,1 x2;
            // ror AX,1 x2; register 0x40+DL
            {
                int ah = ModuleByteAt(si + 0x08);
                int al = ModuleByteAt(si + 0x00);
                ah = (ah << 1) & 0xFF; // 0825: shl AH,1 (D0 E4) — 8-bit, AL untouched
                ah = (ah << 1) & 0xFF;
                int ax = (ah << 8) | al;
                ax = Ror16(ax, 1);       // 0829: ror AX,1 (D1 C8) — 16-bit, twice
                ax = Ror16(ax, 1);
                WriteOplRegister(0x40 + dl, (ax >> 8) & 0xFF);
            }

            // write4 (0834): mov AH,[SI+3]; mov AL,[SI+6]; shl AL,1 x4;
            // shl AX,1 x4; register 0x60+DL
            {
                int ah = ModuleByteAt(si + 0x03);
                int al = ModuleByteAt(si + 0x06);
                al = (al << 4) & 0xFF; // shl AL,1 x4 — 8-bit (D0 E0); high bits drop
                int ax = (ah << 8) | al;
                ax = (ax << 4) & 0xFFFF; // shl AX,1 x4 — 16-bit (D1 E0)
                WriteOplRegister(0x60 + dl, (ax >> 8) & 0xFF);
            }

            // write5 (0851): mov AH,[SI+4]; mov AL,[SI+7]; shl AL,1 x4;
            // shl AX,1 x4; register 0x80+DL
            {
                int ah = ModuleByteAt(si + 0x04);
                int al = ModuleByteAt(si + 0x07);
                al = (al << 4) & 0xFF; // shl AL,1 x4 — 8-bit (D0 E0); high bits drop
                int ax = (ah << 8) | al;
                ax = (ax << 4) & 0xFFFF; // shl AX,1 x4 — 16-bit (D1 E0)
                int carryAh = (ax >> 8) & 0xFF; // AH carries into write6's chain!
                WriteOplRegister(0x80 + dl, carryAh);

                // write6 (086E): the five mov AL/ror AX,1 pairs interleave, and
                // the incoming AH (from write5's shl AX,1 chain) rotates through
                // the pair before `and AX,0xF00F; or AH,AL`. Model AX literally.
                int axw = (carryAh << 8);
                axw = Ror16((axw & 0xFF00) | ModuleByteAt(si + 0x0B), 1);
                axw = Ror16((axw & 0xFF00) | ModuleByteAt(si + 0x05), 1);
                axw = Ror16((axw & 0xFF00) | ModuleByteAt(si + 0x0A), 1);
                axw = Ror16((axw & 0xFF00) | ModuleByteAt(si + 0x09), 1);
                axw = (axw & 0xFF00) | ModuleByteAt(si + 0x01); // last mov AL is NOT rotated
                axw &= 0xF00F;                                     // and AX,0xF00F
                WriteOplRegister(0x20 + dl, (((axw >> 8) & 0xFF) | (axw & 0xFF)) & 0xFF); // or AH,AL
            }
        }
    }

    /// <summary>
    /// 209E:0892 — WriteNoteFrequency. Maps the note's frequency word
    /// through a clamp and a divide-by-12, ORs the quotient into the flag
    /// byte, stores the voice's stored-frequency word and writes the OPL
    /// frequency pair.
    /// </summary>
    private void WriteNoteFrequency(int voice, int frequencyWord)
    {
        // 0892: add AX,0x30; cmp AX,0x60; jb keeps; else xor AX,AX
        int x = (frequencyWord + 0x30) & 0xFFFF;
        if (x >= 0x60) x = 0;

        // 089C: mov BL,0x0C; div BL — AL=Q=x/12 in [0,7], AH=R=x%12 in [0,11]
        int q = x / 12;
        int r = x % 12;

        // 08A0: mov CL,AL; xchg AH,AL; xor AH,AH; add AX,AX — AX=2R
        // 08A8: mov SI,AX; mov AX,[SI+0x144] — noteFreq[R] (in-table word read)
        int noteFreq = ReadWorkspaceWord(0x144 + 2 * r);

        // 08AC: shl CL,1; shl CL,1; or AH,CL — CL=(Q<<2)&0xFF into the flag byte
        int flag = (((noteFreq >> 8) & 0xFF) | ((q << 2) & 0xFF)) & 0xFF;
        int freqLo = noteFreq & 0xFF;

        // 08B6: mov DS:[SI+0x15C],AX — storedVoiceFrequency[voice]
        _storedVoiceFrequency[voice] = (flag << 8) | freqLo;

        // 08B8: or AH,0x20; jmp 08C9
        WriteVoiceFrequencyToOplRegisters(voice, ((flag | 0x20) << 8) | freqLo);
    }

    /// <summary>
    /// The polarity dance shared by all six envelope sub-dances (class 5's
    /// three and ApplyVolumeEnvelope's three). The 8086 sequence
    /// `or gate,gate; jns positive; neg gate; mov al,ah` selects the
    /// operand by the gate byte's sign: gate positive -&gt; operand=AL,
    /// count=(k-gate)&amp;0xFF; gate negative -&gt; operand=AH,
    /// count=(gate+k)&amp;0xFF. The sub-dances' instruction forms differ
    /// (`sub CL,k; neg CL` vs `mov CL,k; sub CL,CH`) but the result is
    /// identical; this helper models the selection and the 8-bit shift.
    /// </summary>
    private static int PolarityShift(int al, int ah, int gate, int k)
    {
        int operand;
        int count;
        if ((gate & 0x80) == 0)
        {
            // JNS taken: operand stays AL; `sub CL,k; neg CL` -> count=(k-gate)&0xFF
            operand = al & 0xFF;
            count = (k - gate) & 0xFF;
        }
        else
        {
            // Fall-through: `neg CL` then `mov AL,AH`; count=(gate+k)&0xFF
            operand = ah & 0xFF;
            count = (gate + k) & 0xFF;
        }
        return ShiftRight8(operand, count);
    }

    /// <summary>
    /// 8-bit logical shift right, using Spice86's 386 semantics: the count is
    /// masked to 5 bits (<c>count &amp;= 0x1F</c>, as in Spice86's Alu8.Shr), then
    /// the byte rule applies — masked-count 0 → unchanged, 1..8 → value&gt;&gt;c,
    /// 9..31 → 0. The two candidate rules (8086: count&gt;=8 → 0, no masking; 386:
    /// count&amp;0x1F) differ only when count&gt;=32 and count mod 32 is in [0,7].
    /// VERIFIED behaviorally inert for WORMINTR: a full 2,000,000-tick model capture
    /// is byte-identical under both rules (m-masked.txt == m-8086rule.txt, 387,858
    /// lines), i.e. the demo's polarity-shift counts never land in a divergence
    /// window. Kept as the 386 form to mirror the oracle exactly; see
    /// docs\re\MCP-COMPARISON.md §4 D6.
    /// </summary>
    private static int ShiftRight8(int value, int count)
    {
        value &= 0xFF;
        int c = count & 0x1F;
        if (c == 0) return value;
        if (c <= 8) return (value >> c) & 0xFF;
        return 0;
    }

    /// <summary>8-bit rotate right through a byte.</summary>
    private static int Ror8(int value, int count)
    {
        value &= 0xFF;
        count &= 7;
        return count == 0 ? value : ((value >> count) | (value << (8 - count))) & 0xFF;
    }

    /// <summary>16-bit rotate right.</summary>
    private static int Ror16(int value, int count)
    {
        value &= 0xFFFF;
        count &= 15;
        return count == 0 ? value : ((value >> count) | (value << (16 - count))) & 0xFFFF;
    }

    /// <summary>
    /// Reads one byte of the player's contiguous workspace (0x144-0x196):
    /// noteFreq (12 words), storedFreq (9 words), slotLow (9), slotHigh
    /// (9), then the 23-byte XLAT tables. The target addresses this as one
    /// flat DS segment; the port keeps the five arrays separate, so the
    /// workspace mapping is re-created here.
    /// </summary>
    private int ReadWorkspaceByte(int address)
    {
        if (address < 0x15C)
        {
            int word = _noteFrequencyTable[(address - 0x144) >> 1];
            return (address & 1) == 0 ? word & 0xFF : (word >> 8) & 0xFF;
        }
        if (address < 0x16E)
        {
            int word = _storedVoiceFrequency[(address - 0x15C) >> 1];
            return (address & 1) == 0 ? word & 0xFF : (word >> 8) & 0xFF;
        }
        if (address < 0x177) return _operatorSlotLow[address - 0x16E];
        if (address < 0x180) return _operatorSlotHigh[address - 0x177];
        return _xlatTables[address - 0x180];
    }

    /// <summary>
    /// Reads one word of the workspace at an even address. Only ever used
    /// for the noteFreq table reads at 0x144+2*index (the B2 straddle —
    /// index can reach 37, so the word read crosses into the following
    /// arrays — is handled by the byte-level mapping above).
    /// </summary>
    private int ReadWorkspaceWord(int address)
    {
        int lo = ReadWorkspaceByte(address);
        int hi = ReadWorkspaceByte(address + 1);
        return (hi << 8) | lo;
    }
}