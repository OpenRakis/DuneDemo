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

public static class Blitter
{
    /// <summary>1CFC:0B99 ScreenOffsetFromCoords — the demo's framebuffer offset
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
    /// at ES:0, i.e. the whole mode-13h framebuffer. Original body:
    /// push AX; push CX; push DI; DI=0; AX=0; CX=0x7D00; rep stosw;
    /// pop DI; pop CX; pop AX; ret far. (0x7D00 words = 0xFA00 bytes.)</summary>
    public static void ScratchClear(VgaScreen screen)
    {
        Array.Clear(screen.Framebuffer, 0, 0xFA00);
    }

    /// <summary>1CFC:09E7 ConvertPixelCountToRows — converts a pixel count in
    /// CX to a row count, and divides BX by 3. Original: push DX; BX = BX/3
    /// (unsigned 16-bit div); word2 = CX-0x300 (16-bit wrap); if word2 &gt;=
    /// 0x300 then CX=0x100 else CX = word2/3; pop DX. BX and CX are the only
    /// effects carried natively (DX is preserved by the caller).</summary>
    public static void ConvertPixelCountToRows(ref int bx, ref int cx)
    {
        bx = (bx & 0xFFFF) / 3;                 // unsigned 16-bit / 3
        int word2 = (cx - 0x300) & 0xFFFF;      // 16-bit wrap
        if (((ushort)word2) >= 0x300) cx = 0x100;
        else cx = ((((ushort)word2) / 3) & 0xFFFF);
    }

    /// <summary>1CFC:0B8F SetRowScale — BaseOffset (slot Word0198) =
    /// (AX * 0x140) &amp; 0xFFFF. Original: DX=0x140; Mul16(AX,DX); AX=low
    /// word; Wr16(CS,0x0198,AX). Only the low word is stored.</summary>
    public static void SetRowScale(CsGlobals g, int ax)
    {
        g.Word0198 = (ushort)((ax * 0x140) & 0xFFFF);
    }

