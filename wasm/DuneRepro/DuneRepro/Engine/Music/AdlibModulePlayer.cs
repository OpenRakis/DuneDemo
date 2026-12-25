using System;

namespace DuneRepro.Engine.Music;

/// <summary>
/// Semantic port of the 209E AdLib/OPL2 module player segment of the Dune demo
/// (1992, Cryo). The cfg graph of the live MCP emulator (files/209e_graph.txt,
/// 166 blocks) is the specification: every method here mirrors one region of
/// that graph, named by what it performs, with the target addresses in the
/// comments.
///
/// This is NOT an 8086 machine. There are no register fields, no flag fields,
/// no segment registers and no instruction dispatch. The segment/offset
/// addressing of the target (DS/ES/CS tags, the +0x4000 EMS bias, the
/// [DI]/[SI] ModRM forms) is an addressing mechanism, not behaviour: it is dissolved
/// here into plain managed state — a module image, named per-voice state, and
/// named tables — while the observable behaviour (which module bytes are
/// consumed, which OPL register writes are produced, which branches are taken)
/// is reproduced exactly.
///
/// The 8086 arithmetic quirks that ARE observable behaviour (the carry chain
/// inside the countdown-word repack at 07AE, the byte-shift-by-&gt;8 yields 0
/// rule, div producing AL=quotient/AH=remainder) are reproduced with plain
/// C# arithmetic at the point they occur.
///
/// Target layout (segment 209E, file offset = segment offset - 0x100):
///   0x112 module header base word   — always 2; dissolved into the constant
///   0x114/0x118 ES tags            — dissolved (module image is indexed directly)
///   0x116 instrument table base     — module word 0 (0x621C for this module)
///   0x11A tick accumulator word     — _tickAccumulator; AdvanceSequencer adds
///                                      the module's tempo word (offset 0x32)
///   0x11B sequencer gate byte       — HIGH byte of _tickAccumulator: the two
///                                      words are ONE 3-byte field; Tick's dec
///                                      hits only 0x11B (8-bit wrap) and the
///                                      per-advance += feeds it back — this
///                                      overlap IS the tempo control
///   0x11C current row word          — _rowWord
///   0x11E rows-remaining byte       — _rowsRemainingByte
///   0x120 backup-count word         — _backupCountWord
///   0x122 dispatch table            — dissolved into DispatchEvent's switch
///   0x132 operator register pairs   — _operatorRegisterPairs (9 words)
///   0x144 note frequency table       — _noteFrequencyTable (12 words)
///   0x15C stored voice frequencies   — _storedVoiceFrequency (9 words, mutable)
///   0x16E/0x177 operator slot tables — _operatorSlotLow/_operatorSlotHigh
///   0x180..0x196 xlat tables        — _xlatTables (ONE contiguous array:
///                                      overflow reads cross table boundaries,
///                                      contiguity is real behaviour)
///   0x197 player status byte         — _statusByte
///   0x198 event counter byte         — _eventCounterByte
///   0x199 dead preserve byte (0x90)  — DROPPED (never read)
///   0x19A..0x1BD per-voice countdown+cursor words — VoiceState[9]
///   0x1BE.. per-voice relocated event pointers    — VoiceState[9].EventBase
///   0x284..0x2A7 backup countdown+cursor words   — backup arrays
/// </summary>
public sealed partial class AdlibModulePlayer
{
    // ------------------------------------------------------------------
    // Module image and instrument table
    // ------------------------------------------------------------------

    /// <summary>The decoded WORMINTR module image (25,956 bytes for this demo).</summary>
    private readonly byte[] _module;

    /// <summary>
    /// Base offset of the 21-instrument table inside the module: module word 0
    /// (0x621C for this module; 21 x 40-byte records ending exactly at EOF).
    /// Written by the pump (target DS:0x116) from the module header.
    /// </summary>
    private int _instrumentTableBase;

    // ------------------------------------------------------------------
    // Player-level runtime state (workspace 0x112..0x121, 0x197..0x198)
    // ------------------------------------------------------------------

    /// <summary>DS:0x197 — player status. 0x80 after a pump; 0 after QueryStatus.</summary>
    private byte _statusByte;

    /// <summary>DS:0x198 — event counter. Pump seeds it with the mode bit; class 7
    /// oscillates it 0 -&gt; 0xFF -&gt; 0.</summary>
    private byte _eventCounterByte;

