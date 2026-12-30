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
//
// Memory model: the demo addresses video through the full 64 KiB A000 segment
// (A000:0000–A000:FFFF). The first 0xFA00 bytes are the mode-13h framebuffer;
// the trailing 1536 bytes (A000:FA00–FFFF) are the demo's video-tail scratch
// region — MaskedRowDraw (1CFC:14CD) backs display rows up there, and
// CopyStridedRowsFromTail (1CFC:1585) reads them back with 16-bit offset wrap.
namespace DuneRepro.Engine.Video;

public sealed class VgaScreen
{
    public const int Width = 320;
    public const int Height = 200;
    public const int FramebufferSize = Width * Height; // 64000 = 0xFA00

    /// <summary>The full 64 KiB A000 segment. Framebuffer indices 0..0xF9FF are
    /// packed pixels; 0xFA00..0xFFFF are the video-tail scratch region.</summary>
    public readonly byte[] Segment = new byte[0x10000];

    /// <summary>Packed framebuffer: one byte (DAC palette index) per pixel.
    /// Framebuffer is the first 0xFA00 bytes of <see cref="Segment"/>; the
    /// original's 16-bit ES:[DI]/ES:[BX] accesses wrap inside this segment.</summary>
    public byte[] Framebuffer => Segment;

    /// <summary>DAC palette: 256 entries x 3 channels (R,G,B), 6 bits each (0..63),
    /// exactly as on real VGA hardware.</summary>
    public readonly byte[] Palette = new byte[256 * 3];

    public void SetPalette(int index, byte r, byte g, byte b)
    {
        Palette[index * 3 + 0] = r;
        Palette[index * 3 + 1] = g;
        Palette[index * 3 + 2] = b;
    }

    // ---- FB write provenance (DIAG) ----
    // Per-writer value histogram: FbValHist[who][value]++ so the uniform-FB
    // corruption hunt can attribute every stored byte to its producer AND value.
    public static readonly System.Collections.Generic.Dictionary<string, long[]> FbValHist = new();
    public static void RecordFbWrite(string who, int value)
    {
        lock (FbValHist)
        {
            var h = FbValHist.TryGetValue(who, out var x);
            if (x == null) { x = new long[256]; FbValHist[who] = x; }
            x[value & 0xFF]++;
        }
    }
}