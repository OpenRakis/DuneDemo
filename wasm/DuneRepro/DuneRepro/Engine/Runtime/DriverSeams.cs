using System;

namespace DuneRepro.Engine.Runtime;

/// <summary>
/// W3 dispatch-seam ports — the scene-change / element-fetch driver family the
/// 017E engine reaches through near call/jmp seams and far-pointer veneers.
/// Every body was verified byte-for-byte against the live target (Spice86 MCP
/// oracle, port 3777, read_disassembly; segment 0x017E). Comment addresses are
/// segment offsets (017E:OOOO), consistent with SceneSystem.cs.
///
/// The target's DS-register juggling (mov ds,[5FEC] &amp;c.) is invisible in the
/// model: the DsPage window is fixed and the DS register value never feeds
/// addressing, so those swaps are noted and skipped. ES juggling IS tracked
/// through the EsSeg register field.
/// </summary>
public sealed partial class SceneSystem
{
    /// <summary>
    /// 017E:2C7E reschedule hook — wired in DemoRuntime to the scheduler's
    /// scene-pump reschedule path (Remove(0x9418) + gated re-add). Unwired it
    /// degrades to a counted seam.
    /// </summary>
    public Action? ScenePumpRescheduleHook { get; set; }

    // ------------------------------------------------------------------
    // 017E:29F9 — scene-change entry (the "jmp 29F9" seam family)
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:29F9..2A1D — scene-change dispatcher: clears the scene counter
    /// word, calls the 509A/9796 driver seams, then branches on the scene gate
    /// byte [0006]: 0xFF → Path2A20, otherwise the table lookup at 30E8 runs
    /// and the sign test can never fire (the product's AH is 0..4), so the
    /// non-0xFF path always lands in Region2.
    /// </summary>
    public void ProcessSceneChange29F9()
    {
        SceneSystem.HotSpot = "ProcessSceneChange29F9";
        CountFamily("29F9");
        SchedulerRemove4465();       // 29F9: call 0x4465 — ported (SceneCascade.cs)
        Ds.W(0x5377, 0);                   // 29FC: mov word [5377],0
        ProjectionCopy509A();       // 2A02: call 0x509A — ported (SceneCursor.cs)
        DriverCall9796();                    // 2A05: call 0x9796
        Ax = 0xFFFF;                           // 2A08: mov AX,0xFFFF
        if (Ds.B(0x0006) != 0xFF)       // 2A0B: cmp byte [6],AL; 2A0F: je 0x2A19
        {
            Dx = Ds.W(0x0002);                  // 2A11: mov DX,[2]
            TableLookup30E8();                    // 2A15: call 0x30E8
            byte loaded = Ds.B(Si);        // 2A18: lods AL,[SI]
            Si = (ushort)((Si + 1) & 0xFFFF);
            Ax = (ushort)((Ax & 0xFF00) | loaded); // lodsb replaces AL only
        }
        if ((Ax & 0x8000) != 0) Path2A20();  // 2A1B: js 0x2A20
        else Region2_2BF1();               // 2A1D: jmp 0x2BF1
    }

    /// <summary>
    /// 017E:30E8..30FD — table lookup: SI = 2*[1396+2*DH] entry + (DL-1)*5.
    /// With DL=0 the dec AL wraps to 0xFF and the product is 1275.
    /// </summary>
    private void TableLookup30E8()
    {
        SceneSystem.HotSpot = "TableLookup30E8";
        ushort dh = (ushort)((Dx >> 8) & 0xFF);   // 30E8: mov AL,DH; 30EA: xor AH,AH
        Si = (ushort)(2 * dh);                       // 30EC: shl AX,1; 30EE: mov SI,AX
        ushort entry = Ds.W((ushort)(0x1396 + Si)); // 30F0: mov SI,[SI+0x1396]
        // 30F4: mov AL,DL; 30F6: dec AL; 30F7: mov AH,5; 30F9: mul AH
        ushort product = (ushort)((((Dx & 0xFF) - 1) & 0xFF) * 5);
        Si = (ushort)((entry + product) & 0xFFFF);  // 30FB: add SI,AX
        Ax = product;                                    // AX at ret = the product
    }

    /// <summary>017E:2A20..2A2A — set the scene flag bit; pick the gate path.</summary>
    private void Path2A20()
    {
        SceneSystem.HotSpot = "Path2A20";
        Ds.B(0x53E6, (byte)(Ds.B(0x53E6) | 1)); // 2A20: or byte [53E6],1
        if ((Ds.B(0x11D2) & 3) != 0)              // 2A25: test byte [11D2],3
        {
            Path2A5E();                              // 2A2A: jne 0x2A5E
        }
        else
        {
            Block2A2C();                              // falls through to 0x2A2C
        }
    }