    /// <summary>DS:0x11A — tick accumulator word; its HIGH byte is the gate byte
    /// DS:0x11B. Tick's per-tick dec hits only the high byte (8-bit wrap 0x00 -&gt;
    /// 0xFF); AdvanceSequencer adds the module's tempo word (module offset 0x32,
    /// 0x0409 for WORMINTR) to the whole word, so the gate gains (AX&gt;&gt;8)+carry
    /// per advance and settles into a short cycle: advance ≈ 200.3 Hz / (AX&gt;&gt;8)
    /// ≈ 49.6 Hz for this module, rows ≈ 0.52/s. Dropping the accumulator (a
    /// free-running gate at 50% duty) doubles the tempo.</summary>
    private ushort _tickAccumulator;

    /// <summary>DS:0x11C — current row word.</summary>
    private int _rowWord;

    /// <summary>DS:0x11E — rows remaining in the current pattern (0x60=96).</summary>
    private byte _rowsRemainingByte;

    /// <summary>DS:0x120 — backup-count word; gates the ApplyRowMarker restore
    /// path. Always ends 0 for this module (dead path, transcribed anyway).</summary>
    private int _backupCountWord;

    // ------------------------------------------------------------------
    // Tables seeded from the DUNEADL image (segment 209E, offset = image index + 0x100)
    // ------------------------------------------------------------------

    /// <summary>
    /// DS:0x132 — nine per-voice operator register pairs. Each word is
    /// (high&lt;&lt;8)|low with low in {00,01,02,08,09,0a,10,11,12} and high in
    /// {03,04,05,0b,0c,0d,13,14,15}: the OPL operator slot indices the driver
    /// uses for each voice. Read through the CS override at 07E5.
    /// </summary>
    private readonly int[] _operatorRegisterPairs;

    /// <summary>DS:0x144 — the twelve-entry note frequency table (semitone
    /// index -&gt; frequency word). Values {0157,016C,0181,0198,01B1,01CB,01E6,
    /// 0203,0222,0243,0266,028A}.</summary>
    private readonly int[] _noteFrequencyTable;

    /// <summary>DS:0x15C — nine per-voice stored frequency words (mutable:
    /// written by WriteNoteFrequency / ComputeVoicePitch tails).</summary>
    private readonly int[] _storedVoiceFrequency;

    /// <summary>DS:0x16E — nine bytes {00,01,02,08,09,0a,10,11,12}: voice -&gt;
    /// operator slot index used by the volume paths (register 0x40+slot).</summary>
    private readonly int[] _operatorSlotLow;

    /// <summary>DS:0x177 — nine bytes {03,04,05,0b,0c,0d,13,14,15}: the second
    /// voice -&gt; operator slot table (register 0x40+slot via the high path).</summary>
    private readonly int[] _operatorSlotHigh;

    /// <summary>
    /// DS:0x180..0x196 — the three xlat lookup tables as ONE contiguous array
    /// (23 bytes: 13 + 5 + 5). The xlat instructions index from bases 0x180,
    /// 0x181, 0x18D and 0x192; an out-of-range index reads across a table
    /// boundary into the next, so the tables must stay contiguous exactly as
    /// they are laid out in the target's memory.
    /// </summary>
    private readonly int[] _xlatTables;

    // ------------------------------------------------------------------
    // Per-voice state
    // ------------------------------------------------------------------

    /// <summary>The nine voices. Index = target voice number (DI = 0x19A + 2v).</summary>
    private readonly VoiceState[] _voices = new VoiceState[9];

    /// <summary>DS:0x284..0x2A7 — backup countdown words (the rep-movs target
    /// region mirrored by ApplyRowMarker).</summary>
    private readonly int[] _backupCountdown = new int[9];

    /// <summary>DS:0x284..0x2A7 — backup event-cursor words.</summary>
    private readonly int[] _backupEventCursor = new int[9];

    /// <summary>
    /// The OPL port-write sink. Invoked as (port, value) for every OUT the
    /// driver performs: (0x388, index) then (0x389, value). Null = discard
    /// (silent). The demo's driver only ever writes the AdLib ports through
    /// the 08DC kernel, so this is the single point where the OPL chip sees
    /// the driver.
    /// </summary>
    private Action<int, int>? _oplPortWrite;

    /// <summary>
    /// Public seam for the OPL sink (see the <c>_oplPortWrite</c> field doc).
    /// Set once at composition time; null = discard (silent).
    /// </summary>
    public Action<int, int>? OplPortWrite
    {
        get => _oplPortWrite;
        set => _oplPortWrite = value;
    }

