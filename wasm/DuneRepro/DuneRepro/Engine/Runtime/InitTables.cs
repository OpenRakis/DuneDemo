using SInt16 = System.Int16;

namespace DuneRepro.Engine.Runtime;

/// <summary>
/// The 0F51/0F8E table-init subsystem (T2): the boot-time table loader
/// chain 0F51 → {0F8E, 10E2, 102B, A5BE, 86BB×2} plus the record-index
/// machinery they drive (58F7/5B88/10A6 walker, 8972/895D/8997 record
/// resolver, 10D2 pointer-fixup loop, BA15 resource loads through the
/// staging helper Ba15Call). Literal 16-bit transcription of the dumps in
/// the session workspace; every instruction carries its 017E:offset. The
/// BA15 register contract (directory word at 42A7+2*entry picks the path —
/// size==0 leaves DI/ES untouched, size!=0 stages DI←[54AC]/ES←[54AE])
/// is oracle-verified at the 0FBB/0FE8 BP captures.
/// </summary>
public sealed partial class SceneSystem
{
    /// <summary>
    /// CS:3418 const table — the 4 words the 0FA7 rep movsw copies into
    /// DS:0xC40C. The target reads them from the code segment (F3 2E A5
    /// carries the CS override); the repro has no code-segment window, so
    /// the literal values live here.
    /// </summary>
    private static readonly ushort[] ConstTable3418 = { 0x0001, 0x0066, 0x013E, 0x0098 };

    // ------------------------------------------------------------------
    // 017E:0F51 — boot table-init entry (called from the entry stub path)
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:0F51 — the demo's table-init entry. Stages the options word the
    /// entry stub 017E:0016 (`mov word [3EBF],bx`, BX=0x0100) would have
    /// written, runs the six init calls, then (gated on the options byte)
    /// pre-loads the three RNG state slots from the BDA timer-tick word.
    /// </summary>
    public void InitBootTables0F51()
    {
        SceneSystem.HotSpot = "InitBootTables0F51";

        // The entry stub 017E:0016 writes the options word W[3EBF]=0x0100
        // (B[3EBF]=0x00, B[3EC0]=0x01) before the demo proper runs; the
        // fresh-boot oracle trace shows exactly that at 0F51 entry. The repro
        // has no 0016 stub, so the staging happens here.
        Ds.W(0x3EBF, 0x0100);

        LoadTableResources0F8E();   // 0F51: call 0F8E
        ScanFFTable10E2();          // 0F54: call 10E2
        BuildRecordIndex102B();     // 0F57: call 102B
        ZeroWordsA5BE();            // 0F5A: call A5BE
        FlagByte86BB();             // 0F5D: call 86BB
        FlagByte86BB();             // 0F60: call 86BB

        // 0F63: test byte DS:[3EBF],0x60 — the options bit 5|6 gate
        if ((Ds.B(0x3EBF) & 0x60) != 0)
        {
            return;                  // 0F68: jne 0F7B (ret)
        }

        // 0F6A: xor AX,AX ; 0F6C: mov ES,AX
        Ax = 0;
        EsSeg = 0;
        // 0F6E: mov AX,word ES:[046C] — on the target this reads the BDA
        // timer-tick word at physical 0x46C (the BIOS 18.2 Hz tick counter
        // lives in the 0000:0000-0040 area; ES=0 makes ES:046C the absolute
        // 0x46C). The repro's heap page is zero at 0x46C, so the seed is
        // always 0 — a known accepted divergence (the seed only pre-loads the
        // RNG state; the generators' first steps reshape it anyway).
        Ax = EsPage.W(0x46C);

        // 0F72/0F75/0F78: the three RNG state slots DS:5E43/5E45/5E47
        Ds.W(0x5E43, Ax);
        Ds.W(0x5E45, Ax);
        Ds.W(0x5E47, Ax);
        // Repro-only: mirror the DS slots into the DemoRandom private state
        // so the generators start from the same seed the target's memory holds.
        Random.MaskedState = Ax;
        Random.RawState = Ax;
        Random.RangedState = Ax;
    }

