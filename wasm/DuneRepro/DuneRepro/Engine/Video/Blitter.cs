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
}