    /// <summary>1CFC:0BB5 PlotPixel — stores one palette index at the
    /// framebuffer offset computed from BX/DX. Original: push BX; DI =
    /// ScreenOffsetFromCoords(BX,DX); pop BX; Stosb ES:[DI],AL (caller sets
    /// ES=0xA000). Natively the ES=0xA000 write becomes a Framebuffer index.</summary>
    public static void PlotPixel(VgaScreen screen, int bx, int dx, byte value)
    {
        int di = ScreenOffsetFromCoords(bx, dx, screen.BaseOffset);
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

    /// <summary>1CFC:0AE8 WriteDacPixels — streams pixel data to the VGA DAC.
    /// Original: DS=ES(entry); SI=DX (source offset); BL = DAC write index;
    /// CX = pixel count. Optional status-port polling (Byte0196) is VGA vsync
    /// timing, a no-op natively. Byte01B2==0: rep outsb streams CX*3 raw bytes
    /// to 0x3C9 filling CX palette entries from the DAC index. Byte01B2!=0:
    /// per-pixel 32-bit fixed-point luminance (weights 0x2666/0x4B85/0x0E14)
    /// reduced to a grayscale byte written three times. The source is supplied
    /// as (source, sourceOffset); the DAC index selects the first palette entry.</summary>
    public static void WriteDacPixels(VgaScreen screen, CsGlobals g, byte[] source, int sourceOffset, int count, int dacIndex)
    {
        if (g.Byte01B2 == 0)
        {
            int n = (count * 3) & 0xFFFF;   // mov AX,CX; add CX,CX; add CX,AX (16-bit)
            int paletteBase = (dacIndex & 0xFFFF) * 3;
            for (int i = 0; i < n; i++)
                screen.Palette[paletteBase + i] = source[sourceOffset + i];
        }
        else
        {
            for (int p = 0; p < count; p++)
            {
                int si = sourceOffset + p * 3;
                int r = source[si + 0] & 0x3F;
                int gg = source[si + 1] & 0x3F;
                int b = source[si + 2] & 0x3F;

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
                int entry = (dacIndex + p) & 0xFFFF;
                screen.Palette[entry * 3 + 0] = gray;
                screen.Palette[entry * 3 + 1] = gray;
                screen.Palette[entry * 3 + 2] = gray;
            }
        }
    }

    /// <summary>1CFC:0A98 ScanRunsAndOutputDac — scans the 256-byte dirty map
    /// (CsGlobals.DirtyMap, originally ES:0x01B4) for runs of non-zero entries
    /// and streams each run to the DAC. If the dirty flag (Byte01B3) is clear
    /// the original is a bare ret-far carrying CMP-equal flags; natively there
    /// are no flags, so it simply returns. For each run the source offset is
    /// 0x05B4+3*j and the DAC write index is j (j = run-start index); the
    /// 0x05B4 base is absorbed by indexing Scratch from 0. Finally the dirty
    /// map (0x80 words) is cleared.</summary>
    public static void ScanRunsAndOutputDac(VgaScreen screen, CsGlobals g)
    {
        if (g.Byte01B3 == 0) return;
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

    /// <summary>1CFC:09A8 CompareAndCopyRow — compares CX source bytes at
    /// (source, sourceOffset) against the scratch row Scratch[BX..]. On any
    /// mismatch it sets the dirty flag, copies all CX source bytes into the
    /// scratch row, and marks the converted dirty-map range. The original is
    /// fully stack-neutral (caller BX/CX restored), so BX/CX are value
    /// parameters here; the converted values are used only internally.</summary>
    public static void CompareAndCopyRow(byte[] source, int sourceOffset, CsGlobals g, int bx, int cx)
    {
        bool mismatch = false;
        for (int i = 0; i < cx; i++)
        {
            if (source[sourceOffset + i] != g.Scratch[bx + i]) { mismatch = true; break; }
        }
        if (!mismatch) return;

        g.Byte01B3 = 1;                                      // dirty flag CS:[01B3]
        Array.Copy(source, sourceOffset, g.Scratch, bx, cx);    // rep movsb source->scratch
        int bxC = bx, cxC = cx;
        ConvertPixelCountToRows(ref bxC, ref cxC);              // BX/=3, CX converted
        for (int i = 0; i < cxC; i++) g.DirtyMap[bxC + i] = 1; // rep stosb dirty map
    }

    /// <summary>1CFC:0A06 CopyRowToDisplay — copies CX bytes from the caller
    /// source into the display row Display[BX..]. The original reads BX but
    /// never modifies it (and restores CX/SI/DI), so BX/CX are value
    /// parameters. Natively the ES=CS write target becomes Display[].</summary>
    public static void CopyRowToDisplay(byte[] source, int sourceOffset, CsGlobals g, int bx, int cx)
    {
        Array.Copy(source, sourceOffset, g.Display, bx, cx);
    }

    /// <summary>1CFC:0A1E CopyScratchToDisplay (also reached through the far
    /// wrapper at 0A2E, which only shoves segments/registers and collapses to
    /// this call natively) — copies the 768-byte scratch row buffer onto the
    /// display row buffer. The original steps with the direction flag; the demo
    /// runs DF=0, so this is a straight forward copy Display[0..767] =
    /// Scratch[0..767].</summary>
    public static void CopyScratchToDisplay(CsGlobals g)
    {
        Array.Copy(g.Scratch, 0, g.Display, 0, g.Display.Length);
    }

    /// <summary>1CFC:0A3C BlitScratchRowToDisplay — copies CX bytes from the
    /// scratch row into the display row at the same BX offset, clears the
    /// scratch source, sets the dirty flag and marks the converted dirty-map
    /// range. Caller GPRs are restored by the original's pusha/popa, so BX/CX
    /// are value parameters.</summary>
    public static void BlitScratchRowToDisplay(CsGlobals g, int bx, int cx)
    {
        Array.Copy(g.Scratch, bx, g.Display, bx, cx);   // scratch -> display
        Array.Clear(g.Scratch, bx, cx);                 // clear scratch source
        g.Byte01B3 = 1;                                 // dirty flag (Stosb at 01B3)
        int bxC = bx, cxC = cx;
        ConvertPixelCountToRows(ref bxC, ref cxC);
        for (int i = 0; i < cxC; i++) g.DirtyMap[bxC + i] = 1;
    }

    /// <summary>1CFC:0A69 ContrastBlend — for CX pixels blends the display row
    /// against the scratch row in place: new = scratch + (display - scratch)/DL,
    /// where DL = entry AL (guarded to 1 when AL==0). The divide is a signed
    /// 16/8 idiv (cbw + idiv DL, truncating toward zero — C# integer division
    /// matches). Then converts the count and streams the blended scratch row to
    /// the DAC. Caller GPRs are restored by the original's pusha/popa, so
    /// BX/CX are value parameters; the DAC source offset is the ORIGINAL BX
    /// (before the /3), exactly as the original pops DX = 0x05B4+BX_entry.</summary>
    public static void ContrastBlend(VgaScreen screen, CsGlobals g, int bx, int cx, int al)
    {
        int divisor = ((al & 0xFF) == 0) ? 1 : (al & 0xFF);  // divisor guard at 0A70-0A76
        sbyte d = (sbyte)divisor;                              // idiv treats DL as signed
        int bxE = bx & 0xFFFF;
        for (int i = 0; i < cx; i++)
        {
            int displayByte = g.Display[bxE + i];                  // Lodsb (display source)
            int scratchByte = g.Scratch[bxE + i];                   // Rd8(DS:[DI])
            int diff = (displayByte - scratchByte) & 0xFF;           // Sub8
            short signedDiff = (sbyte)diff;                          // cbw sign-extend
            int q = signedDiff / d;                                   // idiv (signed 16/8)
            g.Scratch[bxE + i] = (byte)((q + scratchByte) & 0xFF);    // Add8 + Stosb (in place)
        }
        int bxC = bxE, cxC = cx;
        ConvertPixelCountToRows(ref bxC, ref cxC);
        // WriteDacPixels source = Scratch[BX_entry..] (original pops DX=0x05B4+BX_entry),
        // count = converted CX, DAC index = BL = (BX_entry/3)&0xFF.
        WriteDacPixels(screen, g, g.Scratch, bxE, cxC, bxC & 0xFF);
    }
}