    /// <summary>
    /// 017E:2A2C..2A4A — zero the 0x384-word scene table at 0x185B, clear the
    /// two flag bytes, run the pattern block, then fall through into Block2A48.
    /// </summary>
    private void Block2A2C()
    {
        SceneSystem.HotSpot = "Block2A2C";
        // 2A2C: push DS; pop ES — ES=DS is a no-op in the model
        for (int k = 0; k < 0x384; k++)      // 2A2E-2A36: mov DI,0x185B; mov CX,0x384; xor AX,AX; rep stosw
        {
            Ds.W((ushort)(0x185B + 2 * k), 0);
        }
        Ds.B(0x1FC1, 0x14);            // 2A38: mov byte [1FC1],0x14
        Ds.B(0x11D0, 0);               // 2A3D: mov byte [11D0],0
        Block2A74();                         // 2A42: call 0x2A74
        Thunk446B();                // 2A45: call 0x446B — ported (SceneCascade.cs)
        Block2A48();                         // 2A48: fall through (call 0x4563; ...)
    }

    /// <summary>017E:2A48..2A5D — fetch element 0x24, clear the C416 word, stage ES.</summary>
    private void Block2A48()
    {
        SceneSystem.HotSpot = "Block2A48";
        PlacementInit4563();         // 2A48: call 0x4563 — ported (SceneCascade.cs)
        FetchSetElement(0x24);                  // 2A4B: mov AX,0x24; call 0x94A7
        Ds.W(0xC416, 0);                   // 2A51: mov word [C416],0
        EsSeg = Ds.W(0x5FEC);            // 2A57: mov ES,[5FEC]
        PlacementSweep4733();        // 2A5B: jmp 0x4733 — ported (SceneCascade.cs, tail)
    }

    /// <summary>017E:2A5E..2A73 — the gated alternative: pattern block, 9776 driver, 2A48 block.</summary>
    private void Path2A5E()
    {
        SceneSystem.HotSpot = "Path2A5E";
        Block2A74();          // 2A5E: call 0x2A74
        DriverCall9776();             // 2A61: call 0x9776
        Block2A48();          // 2A64: call 0x2A48
        if (Ds.B(0x3977) != 0) return; // 2A67: cmp byte [3977],0; jne 0x2AA2 (bare ret)
        RingInit411E();              // 2A6E: call 0x411E — ported (SceneCascade.cs)
        RingDrain41E5();             // 2A71: jmp 0x41E5 — ported (SceneCascade.cs, tail)
    }

    /// <summary>
    /// 017E:2A74..2A9F — the scene-pump pattern block: fetch the 0x28 element
    /// family, stage the 0x66F6 record {0, [1FBD], 0x140, 0x98}, fill the
    /// pattern buffer through the registered far slot 0x442C.
    /// </summary>
    private void Block2A74()
    {
        SceneSystem.HotSpot = "Block2A74";
        PackPatternWords4706();      // 2A74: call 0x4706 — ported (SceneCascade.cs)
        Block2AA3();                         // 2A77: call 0x2AA3
        EsSeg = Ds.W(0x5FEC);            // 2A7A: mov ES,[5FEC]
        Si = 0x66F6;                          // 2A7E: mov SI,0x66F6
        Ds.W(0x66F6, 0);                  // 2A81: mov word [SI],0
        Ds.W(0x66F8, Ds.W(0x1FBD));     // 2A85-2A88: mov AX,[1FBD]; mov [SI+2],AX
        Ds.W(0x66FA, 0x140);             // 2A8B: mov word [SI+4],0x140
        Ds.W(0x66FC, 0x98);              // 2A90: mov word [SI+6],0x98
        Ax = (ushort)((Ax & 0xFF00) | 0xBF); // 2A95: mov AL,0xBF — AL-only write
        FarCall(0x442C);                       // 2A97: call far [442C] — registered FillPatternBuffer
        Di = 0x185B;                        // 2A9B: mov DI,0x185B
        Ds.W(0x1FC2, 0x185B);            // 2A9E: mov word [1FC2],DI
    }

