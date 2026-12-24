// Presentation seam for the native Mode 13h screen: packed DAC-index
// framebuffer + 6-bit DAC palette -> packed BGRA32.
//
// Mode 13h contract (oracle-verified live: Spice86 MCP read_video_state_detailed
// on the running target reports Mode=Packed, 320x200, BitsPerPixel=8,
// BufferSize=64000): every framebuffer byte is an index into the 256-entry DAC
// palette; the DAC stores 6 bits per channel (0..63). The 8-bit RGB expansion
// here is the standard v8 = (v6*255 + 31)/63 mapping (0->0, 63->255,
// monotonic), which is what real VGA hardware's 6-bit DACs produce when
// displayed on an 8-bit surface.
//
// The presenter is a pure observer of <see cref="VgaScreen"/>: the demo's loop
// thread mutates the framebuffer while a display thread copies it, so torn
// frames can appear — exactly like continuous real-VGA scan-out. Consumers
// (Avalonia WriteableBitmap, a future browser canvas) take the BGRA32 span and
// stride; no engine code depends on this file.
namespace DuneRepro.Engine.Video;

public sealed class FramePresenter
{
    private readonly VgaScreen _screen;
    private readonly byte[] _lut64 = new byte[64];
    private readonly byte[] _bgra;

    public FramePresenter(VgaScreen screen)
    {
        _screen = screen;
        for (int v = 0; v < 64; v++)
        {
            _lut64[v] = (byte)((v * 255 + 31) / 63);
        }
        _bgra = new byte[VgaScreen.Width * VgaScreen.Height * 4];
    }

    /// <summary>Re-convert the whole screen. Torn reads are harmless for
    /// display (see the type remarks).</summary>
    public void Render()
    {
        byte[] fb = _screen.Framebuffer;
        byte[] pal = _screen.Palette;
        byte[] dst = _bgra;
        byte[] lut = _lut64;
        for (int i = 0; i < VgaScreen.FramebufferSize; i++)
        {
            int p = fb[i];            // DAC palette index (0..255)
            int o = i * 4;
            int palBase = p * 3;      // 6-bit RGB stored by VgaScreen.SetPalette
            dst[o + 0] = lut[pal[palBase + 2]]; // B
            dst[o + 1] = lut[pal[palBase + 1]]; // G
            dst[o + 2] = lut[pal[palBase + 0]]; // R
            dst[o + 3] = 0xFF;
        }
    }

    /// <summary>Packed BGRA32 pixels, row-major, <see cref="Stride"/> bytes
    /// per row. The array is reused between renders — copy before retaining.</summary>
    public byte[] BgraArray => _bgra;

    /// <summary>Bytes per row of <see cref="BgraArray"/>.</summary>
    public int Stride => VgaScreen.Width * 4;
}