    // ------------------------------------------------------------------
    // 017E:0F8E — table resource loader
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:0F8E — loads the seven table resources through BA15, byteswaps
    /// the 396-word 0x63DE histogram base in place, runs the 99-iteration
    /// reciprocal loop into 0x6316, stages the 60C7/60C9 base pair, and runs
    /// the three 10D2 pointer-fixup loops.
    /// </summary>
    private void LoadTableResources0F8E()
    {
        SceneSystem.HotSpot = "LoadTableResources0F8E";

        HeapTopGuard845D();          // 0F8E: call 845D

        // 0F91: push CS ; 0F92: pop ES — ES←CS. Inert in the repro: no
        // code-segment window is modelled, and ES is overwritten at 0FA3
        // before any ES-relative access happens.
        // (no code — documented no-op)

        Di = 0x3418;                // 0F93: mov DI,0x3418 — DEAD: overwritten at 0F9F
        Si = 0x52;                  // 0F96: mov SI,0x52 — resource entry id
        Ba15Call(0x52);             // 0F99: call BA15

        Si = 0x3418;                // 0F9C: mov SI,0x3418 — source: the CS const table
        Di = 0xC40C;                // 0F9F: mov DI,0xC40C — dest: the Ds window
        // 0FA2: push DS ; 0FA3: pop ES — ES←DS (engine window, 0x0D48 on the
        // target). Every ES-relative access below that sits between here and
        // the next BA15 re-staging routes through Ds (ES==DS).
        EsSeg = (ushort)Ds.BaseSegment;

        Cx = 4;                     // 0FA4: mov CX,4
        // 0FA7: rep movsw ES:[DI]←CS:[SI] — copy the 4-word const table. The
        // target's F3 2E A5 carries the CS override for the source; the repro
        // has no code-segment window, so the source is the literal table.
        for (int i = 0; i < 4; i++)
        {
            Ds.W((0xC40C + 2 * i) & 0xFFFF, ConstTable3418[i]);
        }
        Di = (ushort)(0xC40C + 8);  // rep movsw leaves DI advanced (0xC414)

        // 0FAA: add word CS:[SI],0x3420 — SI=0x3420 after the rep movsw; the
        // target adds 0x3420 to the code-segment word at CS:3420 (the word
        // just past the 4-entry table). Code-segment writes are not modelled;
        // documented no-op.
        // (no code — documented no-op)

        // 0FAF: mov DI,0x63DE — LIVE: the in-place byteswap base (oracle BP
        // 0FBB capture: DI=0x63DE after BA15(0x4E)).
        Di = 0x63DE;

        Si = 0x4E;                  // 0FB2: mov SI,0x4E
        Ba15Call(0x4E);             // 0FB5: call BA15

        Cx = 0x18C;                 // 0FB8: mov CX,396
        Si = Di;                    // 0FBB: mov SI,DI — the swap window is in place
        // 0FBD-0FC1: byteswap loop ×396 — Ax=lods DS:[SI] (Si+=2), xchg AH,AL,
        // stos ES:[DI] (Di+=2). ES==DS ⇒ the window 0x63DE..0x66F6 swaps in place.
        do
        {
            Ax = Ds.W(Si & 0xFFFF);                    // 0FBD: lods AX,DS:[SI]
            Si = (ushort)(Si + 2);                      // (lods advances SI by 2)
            Ax = (ushort)(((Ax & 0x00FF) << 8) | ((Ax >> 8) & 0xFF)); // 0FBE: xchg AH,AL
            Ds.W(Di & 0xFFFF, Ax);                      // 0FC0: stos ES:[DI]AX (ES==DS ⇒ Ds)
            Di = (ushort)(Di + 2);
            Cx--;
        } while (Cx != 0);                              // 0FC1: loop 0FBD

        Di = 0x6316;                // 0FC3: mov DI,0x6316
        Cx = 0x63;                  // 0FC6: mov CX,99
        Si = 0x63E0;                // 0FC9: mov SI,0x63E0
        // 0FCC-0FE0: reciprocal loop ×99 — Ax=0, Dx=1, Bx=W[SI]<<1, Ax:Dx÷Bx,
        // Ax += (W[SI]<Dx) [the adc after the div-driven cmp], store Ax at
        // ES:[DI] (ES==DS ⇒ Ds), Si+=8. The divisor comes from the resource
        // the 0FB5 BA15 just loaded; when it is zero the target would trap
        // (#DE) — the lenient model keeps Ax/Dx at their pre-div values.
        do
        {
            Ax = 0;                                     // 0FCC: xor AX,AX
            Dx = 1;                                       // 0FCE: mov DX,1
            Bx = (ushort)(Ds.W(Si & 0xFFFF) << 1);        // 0FD1: mov BX,[SI] ; 0FD3: shl BX,1
            UdivLenient(Bx);                               // 0FD5: div BX — dividend Dx:Ax=0x10000
            Carry = Ds.W(Si & 0xFFFF) < Dx;                 // 0FD7: cmp [SI],DX (unsigned)
            if (Carry)
            {
                Ax = (ushort)(Ax + 1);                     // 0FD9: adc AX,0
            }
            Ds.W(Di & 0xFFFF, Ax);                         // 0FDC: stos ES:[DI]AX (ES==DS ⇒ Ds)
            Di = (ushort)(Di + 2);
            Si = (ushort)(Si + 8);                          // 0FDD: add SI,8
            Cx--;
        } while (Cx != 0);                                   // 0FE0: loop 0FCC

        Si = 0x53;                  // 0FE2: mov SI,0x53
        Ba15Call(0x53);             // 0FE5: call BA15 — size path at boot: DI←[54AC]=0,
                                    // ES←[54AE] pre-growth top (oracle BP 0FE8 capture)

        Ax = Di;                    // 0FE8: mov AX,DI — 0 on the size path (oracle: DI=0)
        Ax = (ushort)(Ax + 0x62FC); // 0FEA: add AX,0x62FC
        Ds.W(0x60C7, Ax);           // 0FED: mov [60C7],AX
        Ds.W(0x60C9, EsSeg);        // 0FF0: mov [60C9],ES — the BA7B-staged heap segment

        EsSeg = (ushort)Ds.BaseSegment; // 0FF4: push DS ; 0FF5: pop ES
        Di = 0x552D;                // 0FF6: mov DI,0x552D — DEAD: overwritten at 0FFF
        Si = 0x4F;                  // 0FF9: mov SI,0x4F
        Ba15Call(0x4F);             // 0FFC: call BA15
        Di = 0xC418;                // 0FFF: mov DI,0xC418 — USED by the 1008 10D2
        Si = 0x50;                  // 1002: mov SI,0x50
        Ba15Call(0x50);             // 1005: call BA15
        PointerFixupLoop10D2();     // 1008: call 10D2
        Di = 0xDD7C;                // 100B: mov DI,0xDD7C — USED by the 1014 10D2
        Si = 0x51;                  // 100E: mov SI,0x51
        Ba15Call(0x51);             // 1011: call BA15
        PointerFixupLoop10D2();     // 1014: call 10D2
        Si = 0x3F;                  // 1017: mov SI,0x3F
        Ba15Call(0x3F);             // 101A: call BA15
        Ds.W(0x53EE, Di);           // 101D: mov [53EE],DI — the 1025-loop-advanced Di
        Ds.W(0x53F0, EsSeg);        // 1021: mov [53F0],ES
        PointerFixupLoop10D2();     // 1025: call 10D2
        FetchSetElement(0);          // 1028: jmp 94A0 — `xor AX,AX; jmp 94A7`
    }

