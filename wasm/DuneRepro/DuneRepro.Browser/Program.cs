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
        // LatencyMs sizes the worklet ring buffer. Browser audio is required:
        // fail startup rather than run a success-shaped silent demo.
        await BrowserAudio.InitializeAsync(new BrowserAudioOptions { LatencyMs = 350 });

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