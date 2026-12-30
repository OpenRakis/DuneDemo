using DuneRepro.Engine.Runtime;

namespace DuneRepro.Engine.Video;

// Native port of the 1CFC scaled-line rasterizer family (addresses re-verified
// against the live_1cfc.bin capstone disassembly, 2026-12-30):
//
//   1CFC:16EE SetupScaledRasterAndDraw   (far slot 0x4450 / veneer 0139, retf)
//   1CFC:1782 RasterizeScaledLine        (private near-call from 16EE)
//   1CFC:171C DegenerateConsecutiveRun   (1782's Δx==0 branch, reached via `je 171C`)
//   1CFC:174A DegenerateStridedColumn    (1782's Δy==0 branch, reached via `je 174A`)
//
// Register conventions of the targets (from the LIVE Spice86 cfgcpu dumps):
//   g.Word018B = line-walker Y slot, g.Word018D = line-walker X slot,
//   g.Word018F = Bresenham error/mask word (rol'd per step; plot when the old
//                 bit15 was set → CF=1), g.Word0191 = fill byte (byte-wide slot).
//   0BB3 = Blitter.ScreenOffsetFromCoords(bx=x, dx=y, base) → di & 0xFFFF.
//   The caller stages ES=[5FF0]=0x30D4 before the 4450 far call, so every
//   plot goes through EsStore (heap window), never directly to VgaScreen.
//
// Every 16-bit wrap, flag quirk and do-while (`dec`/`jne` → zero-count runs
// 65536 iterations) of the originals is transcribed literally.
public static class ScaledLine
{
    // ------------------------- 16-bit helpers -------------------------
    // Same semantics as BlockOps/RleDecoder's private sets: plain int locals
    // with 16-bit masking where the 8086 would wrap.

    private static int Add16(int a, int b) => (a + b) & 0xFFFF;

    private static bool Ule(int a, int b) => ((ushort)a) <= ((ushort)b);

    // ====================================================================
    // 1CFC:16EE SetupScaledRasterAndDraw — far slot 0x4450 / veneer 0139, retf.
    //
    // Original body (live capstone disasm of live_1cfc.bin):
    //   16EE mov cs:[018F],BP   ; mask seed = BP (word)
    //   16F3 mov cs:[0191],AL   ; fill byte = AL (byte-wide slot)
    //   16F7..16FB push AX/BX/CX/DX/DI
    //   16FC mov cs:[018B],DX   ; walker Y = DX (y0)
    //   1701 mov cs:[018D],BX   ; walker X = BX (x0)
    //   1706 sub BX,CX; 1708 sub DX,DI; 170A neg BX; 170C neg DX
    //                          ; BX = x1-x0 = Δx, DX = y1-y0 = Δy
    //   170E call 1782; 1711 mov BP,[018F]; pops; 171B retf.
    //
    // Natively: the slot writes are CsGlobals property writes; the 1782 call is
    // a direct private call. The register push/pop frame is owned by the
    // VideoFarBridge handler (the wrapper is GPR-neutral except BP<-[018F]).
    // ====================================================================
    public static void SetupScaledRasterAndDraw(EsStore es, CsGlobals g,
        int x0, int x1, int y0, int y1, int maskSeed, int fillByte)
    {
        g.Word018F = (ushort)maskSeed;   // 16EE mov [018F],BP
        g.Word0191 = (ushort)(fillByte & 0xFF); // 16F3 mov [0191],AL (byte slot)
        g.Word018B = (ushort)y0;         // 16FC mov [018B],DX
        g.Word018D = (ushort)x0;         // 1701 mov [018D],BX

        int dx = Add16(x1, -x0);          // 1706/170A: Δx = -(x0-x1) = x1-x0
        int dy = Add16(y1, -y0);          // 1708/170C: Δy = -(y0-y1) = y1-y0

        RasterizeScaledLine(es, g, dx, dy);
    }

