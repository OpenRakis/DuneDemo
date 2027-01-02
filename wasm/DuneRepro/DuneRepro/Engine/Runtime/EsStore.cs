using System;
using DuneRepro.Engine.Video;

namespace DuneRepro.Engine.Runtime;

/// <summary>
/// Write-side mirror of <see cref="MemSource"/>: resolves ES:[off] stores the
/// way the 8086 does. The engine stages ES to a live window segment before
/// calling into the 1CFC library — the pixel-RLE decoder stores its rows
/// through ES:[DI] — so the destination depends on the register's current
/// value, not on a fixed array. ES=0xA000 addresses the VGA framebuffer
/// plane (<see cref="VgaScreen.Segment"/>); any other ES addresses the 1 MB
/// heap image at (ES&lt;&lt;4)+off, which is how the demo's A/B frame-buffer
/// windows (segments 0x30D4 / 0x2134, oracle-verified) receive decoded rows.
/// </summary>
public sealed class EsStore
{
    /// <summary>DIAG: provenance tag for the current ES:[DI] store burst, set by
    /// the caller (RLE decoder function name) so FB corruption can be attributed.</summary>
    public static string Who = "?";

    private readonly byte[] _heap;       // HeapManager's 1 MB image (Mem.Raw)
    private readonly VgaScreen _screen; // the ES=0xA000 VGA plane
    private readonly Func<int> _esSeg;  // the live ES segment register

    public EsStore(byte[] heap, VgaScreen screen, Func<int> esSeg)
    {
        _heap = heap;
        _screen = screen;
        _esSeg = esSeg;
    }

    /// <summary>Byte store: ES:[off] = value. The offset masks to the 16-bit
    /// ES offset exactly like the target's segment:offset arithmetic.</summary>
    /// <summary>DIAG: per-(Who, ES-segment) heap store counts.</summary>
    public static readonly System.Collections.Generic.Dictionary<string, long[]> EsHeapHist = new();
    public static void RecordEsHeap(string who, int es, int value)
    {
        lock (EsHeapHist)
        {
            var h = EsHeapHist.TryGetValue(who + ":" + es.ToString("X4"), out var x);
            if (x == null) { x = new long[256]; EsHeapHist[who + ":" + es.ToString("X4")] = x; }
            x[value & 0xFF]++;
        }
    }

    public void Store(int off, int value)
    {
        int o = off & 0xFFFF;
        int es = _esSeg() & 0xFFFF;
        if (es == 0xA000) { _screen.Segment[o] = (byte)value; VgaScreen.RecordFbWrite(Who, value); }
        else { _heap[((es << 4) + o) & 0xFFFFF] = (byte)value; if (Who != "?") RecordEsHeap(Who, es, value); }
        if (Who == "39AE") SpaceDiag.LfsrStore(o, value);
    }

    public void Clear(ushort length)
    {
        int es = _esSeg() & 0xFFFF;
        if (es == 0xA000)
        {
            SpaceDiag.FbClear(Who, length);
            Array.Clear(_screen.Segment, 0, length);
            return;
        }

        int start = (es << 4) & 0xFFFFF;
        int firstLength = Math.Min(length, _heap.Length - start);
        Array.Clear(_heap, start, firstLength);
        if (firstLength < length) Array.Clear(_heap, 0, length - firstLength);
    }
}