    /// <summary>
    /// The BA15 (LoadResourceEntry) register contract, oracle-verified at the
    /// 0FBB/0FE8 BP captures: the directory word at 42A7+2*entry picks the
    /// path — size==0 ("zero path") leaves DI/ES untouched; size!=0 ("size
    /// path") runs EnsureHeapSpace, whose `les DI,[54AC]` stages
    /// DI←[54AC], ES←[54AE] (ES = the PRE-this-call heap top: the BA5B
    /// growth runs after BA7B). The repro's LoadResourceEntry only touches
    /// the heap's private register file, so the scene register file must be
    /// staged here.
    /// </summary>
    private void Ba15Call(ushort entry)
    {
        ushort topBefore = Ds.W(0x54AE);
        long zeroBefore = Heap.LoadSizeZeroCalls;
        Heap.LoadResourceEntry(entry);
        if (Heap.LoadSizeZeroCalls == zeroBefore)
        {
            // size path: BA7B staged DI=[54AC], ES=[54AE]-as-of-BA7B-time
            Di = Ds.W(0x54AC);
            EsSeg = topBefore;
        }
        // zero path: the target leaves DI/ES untouched (oracle 0FBB: DI=0x63DE,
        // ES=0x0D48=DS carried through BA15(0x4E))
    }