    // ------------------------------------------------------------------
    // 017E:2AA3 — the 4x8 element dispatch block
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:2AA3..2B0A — sets the 0x11D7 flag, derives the color pattern byte
    /// from [00CF] (Pattern2B7F), runs the gated blit pair, fetches element
    /// 0x28, then dispatches a 4x8 grid of W3 words through 965D. The grid's
    /// step values depend on the scene word [0002] (0x2001/0x3001 → AX step 4,
    /// BP step 0x1E; otherwise AX step 0, BP step 0x14).
    /// </summary>
    public void Block2AA3()
    {
        SceneSystem.HotSpot = "Block2AA3";
        CountFamily("2AA3");
        Ds.B(0x11D7, 1);                       // 2AA3: mov byte [11D7],1
        byte bl = Pattern2B7F();            // 2AA8: call 0x2B7F — Bx becomes 0x3900|pattern
        if (Ds.B(0x51E1) == 0)            // 2AAB: cmp byte [51E1],0
        {
            Block2B94();                        // 2AC5: call 0x2B94
            Block2BAB();                        // 2AC8: call 0x2BAB
        }
        else if (Ds.B(0x51E0) != bl)      // 2AB2: cmp byte [51E0],BL
        {
            Ds.B(0x51E1, 0x30);               // 2AB8: mov byte [51E1],0x30
            Block2B94();                        // 2ABD: call 0x2B94
            Block2BCB();                        // 2BC0: call 0x2BCB
        }
        // else: the je at 0x2AC3 skips both blit blocks entirely
        FetchSetElement(0x28);                  // 2ACB: mov AX,0x28; call 0x94A7
        Dx = Ds.W(0x0002);                  // 2AD1: mov DX,[2]
        ushort axStart = 4;                // 2AD5: mov AX,4
        ushort bpStep = 0x1E;                // 2AD8: mov BP,0x1E
        if (Dx != 0x2001 && Dx != 0x3001) // 2ADB/2AE1: cmp DX,0x2001 / cmp DX,0x3001
        {
            axStart = 0; bpStep = 0x14;       // 2AE7: xor AX,AX; 2AE9: mov BP,0x14
        }
        Bx = 0;                                  // 2AEC: xor BX,BX
        ushort axVal = axStart;
        for (int outer = 0; outer < 4; outer++)   // 2AEE: mov CX,4; 2B08: loop
        {
            Dx = 0;                                  // 2AF1: xor DX,DX
            for (int inner = 0; inner < 8; inner++) // 2AFD: cmp DX,0x140; jb
            {
                Ax = axVal;                        // 2AF5: push AX (target); 965D clobbers AX
                Dispatch965D();                  // 2AF6: call 0x965D
                Dx = (ushort)(Dx + 0x28);           // 2AFA: add DX,0x28
            }
            axVal++;                               // 2B05: inc AX
            Bx = (ushort)(Bx + bpStep);           // 2B06: add BX,BP
        }
        // Exit-state mirror (0x2B0A: ret): the target's loop counters leave
        // CX=0, AX=axStart+4, BX=4*bpStep, DX=0x140, BP=bpStep.
        Cx = 0;
        Ax = axVal;
        Bx = (ushort)(4 * bpStep);
        Dx = 0x140;
        Bp = bpStep;
    }

    /// <summary>
    /// 017E:2B7F..2B93 — color pattern: AL' = table[nibble(AL of [00CF])] +
    /// ((AL of [00CF])&gt;&gt;2)&amp;0x1C; BX becomes 0x3900|AL'. The xlatb index is
    /// the LOW NIBBLE of the original AL (live-confirmed).
    /// </summary>
    private byte Pattern2B7F()
    {
        ushort v = Ds.W(0x00CF);            // 2B7F: mov AX,[00CF]
        byte alOrig = (byte)(v & 0xFF);
        // 2B82-2B88: mov AH,AL; shr AH,1; shr AH,1; and AX,0x1C0F
        byte ah = (byte)((alOrig >> 2) & 0x1C);
        byte al = (byte)(v & 0x0F);
        // 2B8B: mov BX,0x3978; 2B8E: xlatb — table 0x3978..0x3987, index = AL
        al = Ds.B((ushort)((0x3978 + al) & 0xFFFF));
        al = (byte)(al + ah);               // 2B8F: add AL,AH
        Bx = (ushort)(0x3900 | al);          // 2B91: mov BL,AL — BX was 0x3978 → 0x3900|AL
        Ax = (ushort)((ah << 8) | al);      // final AX = (AH&lt;&lt;8)|AL
        return al;
    }