    /// <param name="duneAdlImage">The decoded DUNEADL.SQZ asset
    /// (AssetStore.Decoded["DUNEADL"], 2065 bytes). Provenance, verified
    /// byte-exact: the .SQZ IS the 209E player segment image — the demo exe
    /// does not contain this code; the demo decodes DUNEADL.SQZ at runtime,
    /// loads it into a memory segment and executes it (overlay architecture).
    /// Image index = segment offset - 0x100.</param>
    /// <param name="moduleImage">The decoded WORMINTR.SQZ asset
    /// (AssetStore.Decoded["WORMINTR"], 25,956 bytes): the AdLib module data
    /// the sequencer walks (header words at 0x02.., instrument table via
    /// 0x116).</param>
    public AdlibModulePlayer(byte[] duneAdlImage, byte[] moduleImage)
    {
        // The DUNEADL image covers segment offsets 0x100..0x910 (image index =
        // offset - 0x100). Seed the tables from it rather than hardcoding: a
        // wrong table then fails the harness against the live emulator instead
        // of silently misbehaving. Bounds-safe: missing bytes read as 0.
        _module = moduleImage ?? Array.Empty<byte>();

        _operatorRegisterPairs = new int[9];
        _noteFrequencyTable = new int[12];
        _storedVoiceFrequency = new int[9];
        _operatorSlotLow = new int[9];
        _operatorSlotHigh = new int[9];
        _xlatTables = new int[23];

        SeedTables(duneAdlImage);
    }

    private void SeedTables(byte[]? image)
    {
        if (image is null)
        {
            return;
        }

        // 0x132: nine words (image index 0x32..0x42)
        for (int i = 0; i < 9; i++)
        {
            _operatorRegisterPairs[i] = ReadImageWord(image, 0x132 + 2 * i);
        }

        // 0x144: twelve words (image index 0x44..0x5B)
        for (int i = 0; i < 12; i++)
        {
            _noteFrequencyTable[i] = ReadImageWord(image, 0x144 + 2 * i);
        }

        // 0x15C: nine words (image index 0x5C..0x6B)
        for (int i = 0; i < 9; i++)
        {
            _storedVoiceFrequency[i] = ReadImageWord(image, 0x15C + 2 * i);
        }

        // 0x16E: nine bytes (image index 0x6E..0x76)
        for (int i = 0; i < 9; i++)
        {
            _operatorSlotLow[i] = ReadImageByte(image, 0x16E + i);
        }

        // 0x177: nine bytes (image index 0x77..0x7F)
        for (int i = 0; i < 9; i++)
        {
            _operatorSlotHigh[i] = ReadImageByte(image, 0x177 + i);
        }

        // 0x180..0x196: 23 contiguous table bytes (image index 0x80..0x96)
        for (int i = 0; i < 23; i++)
        {
            _xlatTables[i] = ReadImageByte(image, 0x180 + i);
        }
    }

    private static int ReadImageWord(byte[] image, int offset)
    {
        int lo = ReadImageByte(image, offset);
        int hi = ReadImageByte(image, offset + 1);
        return (hi << 8) | lo;
    }

    private static int ReadImageByte(byte[] image, int offset)
    {
        int index = offset - 0x100;
        return (uint)index < (uint)image.Length ? image[index] : 0;
    }

    // ------------------------------------------------------------------
    // Module access (the target's ES:[cursor] reads, dissolved)
    // ------------------------------------------------------------------

    /// <summary>Module cursor register SI, modelled as a plain offset. The
    /// target's segment-tag dance (push DS / pop ES) only ever selected between
    /// the player workspace and the module image; here the two are distinct
    /// arrays and the tags vanish.</summary>
    private int _moduleCursor;

    /// <summary>Read a module byte (bounds-safe; zero exceptions, per the
    /// no-exceptions rule). Out-of-range reads yield 0 — in a faithful run the
    /// harness proves this never changes behaviour.</summary>
    private int ModuleByteAt(int offset)
    {
        return (uint)offset < (uint)_module.Length ? _module[offset] : 0;
    }

    /// <summary>Read a module word (little-endian). Out-of-range yields 0.</summary>
    private int ModuleWordAt(int offset)
    {
        return ModuleByteAt(offset) | (ModuleByteAt(offset + 1) << 8);
    }

    // ------------------------------------------------------------------
    // 209E:08DC (block 1011) — the OPL register write kernel
    // ------------------------------------------------------------------

