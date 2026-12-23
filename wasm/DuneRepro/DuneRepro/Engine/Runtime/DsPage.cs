// Flat 64 KiB real-mode memory page model for the 017E engine's data segment.
//
// The target runs the whole 017E engine with DS = SS = 0xD48 (oracle-verified:
// read_cpu_state shows DS=SS=3400), so one 64 KiB image serves both the DS-
// relative globals (Word3E0C, the 0x5E63 set-element table, the 0x54xx heap
// words, the 0x5Fxx staged-segment slots) and the SS-relative far-pointer
// dispatch table at 0x44xx. A second page models the ES-swapped data blocks
// (the scene "set" blocks the 0x5E63 table's segment words point at).
//
// Word access is little-endian, exactly as the 8086 would see it; byte access
// is direct. Nothing here interprets contents — that is SceneSystem's job.
namespace DuneRepro.Engine.Runtime;

/// <summary>
/// One 64 KiB real-mode page with 8086-style little-endian word access.
/// </summary>
public sealed class DsPage
{
    public readonly byte[] Img = new byte[0x10000];

    public ushort W(int off) => (ushort)(Img[off] | (Img[off + 1] << 8));

    public void W(int off, ushort value)
    {
        Img[off] = (byte)value;
        Img[off + 1] = (byte)(value >> 8);
    }

    public byte B(int off) => Img[off];

    public void B(int off, byte value) => Img[off] = value;

    /// <summary>Far pair (offset, segment) as the target stores it: offset word
    /// first, then segment word (e.g. the 0x5E63 set table stride 4).</summary>
    public void FarPair(int off, ushort offset, ushort segment)
    {
        W(off, offset);
        W(off + 2, segment);
    }

    public (ushort Offset, ushort Segment) ReadFarPair(int off) => (W(off), W(off + 2));
}