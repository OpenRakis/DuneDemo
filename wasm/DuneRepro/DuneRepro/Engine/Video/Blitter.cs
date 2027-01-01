// Native port of the 1CFC VGA blitter library — the demo's Mode 13h drawing
// routines. Each method reproduces its target function's arithmetic exactly
// (same 16-bit wrap, same coordinate transform, same clipping) as idiomatic
// managed code: no 8086 register state, no flags, no emulation. The target
// address is cited in every method header.
//
// Ground truth: the LIVE Spice86 emulator (cfgcpu via MCP, started --Debug),
// per the standing RE workflow. The Machine16-based 1:1 transcriptions in the
// repo-root re-spec\ folder are the specification these methods are derived
// from; where they disagree with the live emulator, the live emulator wins.
namespace DuneRepro.Engine.Video;

using System;
using DuneRepro.Engine.Runtime;

public static class Blitter
{
    // Overflow telemetry for accesses past the end of the 768-byte Scratch row
    // buffer (CS:0x05B4..0x08B3) or the 768-byte Display buffer (CS:0x02B4..
    // 0x05B3). MCP ground truth (breakpoint at 1CFC:09A8, 2026-12-28): the real
    // target always passes BX+CX <= 765, i.e. it NEVER overruns Scratch. Any
    // overflow here is model-side divergence — the stopgap zero/garbage heap
    // feeding ScanExpandSetEntries. Count dropped accesses instead of throwing,
    // so the walk survives until the B55D block-manager tranche supplies real
    // block content and these counters should fall to zero.
    public static long ScratchOverflowReads, ScratchOverflowWrites;
    public static long DisplayOverflowWrites, DisplayOverflowReads;

    private static byte ScratchAt(CsGlobals g, int index)
    {
        if ((uint)index < (uint)g.Scratch.Length) return g.Scratch[index];
        ScratchOverflowReads++;
        return 0;
    }

    private static void ScratchStore(CsGlobals g, int index, byte value)
    {
        if ((uint)index < (uint)g.Scratch.Length) { g.Scratch[index] = value; return; }
        ScratchOverflowWrites++;
    }

    private static byte DisplayAt(CsGlobals g, int index)
    {
        if ((uint)index < (uint)g.Display.Length) return g.Display[index];
        DisplayOverflowReads++;
        return 0;
    }

    private static void DisplayStore(CsGlobals g, int index, byte value)
    {
        if ((uint)index < (uint)g.Display.Length) { g.Display[index] = value; return; }
        DisplayOverflowWrites++;
    }
    /// <summary>1CFC:0BB3 ScreenOffsetFromCoords — the demo's framebuffer offset
    /// computation. Clamps BX to 0xC7, byte-swaps the 16-bit BX (the original
    /// swaps BH/BL around the transform and swaps back, leaving BX unchanged),
    /// applies the 5/4 transform DI = (BX&gt;&gt;2)+BX, then adds DX and the
    /// screen-buffer base. Here BX/DX are value parameters, so the BH/BL swap is
    /// invisible to the caller; the 16-bit wrap is preserved.</summary>
    public static int ScreenOffsetFromCoords(int bx, int dx, ushort baseOffset)
    {
        if (bx >= 0x00C8) bx = 0x00C7;
        int swapped = ((bx & 0x00FF) << 8) | ((bx >> 8) & 0x00FF);
        int di = (swapped >> 2) + swapped;
        di += dx;
        di += baseOffset;
        return di & 0xFFFF; // 16-bit segment-offset wrap
    }