    /// <summary>
    /// 209E:08DC — write one OPL register. The target pushes DX, sets
    /// DX=0x388, OUTs AL (the register index) to 0x388, burns eight INs from
    /// 0x388 (timing delays — their values are unobservable: no path consumes
    /// AL after this kernel returns), increments DX to 0x389, OUTs AH (the
    /// register value), burns 33 INs, pops DX. The IN delays have no effect on
    /// observable behaviour and are not modelled; the two OUTs are, through the
    /// sink.
    /// </summary>
    private void WriteOplRegister(int index, int value)
    {
        // 08DC: out 0x388,AL (index) ... out 0x389,AL (value)
        _oplPortWrite?.Invoke(0x388, index & 0xFF);
        _oplPortWrite?.Invoke(0x389, value & 0xFF);
    }

    // ------------------------------------------------------------------
    // 209E:08C1 -> 08C9 -> 08D6 -> 08DC — stored-frequency write chain
    // ------------------------------------------------------------------

    /// <summary>
    /// 209E:08C1 (block 1136) — write the voice's stored frequency word to its
    /// OPL register pair. SI=DX*2; AX=word[SI+0x15C]; falls through into 08C9.
    /// </summary>
    private void WriteStoredVoiceFrequency(int voice)
    {
        // 08C1: mov SI,DX; add SI,SI; mov AX,word ptr DS:[SI+0x015C]
        int frequency = _storedVoiceFrequency[voice];

        // 08C9 (block 6937): mov CX,AX; mov AL,DL; add AL,0xA0; mov AH,CL;
        // mov SI,AX; call 08DC
        WriteOplRegister((voice & 0xFF) + 0xA0, frequency & 0xFF);

        // 08D6 (block 1166): mov AX,SI; add AL,0x10; mov AH,CH — falls into
        // 08DC: the second write carries the frequency high byte.
        WriteOplRegister((voice & 0xFF) + 0xB0, (frequency >> 8) & 0xFF);
    }

    /// <summary>
    /// 209E:08C9+08D6 — write an arbitrary frequency word (AX) to the voice's
    /// OPL register pair (0xA0+voice, 0xB0+voice). The target reaches this with
    /// DL=voice from four call sites (08C1, the 06A5 tail at 0783, the 0892
    /// tail, and the class-1 mute at 04F1); the frequency word arrives in AX.
    /// </summary>
    private void WriteVoiceFrequencyToOplRegisters(int voice, int frequency)
    {
        // 08C9: mov CX,AX; mov AL,DL; add AL,0xA0; mov AH,CL; call 08DC
        WriteOplRegister((voice & 0xFF) + 0xA0, frequency & 0xFF);

        // 08D6: mov AX,SI; add AL,0x10; mov AH,CH; falls into 08DC
        WriteOplRegister((voice & 0xFF) + 0xB0, (frequency >> 8) & 0xFF);
    }

    // ------------------------------------------------------------------
    // 209E:07D3 (blocks 1127 -> 1175 -> 1173 -> 1177)
    // ------------------------------------------------------------------

    /// <summary>
    /// 209E:07D3 — initialise all nine voice frequencies from the stored
    /// frequency table. The target's loop walks CX=9..1 calling 08C1 with
    /// DX=CX-1, i.e. voices 8..0 descending; the walk order is matched here so
    /// the emitted OPL write stream keeps the target's order (each voice writes
    /// a distinct register pair, so the final chip state is order-independent).
    /// </summary>
    private void InitializeAllVoiceFrequencies()
    {
        for (int voice = 8; voice >= 0; voice--)
        {
            WriteStoredVoiceFrequency(voice);
        }
    }

    // ------------------------------------------------------------------
    // 209E:0797 (blocks 6597 -> 6605 -> 6616 -> 6618 -> 6632 -> 6603)
    // ------------------------------------------------------------------

