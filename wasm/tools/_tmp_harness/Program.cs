// _tmp_harness - native console driver for the DuneRepro engine.
// Stack dumps on wedge are taken externally with `dotnet-stack report -p <pid>`.
using System.Diagnostics;
using DuneRepro.Engine.Resources;
using DuneRepro.Engine.Runtime;

await AssetStore.LoadAsync();
Console.Error.WriteLine($"[harness] assets loaded: raw={AssetStore.Raw.Count} decoded={AssetStore.Decoded.Count}");

var done = new ManualResetEventSlim(false);
new Thread(() =>
{
    if (done.Wait(TimeSpan.FromSeconds(120))) return;
    Console.Error.WriteLine("[harness] WATCHDOG: 120s elapsed, walk wedged. pid=" + Environment.ProcessId);
    Console.Error.Flush();
    // Do NOT exit: leave the process alive so dotnet-stack can attach.
    while (true) Thread.Sleep(60000);
}) { IsBackground = false, Name = "watchdog" }.Start();

new Thread(() =>
{
    var rt = new DemoRuntime(oplPortWrite: (a, b) => { });
    var sw = Stopwatch.StartNew();
    long n = 0;
    try
    {
        // Native path: Start() launches the DemoClock thread AND its own
        // LoopThread. Without it the engine clock never advances and every
        // pacing gate crawls via the 2s escape hatch (looked like a freeze).
        rt.Start();
        while (true)
        {
            n = rt.Iterations;
            if (n % 65536 == 0 && n > 0) Console.Error.WriteLine($"[harness] iter={n} clock=0x{rt.Chain.EngineClockLow:X4} elapsed={sw.ElapsedMilliseconds}ms");
            Thread.Sleep(250);
        }
    }
    catch (Exception ex) { Console.Error.WriteLine("[harness] walk threw: " + ex.Message); }
    done.Set();
}) { IsBackground = false, Name = "engine" }.Start();

done.Wait();