    /// <summary>
    /// 017E:2B94..2BAA — stage the 0x28 element, record the pattern byte in
    /// [51E0], seam 9559, and point DX at SI+6 (the caller's SI — FetchSetElement
    /// preserves it in the target).
    /// </summary>
    private void Block2B94()
    {
        SceneSystem.HotSpot = "Block2B94";
        Ax = 0x28;                              // 2B94: mov AX,0x28
        Ds.B(0x5FDB, (byte)(Ax & 0xFF)); // 2B97: mov byte [5FDB],AL — AL=0x28
        FetchSetElement(0x28);                  // 2B9A: call 0x94A7 — preserves BX/SI
        Ax = BlByte;                         // 2B9D: mov AL,BL; 2B9F: xor AH,AH — Ax = BL zero-extended
        Ds.B(0x51E0, (byte)(Ax & 0xFF)); // 2BA1: mov byte [51E0],AL
        RingSlot9559();                       // 2BA4: call 0x9559 — SI = ring slot for Ax
        Dx = (ushort)((Si + 6) & 0xFFFF);  // 2BA7: lea DX,[SI+6] — needs SI preserved by FetchSetElement
    }

    /// <summary>017E:2BAB..2BCA — the 0x440C blit pair (first far slot of the family).</summary>
    private void Block2BAB()
    {
        SceneSystem.HotSpot = "Block2BAB";
        Cx = 0xF0;                              // 2BAB: mov CX,0xF0
        Bx = 0x180;                                // 2BAE: mov BX,0x180
        FarCall(0x440C);                            // 2BB1: call far [440C] — unregistered → auto-seam
        if (Ds.B(0x3977) != 0) return;           // 2BB5: cmp byte [3977],0; jne 0x2BCA (bare ret)
        Dx = (ushort)(Dx + 0xF0);              // 2BBC: add DX,0xF0
        Cx = 0x2D;                              // 2BC0: mov CX,0x2D
        Bx = 0x2D0;                                // 2BC3: mov BX,0x2D0
        FarCall(0x440C);                            // 2BC6: call far [440C]
    }

    /// <summary>017E:2BCB..2BEA — the 0x449C blit pair (second far slot of the family).</summary>
    private void Block2BCB()
    {
        SceneSystem.HotSpot = "Block2BCB";
        Cx = 0xF0;                              // 2BCB: mov CX,0xF0
        Bx = 0x180;                                // 2BCE: mov BX,0x180
        FarCall(0x449C);                            // 2BD1: call far [449C] — unregistered → auto-seam
        if (Ds.B(0x3977) != 0) return;           // 2BD5: cmp byte [3977],0; jne 0x2BEA (bare ret)
        Dx = (ushort)(Dx + 0xF0);              // 2BDC?: add DX,0xF0
        Cx = 0x2D;                              // 2BE0?: mov CX,0x2D
        Bx = 0x2D0;                                // 2BE3?: mov BX,0x2D0
        FarCall(0x449C);                            // 2BE6?: call far [449C]
    }

    // ------------------------------------------------------------------
    // 017E:2BF1 — Region 2: the scene-change cascade
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:2BF1..2C7D — fills the 0x5421 sentinel region, then runs the
    /// element-refresh cascade when the scene word [0002] equals 0x2005 or its
    /// low byte is 1, runs RunScript (2D51, T1), and gates the 2C7E reschedule /
    /// Block2C53 element-loop paths.
    /// </summary>
    private void Region2_2BF1()
    {
        SceneSystem.HotSpot = "Region2_2BF1";
        Block2CEB();                                      // 2BF1: call 0x2CEB
        Bx = Ds.W(0x0002);                          // 2BF4: mov BX,[2]
        bool cascade = Bx == 0x2005;           // 2BF8: cmp BX,0x2005; je 0x2C00
        if (!cascade)
        {
            // 2BFE: dec BL — executes on every non-0x2005 path; the decremented
            // low byte stays in BX (cosmetic mirror: nothing reads BX afterwards).
            byte lo = (byte)((Bx & 0xFF) - 1);
            Bx = (ushort)((Bx & 0xFF00) | lo);
            cascade = lo == 0;                  // 2C00: jne 0x2C27 skips the cascade when lo != 0
        }
        if (cascade)
        {
            // 2C02-2C25: the cascade body
            ushort savedAx = Ax;                     // 2C02: push AX
            byte al = Ds.B(0x0006);             // 2C03: mov AL,[6]
            if (al == 0x20 || al == 0x21 || al == 0x30) // 2C06-2C10: cmp AL,0x20/0x21/0x30
            {
                Block2AA3();                                    // 2C17: call 0x2AA3
            }
            else
            {
                Block2A2C();                                    // 2C12: call 0x2A2C
            }
            Ax = savedAx;                              // 2C1A: pop AX
            if ((Ax & 0xFF) == 0x81)              // 2C1B: cmp AL,0x81 — the SAVED AX low byte
            {
                Di = Ds.W(0x10BE);                    // 2C1F: mov DI,[10BE]
                // 2C23 mov AL,[DI]; 2C25 or AL,0x80 — the rewritten AL is the
                // low byte RunScript receives at the 2C27 call (NOT dead: the
                // target falls through with the rewritten AL in AX).
                Ax = (ushort)((Ax & 0xFF00) | (Ds.B(Di) | 0x80));
            }
        }
        RunScript2D51(Ax);                     // 2C27: call 0x2D51 — T1: real port
        if (Ds.B(0x11D7) == 0)                 // 2C2A: cmp byte [11D7],0
        {
            // 2C2F: je 0x2C7E — RescheduleScenePumpCallback: Remove(0x9418),
            // gated re-add {period 12, routine 0x9418} when [0002] low==4 && high<0x20.
            if (ScenePumpRescheduleHook is not null) ScenePumpRescheduleHook();
            else Seam("2C7E", 0x2C7E);
            return;                             // the 2C7E routine ends in a bare ret
        }
        if (Ds.B(0x0002) != 1) return;           // 2C31: cmp byte [2],1; jne 0x2C7D (bare ret)
        if (Ds.B(0x537B) == 0xFF) return;        // 2C38: cmp byte [537B],0xFF; je 0x2C7D
        Cx = Ds.B(0x52F4);                        // 2C3F: mov CL,[52F4]; xor CH,CH
        if (Cx == 0) return;                            // 2C45: jcxz 0x2C7D
        Ds.B(0x537B, 0);                          // 2C47: mov byte [537B],0
        if ((Ds.B(0x53E6) & 0x81) != 0) return; // 2C4C: test byte [53E6],0x81; jne 0x2C7D
        Block2C53();                                       // 2C53: the element loop
    }

