namespace DuneRepro.Engine.Video;

// Native port of the 1CFC scaled-line rasterizer family:
//
//   1CFC:1640 SetupScaledRasterAndDraw   (veneer 0139, ret far)
//   1CFC:16D4 RasterizeScaledLine        (private near-call from 1640)
//   1CFC:166E DegenerateConsecutiveRun   (16D4's Δx==0 branch, reached via `je 166E`)
//   1CFC:169C DegenerateStridedColumn    (16D4's Δy==0 branch, reached via `je 169C`)
//
// Register conventions of the targets (from the LIVE Spice86 cfgcpu dumps):
//   g.Word018B = line-walker Y slot, g.Word018D = line-walker X slot,
//   g.Word018F = Bresenham error/mask word (rol'd per step; plot when the old
//                 bit15 was set → CF=1), g.Word0191 = fill byte (byte-wide slot).
//   0B99 = Blitter.ScreenOffsetFromCoords(bx=x, dx=y, base) → di & 0xFFFF.
//   ES=0xA000 writes become VgaScreen.Segment indices (DF=0 convention).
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
    // 1CFC:1640 SetupScaledRasterAndDraw — veneer 0139, ret far.
    //
    // Original body (verified against live dump, segment 0x1CFC):
    //   1640 push BP            ; save caller frame (ret far pops it)
    //   1641 mov [018F],BP      ; mask seed = BP (word)
    //   1645 mov [0191],AL      ; fill byte = AL (byte-wide slot)
    //   1649 mov [018B],DX      ; walker Y = DX (y0)
    //   164D mov [018D],BX      ; walker X = BX (x0)
    //   Δx = (x1-x0)&0xFFFF, Δy = (y1-y0)&0xFFFF with x0=BX_in, x1=CX_in,
    //   y0=DX_in, y1=DI_in; call 16D4; then BP=[018F] restore (no native
    //   effect — the walker slots keep whatever 16D4 left behind).
    //
    // Natively: the slot writes are CsGlobals property writes; the 16D4 call is
    // a direct private call. The BP push/pop frame is elided (no observable
    // effect — BP is restored by the pop in the original too).
    // ====================================================================
    public static void SetupScaledRasterAndDraw(VgaScreen screen, CsGlobals g,
        int x0, int x1, int y0, int y1, int maskSeed, int fillByte)
    {
        g.Word018F = (ushort)maskSeed;   // 1641 mov [018F],BP
        g.Word0191 = (ushort)(fillByte & 0xFF); // 1645 mov [0191],AL (byte slot)
        g.Word018B = (ushort)y0;         // 1649 mov [018B],DX
        g.Word018D = (ushort)x0;          // 164D mov [018D],BX

        int dx = Add16(x1, -x0);          // Δx (16-bit wrap)
        int dy = Add16(y1, -y0);          // Δy (16-bit wrap)

        RasterizeScaledLine(screen, g, dx, dy);
    }

    // ====================================================================
    // 1CFC:16D4 RasterizeScaledLine — private near-call from 1640.
    //
    // Bresenham-style scaled line from (x0,y0) by (Δx,Δy). Original body:
    //   16D4 or BX,BX / je 166E        ; Δx==0 → consecutive run
    //   signX = bit15(Δx) ? -1 : +1; absX = |Δx| (neg-corrected 16-bit;
    //          |−32768| stays 0x8000 — transcribed literally)
    //   16DD or DX,DX / je 169C        ; Δy==0 → strided column
    //   signY same treatment; absY = |Δy|
    //   Frame: [BP+0]=signY, [BP+2]=signX, [BP+4]=signY, [BP+6]=signX
    //   SI=absX, DI=absY; 170E convergence: AX=DI>>1 (error), CX=DI (count)
    //   cmp DX,BX / jbe 1705           ; |Δy| ≤ |Δx| (unsigned) → Path B
    //     Path B (shallow): xchg SI↔DI; [BP+0]=0 → x advances every
    //     step (bp0=0/bp2=signX below threshold; signY/signX on overflow)
    //     Path A (steep): [BP+2]=0 → y advances every step.
    //     (Dead `or BX,BX / je 1753` at 1705: BX≥1 by construction.)
    //   Loop top 1714 (CX=absDominant iterations, do-while; 0 → 65536):
    //     add AX,SI / cmp AX,DI / jb 1724
    //       below: DX=bp0, BX=bp2 (AX NOT decremented)
    //       else:  AX -= DI, DX=signY, BX=signX
    //     [018B] += DX; [018D] += BX   (16-bit walker slots)
    //     rol [018F],1; plot iff old bit15 set (CF=1; `jae` skips):
    //       0B99(BX=x, DX=y) → off; AL=[0191]; stosb ES:[off]
    //   Epilogue: add SP,8; pop SI,DI; ret.
    //
    // The frame slots are plain locals here; the SI/DI/AX register state is
    // carried by local variables with identical 16-bit semantics.
    // ====================================================================
    private static void RasterizeScaledLine(VgaScreen screen, CsGlobals g, int dxIn, int dyIn)
    {
        if (((ushort)dxIn) == 0)            // 16D4 or BX,BX / je 166E
        {
            DegenerateConsecutiveRun(screen, g, dyIn);
            return;
        }

        int signX = (((ushort)dxIn) & 0x8000) != 0 ? -1 : 1;
        int absX = NegCorrect16(dxIn);      // |Δx|, 0x8000 quirk preserved
        if (((ushort)dyIn) == 0)            // 16DD or DX,DX / je 169C
        {
            DegenerateStridedColumn(screen, g, dxIn);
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
        int ax;                                   // error accumulator (170E: AX=DI>>1)
        int cx;                                 // dominant-axis iteration count (170E: CX=DI)

        if (Ule(((ushort)absY), ((ushort)absX)))  // 1705 cmp DX,BX / jbe — |Δy| ≤ |Δx|
        {
            // Path B (shallow): x advances every step; y on error overflow.
            // xchg SI↔DI: SI=absY (threshold), DI=absX (dominant).
            (si, di) = (di, si);
            bp0 = 0;                                 // [BP+0]=0 → Y frozen below threshold
            bp2 = signX;                                 // [BP+2]=signX
            cx = di;                                       // 170E mov CX,DI (dominant)
        }
        else
        {
            // Path A (steep): y advances every step; x on error overflow.
            bp0 = signY;                                 // [BP+0]=signY
            bp2 = 0;                                 // [BP+2]=0 → X frozen below threshold
            cx = di;                                       // 170E mov CX,DI (dominant)
        }
        ax = ((ushort)di) >> 1;               // 170E mov AX,DI / shr AX,1 — error starts at dominant>>1

        do
        {
            ax = Add16(ax, si);                  // 1714 add AX,SI
            int dxStep, bxStep;                   // DX=[BP+0 or BP+4], BX=[BP+2 or BP+6]
            if (((ushort)ax) < ((ushort)di))    // 1716 cmp AX,DI / jb 1724
            {
                dxStep = bp0;                            // 1724 mov DX,[BP+0]
                bxStep = bp2;                            // 1722(?) mov BX,[BP+2]
                // AX NOT decremented
            }
            else
            {
                ax = Add16(ax, -di);              // 1718 sub AX,DI
                dxStep = signY;                               // [BP+4]=signY
                bxStep = signX;                               // [BP+6]=signX
            }

            g.Word018B = (ushort)Add16(g.Word018B, dxStep); // 1726 add [018B],DX (16-bit)
            g.Word018D = (ushort)Add16(g.Word018D, bxStep); // 172A add [018D],BX (16-bit)

            int oldMask = g.Word018F;              // rol [018F],1 — plot iff old bit15
            g.Word018F = (ushort)(((oldMask << 1) | (oldMask >> 15)) & 0xFFFF);
            if ((oldMask & 0x8000) != 0)          // CF=1 from the rol → jae not taken
            {
                int off = Blitter.ScreenOffsetFromCoords(g.Word018D, g.Word018B, g.Word0198);
                screen.Segment[off] = (byte)g.Word0191; // stosb ES:[DI] (DF=0 convention)
            }
        }
        while (--cx != 0);                        // loop 1714 — do-while, cx==0 → 65536 iters
    }

    // |Δ| with the 8086 `neg`-correction quirk: |−32768| stays 0x8000.
    private static int NegCorrect16(int v)
    {
        v &= 0xFFFF;
        return v == 0x8000 ? 0x8000 : (v < 0x8000 ? v : 0x10000 - v);
    }

    // ====================================================================
    // 1CFC:166E DegenerateConsecutiveRun — 16D4's Δx==0 branch (`je 166E`).
    //
    // Draws a CONSECUTIVE-RUN column (transposed quirk of the original: the
    // degenerate Δx case strides Y, not X). Original body:
    //   BX = [018D] = x0 (walker X); CX = Δy (raw signed word);
    //   DX = [018B] = y0; add [018B],CX (16-bit, CF from unsigned add)
    //   jae (CF=0, i.e. unsigned y0+Δy ≤ 0xFFFF) → NO correction:
    //     0B99 with DX=y0 (START); count = (Δy+1)&0xFFFF
    //   CF=1 (happens iff unsigned y0+Δy > 0xFFFF, e.g. Δy<0 and y0≥1):
    //     DX = Add16(y0,Δy) = y1 (END); CX = -Δy; inc CX → |Δy|+1
    //   Loop do-while count: rol [018F],1; plot iff CF=1; net DI+1 per
    //   iteration unconditionally (stosb +1 cancelled by dec/inc pair, or
    //   plain inc when the plot is skipped).
    //   Slot side effect: [018B] := Add16(y0,Δy) always.
    //
    // Quirk transcribed literally: y0=0 & Δy<0 → CF=0 → count=(Δy+1)&0xFFFF
    // is huge (e.g. Δy=−3 → 65534 iterations) — same as the original.
    // ====================================================================
    private static void DegenerateConsecutiveRun(VgaScreen screen, CsGlobals g, int dyIn)
    {
        int x0 = g.Word018D;                 // BX = walker X
        int y0 = g.Word018B;                 // DX = walker Y
        int sum = Add16(y0, dyIn);          // add [018B],CX (16-bit; CF from unsigned add)
        g.Word018B = (ushort)sum;            // slot side effect: always

        int dxPlot;                            // DX at the 0B99 call
        int count;                               // loop count (do-while)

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

        // The 0B99 offset is computed ONCE, pre-loop (1685); the write target
        // is ES:[DI] with DI advancing +1 per iteration (net, unconditionally).
        int di = Blitter.ScreenOffsetFromCoords(x0, dxPlot, g.Word0198);

        do
        {
            int oldMask = g.Word018F;              // rol [018F],1
            g.Word018F = (ushort)(((oldMask << 1) | (oldMask >> 15)) & 0xFFFF);
            if ((oldMask & 0x8000) != 0)          // plot iff CF=1
            {
                screen.Segment[di & 0xFFFF] = (byte)g.Word0191; // stosb ES:[DI]
            }
            // Net DI+1 per iteration unconditionally: the original's stosb
            // (+1) is cancelled by the dec/inc pair when the plot is skipped,
            // or plain inc when it is taken — same net stride either way.
            di = Add16(di, 1);
        }
        while (--count != 0);                     // do-while; count==0 → 65536 iters
    }

    // ====================================================================
    // 1CFC:169C DegenerateStridedColumn — 16D4's Δy==0 branch (`je 169C`).
    //
    // Draws a 0x140-STRIDED COLUMN. Original body:
    //   CX = BX = |Δx| (NO CF correction anywhere); BX = [018D] = x0;
    //   DX = [018B] = y0; `or AX,AX / jns` tests signX:
    //     Δx > 0 → [018D] += |Δx| (slot → x1), 0B99 with BX=x0 (START)
    //     Δx < 0 → [018D] -= |Δx| (slot → x1), BX=x1, 0B99 with BX=x1 (END)
    //   count = |Δx|+1 (≥2 since Δx≠0). Loop: rol mask; plot; stosb;
    //   dec DI; add DI,0x140 → net +0x140/iter unconditional.
    //   Slot side effect: [018D] := x1.
    // ====================================================================
    private static void DegenerateStridedColumn(VgaScreen screen, CsGlobals g, int dxIn)
    {
        int absX = NegCorrect16(dxIn);          // |Δx| (0x8000 quirk preserved)
        int x0 = g.Word018D;                    // BX = walker X
        int y0 = g.Word018B;                     // DX = walker Y

        int bxPlot;                               // BX at the 0B99 call
        if (((ushort)dxIn) < 0x8000)              // `or AX,AX / jns` — Δx ≥ 0 (sign bit clear)
        {
            g.Word018D = (ushort)Add16(x0, absX);        // [018D] += |Δx| → x1
            bxPlot = x0;                          // START
        }
        else
        {
            g.Word018D = (ushort)Add16(x0, -absX);       // [018D] -= |Δx| → x1
            bxPlot = Add16(x0, -absX);          // END = x1
        }

        int count = absX + 1;                      // |Δx|+1 (≥2 since Δx≠0)

        // The 0B99 offset is computed ONCE, pre-loop (16BA); the write target
        // is ES:[DI] with DI advancing +0x140 per iteration (net).
        int di = Blitter.ScreenOffsetFromCoords(bxPlot, y0, g.Word0198);

        do
        {
            int oldMask = g.Word018F;              // rol [018F],1
            g.Word018F = (ushort)(((oldMask << 1) | (oldMask >> 15)) & 0xFFFF);
            if ((oldMask & 0x8000) != 0)          // plot iff CF=1
            {
                screen.Segment[di & 0xFFFF] = (byte)g.Word0191; // stosb ES:[DI]
            }
            // Net DI+0x140 per iteration unconditional (dec DI / add DI,0x140
            // cancel the stosb +1, or plain +0x140 when the plot is skipped).
            di = Add16(di, 0x140);
        }
        while (--count != 0);                      // do-while
    }
}