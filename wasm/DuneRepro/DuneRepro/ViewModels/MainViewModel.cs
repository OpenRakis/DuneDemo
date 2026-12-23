using System;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using DuneRepro.Engine.Audio;
using DuneRepro.Engine.Core;
using DuneRepro.Engine.Music;
using DuneRepro.Engine.Resources;

namespace DuneRepro.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _status = "loading demo assets…";

    /// <summary>The wired-up music subsystem: PitTimerChain + DemoRandom +
    /// MusicControl (017E glue) + AdlibModulePlayer (209E, DUNEADL image),
    /// with its OPL port writes routed into the real Opl3Fm chip.</summary>
    public MusicStack? Music { get; private set; }

    /// <summary>The step-2B real-time driver: emits Chain.Tick() at the
    /// demo's true INT 8 rate (1193182/5957 Hz ~= 200.30 Hz) on a dedicated
    /// background thread. Null until assets load.</summary>
    public DemoClock? Clock { get; private set; }

    private OplSinkAdapter? _oplSink;

    public async Task LoadAssetsAsync()
    {
        try
        {
            await AssetStore.LoadAsync();
            var sb = new StringBuilder();
            sb.AppendLine($"assets loaded: {AssetStore.Raw.Count} files, {AssetStore.Decoded.Count} .SQZ decoded");
            foreach (var (name, data) in AssetStore.Decoded)
                sb.AppendLine($"{name,-10} {data.Length,7:N0} bytes");

            // Music wiring: the 209E player image IS the decoded DUNEADL.SQZ
            // (overlay architecture — the exe contains no 209E code), and the
            // module data is the decoded WORMINTR.SQZ. Both are present for the
            // real demo assets; guard anyway so a partial asset set degrades to
            // the old status text instead of failing the load.
            if (AssetStore.Decoded.ContainsKey("DUNEADL") && AssetStore.Decoded.ContainsKey("WORMINTR"))
            {
                _oplSink = new OplSinkAdapter(realBackend: true);
                Music = MusicStack.FromLoadedAssets(_oplSink.PortWrite); // OPL3 sink: audible
                Music.StartMusic();                     // 209E:02A8 veneer
                Clock = new DemoClock(Music.Chain);
                Clock.Start();                           // INT 8 @ 1193182/5957 Hz
                sb.AppendLine("music: player installed; DemoClock driving the INT-08 chain at 200.30 Hz (OPL3 sink audible)");
            }

            Status = sb.ToString();
        }
        catch (Exception ex)
        {
            Status = "asset load failed: " + ex;
        }
    }

    /// <summary>Stop the demo clock (window close / app shutdown).</summary>
    public void StopDemo()
    {
        Clock?.Stop();
        _oplSink?.Dispose();
    }
}
