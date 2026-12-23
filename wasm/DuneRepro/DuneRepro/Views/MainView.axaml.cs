using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using DuneRepro.ViewModels;

namespace DuneRepro.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        // The demo is non-interactive, but the gate requires Esc (reset the loop)
        // and Ctrl-C (pause the engine clock) to reach the INT 9 model. Keyboard
        // events are only raised while something in the window holds focus, so make
        // this view focusable and take focus once it is in the visual tree.
        Focusable = true;
        Loaded += (_, _) => Focus();
        AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel | RoutingStrategies.Bubble);
        AddHandler(KeyUpEvent, OnKeyUp, RoutingStrategies.Tunnel | RoutingStrategies.Bubble);
        // DataContext arrives after the constructor (set by App via object
        // initializer), so hook the change rather than reading it in the ctor.
        DataContextChanged += (_, _) =>
        {
            if (DataContext is MainViewModel vm)
                _ = vm.LoadAssetsAsync();
        };
    }

    // Key-down presents the Set-1 make code to the INT 9 model (KeyboardHandler
    // stores 0xFF in the held-key table and dispatches make codes only). The
    // demo's secret combinations (Ctrl-C, Ctrl-S) are gated on Left Ctrl being
    // held, which the table entry 0x1D reflects — fed here via the Ctrl keys.
    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (ScancodeMap.TryMakeCode(e.Key, out byte make))
        {
            Runtime()?.Keyboard?.HandleScancode(make);
        }
    }

    // Key-up presents the break code (make | 0x80) so the held-key table entry
    // clears, exactly as a real keyboard's release would.
    private void OnKeyUp(object? sender, KeyEventArgs e)
    {
        if (ScancodeMap.TryMakeCode(e.Key, out byte make))
        {
            Runtime()?.Keyboard?.HandleScancode(ScancodeMap.BreakCode(make));
        }
    }

    private MainViewModel? ViewModel => DataContext as MainViewModel;

    private DuneRepro.Engine.Runtime.DemoRuntime? Runtime() => ViewModel?.Runtime;
}