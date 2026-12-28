using System;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using DuneRepro.Engine.Audio;
using DuneRepro.Engine.Core;
using DuneRepro.Engine.Music;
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

    private OplSinkAdapter? _oplSink;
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

            // Music wiring: the 209E player image IS the decoded DUNEADL.SQZ
            // (overlay architecture — the exe contains no 209E code), and the
            // module data is the decoded WORMINTR.SQZ. Both are present for the
            // real demo assets; guard anyway so a partial asset set degrades to
            // the old status text instead of failing the load.
            if (AssetStore.Decoded.ContainsKey("DUNEADL") && AssetStore.Decoded.ContainsKey("WORMINTR"))
            {
                // 2C: the composition root owns the whole engine graph —
                // PitTimerChain, DemoClock (INT 8 @ 200.30 Hz), TimingCore
                // pacing, Scheduler, MusicStack/AdlibModulePlayer on a real
                // OPL3 sink, and the 017E:0749 driver loop on its own thread.
                _oplSink = new OplSinkAdapter(realBackend: true);
                Runtime = new DemoRuntime(_oplSink.PortWrite);
                Runtime.Start();
                if (OperatingSystem.IsBrowser())
                {
                    // browser-wasm is single-threaded: DemoRuntime.Start/DemoClock/
                    // SoftwareMixer skip their background threads there, so a UI-thread
                    // pump drives the INT 8 clock, the mixer, and the driver loop.
                    _browserPump = new BrowserPump(Runtime, _oplSink.Mixer);
                }
                _oplSink = null; // ownership moved to the runtime
                sb.AppendLine("demo: DemoRuntime composing the 017E engine — main loop + DemoClock (200.30 Hz) running, OPL3 sink audible");
            }

            Status = sb.ToString();
            Console.WriteLine(Status);
        }
        catch (Exception ex)
        {
            Status = "asset load failed: " + ex;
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
        _oplSink?.Dispose();
        _oplSink = null;
    }
}
