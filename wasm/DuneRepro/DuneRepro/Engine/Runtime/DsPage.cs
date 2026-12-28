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
using System;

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
    private readonly Func<int>? _baseProvider; // live segment-register emulation:
                       // when set, the base is (provider() << 4) read at every
                       // access, so the window tracks the emulated ES/DS register
                       // instead of a fixed anchor.

    /// <summary>Standalone 64 KiB page (tests): own memory, base 0.</summary>
    public DsPage() : this(new RealMem(), 0)
    {
    }

    /// <summary>Window over shared memory at segment <paramref name="baseSeg"/>.</summary>
    public DsPage(RealMem mem, int baseSeg) : this(mem, baseSeg, null)
    {
    }

    /// <summary>Window whose segment base is provided live by
    /// <paramref name="baseProvider"/> (returns the current segment register
    /// value); <paramref name="baseSeg"/> seeds the fallback used only when the
    /// provider is null. NOTE: no 64 KiB alignment assumption — real-mode
    /// segments need not be aligned (the target's heap ES is e.g. 0x9746), and
    /// masking the linear base to 0xFFFF0 would drop the segment's top nibble
    /// (0x9746 &lt;&lt; 4 = 0x97460, not 0x7460).</summary>
    public DsPage(RealMem mem, int baseSeg, Func<int>? baseProvider)
    {
        _mem = mem;
        _base = baseSeg << 4;
        _baseProvider = baseProvider;
    }

    private int EffectiveBase => _baseProvider != null ? _baseProvider() << 4 : _base;

    /// <summary>The segment this window is anchored at (DS value on the target).</summary>
    public int BaseSegment => EffectiveBase >> 4;

    /// <summary>Re-anchor the window at a new segment base — the model's
    /// equivalent of the target swapping DS (or ES) to a different segment,
    /// e.g. the 9594 `lds SI,[5FD7]` that points DS at the staged block
    /// segment [5FD9]. No-op when the window was built with a base provider.</summary>
    public void Rebase(int baseSeg)
    {
        _base = baseSeg << 4;
    }

    /// <summary>The raw 1 MiB image backing this window. Native 1CFC ports
    /// index their `source` parameter by 16-bit offset; for a base-0 window
    /// this array is the window itself (Image[off] == B(off)).</summary>
    public byte[] Image => _mem.Raw;

    public ushort W(int off) => _mem.RdW(EffectiveBase + off);

    public void W(int off, ushort value) => _mem.WrW(EffectiveBase + off, value);

    public byte B(int off) => _mem.Rd(EffectiveBase + off);

    public void B(int off, byte value) => _mem.Wr(EffectiveBase + off, value);

    /// <summary>Far pair (offset, segment) as the target stores it: offset word
    /// first, then segment word (e.g. the 0x5E63 set table stride 4).</summary>
    public void FarPair(int off, ushort offset, ushort segment)
    {
        W(off, offset);
        W(off + 2, segment);
    }

    public (ushort Offset, ushort Segment) ReadFarPair(int off) => (W(off), W(off + 2));
}