    // ====================================================================
    // 1CFC:1782 RasterizeScaledLine — private near-call from 16EE.
    //
    // Bresenham-style scaled line from (x0,y0) by (Δx,Δy). Original body:
    //   1782 push DI/SI; or BX,BX / je 171C  ; Δx==0 → consecutive run
    //   signX = bit15(Δx) ? -1 : +1; absX = |Δx| (neg-corrected 16-bit;
    //          |−32768| stays 0x8000 — transcribed literally)
    //   1791 or DX,DX / je 174A        ; Δy==0 → strided column
    //   signY same treatment; absY = |Δy|
    //   Frame: [BP+0]=signY, [BP+2]=signX, [BP+4]=signY, [BP+6]=signX
    //   SI=absX, DI=absY; 17BC convergence: AX=DI>>1 (error), CX=DI (count)
    //   cmp DX,BX / jbe 17B3           ; |Δy| ≤ |Δx| (unsigned) → shallow
    //     Shallow: xchg SI↔DI; [BP+0]=0 → x advances every step
    //     (bp0=0/bp2=signX below threshold; signY/signX on overflow)
    //     Steep: [BP+2]=0 → y advances every step.
    //     (Dead `or BX,BX / je 1801` at 17B3: BX≥1 by construction.)
    //   Loop top 17C2 (CX=absDominant iterations, literal LOOP; 0 → 65536):
    //     add AX,SI / cmp AX,DI / jb 17D2
    //       below: DX=bp0, BX=bp2 (AX NOT decremented)
    //       else:  AX -= DI, DX=signY, BX=signX
    //     [018B] += DX; [018D] += BX   (16-bit walker slots)
    //     rol [018F],1; plot iff old bit15 set (CF=1; `jae` skips):
    //       0BB3(BX=x, DX=y) → DI; AL=[0191]; stosb ES:[DI]; the plot's DI
    //       advance is discarded by the 17FD pop DI (DI is the loop axis).
    //   Epilogue: add SP,8; pop SI,DI; ret.
    //
    // The frame slots are plain locals here; the SI/DI/AX register state is
    // carried by local variables with identical 16-bit semantics.
    // ====================================================================
    private static void RasterizeScaledLine(EsStore es, CsGlobals g, int dxIn, int dyIn)
    {
        if (((ushort)dxIn) == 0)            // 1784 or BX,BX / 1786 je 171C
        {
            DegenerateConsecutiveRun(es, g, dyIn);
            return;
        }

        int signX = (((ushort)dxIn) & 0x8000) != 0 ? -1 : 1;
        int absX = NegCorrect16(dxIn);      // |Δx|, 0x8000 quirk preserved
        if (((ushort)dyIn) == 0)            // 1791 or DX,DX / 1793 je 174A
        {
            DegenerateStridedColumn(es, g, dxIn);
            return;
        }

        int signY = (((ushort)dyIn) & 0x8000) != 0 ? -1 : 1;
        int absY = NegCorrect16(dyIn);

        // Frame: [BP+0]=signY, [BP+2]=signX, [BP+4]=signY, [BP+6]=signX.
        // The loop reads [BP+0]/[BP+2] below threshold and [BP+4]/[BP+6] on
        // overflow; none of the four slots is ever written inside the loop, so
        // the below-threshold steps are constant per path:
        //   Path B: bp0=0 (Y frozen), bp2=signX (X advances every step)
        //   Path A: bp0=signY (Y advances every step), bp2=0 (X frozen)
        // Overflow steps are signY/signX on BOTH paths.
        int bp0;                                    // [BP+0]
        int bp2;                                    // [BP+2]

        int si = absX;                       // SI = absX
        int di = absY;                        // DI = absY
        int ax;                                   // error accumulator (17BC: AX=DI>>1)
        int cx;                                 // dominant-axis iteration count (17BE: CX=DI)

        if (Ule(((ushort)absY), ((ushort)absX)))  // 17AA cmp DX,BX / 17AC jbe — |Δy| ≤ |Δx|
        {
            // Shallow: x advances every step; y on error overflow.
            // 17B7 xchg SI↔DI: SI=absY (minor), DI=absX (dominant).
            (si, di) = (di, si);
            bp0 = 0;                                 // [BP+0]=0 → Y frozen below threshold
            bp2 = signX;                                 // [BP+2]=signX
            cx = di;                                       // 17BE mov CX,DI (dominant)
        }
        else
        {
            // Steep: y advances every step; x on error overflow.
            bp0 = signY;                                 // [BP+0]=signY
            bp2 = 0;                                 // [BP+2]=0 → X frozen below threshold
            cx = di;                                       // 17BE mov CX,DI (dominant)
        }
        ax = ((ushort)di) >> 1;               // 17BC mov AX,DI / 17C0 shr AX,1 — error starts at dominant>>1

        // Literal 8086 LOOP at 17FF: body; dec cx; jnz (cx==0 → 65536 bodies).
        while (true)
        {
            ax = Add16(ax, si);                  // 17C2 add AX,SI
            int dxStep, bxStep;                   // DX=[BP+0 or BP+4], BX=[BP+2 or BP+6]
            if (((ushort)ax) < ((ushort)di))    // 17C4 cmp AX,DI / 17C6 jb 17D2
            {
                dxStep = bp0;                            // 17D2 mov DX,[BP+0]
                bxStep = bp2;                            // 17D5 mov BX,[BP+2]
                // AX NOT decremented
            }
            else
            {
                ax = Add16(ax, -di);              // 17C8 sub AX,DI
                dxStep = signY;                               // 17CA [BP+4]=signY
                bxStep = signX;                               // 17CD [BP+6]=signX
            }

            g.Word018B = (ushort)Add16(g.Word018B, dxStep); // 17D8 add DX,[018B]; 17E2 store
            g.Word018D = (ushort)Add16(g.Word018D, bxStep); // 17DD add BX,[018D]; 17E7 store

            int oldMask = g.Word018F;              // 17EE rol [018F],1 — plot iff old bit15
            g.Word018F = (ushort)(((oldMask << 1) | (oldMask >> 15)) & 0xFFFF);
            if ((oldMask & 0x8000) != 0)          // CF=1 from the rol → 17F3 jae not taken
            {
                int off = Blitter.ScreenOffsetFromCoords(g.Word018D, g.Word018B, g.Word0198);
                // 17F5 call 0BB3; 17FC stosb ES:[DI]. The stosb's DI advance is
                // discarded by the 17FD pop DI (the loop-axis DI is restored),
                // so the offset is used directly with no pointer bookkeeping.
                es.Store(off, (byte)g.Word0191);
            }

            cx = (cx - 1) & 0xFFFF;               // 17FF loop 17C2
            if (cx == 0) break;
        }
    }