    /// <summary>
    /// 017E:2C53..2C7D — fetch element 0x33, stage the [5377]/[5379] pair,
    /// then run CX (= [52F4], set by the Region2 gate and preserved across
    /// FetchSetElement by the target's push/pop discipline) element rows through
    /// Block2CAB.
    /// </summary>
    public void Block2C53()
    {
        SceneSystem.HotSpot = "Block2C53";
        CountFamily("2C53");
        FetchSetElement(0x33);                  // 2C53: mov AX,0x33; call 0x94A7 — preserves CX
        // Inline 0x2C97 block:
        Dx = 0x95; Bx = 0x39;                    // 2C97-2C9A: mov DX,0x95; mov BX,0x39
        if (Ds.B(0x0003) >= 0x20)             // 2C9D: cmp byte [3],0x20; jb skip
        {
            Dx = 0xB5; Bx = 0x49;                   // 2CA0-2CA3: mov DX,0xB5; mov BX,0x49
        }
        Ds.W(0x5377, (ushort)(Dx + 0xC));    // 2CA5-2CA8: the [5377]/[5379] staging pair
        Ds.W(0x5379, (ushort)(Bx + 8));
        int n = Cx;                                  // the Region2 gate's count: CX = [52F4]
        for (int i = 0; i < n; i++)
        {
            ushort sd = Dx, sb = Bx;        // 2C6C-2C6E: target pushes DX/BX around the 2CAB call
            Block2CAB();                             // 2C6F: call 0x2CAB
            Dx = (ushort)(sd + 0x46);       // 2C75: add DX,0x46
            Bx = (ushort)(sb + 0xA);          // 2C78: add BX,0xA
        }                                       // 2C7B: loop — exits with CX=0
        Cx = 0;                                   // exit mirror: the loop counter ran out
    }

    /// <summary>
    /// 017E:2CAB..2CE8 — one element row: three 9665 dispatches (AX = 0, 1,
    /// clamp([537B])) bracketed by DX/BX arithmetic, then a tail jump into
    /// 966D with AX = min([537B],0xE)+8.
    /// </summary>
    private void Block2CAB()
    {
        SceneSystem.HotSpot = "Block2CAB";
        Ax = 0;                              // 2CAB: xor AX,AX
        Dispatch9665();                        // 2CAD: call 0x9665
        Dx = (ushort)(Dx + 6);              // 2CB0: add DX,6
        Bx = (ushort)(Bx + 0x1E);           // 2CB3: add BX,0x1E
        Ax = 1;                              // 2CB6: mov AX,1
        Dispatch9665();                        // 2CB9: call 0x9665
        Dx = (ushort)(Dx - 2);               // 2CBC: sub DX,2
        Bx = (ushort)(Bx + 0x14);           // 2CBF: add BX,0x14
        byte al = Ds.B(0x537B);                // 2CC2: mov AL,[537B]; 2CC5: xor AH,AH
        ushort savedAx = al;                     // 2CC7: push AX (= 0x0000|AL)
        // 2CC8: sub AL,0xF; jae keep; 2CCC: xor AX,AX — clamp the low byte
        byte clamped = al >= 0x0F ? (byte)(al - 0x0F) : (byte)0;
        if (clamped > 5) clamped = 5;          // 2CCE-2CD2: cmp AL,5; jbe keep; mov AL,5
        clamped = (byte)(clamped + 2);       // 2CD4: add AL,2 → [2..7]
        Ax = clamped;                            // 966D reads AX (BP = AX&lt;&lt;1)
        Dispatch9665();                        // 2CD6: call 0x9665
        Dx = (ushort)(Dx - 0x55);              // 2CD9: sub DX,0x55
        Bx = (ushort)(Bx - 0x35);           // 2CDC: sub BX,0x35
        Ax = savedAx;                            // 2CDF: pop AX (= 0x0000|original AL)
        byte final = (byte)(al < 0x0E ? al : 0x0E); // 2CE0-2CE4: cmp AL,0xE; jb keep; mov AL,0xE
        final = (byte)(final + 8);              // 2CE6: add AL,8
        Ax = final;                                  // 966D: BP = AX&lt;&lt;1
        Dispatch966D();                             // 2CE8: jmp 0x966D (tail)
    }

