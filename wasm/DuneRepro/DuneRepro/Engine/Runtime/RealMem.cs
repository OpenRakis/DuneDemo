// Flat 1 MiB real-mode memory model shared by every windowed view.
//
// The target's address space is one contiguous 20-bit real-mode space: the
// 017E engine globals live at DS=SS=0x0D48 (linear 0xD480..), the heap the
// loader bump-allocates sits at segment values derived from the DS:0x54AE
// counter (oracle-observed 0x9A22..0x9FB1 climbing live), VGA planar memory
// starts at linear 0xA0000, and the EMS page frame maps at 0xE0000. Modelling
// each region as an isolated 64 KiB page (the old DsPage-only layout) cannot
// express CompactHeap's segment juggling (mov es,dx / mov ds,dx moving the
// heap between real segments) or the eventual VGA/EMS overlays, so this class
// is the single source of truth: every DsPage window and every HeapManager
// segment-relative access resolves through here.
//
// Addressing rules (faithful to the machine):
//   * linear = (segment << 4) + offset, with the offset a 16-bit value;
//   * the final linear address wraps at 20 bits (& 0xFFFFF), exactly as an
//     8088/80286 in real mode with A20 enabled would.
namespace DuneRepro.Engine.Runtime;

/// <summary>
/// The full 1 MiB real-mode address space, 8086-style little-endian access.
/// </summary>
public sealed class RealMem
{
    private readonly byte[] _img = new byte[0x100000];

    /// <summary>Byte read with 20-bit address wrap.</summary>
    public byte Rd(int linear) => _img[linear & 0xFFFFF];

    /// <summary>Byte write with 20-bit address wrap.</summary>
    public void Wr(int linear, byte value) => _img[linear & 0xFFFFF] = value;

    /// <summary>
    /// Little-endian word read. A word at offset 0xFFFF straddles into the
    /// next paragraph, exactly as the machine does (each byte address wraps
    /// independently at 20 bits).
    /// </summary>
    public ushort RdW(int linear) =>
        (ushort)(_img[linear & 0xFFFFF] | (_img[(linear + 1) & 0xFFFFF] << 8));

    /// <summary>Little-endian word write (same straddle semantics).</summary>
    public void WrW(int linear, ushort value)
    {
        Wr(linear, (byte)value);
        Wr(linear + 1, (byte)(value >> 8));
    }

    /// <summary>The raw image, for oracle snapshots and tests.</summary>
    public byte[] Raw => _img;
}