    // ------------------------------------------------------------------
    // 017E:845D / 84A8 — heap-top guard + options gate
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:845D — the heap-top guard: when the options gate passes and the
    /// 5FDC/5FDE guard pair is zero, publishes the heap-top far pointer with
    /// CX=0x9C50 (the boot grow path: top 0x4074 → 0x4A39).
    /// </summary>
    private void HeapTopGuard845D()
    {
        SceneSystem.HotSpot = "HeapTopGuard845D";
        OptionsGate84A8();           // 845D: call 84A8
        if (Carry)
        {
            return;                  // 8460: jb 845C (845C = the prior function's ret)
        }
        Di = 0x5FDC;                 // 8462: mov DI,0x5FDC — persists after return (faithful)
        // 8465: mov AX,[DI] ; 8467: or AX,[DI+2] — DS:[DI]/DS:[DI+2]
        Ax = (ushort)(Ds.W(Di & 0xFFFF) | Ds.W((Di + 2) & 0xFFFF));
        if (Ax != 0)
        {
            return;                  // 846A: jne 845C
        }
        Cx = 0x9C50;                 // 846C: mov CX,0x9C50
        // 846F: jmp BA52 — PublishHeapTop falls through into GrowAllocationArea,
        // which consumes CX as the requested byte count.
        Heap.StageDiCx(Di, Cx);
        Heap.PublishHeapTop();
    }

    /// <summary>
    /// 017E:84A8 — the options gate: CF=1 when the options byte 0x3EC0 has
    /// bit 4 set or bits 0-1 both clear; CF=0 otherwise. Boot BL=0x01 → CF=0.
    /// </summary>
    private void OptionsGate84A8()
    {
        SceneSystem.HotSpot = "OptionsGate84A8";
        BlByte = Ds.B(0x3EC0);       // 84A8: mov BL,[3EC0]
        if ((BlByte & 0x10) != 0)    // 84AC: test BL,0x10 — jne → stc
        {
            Carry = true;              // 84B8: stc
            return;
        }
        if ((BlByte & 3) == 0)        // 84B1: test BL,3 — je → stc
        {
            Carry = true;              // 84B8: stc
            return;
        }
        Carry = false;                 // 84B6: clc
    }

    // ------------------------------------------------------------------
    // 017E:10E2 — 0xFF-delimited scan table
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:10E2 — fills the 286-word table at 0x60DA: entry [0]=0x2038,
    /// entries [1..285] = the position after each 0xFF delimiter found scanning
    /// up from 0x2038. The first iteration skips the scan (10ED jmp 10F4).
    /// </summary>
    private void ScanFFTable10E2()
    {
        SceneSystem.HotSpot = "ScanFFTable10E2";
        EsSeg = (ushort)Ds.BaseSegment; // 10E2: push DS ; 10E3: pop ES — ES==DS
        Si = 0x2038;                   // 10E4: mov SI,0x2038
        Di = 0x60DA;                   // 10E7: mov DI,0x60DA
        Cx = 0x11E;                    // 10EA: mov CX,286
        // 10ED: jmp short 10F4 — the first iteration stores without scanning;
        // the loop back-edge (10F7: loop 10EF) re-enters the scan at 10EF.
        bool first = true;
        do
        {
            if (!first)
            {
                do
                {
                    AlByte = Ds.B(Si & 0xFFFF);   // 10EF: lods AL,DS:[SI]
                    Si = (ushort)(Si + 1);
                } while (AlByte != 0xFF);           // 10F0/10F2: cmp/jne 10EF
            }
            first = false;
            Ax = Si;                               // 10F4: mov AX,SI
            Ds.W(Di & 0xFFFF, Ax);                   // 10F6: stos ES:[DI]AX (ES==DS ⇒ Ds)
            Di = (ushort)(Di + 2);
            Cx--;
        } while (Cx != 0);                           // 10F7: loop 10EF
    }

