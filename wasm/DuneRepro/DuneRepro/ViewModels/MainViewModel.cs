using System;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using DuneRepro.Engine.Resources;
using DuneRepro.Engine.Runtime;

namespace DuneRepro.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _status = "loading demo assets…";

    /// <summary>The step-2C composition root: the full 017E engine graph
    /// (PitTimerChain + DemoClock INT 8 @ 200.30 Hz, TimingCore pacing,
    /// Scheduler, MusicStack/AdlibModulePlayer on a real OPL3 sink) plus the
    /// 017E:0749 main-loop driver thread. Null until assets load.</summary>
    public DemoRuntime? Runtime { get; private set; }

    private BrowserPump? _browserPump;

    public async Task LoadAssetsAsync()
    {
        try
        {
            await AssetStore.LoadAsync();
            var sb = new StringBuilder();
            sb.AppendLine($"assets loaded: {AssetStore.Raw.Count} files, {AssetStore.Decoded.Count} .SQZ decoded");
            foreach (var (name, data) in AssetStore.Decoded)
                sb.AppendLine($"{name,-10} {data.Length,7:N0} bytes");
            Console.WriteLine(sb.ToString());

            // The runtime owns the OPL chip and audio backend. Do not inject a
            // detached port delegate here: that would bypass runtime disposal.
            Runtime = new DemoRuntime();
            Runtime.Start();
            if (OperatingSystem.IsBrowser())
            {
                // Browser WASM is single-threaded, so this UI-thread pump drives
                // the clock, mixer and main loop.
                var mixer = Runtime.OwnedSink?.Mixer
                    ?? throw new InvalidOperationException("The browser runtime must own its OPL audio output.");
                _browserPump = new BrowserPump(Runtime, mixer);
            }

            sb.AppendLine("demo: engine and OPL3 audio output running");
            Status = sb.ToString();
            Console.WriteLine(Status);
        }
        catch (Exception ex)
        {
            Status = "demo startup failed: " + ex;
            Console.WriteLine(Status);
        }
    }

    /// <summary>Stop the demo (window close / app shutdown).</summary>
    public void StopDemo()
    {
        _browserPump?.Dispose();
        _browserPump = null;
        Runtime?.Dispose();
        Runtime = null;
    }
}
