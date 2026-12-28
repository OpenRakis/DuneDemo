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

    public ushort Word0192; // RLE row pitch (words per row). Byte0193 is its HIGH
                            // byte (little-endian): the original writes/reads
                            // CS:[0193] as a byte slot, so a write of [0193]
                            // replaces the high half of this word. RleDecoder
                            // models that aliasing explicitly at each site.

    // --- Byte slots ---
    public byte Byte0196; // vsync poll enable
    public byte Byte0197; // vsync expected status bit
    public byte Byte01B2; // DAC write mode: 0 => raw RGB rep-outsb; non-zero => fixed-point grayscale
    public byte Byte01B3; // dirty flag: set when a scratch row changes

    // --- 8086 DF flag model ---
    // The demo's decoders steer stos/rep-stosw direction through the real DF
    // flag (std @0D99:0E35 before the 0C47 family; cld in the 0C47/0CF7
    // epilogues). Shared machine state across calls, like the hardware flag.
    public bool DirectionFlag;

    // --- RLE decoder slot map, CS:0x0BBD..0x14BD (the 0BBC-14CC family) ---
    // Several slots double as instruction imm fields: the target's `mov BP,imm16`
    // / `add SI,imm8` prologue instructions occupy the slot bytes themselves, so
    // the value is read at execution time. They are patched in place by the clip
    // wrappers (10AF/118B) and the dispatch blocks (11EB/122F/125F) and read
    // back by the decoders.
    public ushort Word0BBD;   // 0BBC prologue BP = [0BBD] (words/row)
    // Patchable `add/sub DI,imm16` sites (0BBC/0C47 prologues). The target's
    // `81 C7 40 01` / `81 EF 40 01` instruction encodings supply the initial
    // values: modrm byte C7 (add) or EF (sub) + constant imm16 0x0140. The
    // 0D99 dispatcher patches the modrm to EF; the decoder epilogues restore C7.
    public byte Byte0BC4 = 0xC7;   // modrm of the 0BC3 patchable DI site
    public ushort Word0BC5 = 0x0140; // imm16 of the 0BC3 patchable DI site
    public byte Byte0C4F = 0xC7;   // modrm of the 0C4E patchable DI site
    public ushort Word0C50 = 0x0140; // imm16 of the 0C4E patchable DI site
    public ushort Word0C48;   // 0C47 prologue BP = [0C48]
    public ushort Word0CF3;   // 0CF7 pixels/row (masked 0x3FF); 0D99 neg path stores DI&0x1FFF
    public ushort Word0CF5;   // 0CF7 row accumulator ([0CF5] += BP per row)
    public ushort Word0D4F;   // 0CF7 row head imm (mov AX,[0D4F])
    public byte Byte0D7F;     // 0CF7 patchable modrm: 0xC7 add DI / 0xEF sub DI
    public ushort Word0D80 = 0x0140; // imm16 of the 0CF7-epilogue patchable DI site
                                      // (the target's `81 C7 40 01` instruction encoding
                                      // supplies the initial value; only the modrm byte
                                      // is ever patched, but the imm is read at runtime)
    public byte Byte0D92;     // 0CF7 zero-nibble patch: 0x47 inc DI / 0x4F dec DI
    public ushort Word12BD;   // 12BC words/row; ClipWrap scratch
    public ushort Word0E39;   // 0F3B family clip slot (patched by 1155/0FEA/1051)
    public ushort Word0E3B;   // 0E3F/0F3B family clip slot (patched by 112E/1155)
    public ushort Word0E3D;   // 0E3F/0F3B family clip slot (patched by 112E/1155/1177)
    public byte Byte1356;     // 131F family dynamic row-loop rel8 (patched by 11EB)
    public byte Byte146B;     // 1425 family dynamic row-loop rel8 (patched by 125F)
    public byte Byte13B4;     // 13B2 prologue imm8 (patched by 122F)
    public ushort Word13B6;   // 13B2 prologue imm16 (patched by 122F)
    // Prelogue imm slot pairs (imm8 add SI / imm16 mov BP), patched by the
    // 11EB (131F family) and 125F (1425 family) dispatch blocks:
    public byte Byte1321; public ushort Word1323; // prelogue 131F
    public byte Byte1386; public ushort Word1388; // prelogue 1384
    public byte Byte1397; public ushort Word1399; // prelogue 1395
    public byte Byte13A3; public ushort Word13A5; // prelogue 13A1
    public byte Byte1427; public ushort Word1429; // prelogue 1425
    public byte Byte149A; public ushort Word149C; // prelogue 1498
    public byte Byte14AD; public ushort Word14AF; // prelogue 14AB
    public byte Byte14BB; public ushort Word14BD; // prelogue 14B9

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

    // --- Scratch row buffer, CS:0x05B4..0x08B3 ---
    // ScanRunsAndOutputDac reads DAC source data from CS:0x05B4 + 3*j (j =
    // dirty-map index), i.e. three source bytes per dirty-map entry. Modelled
    // as its own array indexed from 0, so original absolute offset 0x05B4+X
    // becomes Scratch[X]. Size 768 = 256 entries * 3 bytes. Reads past the end
    // resolve into the runtime-generated code region 0x08B4-0x0BB3 (captured in
    // BlitterCodeTail) via Blitter.ReadSourceByte — ContrastBlend's DAC window
    // deliberately overreads the scratch row into the blitter library's own code.
    public readonly byte[] Scratch = new byte[768];
}