    /// <summary>017E:2CEB..2CFA — fill the 0x2D-word sentinel region at 0x5421 with 0xFFFF.</summary>
    private void Block2CEB()
    {
        SceneSystem.HotSpot = "Block2CEB";
        // 2CEB: push DS; pop ES — ES=DS is a no-op in the model
        for (int k = 0; k < 0x2D; k++)      // 2CEC-2CF8: mov DI,0x5421; mov CX,0x2D; rep stosw (AX=0xFFFF)
        {
            Ds.W((ushort)(0x5421 + 2 * k), 0xFFFF);
        }
        // AX preserved across the block (the target's push/pop discipline)
    }

    // ------------------------------------------------------------------
    // 017E:9418 / 9439 / 944D — the W3 driver veneers
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:9418..942C — the scene-pump callback routine: AL=0x0C, ES=[5FEE],
    /// BP=0x54BF, call far [447C]. The far slot is unregistered → auto-seam.
    /// </summary>
    public void ScenePump9418()
    {
        SceneSystem.HotSpot = "ScenePump9418";
        CountFamily("9418");
        Ax = (ushort)((Ax & 0xFF00) | 0x0C); // 9418: mov AL,0x0C — AL-only write
        EsSeg = Ds.W(0x5FEE);            // 941A: mov ES,[5FEE]
        // 941C?: mov DS,[5FEC] — DS swap invisible in the model
        Bp = 0x54BF;                            // 9420?: mov BP,0x54BF
        FarCall(0x447C);                            // 9423?: call far [447C] — unregistered → auto-seam
    }

    /// <summary>
    /// 017E:9439..9446 — the scene-DS-differs gate: AX=[5FEC]; if AX !=
    /// [5FEE] call far [4484] (registered → ScanRunsAndOutputDac). AX always
    /// ends up as [5FEC] (the mov executes before the compare).
    /// </summary>
    public void DriverCall9439()
    {
        SceneSystem.HotSpot = "DriverCall9439";
        CountFamily("9439");
        Ax = Ds.W(0x5FEC);                  // 9439: mov AX,[5FEC] — live-confirmed
        if (Ax != Ds.W(0x5FEE))             // 943C: cmp AX,[5FEE]; 9440: je 0x9446
        {
            FarCall(0x4484);                 // 9442: call far [4484] — registered
        }
        // 9446: ret — AX stays [5FEC]
    }

    /// <summary>
    /// 017E:944D..947B — the W3 driver sequence: flag [60AF]=0x80, run the
    /// 93F9 DS juggle around the 0x121C handler (a clean no-op in the model),
    /// restore the caller's AX/DX, then the [5FF4]/[5FEE] register staging and
    /// the far [4470]/9826/[4484] tail.
    /// </summary>
    public void DriverSequence944D(ushort w3)
    {
        SceneSystem.HotSpot = "DriverSequence944D";
        CountFamily("944D");
        Ds.B(0x60AF, 0x80);                 // 944D: mov byte [60AF],0x80
        ushort savedAx = w3, savedDx = Dx;    // 07A0 passes W3 in AX; 9452-9453 save it
        Ax = w3;                              // the W3 word rides AX (set at the 07A0 call site)
        Dispatch93F9(0x121C);              // 9454: call 0x93F9 — BP=0x121C; case 0x121C is a clean no-op
        Dx = savedDx; Ax = savedAx;          // 9457-9458: pop DX; pop AX — the caller's values survive
        Si = Ds.W(0x5FF4);              // 945A: mov SI,[5FF4]
        EsSeg = Ds.W(0x5FEE);           // 945E: mov ES,[5FEE]
        ushort savedDs = Heap.DsSegment;
        Heap.DsSegment = Ds.W(0x5FEC); // 9462: mov DS,[5FEC]
        Bp = 0x54BF;                            // 9466: mov BP,0x54BF
        FarCall(0x4470);                            // 9469: call far SS:[4470] — SceneEffectDispatcher
        Heap.DsSegment = savedDs; // 946E: pop DS
        DriverCall9826();                      // 946F: call 0x9826 — heap-window→FB full-frame present
        FarCall(0x4484);                            // 9472: call far [4484] — registered → ScanRunsAndOutputDac
        Ds.B(0x60AF, 0);                  // 9476: mov byte [60AF],0
    }

