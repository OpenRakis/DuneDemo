using System;

namespace DuneRepro.Engine.Runtime;

/// <summary>
/// Base-aware read-only view of a real-mode segment window. Index <c>i</c>
/// resolves to <c>((baseSegment() &lt;&lt; 4) + i) &amp; 0xFFFFF</c> — exactly the
/// 8086 DS:offset linear address the target's 1CFC code reads through
/// DS:SI/DX/BX. The RLE decoder family models DS-relative source reads as
/// 16-bit-offset array indexing (<c>source[x &amp; 0xFFFF]</c>); on the target
/// DS at decoder entry is the staged set-block segment word [5FD9], which the
/// 9594 handler's <c>lds si,[5FD7]</c> loads into DS before the far
/// 4418/4490 calls (restored to SS=0xD48 only at 95CD/9805, after the
/// decoder returns). The base provider supplies that live segment value, so
/// the decoder's source reads land in HeapManager's memory — the same array
/// the BBCE/heap loader fills — instead of the base-0 engine globals window.
/// </summary>
public sealed class MemSource
{
    private readonly byte[] _mem;
    private readonly Func<int> _baseSegment;

    public MemSource(byte[] mem, Func<int> baseSegment)
    {
        _mem = mem;
        _baseSegment = baseSegment;
    }

    /// <summary>DS:[i] read — 20-bit linear wrap, as the 8086 would do.</summary>
    public byte this[int i] => _mem[((_baseSegment() << 4) + i) & 0xFFFFF];
}