    // ------------------------------------------------------------------
    // 017E:102B — record index build (histogram + two chain walks)
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:102B — FetchSetElement(0x3A), fill the 256-word histogram head at
    /// 0x66F6 with 0x0007, run the 50681-byte ES-window histogram (1047), then
    /// the two 0x1D-stride record-chain walks (walk1 1054-108C, walk2 1091-10A3).
    /// </summary>
    private void BuildRecordIndex102B()
    {
        SceneSystem.HotSpot = "BuildRecordIndex102B";
        FetchSetElement(0x3A);         // 102B: mov AX,0x3A ; 102E: call 94A7
        EsSeg = (ushort)Ds.BaseSegment; // 1031: push DS ; 1032: pop ES — ES==DS
        Di = 0x66F6;                   // 1033: mov DI,0x66F6
        // 1036: push DI ... 103F: pop DI — DI restored after the fill
        Ax = 7;                        // 1037: mov AX,7
        Cx = 0x100;                    // 103A: mov CX,256
        // 103D: rep stosw — fill the 256-word histogram head with 0x0007
        for (int i = 0; i < 0x100; i++)
        {
            Ds.W((0x66F6 + 2 * i) & 0xFFFF, 7);
        }
        Di = 0x66F6;                   // (103F: pop DI restores)

        // 1040: les SI,[5FD7] — SI←[5FD7], ES←[5FD9]
        Si = Ds.W(0x5FD7);
        EsSeg = Ds.W(0x5FD9);
        Cx = 0xC5F9;                   // 1044: mov CX,50681
        // 1047-104F: histogram loop — AlByte=lods ES:[SI] (Si+=1); Bx=Ax (AH=0
        // since Ax was 0x0007 and lodsb only replaced AL); Bx<<=1; inc word
        // DS:[Bx+Di] — the 16-bit EA wraps inside the DS window.
        do
        {
            AlByte = EsPage.B(Si & 0xFFFF);   // 1047: lods AL,ES:[SI]
            Si = (ushort)(Si + 1);
            Bx = Ax;                           // 1049: mov BX,AX
            Bx = (ushort)(Bx << 1);             // 104B: shl BX,1
            Ds.W((Bx + Di) & 0xFFFF,           // 104D: inc word DS:[BX+DI]
                (ushort)(Ds.W((Bx + Di) & 0xFFFF) + 1));
            Cx--;
        } while (Cx != 0);                       // 104F: loop 1047

        // walk1: 1051-108C — the record-chain resolution walk
        Si = 0xD5;                   // 1051: mov SI,0xD5
        do
        {
            Dx = Ds.W((Si + 2) & 0xFFFF);           // 1054: mov DX,[SI+2]
            Bx = Ds.W((Si + 4) & 0xFFFF);           // 1057: mov BX,[SI+4]
            ResolveQuotient8997();                   // 105A: call 8997
            Ds.W((Si + 2) & 0xFFFF, Dx);            // 105D: mov [SI+2],DX
            Ds.W((Si + 6) & 0xFFFF, Di);            // 1060: mov [SI+6],DI — the resolved Di
            // 1063: or byte ES:[DI],0x40 — ES is the [60C9]-staged window
            // (895D's les DI,[60C7] set it), NOT the DS window.
            EsPage.B(Di & 0xFFFF, (byte)(EsPage.B(Di & 0xFFFF) | 0x40));
            EsSeg = Ds.W(0x5FD9);   // 1067: mov ES,[5FD9]
            AlByte = EsPage.B(Di & 0xFFFF); // 106B: mov AL,ES:[DI]
            Ds.B((Si + 0x11) & 0xFFFF, AlByte); // 106E: mov [SI+11],AL
            Bx = AlByte;             // 1071: xor BX,BX ; 1073: mov BL,AL
            Bx = (ushort)(Bx << 1);  // 1075: shl BX,1
            Ax = Ds.W((Bx + 0x66F6) & 0xFFFF); // 1077: mov AX,[BX+66F6]
            Ax = (ushort)(Ax >> 1);  // 107B: shr AX,1
            Ax = (ushort)(Ax >> 1);  // 107D: shr AX,1
            Ax = (ushort)(Ax >> 1);  // 107F: shr AX,1
            Ax = (ushort)(Ax >> 1);  // 1081: shr AX,1
            Ds.B((Si + 0x12) & 0xFFFF, AlByte); // 1083: mov [SI+12],AL
            Si = (ushort)(Si + 0x1D);           // 1086: add SI,0x1D
        } while (Ds.B(Si & 0xFFFF) != 0xFF);    // 1089/108C: cmp byte [SI],0FF; jne 1054

        // walk2: 108E-10A3 — the second chain walk. BP=0x10A6 is re-staged
        // every iteration: the jne target is 1091 (the mov BP), not 1094.
        Di = 0xD5;                   // 108E: mov DI,0xD5
        do
        {
            Bp = 0x10A6;             // 1091: mov BP,0x10A6
            Dx = Ds.W((Di + 2) & 0xFFFF); // 1094: mov DX,[DI+2]
            Bx = Ds.W((Di + 4) & 0xFFFF); // 1097: mov BX,[DI+4]
            WalkTable58F7();          // 109A: call 58F7
            Di = (ushort)(Di + 0x1D); // 109D: add DI,0x1D
        } while (Ds.B(Di & 0xFFFF) != 0xFF); // 10A0/10A3: cmp byte [DI],0FF; jne 1091
    }

