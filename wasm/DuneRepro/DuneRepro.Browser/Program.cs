using System;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Browser;
using DuneRepro;
using Spice86.Audio.Backend.Audio.CrossPlatform.Browser;

internal sealed partial class Program
{
    private static async Task Main(string[] args)
    {
        // Browser audio backend (plan step 3): load the Web Audio scripts and
        // create the AudioContext once, before the demo runtime builds its OPL
        // sink (OplSinkAdapter -> SoftwareMixer -> AudioPlayerFactory ->
        // BrowserAudioPlayer). The JS side resumes the context on the first
        // trusted click/keydown/touchend, so no gesture wiring is needed here.
        // Best-effort: if the browser blocks Web Audio (e.g. a strict CSP that
        // also blocks data: module imports), the demo still runs silently.
        try
        {
            // LatencyMs sizes the worklet ring buffer (BrowserAudioPlayer
            // capacity). The single-threaded browser host writes in bursts
            // whenever the UI thread is busy; a ring with only ~100 ms of
            // headroom starves between bursts (audible underruns). 350 ms
            // absorbs the busiest foreground gaps; the cost is latency, which
            // nothing in this demo measures.
            await BrowserAudio.InitializeAsync(new BrowserAudioOptions { LatencyMs = 350 });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Browser audio unavailable, running silent: {ex}");
        }

        await BuildAvaloniaApp()
                .WithInterFont()
#if DEBUG
                .WithDeveloperTools()
#endif
                .StartBrowserAppAsync("out");
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>();
}