    /// <summary>
    /// 209E:0797 — decode one event-stream payload into the current voice's
    /// 16-bit countdown word, and record the post-payload module cursor.
    ///
    /// The target's kernel slides payload bytes through a four-byte pipeline
    /// (CH,CL,AH,AL) until a positive byte terminates the run, then repacks the
    /// pipeline through a fixed 8086 shift/carry chain (07AE..07C7). The carry
    /// chain is part of the module's countdown encoding, so it is reproduced
    /// here with an explicit carry variable — this is data-format decoding, not
    /// machine emulation.
    ///
    /// Returns the decoded countdown word (also stored into the voice). The
    /// caller's control word is NOT touched by this method in the target (0797
    /// preserves AX across the call), which here is automatic: the control word
    /// lives in the caller's local.
    /// </summary>
    private int DecodeEventCountdown()
    {
        // 6597 (0797): xor AX,AX; lods AL ES:[SI] — load the first payload byte
        // and advance the module cursor past it.
        int firstByte = ModuleByteAt(_moduleCursor);
        _moduleCursor = (_moduleCursor + 1) & 0xFFFF;

        int countdown;
        if ((firstByte & 0x80) == 0)
        {
            // 0797: or AL,AL; jns 07CC — a positive first byte IS the countdown.
            countdown = firstByte;
        }
        else
        {
            // 6605 (07A0): xor CX,CX — the negative-byte run pipeline.
            // 6616 (07A2) loop: mov CH,CL; mov CL,AH; mov AH,AL; lods AL;
            // or AL,AL; js loop — slide bytes through the four-deep pipeline
            // until a positive byte lands in AL and terminates the run.
            //
            // The kernel's opening `lods AL` leaves the first payload byte in AL
            // (AH=0 from `xor AX,AX`); the loop's first `mov AH,AL` therefore
            // slides that byte into the pipeline — the AL slot must be seeded
            // with it, not zero.
            int pipelineD = 0; // CH slot
            int pipelineC = 0; // CL slot
            int pipelineB = 0; // AH slot
            int pipelineA = firstByte; // AL slot (the kernel's initial lods AL)

            while (true)
            {
                // 6616: mov CH,CL; mov CL,AH; mov AH,AL; lods AL ES:[SI]
                pipelineD = pipelineC;
                pipelineC = pipelineB;
                pipelineB = pipelineA;
                pipelineA = ModuleByteAt(_moduleCursor);
                _moduleCursor = (_moduleCursor + 1) & 0xFFFF;

                // 6616: or AL,AL; js 07A2 — keep sliding while negative.
                if ((pipelineA & 0x80) != 0)
                {
                    continue;
                }

                break;
            }

            // 6618 (07AE..07C7): repack the pipeline. The instruction sequence
            // is: and AX,0x7F7F; and CX,0x7F7F; shl CL,1; shr CX,1; shl AL,1;
            // shl AX,1; shr CX,1; rcr AX,1; shr CX,1; rcr AX,1; or CX,CX;
            // je 07CC / else mov AX,0xFFFF.
            //
            // AX = (pipelineB<<8)|pipelineA, CX = (pipelineD<<8)|pipelineC.
            // The rcr AX,1 instructions consume the carry flag produced by the
            // immediately preceding shr CX,1 — that carry chain is part of the
            // encoding and is tracked explicitly.
            int ax = ((pipelineB & 0x7F) << 8) | (pipelineA & 0x7F);
            int cx = ((pipelineD & 0x7F) << 8) | (pipelineC & 0x7F);

            int carry = 0;
            // shl CL,1 (8-bit byte shift: bits shifted out are lost)
            int cl = cx & 0xFF;
            cl = (cl << 1) & 0xFF;
            cx = (cx & 0xFF00) | cl;

            // shr CX,1 (16-bit): CF = old CX bit 0
            carry = cx & 1;
            cx >>= 1;

            // shl AL,1 (8-bit): AL=(AL<<1)&0xFF — the byte shifted out of AL is
            // lost; it does NOT flow into AH.
            ax = (ax & 0xFF00) | (((ax & 0xFF) << 1) & 0xFF);

            // shl AX,1 (16-bit): shifts the whole word — the (already halved)
            // AL moves into AH here.
            ax = (ax << 1) & 0xFFFF;

            // shr CX,1: CF = old CX bit 0
            carry = cx & 1;
            cx >>= 1;

            // rcr AX,1 through carry: AX = (AX>>1 & 0x7FFF) | (carry<<15).
            // The CF rcr itself produces (old AX bit 0) is never consumed — the
            // next flag-setting op is the following shr CX,1.
            ax = ((ax >> 1) & 0x7FFF) | (carry << 15);

            // shr CX,1: CF = old CX bit 0
            carry = cx & 1;
            cx >>= 1;

            // rcr AX,1 through carry
            ax = ((ax >> 1) & 0x7FFF) | (carry << 15);

            // 6618: or CX,CX; je 07CC — store AX, else 6632 (07C9): AX=0xFFFF
            if (cx != 0)
            {
                ax = 0xFFFF;
            }

            countdown = ax;
        }

        // 6603 (07CC): mov word ptr DS:[DI],AX — store the countdown into the
        // current voice; mov word ptr DS:[DI+0x12],SI — record the post-payload
        // module cursor.
        _voices[_currentVoice].Countdown = countdown & 0xFFFF;
        _voices[_currentVoice].EventCursor = _moduleCursor;

        return countdown;
    }

