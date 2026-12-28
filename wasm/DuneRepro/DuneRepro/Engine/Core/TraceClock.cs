using System.Diagnostics;

namespace DuneRepro.Engine.Core;

/// <summary>
/// Wall-clock timestamp source for the browser diagnostic breadcrumbs.
/// Diagnostic-only; stripped before commit.
/// </summary>
internal static class TraceClock
{
    private static readonly Stopwatch Sw = Stopwatch.StartNew();
    public static long Ms => Sw.ElapsedMilliseconds;
}