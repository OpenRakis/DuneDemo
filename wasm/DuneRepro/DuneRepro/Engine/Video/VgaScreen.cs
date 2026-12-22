// Native VGA Mode 13h video core for the Dune demo WASM recreation.
//
// The original demo drives a real VGA in Mode 13h: 320x200, 256-color packed
// bytes, linear framebuffer at A000:0000, plus a 256-entry 6-bit DAC palette.
// This class is the native, allocation-based model of that same observable
// state — packed pixel bytes + palette, nothing else. There is no CPU or memory
// emulation here: the 1CFC blitter library is reimplemented as native methods
// (see Blitter.cs) that operate directly on <see cref="Framebuffer"/>.
//
// Pixel addressing: the original computes framebuffer offsets with
// ScreenOffsetFromCoords (1CFC:0B99), reproduced faithfully in Blitter.cs.
namespace DuneRepro.Engine.Video;

public sealed class VgaScreen
{
    public const int Width = 320;
    public const int Height = 200;
    public const int FramebufferSize = Width * Height; // 64000 = 0xFA00

    /// <summary>Packed framebuffer: one byte (DAC palette index) per pixel.</summary>
    public readonly byte[] Framebuffer = new byte[FramebufferSize];

    /// <summary>DAC palette: 256 entries x 3 channels (R,G,B), 6 bits each (0..63),
    /// exactly as on real VGA hardware.</summary>
    public readonly byte[] Palette = new byte[256 * 3];

    /// <summary>Screen-buffer base offset added to every computed offset — the
    /// original's CS:[0198] global slot (see Blitter.ScreenOffsetFromCoords).</summary>
    public ushort BaseOffset;

    public void SetPalette(int index, byte r, byte g, byte b)
    {
        Palette[index * 3 + 0] = r;
        Palette[index * 3 + 1] = g;
        Palette[index * 3 + 2] = b;
    }
}