    // ------------------------------------------------------------------
    // Per-voice state record
    // ------------------------------------------------------------------

    /// <summary>
    /// One voice's state. The target addresses these as DS:[0x19A+2v+off]; the
    /// field names come from what each field performs. Fields at +0x36/+0x37,
    /// +0x48, +0x5A/+0x5B, +0x6C, +0x7E, +0x90, +0xA2, +0xB4, +0xC6,
    /// +0xD8/+0xD9 are instrument/envelope data cached per voice; where the
    /// module format's intent is not proven, the name states the source record
    /// offset honestly rather than inventing a meaning.
    /// </summary>
    private struct VoiceState
    {
        /// <summary>+0x00 — event pacing countdown (dec'd each sequencer
        /// advance; an event fires when it reaches 0).</summary>
        public int Countdown;

        /// <summary>+0x12 — module cursor into this voice's event stream.</summary>
        public int EventCursor;

        /// <summary>+0x24 — relocated event-stream pointer (filled by the
        /// pump's relocate pass at 02FC: module word + 2).</summary>
        public int EventBase;

        /// <summary>+0x36 — last instrument number seen (class 4 dedupe).</summary>
        public int LastInstrument;

        /// <summary>+0x37 — pending note (class 0/1 write it; ComputeVoicePitch
        /// consumes it; class 0 clears it after a match).</summary>
        public int PendingNote;

        /// <summary>+0x48 — cached copy of instrument record byte pair 0x21..0x22
        /// (class 4 stores the word ES:[SI+0x21]; ComputeVoicePitch branches on
        /// its low byte; class 0 reads its high byte at +0x49).</summary>
        public int InstrumentRecord21;

        /// <summary>+0x5A — vibrato/envelope tick counter (class 1 seeds it from
        /// +0x5B; the sequencer's vibrato path decs it and calls ComputeVoicePitch
        /// while it is non-zero).</summary>
        public int VibratoCounter;

        /// <summary>+0x5B — envelope depth byte (class 1 copies it into +0x5A;
        /// zeroed by the pump's word-fill at 0x1F4).</summary>
        public int VibratoField5B;

        /// <summary>+0x6C — vibrato phase accumulator (class 1 seeds 0x40; the
        /// vibrato path adds low+high bytes each tick).</summary>
        public int VibratoPhase;

        /// <summary>+0x6D — high byte of the +0x6C phase word. Class 4 writes
        /// instrument record byte 0x24 here; the vibrato path's word read at
        /// +0x6C spans both bytes (add AL,AH), and only the low byte is ever
        /// written back.</summary>
        public int Record6D;

        /// <summary>+0x7E — cached instrument record word 0x1E..0x1F (class 4);
        /// read by the class-1 volume path (05F6) as CX.</summary>
        public int Record1E;

        /// <summary>+0x90 — class-4 computed field (from record bytes 02/0F/17/0A);
        /// read by the class-1 volume path (05F6) as BX.</summary>
        public int ComputedField90;

        /// <summary>+0xA2 — class-1 volume path stores BX here (0668); read back
        /// by the class-5 envelope path (055E).</summary>
        public int RecordA2;

        /// <summary>+0xB4 — class-4 computed field (from record bytes 0E/04/20);
        /// read by the class-1 volume path (0668) as CX.</summary>
        public int ComputedFieldB4;

        /// <summary>+0xC6 — cached instrument record word 0x26..0x27 (class 4);
        /// read by the class-5 envelope path (055E) as CX.</summary>
        public int RecordC6;

        /// <summary>+0xD8 — cached instrument record byte 0x1B, zero-extended to a
        /// word (class 4); read by the class-5 envelope path (055E) as CX.</summary>
        public int RecordD8;

        /// <summary>+0xD9 — envelope path output byte (written by the 05F6 dance
        /// and by 7263; read as CH by the class-5 path-3 dance).</summary>
        public int RecordD9;
    }

    // ------------------------------------------------------------------
    // Current-voice dispatch context
    // ------------------------------------------------------------------

    /// <summary>
    /// The voice the dispatch/sequencer is currently addressing (the target's
    /// DI register = 0x19A + 2v). Set by AdvanceSequencer before each handler
    /// call; the handlers index _voices[_currentVoice].
    /// </summary>
    private int _currentVoice;
}