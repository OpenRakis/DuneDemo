using System;

namespace DuneRepro.Engine.Runtime;

/// <summary>
/// DIAG: ordered event trace for the space-scene star path —
/// LfsrFill (1CFC:39AE) heap stores, heap→FB present copies, and FB clears —
/// so the black space window can be attributed to an ordering/clobber cause.
/// Temporary instrumentation; removed once the mismatch is closed.
/// </summary>
public static class SpaceDiag
{
    private static long _lfsrStores;
    private static int _lfsrMinOff = int.MaxValue, _lfsrMaxOff = int.MinValue;
    private static long _lfsrFirstMs = -1, _lfsrLastMs = -1;
    private static long _lfsrNonZero;
    private static readonly long[] _lfsrValHist = new long[256];

    public static void LfsrStore(int off, int value)
    {
        _lfsrStores++;
        if (off < _lfsrMinOff) _lfsrMinOff = off;
        if (off > _lfsrMaxOff) _lfsrMaxOff = off;
        if (_lfsrFirstMs < 0) _lfsrFirstMs = Engine.Core.TraceClock.Ms;
        _lfsrLastMs = Engine.Core.TraceClock.Ms;
        if (value != 0) _lfsrNonZero++;
        _lfsrValHist[value & 0xFF]++;
        if ((_lfsrStores & 0xFFFFF) == 0) DumpLfsr();
    }

    private static void DumpLfsr()
    {
        Console.Error.WriteLine(
            $"[spacediag] t={Engine.Core.TraceClock.Ms} lfsrStores={_lfsrStores} nz={_lfsrNonZero} " +
            $"offRange=[{_lfsrMinOff:X4}..{_lfsrMaxOff:X4}] firstMs={_lfsrFirstMs} lastMs={_lfsrLastMs}");
    }

    public static void FbClear(string who, int length)
    {
        Console.Error.WriteLine($"[spacediag] t={Engine.Core.TraceClock.Ms} FBCLEAR who={who} len={length}");
    }

    public static void Present(string srcSegHex, int srcBase, int dstBase, bool toFb, long nzInSrc)
    {
        Console.Error.WriteLine(
            $"[spacediag] t={Engine.Core.TraceClock.Ms} PRESENT src={srcSegHex} srcBase={srcBase:X5} " +
            $"dstBase={dstBase:X5} toFb={toFb} nzInSrcRange={nzInSrc} lfsrStores={_lfsrStores}");
    }
}