    // ------------------------------------------------------------------
    // 017E:965D / 9665 / 966D — the element dispatch chain
    // ------------------------------------------------------------------

    /// <summary>017E:965D..9664 — push BX/DX; call 0x9594 (the word-list pair dispatcher); pop.</summary>
    private void Dispatch965D()
    {
        SceneSystem.HotSpot = "Dispatch965D";
        ushort savedBx = Bx, savedDx = Dx;
        DispatchWordListPair();            // = the 0x9594 port (SceneSystem.cs)
        Bx = savedBx; Dx = savedDx;
    }

    /// <summary>017E:9665..966C — push BX/DX; call 0x966D; pop. AX is NOT saved — it propagates.</summary>
    private void Dispatch9665()
    {
        SceneSystem.HotSpot = "Dispatch9665";
        CountFamily("9665");
        ushort savedBx = Bx, savedDx = Dx;
        Dispatch966D();
        Bx = savedBx; Dx = savedDx;
    }

    /// <summary>
    /// 017E:966D..9690 — the element dispatcher: ES=[5FF0], lds SI,[5FD7],
    /// BP=AX&lt;&lt;1 (NO mask — unlike 9594's 0x1FF), SI += [BP+SI], then two
    /// lodsw reads stage DI/AX/CX before the far [441C] call.
    /// </summary>
    private void Dispatch966D()
    {
        SceneSystem.HotSpot = "Dispatch966D";
        EsSeg = Ds.W(0x5FF0);                 // 017E:966D mov ES,[5FF0]
        LoadSetElementPointer();              // 017E:9671 lds SI,[5FD7]
        Ax = BlockPage.W(Si);                 // 017E:967C lodsw
        Si = (ushort)(Si + 2);
        Di = Ax;                              // 017E:967D mov DI,AX
        Ax = BlockPage.W(Si);                 // 017E:967F lodsw
        Si = (ushort)(Si + 2);
        Ax = (ushort)(Ax & 0xFF);             // 017E:9680 xor AH,AH
        Cx = Ax;                              // 017E:9682 mov CX,AX
        Bp = 0x5E53;                          // 017E:9684 mov BP,0x5E53
        FarCall(0x441C);                      // 017E:9687 call far SS:[441C] -> 1CFC:0112
        RestoreDataSegmentFromStack();        // 017E:968C mov AX,SS; mov DS,AX
    }

    /// <summary>
    /// 017E:96A5 — element half-draw: resolve the block descriptor, subtract
    /// half-width/height from DX/BX, then call the registered RLE blitter.
    /// </summary>
    private void Dispatch96A5()
    {
        SceneSystem.HotSpot = "Dispatch96A5";
        CountFamily("96A5");
        EsSeg = Ds.W(0x5FF0);                 // 017E:96A5 mov ES,[5FF0]
        LoadSetElementPointer();              // 017E:96A9 lds SI,[5FD7]
        Ax = BlockPage.W(Si);                 // 017E:96B4 lodsw
        Si = (ushort)(Si + 2);
        Di = Ax;                              // 017E:96B5 mov DI,AX
        Ax = (ushort)(Ax & 0x0FFF);           // 017E:96B7 and AH,0x0F
        Ax = (ushort)(Ax >> 1);               // 017E:96B9 shr AX,1
        Dx = (ushort)(Dx - Ax);               // 017E:96BB sub DX,AX
        Ax = BlockPage.W(Si);                 // 017E:96BD lodsw
        Si = (ushort)(Si + 2);
        Ax = (ushort)(Ax & 0xFF);             // 017E:96BE xor AH,AH
        Cx = Ax;                              // 017E:96C0 mov CX,AX
        Ax = (ushort)(Ax >> 1);               // 017E:96C2 shr AX,1
        Bx = (ushort)(Bx - Ax);               // 017E:96C4 sub BX,AX
        Bp = 0x5E53;                          // 017E:96C6 mov BP,0x5E53
        FarCall(0x441C);                      // 017E:96C9 call far SS:[441C] -> 1CFC:0112
        RestoreDataSegmentFromStack();        // 017E:96CE mov AX,SS; mov DS,AX
    }

