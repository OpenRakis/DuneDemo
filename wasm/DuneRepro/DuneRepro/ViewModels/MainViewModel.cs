using System;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using DuneRepro.Engine.Resources;

namespace DuneRepro.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _status = "loading demo assets…";

    public async Task LoadAssetsAsync()
    {
        try
        {
            await AssetStore.LoadAsync();
            var sb = new StringBuilder();
            sb.AppendLine($"assets loaded: {AssetStore.Raw.Count} files, {AssetStore.Decoded.Count} .SQZ decoded");
            foreach (var (name, data) in AssetStore.Decoded)
                sb.AppendLine($"{name,-10} {data.Length,7:N0} bytes");
            Status = sb.ToString();
        }
        catch (Exception ex)
        {
            Status = "asset load failed: " + ex;
        }
    }
}