    /// <summary>1CFC:1630 ScratchClear — clears the 0xFA00-byte (64000) region
    /// at ES:0. Original body:
    /// push AX; push CX; push DI; DI=0; AX=0; CX=0x7D00; rep stosw;
    /// pop DI; pop CX; pop AX; ret far. (0x7D00 words = 0xFA00 bytes.)</summary>
    public static void ScratchClear(EsStore esStore)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "ScratchClear";
        ScratchClearCalls++;
        esStore.Clear(0xFA00);
    }

    /// <summary>DIAG (corruption hunt): count of full-FB clears (per-scene vs per-iteration).</summary>
    public static long ScratchClearCalls;

    /// <summary>1CFC:09E7 ConvertPixelCountToRows — oracle-verified via MCP
    /// (read_memory 1CFC:09E7..0A05): push DX; mov AX,BX; mov DL,3; div DL;
    /// xor AH,AH; mov BX,AX; mov AX,CX; cmp AX,0x300; jnb -&gt; CX=0x100; else
    /// div DL -&gt; CX=CX/3; pop DX; ret. True semantics: BX = BX/3 (unsigned
    /// 16-bit); CX_new = (CX &gt;= 0x300) ? 0x100 : CX/3. A real 8086 #DIV-traps
    /// if BX &gt; 0x2FF (quotient &gt; 0xFF overflows AL); the demo never does, and
    /// the model stays lenient there.</summary>
    public static void ConvertPixelCountToRows(ref int bx, ref int cx)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "ConvertPixelCountToRows";
        bx = (bx & 0xFFFF) / 3;                 // unsigned 16-bit / 3
        int c = cx & 0xFFFF;
        cx = (c >= 0x300) ? 0x100 : (c / 3);
    }

    /// <summary>1CFC:0BA9 SetRowScale — BaseOffset (slot Word0198) =
    /// (AX * 0x140) &amp; 0xFFFF. Original: DX=0x140; Mul16(AX,DX); AX=low
    /// word; Wr16(CS,0x0198,AX). Only the low word is stored.</summary>
    public static void SetRowScale(CsGlobals g, int ax)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "SetRowScale";
        g.Word0198 = (ushort)((ax * 0x140) & 0xFFFF);
    }

    /// <summary>1CFC:0BD0 PlotPixel — stores one palette index at the
    /// framebuffer offset computed from BX/DX. Original: push BX; DI =
    /// ScreenOffsetFromCoords(BX,DX); pop BX; Stosb ES:[DI],AL (caller sets
    /// ES=0xA000). Natively the ES=0xA000 write becomes a Framebuffer index.</summary>
    public static void PlotPixel(VgaScreen screen, CsGlobals g, int bx, int dx, byte value)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "PlotPixel";
        int di = ScreenOffsetFromCoords(bx, dx, g.Word0198);
        FbPlotPixelWrites++;
        screen.Framebuffer[di] = value;
    }

    /// <summary>16x16 -&gt; 32 unsigned multiply split into low/high 16-bit words,
    /// matching the 8086 MUL semantics used by the fixed-point path. Callers
    /// here only pass operands whose product fits in a positive Int32.</summary>
    private static (int lo, int hi) Mul16(int a, int b)
    {
        int product = a * b;
        return (product & 0xFFFF, (product >> 16) & 0xFFFF);
    }

    /// <summary>1CFC:0B00 WriteDacPixels — streams pixel data to the VGA DAC.
    /// Original: DS=ES(entry); SI=DX (source offset); BL = DAC write index;
    /// CX = pixel count. Optional status-port polling (Byte0196) is VGA vsync
    /// timing, a no-op natively. Byte01B2==0 (0B2B cmp/jne): the lods/out/loop
    /// at 0B39 streams CX*3 raw bytes to 0x3C9; the DAC index written once at
    /// 0B1F-0B21 auto-increments per byte and wraps at the hardware's 256
    /// entries, so stream byte i lands in palette entry (dacIndex+i/3)&amp;0xFF,
    /// channel i%3. Byte01B2!=0 (0B41 loop): per-pixel 32-bit fixed-point
    /// luminance (weights 0x2666/0x4B85/0x0E14) reduced to a grayscale byte
    /// written three times (0B77-0B79 out x3), same 256-entry wrap. The source
    /// is supplied as (source, sourceOffset); reads past the end of a Scratch
    /// source continue into the runtime-generated code tail (<see
    /// cref="BlitterCodeTail"/>) exactly as the target's flat 1CFC image does —
    /// ContrastBlend's DAC window [0x085A,0x0B5A) consumes 678 bytes of the
    /// blitter library's own code as palette data during the scene fade.</summary>
    public static long DacCalls, DacBytes, DacNonZero;
    public static string LastDacCall = "";

    public static void WriteDacPixels(VgaScreen screen, CsGlobals g, byte[] source, int sourceOffset, int count, int dacIndex)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "WriteDacPixels";
        DacCalls++;
        LastDacCall = $"srcOff={sourceOffset:X4} count={count:X4} dacIndex={dacIndex:X4} b2={g.Byte01B2:X2}";
        if (g.Byte01B2 == 0)
        {
            int n = (count * 3) & 0xFFFF;   // mov AX,CX; add CX,CX; add CX,AX (16-bit)
            for (int i = 0; i < n; i++)
            {
                // 0B1F mov AL,BL / 0B21 out DX,AL sets the index once; the DAC
                // auto-increments per byte and wraps at 256 entries. The real
                // VGA DAC stores 6 bits per channel — the top two bits of every
                // data byte are discarded by the hardware — so mask here; the
                // palette then holds true 6-bit values (FramePresenter's lut
                // is indexed 0..63).
                int entry = (dacIndex + (i / 3)) & 0xFF;
                byte val = (byte)(ReadSourceByte(g, source, sourceOffset + i) & 0x3F);
                DacBytes++;
                if (val != 0) DacNonZero++;
                screen.Palette[entry * 3 + (i % 3)] = val;
            }
        }
        else
        {
            for (int p = 0; p < count; p++)
            {
                int si = sourceOffset + p * 3;
                int r = ReadSourceByte(g, source, si + 0) & 0x3F;
                int gg = ReadSourceByte(g, source, si + 1) & 0x3F;
                int b = ReadSourceByte(g, source, si + 2) & 0x3F;

                // BP:BX accumulator, split the way the original splits it:
                // BP = low 16 bits, BX = high 16 bits. Each step reproduces the
                // 8086 16-bit wrap and the carry between the halves.
                (int lo, int hi) = Mul16(r, 0x2666);
                int bp = lo;
                int bx = hi;
                (lo, hi) = Mul16(gg, 0x4B85);
                int sumLo = bp + lo;
                int carry = sumLo >> 16;
                bp = sumLo & 0xFFFF;
                bx = (bx + hi + carry) & 0xFFFF;
                (lo, hi) = Mul16(b, 0x0E14);
                sumLo = bp + lo;
                carry = sumLo >> 16;
                bp = sumLo & 0xFFFF;
                bx = (bx + hi + carry) & 0xFFFF;

                // shl BP,1 (CF = old BP bit15); rcl BX,1 (BX = (BX<<1)|CF)
                int cf = (bp >> 15) & 1;
                bp = (bp << 1) & 0xFFFF;
                bx = ((bx << 1) | cf) & 0xFFFF;

                // add BP,0x8000 (CF = overflow); adc BL,0 (BL += CF)
                int s = bp + 0x8000;
                int carry2 = s >> 16;
                bp = s & 0xFFFF;
                int bl = (bx & 0x00FF) + carry2;
                bx = (bx & 0xFF00) | (bl & 0x00FF);

                byte gray = (byte)(bx & 0x00FF);   // low byte of BX, written 3x
                byte gray6 = (byte)(gray & 0x3F);  // hardware DAC keeps 6 bits
                int entry = (dacIndex + p) & 0xFF;  // DAC index wraps at 256 entries
                DacBytes += 3;
                if (gray6 != 0) DacNonZero += 3;
                screen.Palette[entry * 3 + 0] = gray6;
                screen.Palette[entry * 3 + 1] = gray6;
                screen.Palette[entry * 3 + 2] = gray6;
            }
        }
    }

    /// <summary>Resolves a read from the target's contiguous 1CFC memory image.
    /// The scratch row (CS:0x05B4, 768 bytes) is immediately followed by the
    /// runtime-generated blitter code region (CS:0x08B4-0x0BB3, captured in
    /// <see cref="BlitterCodeTail"/>), so a read past the end of the Scratch
    /// array continues into the code tail exactly as the target's flat segment
    /// image would. Other source arrays are indexed directly — no wired caller
    /// overreads them today; an overread would throw loudly rather than model
    /// the target's silent corruption of adjacent memory.</summary>
    private static byte ReadSourceByte(CsGlobals g, byte[] source, int index)
    {
        if (ReferenceEquals(source, g.Scratch) && index >= source.Length)
            return BlitterCodeTail.Bytes[index - source.Length];
        return source[index];
    }

    /// <summary>Marks one dirty-map entry the way the target's rep stosb writes
    /// through ES:0x01B4: the 256-byte dirty map (CS:0x01B4-0x02B3) is followed
    /// contiguously by the 768-byte display row buffer (CS:0x02B4-0x05B3), so a
    /// converted index &gt;= 256 spills into Display[index-256] in the flat
    /// image. Wired callers reach indices 226..481 (BX=0x2A6 → BX/3=226, CX=0xC
    /// → 256 converted marks); an index past the display buffer throws loudly
    /// instead of modelling the target's corruption of the code region beyond.</summary>
    private static void MarkDirty(CsGlobals g, int index)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "MarkDirty";
        if (index < 0x100) g.DirtyMap[index] = 1;
        else DisplayStore(g, index - 0x100, 1);
    }

    /// <summary>1CFC:0AA4 ScanRunsAndOutputDac — scans the 256-byte dirty map
    /// (CsGlobals.DirtyMap, originally ES:0x01B4) for runs of non-zero entries
    /// and streams each run to the DAC. If the dirty flag (Byte01B3) is clear
    /// the original is a bare ret-far carrying CMP-equal flags; natively there
    /// are no flags, so it simply returns. For each run the source offset is
    /// 0x05B4+3*j and the DAC write index is j (j = run-start index); the
    /// 0x05B4 base is absorbed by indexing Scratch from 0. Finally the dirty
    /// map (0x80 words) is cleared.</summary>
    public static string LastScanRunsEntry = "";
    public static long ScanRunsEarlyReturns, ScanRunsRunWrites;

    public static void ScanRunsAndOutputDac(VgaScreen screen, CsGlobals g)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "ScanRunsAndOutputDac";
        LastScanRunsEntry = $"b3={g.Byte01B3:X2}";
        if (g.Byte01B3 == 0) { ScanRunsEarlyReturns++; return; }
        ScanRunsRunWrites++;
        g.Byte01B3 = 0;

        int di = 0x01B4;          // ES:0x01B4 == DirtyMap[di-0x01B4]
        int cx = 0x0100;
        bool zf;
        do
        {
            // repe scasb (AL=0): skip zeros, stop at first non-zero or CX=0.
            zf = true;
            while (cx != 0)
            {
                zf = (g.DirtyMap[di - 0x01B4] == 0);
                di++;
                cx--;
                if (!zf) break;
            }
            if (zf) break;                     // whole map clean
            di--;                               // dec DI -> first non-zero byte
            cx++;                                // inc CX
            int word1 = cx;                       // BX = 0x100-j basis
            // repne scasb: skip the non-zero run, stop at first zero or CX=0.
            while (cx != 0)
            {
                zf = (g.DirtyMap[di - 0x01B4] == 0);
                di++;
                cx--;
                if (zf) break;
            }
            int pushedCx = cx;
            if (zf) cx++;                         // inc CX only on the ZF=1 path
            int runLength = (0 - ((cx - word1) & 0xFFFF)) & 0xFFFF;   // neg CX
            int j = (0x0100 - word1) & 0xFFFF;     // run-start index
            WriteDacPixels(screen, g, g.Scratch, 3 * j, runLength, j);
            cx = pushedCx;
        } while (cx != 0);

        // Clear the 0x80-word dirty map at ES:0x01B4.
        Array.Clear(g.DirtyMap, 0, g.DirtyMap.Length);
    }

    /// <summary>1CFC:09A8 CompareAndCopyRow — oracle-verified via MCP
    /// (read_memory 1CFC:09A8..09E6). Compares CX source bytes at the linear
    /// sourceOffset (the caller's ES-window base added by VideoFarBridge.EsLinear;
    /// each access wraps at 20 bits, exactly as repe cmps does on real hardware)
    /// against the scratch row Scratch[BX..]. On any mismatch it sets the dirty
    /// flag (mov byte CS:[01B3],1 — the CS override is confirmed in the oracle
    /// bytes), copies all CX source bytes into the scratch row, and marks the
    /// converted dirty-map range. The original is fully stack-neutral (caller
    /// BX/CX restored), so BX/CX are value parameters here.</summary>
    public static string LastCompareState = "";
    public static long CompareCalls, CompareMismatches;

    public static void CompareAndCopyRow(byte[] source, int sourceOffset, CsGlobals g, int bx, int cx)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "CompareAndCopyRow";
        CompareCalls++;
        bool mismatch = false;
        for (int i = 0; i < cx; i++)
        {
            if (ScratchAt(g, bx + i) != source[(sourceOffset + i) & 0xFFFFF]) { mismatch = true; break; }
        }
        if (mismatch) CompareMismatches++;
        LastCompareState = $"srcOff={sourceOffset:X5} bx={bx:X4} cx={cx:X4} mismatch={(mismatch ? 1 : 0)}";
        if (!mismatch) return;

        g.Byte01B3 = 1;                                      // dirty flag CS:[01B3]
        for (int i = 0; i < cx; i++)                            // rep movsb source->scratch
        {
            ScratchStore(g, bx + i, source[(sourceOffset + i) & 0xFFFFF]);
        }
        int bxC = bx, cxC = cx;
        ConvertPixelCountToRows(ref bxC, ref cxC);              // BX/=3, CX converted
        for (int i = 0; i < cxC; i++) MarkDirty(g, bxC + i);    // rep stosb dirty map
    }

    /// <summary>1CFC:0A06 CopyRowToDisplay — oracle-verified via MCP
    /// (read_memory 1CFC:0A06..0A1D). Copies CX bytes from the caller-window
    /// source (linear sourceOffset, 20-bit wrap per access) into the display
    /// row Display[BX..]. The original reads BX but never modifies it (and
    /// restores CX/SI/DI), so BX/CX are value parameters. Natively the ES=CS
    /// write target becomes Display[].</summary>
    public static void CopyRowToDisplay(byte[] source, int sourceOffset, CsGlobals g, int bx, int cx)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "CopyRowToDisplay";
        for (int i = 0; i < cx; i++)
        {
            DisplayStore(g, bx + i, source[(sourceOffset + i) & 0xFFFFF]);
        }
    }

    /// <summary>1CFC:0A1E CopyScratchToDisplay (also reached through the far
    /// wrapper at 0A2E, which only shoves segments/registers and collapses to
    /// this call natively) — copies the 768-byte scratch row buffer onto the
    /// display row buffer. The original steps with the direction flag; the demo
    /// runs DF=0, so this is a straight forward copy Display[0..767] =
    /// Scratch[0..767].</summary>
    public static void CopyScratchToDisplay(CsGlobals g)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "CopyScratchToDisplay";
        Array.Copy(g.Scratch, 0, g.Display, 0, g.Display.Length);
    }

    /// <summary>1CFC:0A3C BlitScratchRowToDisplay — copies CX bytes from the
    /// scratch row into the display row at the same BX offset, clears the
    /// scratch source, sets the dirty flag and marks the converted dirty-map
    /// range. Caller GPRs are restored by the original's pusha/popa, so BX/CX
    /// are value parameters.</summary>
    public static void BlitScratchRowToDisplay(CsGlobals g, int bx, int cx)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "BlitScratchRowToDisplay";
        for (int i = 0; i < cx; i++)                               // scratch -> display
        {
            DisplayStore(g, bx + i, ScratchAt(g, bx + i));
        }
        for (int i = 0; i < cx; i++) ScratchStore(g, bx + i, 0);     // clear scratch source
        g.Byte01B3 = 1;                                 // dirty flag (Stosb at 01B3)
        int bxC = bx, cxC = cx;
        ConvertPixelCountToRows(ref bxC, ref cxC);
        for (int i = 0; i < cxC; i++) MarkDirty(g, bxC + i);
    }

    /// <summary>1CFC:0A6F ContrastBlend — for CX pixels blends the display row
    /// against the scratch row in place: new = scratch + (display - scratch)/DL,
    /// where DL = entry AL (guarded to 1 when AL==0). The divide is a signed
    /// 16/8 idiv (cbw + idiv DL, truncating toward zero — C# integer division
    /// matches). Then converts the count and streams the blended scratch row to
    /// the DAC. Caller GPRs are restored by the original's pusha/popa, so
    /// BX/CX are value parameters; the DAC source offset is the ORIGINAL BX
    /// (before the /3), exactly as the original pops DX = 0x05B4+BX_entry. With
    /// the wired scene call (BX=0x2A6, CX=0xC → 256 converted pixels) the DAC
    /// source window [0x085A,0x0B5A) runs 678 bytes past the end of Scratch and
    /// consumes the runtime-generated code region (<see cref="BlitterCodeTail"/>)
    /// as palette data — reproduced faithfully, not clamped.</summary>
    public static void ContrastBlend(VgaScreen screen, CsGlobals g, int bx, int cx, int al)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "ContrastBlend";
        int divisor = ((al & 0xFF) == 0) ? 1 : (al & 0xFF);  // divisor guard at 0A70-0A76
        sbyte d = (sbyte)divisor;                              // idiv treats DL as signed
        int bxE = bx & 0xFFFF;
        for (int i = 0; i < cx; i++)
        {
            int displayByte = DisplayAt(g, bxE + i);                  // Lodsb (display source)
            int scratchByte = ScratchAt(g, bxE + i);                   // Rd8(DS:[DI])
            int diff = (displayByte - scratchByte) & 0xFF;           // Sub8
            short signedDiff = (sbyte)diff;                          // cbw sign-extend
            int q = signedDiff / d;                                   // idiv (signed 16/8)
            ScratchStore(g, bxE + i, (byte)((q + scratchByte) & 0xFF));    // Add8 + Stosb (in place)
        }
        int bxC = bxE, cxC = cx;
        ConvertPixelCountToRows(ref bxC, ref cxC);
        // WriteDacPixels source = Scratch[BX_entry..] (original pops DX=0x05B4+BX_entry),
        // count = converted CX, DAC index = BL = (BX_entry/3)&0xFF.
        WriteDacPixels(screen, g, g.Scratch, bxE, cxC, bxC & 0xFF);
    }

    /// <summary>1CFC:22E8 swaps the row buffers; 229D fades the old palette
    /// to black, then 2207 blends it toward the incoming display palette. The
    /// target processes entries 0..254 in 85-entry DAC writes over 22 passes.</summary>
    public static void SwapSceneRows(CsGlobals g)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "SwapSceneRows";
        for (int i = 0; i < g.Scratch.Length; i++)
        {
            byte oldScratch = g.Scratch[i];
            g.Scratch[i] = g.Display[i];
            g.Display[i] = oldScratch;
        }
    }

    /// <summary>1CFC:229D: subtracts DH=3 from each scratch RGB byte, clamping
    /// at zero, for DL=22 passes; each 85-color group is streamed to the DAC.</summary>
    public static void FadeScratchPaletteToBlack(VgaScreen screen, CsGlobals g)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "FadeScratchPaletteToBlack";
        const int passCount = 0x16;
        const int colorsPerGroup = 0x55;
        const int bytesPerGroup = 0xFF;

        for (int remaining = passCount; remaining > 0; remaining--)
        {
            for (int paletteStart = 0; paletteStart < 0xFF; paletteStart += colorsPerGroup)
            {
                int sourceOffset = paletteStart * 3;
                for (int i = 0; i < bytesPerGroup; i++)
                {
                    int value = g.Scratch[sourceOffset + i] - 3;
                    g.Scratch[sourceOffset + i] = value < 0 ? (byte)0 : (byte)value;
                }
                WriteDacPixels(screen, g, g.Scratch, sourceOffset, colorsPerGroup, paletteStart);
            }
        }
    }

    /// <summary>1CFC:2207: converges scratch toward display over 22 passes.
    /// The unsigned delta is divided by three; a step is applied only when its
    /// remaining distance fits the remaining passes, matching 2244-2248.</summary>
    public static void BlendScratchPaletteTowardDisplay(VgaScreen screen, CsGlobals g)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "BlendScratchPaletteTowardDisplay";
        const int passCount = 0x16;
        const int colorsPerGroup = 0x55;
        const int bytesPerGroup = 0xFF;

        for (int remaining = passCount; remaining > 0; remaining--)
        {
            for (int byteOffset = 0; byteOffset < 0x2FD; byteOffset += bytesPerGroup)
            {
                int paletteStart = byteOffset / 3;
                for (int i = 0; i < bytesPerGroup; i++)
                {
                    int index = byteOffset + i;
                    int difference = (g.Display[index] - g.Scratch[index]) & 0xFF;
                    if (difference == 0) continue;

                    int remainder = difference % 3;
                    int distanceInPasses = (difference / 3) + (remainder == 0 ? 0 : 1);
                    if (distanceInPasses < remaining) continue;

                    int step = remainder == 0 ? 3 : remainder;
                    g.Scratch[index] = (byte)((g.Scratch[index] + step) & 0xFF);
                }
                WriteDacPixels(screen, g, g.Scratch, byteOffset, colorsPerGroup, paletteStart);
            }
        }
    }

    // =====================================================================
    // ExpandByN magnifier family (1CFC:2E44/2E8E/2EC6) + table dispatch.
    //
    // Each ExpandByN reads CX source bytes from the caller-supplied source
    // array (the original's DS segment) at a stride of N (ExpandBy2 stride 2,
    // ExpandBy4 stride 4, ExpandBy8 stride 8 — confirmed byte-for-byte against
    // the live emulator: `lods AL,DS:[SI]` followed by `inc SI`/`add SI,3`/
    // `add SI,7`), duplicates each into a 16-bit word pattern (AX = byte*0x101)
    // and scatters it across N rows of the ES display framebuffer (base slot
    // Word0198 = rowScale*320). The original's per-group push/pop of SI/DI
    // means each group of source bytes restarts the SI/DI cursors from the
    // group base, so the group base advances by a fixed stride per group
    // (0x280 / 0x500 / 0xA00). Natively the DS/ES segments collapse to
    // (source array, framebuffer); the 8086 stack/flag mechanics of
    // PopCxEpilogue (AX = SS:[BP]-BX-0x24, CF from the subtract) are caller
    // facing return details that collapse natively — the engine will read the
    // expansion result from the framebuffer directly.
    // =====================================================================

    /// <summary>Writes a 16-bit little-endian word at a 16-bit framebuffer
    /// offset (the original's Wr16(ES, off, val)). Offsets are used as-is; the
    /// demo keeps them inside the 64000-byte mode-13h framebuffer.</summary>
    public static long FbWord16Writes, FbDword32Writes, FbPlotPixelWrites;
    private static void WriteWord16(byte[] framebuffer, int offset, int value)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "WriteWord16";
        FbWord16Writes++;
        framebuffer[offset] = (byte)value;
        framebuffer[offset + 1] = (byte)(value >> 8);
    }

    /// <summary>Writes a 32-bit little-endian dword at a framebuffer offset
    /// (the original's Wr32(ES, off, val)).</summary>
    private static void WriteDword32(byte[] framebuffer, int offset, int value)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "WriteDword32";
        FbDword32Writes++;
        framebuffer[offset + 0] = (byte)value;
        framebuffer[offset + 1] = (byte)(value >> 8);
        framebuffer[offset + 2] = (byte)(value >> 16);
        framebuffer[offset + 3] = (byte)(value >> 24);
    }

    /// <summary>1CFC:2EC6 ExpandBy2 — 2x magnifier. CX source bytes read at
    /// stride 2 become duplicated 16-bit words at DI and DI+0x140 (a 2-row
    /// block), CX&gt;&gt;1 groups each advancing the SI/DI group base 0x280. The
    /// stride-2 source read (lodsb + inc SI) is verified against the live
    /// emulator.</summary>
    public static void ExpandBy2(VgaScreen screen, CsGlobals g, byte[] source, int si, int cx)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "ExpandBy2";
        int w = g.Word0198;
        si = (si + w) & 0xFFFF;             // SI = Add16(SI, Word0198)
        int groups = (cx & 0xFFFF) >> 1;    // CX >>= 1 (logical)
        int siBase = si, diBase = w;
        do
        {
            for (int j = 0; j < 0x00A0; j++)   // 160 source bytes = one 320-wide half-row
            {
                int al = source[(siBase + j * 2) & 0xFFFF];   // Rd8(DS, SI), stride 2
                int ax = (al << 8) | al;                       // AH=AL -> AX=byte*0x101
                WriteWord16(screen.Framebuffer, (diBase + j * 2 + 0x0140) & 0xFFFF, ax);
                WriteWord16(screen.Framebuffer, (diBase + j * 2) & 0xFFFF, ax);
            }
            siBase = (siBase + 0x0280) & 0xFFFF;   // pop SI; add SI,0x280
            diBase = (diBase + 0x0280) & 0xFFFF;   // pop DI; add DI,0x280
            groups = (groups - 1) & 0xFFFF;
        } while (groups != 0);
    }

    /// <summary>1CFC:2E8E ExpandBy4 — 4x magnifier. Each source byte (read at
    /// stride 4) becomes four duplicated words down 4 rows (+0x140 per scatter
    /// step; the original's per-byte DI -= 0x4FC folds into a net +4 per source
    /// byte, so byte j writes from base diBase + 4j). CX&gt;&gt;2 groups advance
    /// the SI/DI group base 0x500.</summary>
    public static void ExpandBy4(VgaScreen screen, CsGlobals g, byte[] source, int si, int cx)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "ExpandBy4";
        int w = g.Word0198;
        si = (si + w) & 0xFFFF;
        int groups = (cx & 0xFFFF) >> 2;    // CX >>= 2
        int siBase = si, diBase = w;
        do
        {
            for (int j = 0; j < 0x0050; j++)   // 80 source bytes
            {
                int al = source[(siBase + j * 4) & 0xFFFF];   // stride 4
                int ax = (al << 8) | al;
                int di = (diBase + j * 4) & 0xFFFF;  // per-byte DI cursor: 4 scatter steps (+0x140 each) minus the 0x4FC fold = +4/byte
                for (int dx = 4; dx != 0; dx--)
                {
                    WriteWord16(screen.Framebuffer, di & 0xFFFF, ax);
                    int index = (di + 2) & 0xFFFF;             // DF=0 -> +2
                    WriteWord16(screen.Framebuffer, index, ax);
                    di = (index + 2 + 0x013C) & 0xFFFF;         // DI = index+2; DI += 0x13C -> +0x140/step
                }
            }
            siBase = (siBase + 0x0500) & 0xFFFF;   // group advance
            diBase = (diBase + 0x0500) & 0xFFFF;
            groups = (groups - 1) & 0xFFFF;
        } while (groups != 0);
    }

    /// <summary>1CFC:2E44 ExpandBy8 — 8x magnifier. Each source byte (read at
    /// stride 8) becomes eight duplicated dword pairs (EAX = the byte pattern
    /// twice, 8 bytes per row) down 8 rows; the original's per-byte DI -= 0x9F8
    /// folds into a net +8 per source byte, so byte j writes from base
    /// diBase + 8j. CX&gt;&gt;3 groups advance the SI/DI group base 0xA00.</summary>
    public static void ExpandBy8(VgaScreen screen, CsGlobals g, byte[] source, int si, int cx)
    {
        DuneRepro.Engine.Runtime.SceneSystem.HotSpot = "ExpandBy8";
        int w = g.Word0198;
        si = (si + w) & 0xFFFF;
        int groups = (cx & 0xFFFF) >> 3;    // CX >>= 3
        int siBase = si, diBase = w;
        do
        {
            for (int j = 0; j < 0x0028; j++)   // 40 source bytes
            {
                int al = source[(siBase + j * 8) & 0xFFFF];   // stride 8
                int word1 = (al << 8) | al;                    // AX = byte*0x101
                uint eax = (uint)((uint)word1 << 16 | (uint)word1);  // EAX = 32-bit pattern
                int di = (diBase + j * 8) & 0xFFFF;  // per-byte DI cursor: 8 scatter steps (+0x140 each) minus the 0x9F8 fold = +8/byte
                for (int dx = 8; dx != 0; dx--)
                {
                    WriteDword32(screen.Framebuffer, di & 0xFFFF, (int)eax);
                    WriteDword32(screen.Framebuffer, (di + 4) & 0xFFFF, (int)eax);
                    di = ((di + 8) & 0xFFFF) + 0x0138;   // DI += 8; DI += 0x138 -> +0x140/step
                    di &= 0xFFFF;
                }
            }
            siBase = (siBase + 0x0A00) & 0xFFFF;   // group advance
            diBase = (diBase + 0x0A00) & 0xFFFF;
            groups = (groups - 1) & 0xFFFF;
        } while (groups != 0);
    }
}