    // ------------------------------------------------------------------
    // 017E:10D2 — pointer-fixup loop
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:10D2 — ES:[DI] holds a word count; the loop rewrites each of the
    /// count/2 words in place as ES:[DI] += DI-base. The Di field advances
    /// (the target's stos does too). Divergence note: the target reads the ES
    /// window with ES whatever BA15 staged (or the DS window after 0FF4's
    /// push/pop); the repro routes every ES-relative access through EsPage —
    /// when ES==DS the target would read the Ds window instead. Established
    /// EsPage convention; compare-only.
    /// </summary>
    private void PointerFixupLoop10D2()
    {
        SceneSystem.HotSpot = "PointerFixupLoop10D2";
        Cx = (ushort)(EsPage.W(Di & 0xFFFF) >> 1); // 10D2: mov CX,[DI] ; 10D5: shr CX,1
        Bx = Di;                       // 10D7: mov BX,DI
        do
        {
            Ax = (ushort)(EsPage.W(Di & 0xFFFF) + Bx); // 10D9: mov AX,[DI] ; 10DC: add AX,BX
            EsPage.W(Di & 0xFFFF, Ax);                 // 10DE: stos ES:[DI]AX
            Di = (ushort)(Di + 2);
            Cx--;
        } while (Cx != 0);                            // 10DF: loop 10D9
    }

    // ------------------------------------------------------------------
    // 017E:58F7 / 5B88 / 10A6 — the record walker family
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:58F7 — walk the record chain: AL=[DI+9] seeds the chain; each step
    /// resolves the next record index through 5B88 (Si←index), invokes the BP
    /// callback (walk2 stages BP=0x10A6 → RecordCallback10A6), then takes
    /// AL=[SI+1] as the next link. SI is restored on exit (push/pop SI); DI is
    /// NOT modified by this body.
    /// </summary>
    private void WalkTable58F7()
    {
        SceneSystem.HotSpot = "WalkTable58F7";
        ushort savedSi = Si;                    // 58F7: push SI (590F: pop SI restores)
        AlByte = Ds.B((Di + 9) & 0xFFFF);       // 58F8: mov AL,[DI+9] — read ONCE
        while (AlByte != 0)                       // 58FB: or AL,AL / 58FD: je 590F
        {
            TableIndex5B88();                      // 58FF: call 5B88 — Si←index result
            if (Bp == 0x10A6)                      // 5905: call BP — walk2 stages BP=0x10A6
            {
                RecordCallback10A6();
            }
            else
            {
                Seam("WalkCallback", Bp);          // unmodelled callback target
            }
            AlByte = Ds.B((Si + 1) & 0xFFFF);     // 590A: mov AL,[SI+1]
        }
        Si = savedSi;                              // 590F: pop SI
    }

    /// <summary>
    /// 017E:5B88 — table-index resolver: Si = (AL-1)*0x1B + 0x834 (8-bit
    /// multiply F6 E4; DX untouched). The xchg SI,AX leaves the caller's old
    /// SI in AX (faithful); the trailing cmp byte [SI+3],0x80 sets flags the
    /// 58F7 caller never consumes (or AL,AL re-tests) — the read is kept.
    /// </summary>
    private void TableIndex5B88()
    {
        SceneSystem.HotSpot = "TableIndex5B88";
        Si = Ax;                          // 5B88: mov SI,AX
        AlByte = (byte)(AlByte - 1);       // 5B89: dec AL — 8-bit wrap
        AhByte = 0x1B;                      // 5B8B: mov AH,0x1B
        Ax = (ushort)(AlByte * AhByte);    // 5B8D: mul AH — 8-bit multiply, DX untouched
        Ax = (ushort)(Ax + 0x834);          // 5B8F: add AX,0x834
        (Si, Ax) = (Ax, Si);                // 5B91: xchg SI,AX — Ax←old Si (faithful)
        _ = Ds.B((Si + 3) & 0xFFFF);        // 5B92: cmp byte [SI+3],0x80 — flags dead here
    }

