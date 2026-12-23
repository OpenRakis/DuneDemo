using System;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using DuneRepro.Engine.Music;
using DuneRepro.Engine.Resources;

namespace DuneRepro.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _status = "loading demo assets…";

    /// <summary>The wired-up music subsystem: PitTimerChain + DemoRandom +
    /// MusicControl (017E glue) + AdlibModulePlayer (209E, DUNEADL image).
    /// Silent until an OPL port-write sink is provided (the audio backend is
    /// deferred); the deferred full-demo runtime drives its Chain ticks.</summary>
    public MusicStack? Music { get; private set; }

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
                Music = MusicStack.FromLoadedAssets(); // OPL sink null = silent
                Music.StartMusic();                     // 209E:02A8 veneer
                sb.AppendLine("music: player installed (InstallMusic done; ticks deferred to the demo runtime)");
            }

            Status = sb.ToString();
        }
        catch (Exception ex)
        {
            Status = "asset load failed: " + ex;
        }
    }
}
