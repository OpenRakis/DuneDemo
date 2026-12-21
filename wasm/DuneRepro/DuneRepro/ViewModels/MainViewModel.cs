using CommunityToolkit.Mvvm.ComponentModel;

namespace DuneRepro.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _greeting = "Welcome to Avalonia!";
}