    /// <summary>
    /// 017E:10A6 — the walk2 record callback: splices {Di, Dx, Bx} into the
    /// record at Si, then folds the [SI+0x13] flag byte through the nested
    /// AL&gt;3/5/9 threshold chain (each tier toggles AH's bit 7).
    /// </summary>
    private void RecordCallback10A6()
    {
        SceneSystem.HotSpot = "RecordCallback10A6";
        Ds.W((Si + 4) & 0xFFFF, Di);        // 10A6: mov [SI+4],DI
        Ds.W((Si + 6) & 0xFFFF, Dx);        // 10A9: mov [SI+6],DX
        Ds.W((Si + 8) & 0xFFFF, Bx);        // 10AC: mov [SI+8],BX
        AlByte = Ds.B(Di & 0xFFFF);          // 10AF: mov AL,[DI]
        AhByte = Ds.B((Si + 0x13) & 0xFFFF); // 10B1: mov AH,[SI+0x13]
        Ax = (ushort)(Ax & 0x700F);           // 10B4: and AX,0x700F
        if (AlByte > 3)                       // 10B7/10B9: cmp AL,3; jbe 10CC
        {
            AhByte ^= 0x80;                    // 10BB: xor AH,0x80
            if (AlByte > 5)                      // 10BE/10C0: cmp AL,5; jbe 10CC
            {
                AhByte ^= 0x80;                    // 10C2: xor AH,0x80
                if (AlByte > 9)                     // 10C5/10C7: cmp AL,9; jbe 10CC
                {
                    AhByte ^= 0x80;                 // 10C9: xor AH,0x80
                }
            }
        }
        AlByte = (byte)(AlByte | AhByte);    // 10CC: or AL,AH
        Ds.B((Si + 0x13) & 0xFFFF, AlByte); // 10CE: mov [SI+13],AL
    }

    // ------------------------------------------------------------------
    // 017E:8972 / 895D / 8997 — the record resolver chain
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:8972 — resolve the record descriptor: Bx&lt;&lt;3 indexes the
    /// byteswapped 0x63DE histogram base; the sign of the shifted Bx picks the
    /// plain vs negated read. push BX...pop BX makes Bx net-zero; Dx untouched.
    /// </summary>
    private void ResolveRecord8972()
    {
        SceneSystem.HotSpot = "ResolveRecord8972";
        // 8972: push BX ... 8989/8995: pop BX — Bx net-zero on the target.
        ushort bxEff = (ushort)(Bx << 3);  // 8973-8977: shl BX,1 ×3 (16-bit wrap)
        if (((SInt16)bxEff) >= 0)          // 8979: jns 898B — SF after the shifts
        {
            Ax = Ds.W((bxEff + 0x63DE) & 0xFFFF);          // 898B: mov AX,[BX+63DE]
            Bp = Ds.W((bxEff + 0x63E0) & 0xFFFF);          // 898F: mov BP,[BX+63E0]
            Bp = (ushort)(Bp << 1);                        // 8993: shl BP,1
        }
        else
        {
            bxEff = (ushort)(0 - bxEff);                    // 897B: neg BX
            Ax = (ushort)(0 - Ds.W((bxEff + 0x63DE) & 0xFFFF)); // 897D/8981: mov AX,[..]; neg AX
            Bp = Ds.W((bxEff + 0x63E0) & 0xFFFF);          // 8983: mov BP,[BX+63E0]
            Bp = (ushort)(Bp << 1);                        // 8987: shl BP,1
        }
    }

    /// <summary>
    /// 017E:895D — resolve the offset: les DI,[60C7] stages the base pair,
    /// Di += Ax, then the 32-bit product Bp×Dx doubles into Di via the
    /// shl/adc pair.
    /// </summary>
    private void ResolveOffset895D()
    {
        SceneSystem.HotSpot = "ResolveOffset895D";
        ResolveRecord8972();           // 895D: call 8972 — Ax/Bp set, Bx net-zero
        Di = Ds.W(0x60C7);             // 8960: les DI,[60C7] — DI←[60C7]
        EsSeg = Ds.W(0x60C9);          //          ES←[60C9]
        Di = (ushort)(Di + Ax);         // 8964: add DI,AX
        Ax = Bp;                        // 8966: mov AX,BP
        // 8968: mul DX — unsigned 16×16 → DX:AX product
        uint product = (uint)Ax * Dx;
        Ax = (ushort)product;             // product low word
        Dx = (ushort)(product >> 16);    // product high word
        bool carry = (Ax & 0x8000) != 0; // 896A: shl AX,1 — CF←old bit15
        Ax = (ushort)(Ax << 1);
        if (carry)
        {
            Dx = (ushort)(Dx + 1);       // 896C: adc DX,0
        }
        Di = (ushort)(Di + Dx);          // 896F: add DI,DX
    }

