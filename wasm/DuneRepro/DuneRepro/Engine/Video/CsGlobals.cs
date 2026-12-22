// Native model of the 1CFC code-segment global slots (CS:0x0181..0x01B4+).
//
// In the original demo these "globals" are ordinary words/bytes living in the
// low data area of the 1CFC blitter code segment, communicated between the
// blitter routines by absolute segment:offset (e.g. NibbleTileBlit writes
// CS:[0181] and PlanarCopy reads it back). Field names mirror the Spice86
// CFG-generated CsGlobals so the ASM tiles, the C# overrides and this native
// port all cross-reference one-to-one. There is no segment register here —
// the offsets collapse to plain managed fields.
namespace DuneRepro.Engine.Video;

public sealed class CsGlobals
{
    // --- Word slots, CS:0x0181..0x0191 (consecutive 16-bit globals) ---
    public ushort Word0181; // destination framebuffer offset
    public ushort Word0183; // bytes per row
    public ushort Word0185; // row count
    public ushort Word0187; // row-loop CX (re-read each iteration)
    public ushort Word0189; // row counter (decremented per row)
    public ushort Word018B; // Bresenham line-walker accumulator Y
    public ushort Word018D; // Bresenham line-walker accumulator X
    public ushort Word018F; // Bresenham error/bitmask (rol'd per step)
    public ushort Word0191; // fill byte for MaskedLineDraw
    public ushort Word0194; // VGA input status port number (0x3DA on real DOS)
    public ushort Word0198; // screen-buffer base offset (row scale * 320)

    // --- Byte slots ---
    public byte Byte0196; // vsync poll enable
    public byte Byte0197; // vsync expected status bit
    public byte Byte01B2; // DAC write mode: 0 => raw RGB rep-outsb; non-zero => fixed-point grayscale
    public byte Byte01B3; // dirty flag: set when a scratch row changes

    // --- Dirty map, CS:0x01B4..0x02B3 (256 bytes) ---
    // One byte per source row; ScanRunsAndOutputDac scans it for runs of
    // non-zero entries and streams each run to the DAC via WriteDacPixels.
    public readonly byte[] DirtyMap = new byte[256];

    // --- Display row buffer, CS:0x02B4..0x05B3 (768 bytes) ---
    // CopyRowToDisplay / BlitScratchRowToDisplay / ContrastBlend read/write the
    // display row here. Modelled as its own array indexed from 0, so original
    // absolute offset 0x02B4+X becomes Display[X]. It sits immediately below the
    // scratch buffer (0x05B4 - 0x02B4 = 0x300), hence the same 768-byte size.
    public readonly byte[] Display = new byte[768];

    // --- Scratch row buffer, CS:0x05B4.. ---
    // ScanRunsAndOutputDac reads DAC source data from CS:0x05B4 + 3*j (j =
    // dirty-map index), i.e. three source bytes per dirty-map entry. Modelled
    // as its own array indexed from 0, so original absolute offset 0x05B4+X
    // becomes Scratch[X]. Size 768 = 256 entries * 3 bytes; widened during
    // verification if a caller proves to index further.
    public readonly byte[] Scratch = new byte[768];
}