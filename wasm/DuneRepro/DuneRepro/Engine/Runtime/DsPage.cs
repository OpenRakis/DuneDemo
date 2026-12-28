// Windowed 64 KiB view over the shared 1 MiB RealMem.
//
// The target runs the whole 017E engine with DS = SS = 0xD48 (oracle-verified:
// read_cpu_state shows DS=SS=3400), so one window serves both the DS-relative
// globals (Word3E0C, the 0x5E63 set-element table, the 0x54xx heap words, the
// 0x5Fxx staged-segment slots) and the SS-relative far-pointer dispatch table
// at 0x44xx. A second window (base 0x0000) models the ES-swapped data blocks
// (the scene "set" blocks the 0x5E63 table's segment words point at).
//
// Since the heap-tranche rework both windows share one RealMem, so heap
// segments juggled by CompactHeap (0x9xxxx-range linear addresses) and the
// later VGA (0xA0000) / EMS (0xE0000) regions live in one address space —
// the windows themselves do not overlap, so existing window-relative access
// is bit-identical to the old isolated-page model.
//
// Word access is little-endian, exactly as the 8086 would see it; byte access
// is direct. Nothing here interprets contents — that is SceneSystem's job.
namespace DuneRepro.Engine.Runtime;

/// <summary>
/// One 64 KiB real-mode window over a <see cref="RealMem"/>, with 8086-style
/// little-endian word access. Offsets are window-relative; the linear address
/// is (baseSegment &lt;&lt; 4) + offset with 20-bit wrap.
/// </summary>
public sealed class DsPage
{
    private readonly RealMem _mem;
    private int _base; // linear address of the window's segment base (mutable: the
                       // 9594 walk's `lds SI,[5FD7]` DS-swap is emulated by
                       // re-anchoring this window at the staged block segment)

    /// <summary>Standalone 64 KiB page (tests): own memory, base 0.</summary>
    public DsPage() : this(new RealMem(), 0)
    {
    }

    /// <summary>Window over shared memory at segment <paramref name="baseSeg"/>.</summary>
    public DsPage(RealMem mem, int baseSeg)
    {
        _mem = mem;
        _base = (baseSeg << 4) & 0xFFFF0;
    }

    /// <summary>The segment this window is anchored at (DS value on the target).</summary>
    public int BaseSegment => _base >> 4;

    /// <summary>Re-anchor the window at a new segment base — the model's
    /// equivalent of the target swapping DS (or ES) to a different segment,
    /// e.g. the 9594 `lds SI,[5FD7]` that points DS at the staged block
    /// segment [5FD9].</summary>
    public void Rebase(int baseSeg)
    {
        _base = (baseSeg << 4) & 0xFFFF0;
    }

    /// <summary>The raw 1 MiB image backing this window. Native 1CFC ports
    /// index their `source` parameter by 16-bit offset; for a base-0 window
    /// this array is the window itself (Image[off] == B(off)).</summary>
    public byte[] Image => _mem.Raw;

    public ushort W(int off) => _mem.RdW(_base + off);

    public void W(int off, ushort value) => _mem.WrW(_base + off, value);

    public byte B(int off) => _mem.Rd(_base + off);

    public void B(int off, byte value) => _mem.Wr(_base + off, value);

    /// <summary>Far pair (offset, segment) as the target stores it: offset word
    /// first, then segment word (e.g. the 0x5E63 set table stride 4).</summary>
    public void FarPair(int off, ushort offset, ushort segment)
    {
        W(off, offset);
        W(off + 2, segment);
    }

    public (ushort Offset, ushort Segment) ReadFarPair(int off) => (W(off), W(off + 2));
}