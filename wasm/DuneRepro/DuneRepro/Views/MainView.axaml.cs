using Avalonia.Controls;
using DuneRepro.ViewModels;

namespace DuneRepro.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        // DataContext arrives after the constructor (set by App via object
        // initializer), so hook the change rather than reading it in the ctor.
        DataContextChanged += (_, _) =>
        {
            if (DataContext is MainViewModel vm)
                _ = vm.LoadAssetsAsync();
        };
    }
}