    private void LoadSetElementPointer()
    {
        Heap.DsSegment = Ds.W(0x5FD9);        // lds SI,[5FD7] loads this segment
        Si = Ds.W(0x5FD7);
        Bp = (ushort)(Ax << 1);               // mov BP,AX; shl BP,1 — no mask
        Si = (ushort)((Si + BlockPage.W((ushort)(Bp + Si))) & 0xFFFF); // add SI,[BP+SI]
    }

    private void RestoreDataSegmentFromStack()
    {
        Ax = (ushort)Ds.BaseSegment;          // mov AX,SS
        Heap.DsSegment = Ax;                  // mov DS,AX
    }

    // ------------------------------------------------------------------
    // 017E:9776 / 9796 / 7B9E — the driver-call family
    // ------------------------------------------------------------------

    /// <summary>017E:9776..9785 — push DS; ES=[5FF4]; DS=[5FF0]; call far
    /// [4430] → 1CFC:1807 full-frame `rep movs` (64000 bytes); pop DS. The
    /// staged DS/ES windows select the copy source/destination exactly as the
    /// target's blitter sees them (ES=[5FF4] dest, DS=[5FF0] source).</summary>
    public void DriverCall9776()
    {
        SceneSystem.HotSpot = "DriverCall9776";
        CountFamily("9776");
        EsSeg = Ds.W(0x5FF4); // 9777: mov ES,[5FF4] — destination window
        ushort savedDs = Heap.DsSegment;
        Heap.DsSegment = Ds.W(0x5FF0); // 977B: mov DS,[5FF0] — source window
        FarCall(0x4430);            // 977F: call far SS:[4430] → full-frame copy
        Heap.DsSegment = savedDs; // 9784: pop DS
    }

    /// <summary>017E:9796..97A1 — SI=0x1440; ES=[5FF0]; call far [4428]. Unregistered → auto-seam.</summary>
    public void DriverCall9796()
    {
        SceneSystem.HotSpot = "DriverCall9796";
        CountFamily("9796");
        Si = 0x1440;                      // 9796: mov SI,0x1440
        EsSeg = Ds.W(0x5FF0);             // 9799: mov ES,[5FF0]
        FarCall(0x4428);                   // 979D: call far [4428] → 1CFC:011B — unregistered → auto-seam
    }

    /// <summary>
    /// 017E:7B9E..7BD3 — refresh the scene content: the 4232 seam, the [53E2]
    /// early-out, the 76FB/7CB9 seams, the optional 97D0 refresh, the [5407]
    /// scene-pointer branch, then the 9439 driver gate and the 9836 tail.
    /// </summary>
    public void RefreshSceneContent7B9E()
    {
        SceneSystem.HotSpot = "RefreshSceneContent7B9E";
        CountFamily("7B9E");
        SetFlag11D3_4232();          // 7B9E: call 0x4232 — ported (SceneCascade.cs)
        Ax = Ds.W(0x53E2);             // 7BA1: mov AX,word ptr DS:[53E2] — target loads the score into AX;
                                        // this AX (NOT residual) is the glyph-mapping input fed to 76FB at 7BA9.
        if (Ax == 0xFFFF) return;       // 7BA4-7BA7: cmp AX,0xFFFF; je 0x7BD3 (bare ret)
        CursorScoreUpdate76FB();       // 7BA9: call 0x76FB — ported (SceneCursor.cs)
        CursorRefresh7CB9();            // 7BAC: call 0x7CB9 — ported (SceneCursor.cs)
        if (Ds.W(0x53DC) != 0)             // 7BAF: cmp word [53DC],0
        {
            Si = 0x33DB;                        // 7BB6: mov SI,0x33DB
            RecordCopy97D0();           // 7BB9: call 0x97D0 — record body, SI=0x33DB
        }
        Si = Ds.W(0x5407);                  // 7BBC: mov SI,[5407]
        if (Si != 0)                              // 7BC0: or SI,SI; je skip
        {
            Ds.W(0x504A, 0);                  // 7BC4: mov word [504A],0
            ScoreEntry7E0B();      // 7BCA: call 0x7E0B — ported (SceneCursor.cs)
        }
        DriverCall9439();                            // 7BCD: call 0x9439
        DriverCall9836();            // 7BD0: jmp 0x9836 — tail of RefreshSceneContent7B9E
    }
}