    // |Δ| with the 8086 `neg`-correction quirk: |−32768| stays 0x8000.
    private static int NegCorrect16(int v)
    {
        v &= 0xFFFF;
        return v == 0x8000 ? 0x8000 : (v < 0x8000 ? v : 0x10000 - v);
    }

    // ====================================================================
    // 1CFC:171C DegenerateConsecutiveRun — 1782's Δx==0 branch (`je 171C`).
    //
    // Draws a CONSECUTIVE-RUN column (transposed quirk of the original: the
    // degenerate Δx case strides Y, not X). Live body:
    //   171C BX=[018D]=x0; 1721 CX=DX=Δy raw; 1723 DX=[018B]=y0;
    //   1728 add [018B],CX (CF from unsigned add); 172D jae 1733:
    //     CF=0 → DX stays y0 (START); 1736 inc CX → count=(Δy+1)&0xFFFF
    //     CF=1 → 172F add DX,CX (y1 END); 1731 neg CX; 1736 inc → |Δy|+1
    //   1733 call 0BB3 ONCE; loop 173B:
    //     rol [018F],1; 1740 jae 1744 (skip plot)
    //     1742 stosb (DI += DF?−1:+1); 1743 dec DI (−1)
    //     1744 inc DI (+1, shared by plot and skip paths); 1745 loop.
    //   Net DI advance: plot iter = DF?−1:+1 (stosb ±1, dec/inc cancel);
    //   skip iter = +1. At rest DF=0 so both are +1.
    //   Slot side effect: [018B] := Add16(y0,Δy) always.
    //
    // Quirk transcribed literally: y0=0 & Δy<0 → CF=0 → count=(Δy+1)&0xFFFF
    // is huge (e.g. Δy=−3 → 65534 iterations) — same as the original.
    // ====================================================================
    private static void DegenerateConsecutiveRun(EsStore es, CsGlobals g, int dyIn)
    {
        int x0 = g.Word018D;                 // BX = walker X
        int y0 = g.Word018B;                 // DX = walker Y
        int sum = Add16(y0, dyIn);          // 1728 add [018B],CX (16-bit; CF from unsigned add)
        g.Word018B = (ushort)sum;            // slot side effect: always

        int dxPlot;                            // DX at the 0BB3 call
        int count;                               // loop count (literal LOOP)

        // jae taken iff CF=0 ⇔ unsigned (y0+Δy) ≤ 0xFFFF. In C#: the 16-bit
        // unsigned add carried iff (y0 & 0xFFFF) + (dyIn & 0xFFFF) > 0xFFFF.
        bool cf = ((ushort)y0 + (ushort)dyIn) > 0xFFFF;
        if (!cf)
        {
            dxPlot = y0;                         // START
            count = Add16(dyIn, 1);               // (Δy+1)&0xFFFF
        }
        else
        {
            dxPlot = sum;                         // END = y1
            count = ((ushort)(-(ushort)dyIn) + 1) & 0xFFFF; // |Δy|+1 (neg-corrected + inc CX)
        }

        // The 0BB3 offset is computed ONCE, pre-loop (1733).
        int di = Blitter.ScreenOffsetFromCoords(x0, dxPlot, g.Word0198);

        while (true)
        {
            int oldMask = g.Word018F;              // 173B rol [018F],1
            g.Word018F = (ushort)(((oldMask << 1) | (oldMask >> 15)) & 0xFFFF);
            if ((oldMask & 0x8000) != 0)          // 1740 jae skips when CF=0
            {
                es.Store(di & 0xFFFF, (byte)g.Word0191); // 1742 stosb ES:[DI]
                di = (di + (g.DirectionFlag ? -1 : 1)) & 0xFFFF; // STOSB auto-advance
                di = (di - 1) & 0xFFFF;            // 1743 dec DI
            }
            di = (di + 1) & 0xFFFF;                // 1744 inc DI (shared)

            count = (count - 1) & 0xFFFF;         // 1745 loop 173B
            if (count == 0) break;
        }
    }