    /// <summary>
    /// 017E:8997 — resolve the quotient: after 895D, Ax=0 and the dividend
    /// Dx:Ax = Dx&lt;&lt;16 divides by Bp; Dx←quotient.
    /// </summary>
    private void ResolveQuotient8997()
    {
        SceneSystem.HotSpot = "ResolveQuotient8997";
        ResolveOffset895D();     // 8997: call 895D
        Ax = 0;                 // 899A: xor AX,AX
        UdivLenient(Bp);        // 899C: div BP — dividend Dx:Ax
        Dx = Ax;                 // 899E: mov DX,AX
    }

    /// <summary>
    /// 8086 DIV r16, lenient model: the real CPU traps (#DE) on a zero
    /// divisor or an overflowing quotient; the repro keeps the pre-div
    /// Ax/Dx values instead of trapping. Otherwise Ax←quotient, Dx←remainder.
    /// </summary>
    private void UdivLenient(ushort divisor)
    {
        uint dividend = ((uint)Dx << 16) | Ax;
        if (divisor == 0)
        {
            return;
        }
        uint q = dividend / divisor;
        if (q > 0xFFFF)
        {
            return;
        }
        Ax = (ushort)q;
        Dx = (ushort)(dividend % divisor);
    }

    // ------------------------------------------------------------------
    // 017E:A5BE / 86BB / 7AD2 — the zero/flag/scanner trio
    // ------------------------------------------------------------------

    /// <summary>017E:A5BE — zero the 6033 count word and the 51E1 byte.</summary>
    private void ZeroWordsA5BE()
    {
        SceneSystem.HotSpot = "ZeroWordsA5BE";
        Ds.W(0x6033, 0);   // A5BE: mov word [6033],0
        Ds.B(0x51E1, 0);   // A5C4: mov byte [51E1],0
        // A5C9: ret
    }

    /// <summary>
    /// 017E:86BB — set the 0x00B3 flag bit 7 around the 7AD2 scanner setup,
    /// then restore it (push AX...pop AX makes Ax net-zero).
    /// </summary>
    private void FlagByte86BB()
    {
        SceneSystem.HotSpot = "FlagByte86BB";
        byte saved = AlByte;             // 86BB: mov AL,[00B3] ; 86BE: push AX
        AlByte = (byte)(saved | 0x80);  // 86BF: or AL,0x80
        Ds.B(0x00B3, AlByte);            // 86C1: mov [00B3],AL
        ScannerSetup7AD2();               // 86C4: call 7AD2
        AlByte = saved;                  // 86C7: pop AX ; 86C8: mov [00B3],AL — Ax net-zero
    }

    /// <summary>
    /// 017E:7AD2 — scanner setup: save the 53E2/5402 pair, force
    /// {53E2}=0x10 / low byte of 5402=0x80, load Si←[DE8A], invoke the
    /// unported 805A scanner (Seam), then restore the pair. Si persists after
    /// return (faithful). push word [5402] saves the full word; the 0x80 write
    /// touches only the low byte; the pop restores both.
    /// </summary>
    private void ScannerSetup7AD2()
    {
        SceneSystem.HotSpot = "ScannerSetup7AD2";
        ushort saved53E2 = Ds.W(0x53E2); // 7AD2: push word [53E2]
        ushort saved5402 = Ds.W(0x5402); // 7AD6: push word [5402]
        Ds.W(0x53E2, 0x10);              // 7ADA: mov word [53E2],0x10
        Ds.B(0x5402, 0x80);              // 7AE0: mov byte [5402],0x80
        Si = Ds.W(0xDE8A);               // 7AE5: mov SI,[DE8A] — persists after return
        Seam("805A", 0x805A);            // 7AE9: call 805A — unported
        Ds.W(0x5402, saved5402);          // 7AEC: pop word [5402]
        Ds.W(0x53E2, saved53E2);          // 7AF0: pop word [53E2]
    }
}