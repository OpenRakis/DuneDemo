// VGA Mode 13h-equivalent frame-buffer model: 320x200, 256-color packed
// bytes, plus the 256-entry 6-bit DAC palette. This is the machine state the
// demo's 1CFC blitter library drives (SetVideoMode320x200 1CFC:0100,
// ScanRunsAndOutputDac 1CFC:0A98, WriteDacPixels 1CFC:0AE8,
// CopyScratchToDisplay 1CFC:0A1E — see docs\re\1CFC.md).
//
// The original writes through a real VGA in Mode 13h (linear framebuffer at
// A000:0000, DAC state registers); we model the same observable state:
// packed pixel bytes + palette, nothing else.
namespace DuneRepro.Engine.Video;

public sealed class VgaScreen
{
    public const int Width = 320;
    public const int Height = 200;

    /// <summary>Packed framebuffer, one byte (palette index) per pixel,
    /// row-major: offset = y * 320 + x (mirrors ScreenOffsetFromCoords
    /// 1CFC:0B99).</summary>
    public readonly byte[] Framebuffer = new byte[Width * Height];

    /// <summary>DAC palette: 256 entries x 3 channels (R,G,B), 6 bits each
    /// (0..63) as on real VGA hardware.</summary>
    public readonly byte[] Palette = new byte[256 * 3];

    public int Offset(int x, int y) => y * Width + x;

    public byte GetPixel(int x, int y) => Framebuffer[y * Width + x];

    public void SetPixel(int x, int y, byte paletteIndex)
        => Framebuffer[y * Width + x] = paletteIndex;

    public void SetPalette(int index, byte r, byte g, byte b)
    {
        Palette[index * 3 + 0] = r;
        Palette[index * 3 + 1] = g;
        Palette[index * 3 + 2] = b;
    }

    /// <summary>Alias the VGA framebuffer window (physical 0xA0000..0xAFA00,
    /// i.e. ES=0xA000 with 16-bit offsets up to 64000) into this screen: the
    /// demo's writes to the mode-13h linear framebuffer land in
    /// <see cref="Framebuffer"/>; anything else still hits Machine16.Mem.
    /// </summary>
    public void MapFramebufferTo(DuneRepro.Engine.Virtual8086.Machine16 m)
    {
        const int fbBase = 0xA0000;
        const int fbEnd = fbBase + Width * Height; // 0xAFA00 = 320*200
        m.PhysReadHook = phys => phys >= fbBase && phys < fbEnd ? Framebuffer[phys - fbBase] : m.Mem[phys];
        m.PhysWriteHook = (phys, value) =>
        {
            if (phys >= fbBase && phys < fbEnd) Framebuffer[phys - fbBase] = value;
        };
    }
}