    // ====================================================================
    // 1CFC:174A DegenerateStridedColumn — 1782's Δy==0 branch (`je 174A`).
    //
    // Draws a 0x140-STRIDED COLUMN. Live body (entry BX=|Δx|, AX=signX):
    //   174A CX=BX=|Δx|; 174C BX=[018D]=x0; 1751 DX=[018B]=y0;
    //   1756 or AX,AX; 1758 jns 1763 (signX=+1):
    //     +: 1763 add [018D],CX (slot→x1), BX stays x0 → 0BB3 START
    //     −: 175A sub [018D],CX; 175F sub BX,CX (BX=x1) → 0BB3 END
    //   1768 call 0BB3; 176B inc CX → count=|Δx|+1. Loop 1770:
    //     rol [018F],1; 1775 jae 1779 (skip)
    //     1777 stosb (DI += DF?−1:+1); 1778 dec DI (−1)
    //     1779 add DI,0x140 (shared); 177D loop.
    //   Net DI advance: plot iter = DF?0x13E:0x140 (+stosb ±1, dec −1,
    //   +0x140); skip iter = +0x140. At rest DF=0 → +0x140 either way.
    //   Slot side effect: [018D] := x1.
    // ====================================================================
    private static void DegenerateStridedColumn(EsStore es, CsGlobals g, int dxIn)
    {
        int absX = NegCorrect16(dxIn);          // |Δx| (0x8000 quirk preserved)
        int x0 = g.Word018D;                    // BX = walker X
        int y0 = g.Word018B;                     // DX = walker Y

        int bxPlot;                               // BX at the 0BB3 call
        if (((ushort)dxIn) < 0x8000)              // 1756 or AX,AX / 1758 jns — Δx ≥ 0
        {
            g.Word018D = (ushort)Add16(x0, absX);        // 1763 add [018D],CX → x1
            bxPlot = x0;                          // BX unchanged → START
        }
        else
        {
            g.Word018D = (ushort)Add16(x0, -absX);       // 175A sub [018D],CX → x1
            bxPlot = Add16(x0, -absX);          // 175F sub BX,CX → END = x1
        }

        int count = (absX + 1) & 0xFFFF;          // 176B inc CX → |Δx|+1

        // The 0BB3 offset is computed ONCE, pre-loop (1768).
        int di = Blitter.ScreenOffsetFromCoords(bxPlot, y0, g.Word0198);

        while (true)
        {
            int oldMask = g.Word018F;              // 1770 rol [018F],1
            g.Word018F = (ushort)(((oldMask << 1) | (oldMask >> 15)) & 0xFFFF);
            if ((oldMask & 0x8000) != 0)          // 1775 jae skips when CF=0
            {
                es.Store(di & 0xFFFF, (byte)g.Word0191); // 1777 stosb ES:[DI]
                di = (di + (g.DirectionFlag ? -1 : 1)) & 0xFFFF; // STOSB auto-advance
                di = (di - 1) & 0xFFFF;            // 1778 dec DI
            }
            di = Add16(di, 0x140);                // 1779 add DI,0x140 (shared)

            count = (count - 1) & 0xFFFF;         // 177D loop 1770
            if (count == 0) break;
        }
    }
}