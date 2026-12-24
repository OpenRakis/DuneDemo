using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using DuneRepro.Engine.Video;
using DuneRepro.ViewModels;

namespace DuneRepro.Views;

public partial class MainView : UserControl
{
    private readonly DispatcherTimer _frameTimer;
    private FramePresenter? _presenter;
    private WriteableBitmap? _videoBitmap;

    public MainView()
    {
        InitializeComponent();
        // The demo is non-interactive, but the gate requires Esc (reset the loop)
        // and Ctrl-C (pause the engine clock) to reach the INT 9 model. Keyboard
        // events are only raised while something in the window holds focus, so make
        // this view focusable and take focus once it is in the visual tree.
        Focusable = true;
        Loaded += (_, _) => { Focus(); _frameTimer.Start(); };
        AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel | RoutingStrategies.Bubble);
        AddHandler(KeyUpEvent, OnKeyUp, RoutingStrategies.Tunnel | RoutingStrategies.Bubble);
        // Step 2C video presentation: sample the Mode 13h framebuffer at ~30 Hz.
        // The engine loop thread mutates it continuously (the target's VGA
        // scan-out does the same), so torn frames are expected and harmless.
        _frameTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        _frameTimer.Tick += OnFrameTick;
        Unloaded += (_, _) => _frameTimer.Stop();
        // DataContext arrives after the constructor (set by App via object
        // initializer), so hook the change rather than reading it in the ctor.
        DataContextChanged += (_, _) =>
        {
            if (DataContext is MainViewModel vm)
                _ = vm.LoadAssetsAsync();
        };
    }

    // Push the runtime's framebuffer into the WriteableBitmap. The presenter
    // (and with it the bitmap) is created lazily once the runtime appears —
    // asset loading is asynchronous.
    private void OnFrameTick(object? sender, EventArgs e)
    {
        var runtime = ViewModel?.Runtime;
        if (runtime is null) return;
        if (_presenter is null)
        {
            _presenter = new FramePresenter(runtime.Video.Screen);
            _videoBitmap = new WriteableBitmap(
                new PixelSize(VgaScreen.Width, VgaScreen.Height),
                new Vector(96, 96),
                Avalonia.Platform.PixelFormat.Bgra8888,
                Avalonia.Platform.AlphaFormat.Premul);
            VideoImage.Source = _videoBitmap;
        }
        _presenter.Render();
        // Avalonia 12's WriteableBitmap exposes CopyPixels(rect, IntPtr dest,
        // destStride, rowBytes) — pin the presenter's reused buffer for the
        // copy instead of allocating a fresh array per frame.
        var handle = System.Runtime.InteropServices.GCHandle.Alloc(_presenter.BgraArray,
            System.Runtime.InteropServices.GCHandleType.Pinned);
        try
        {
            _videoBitmap!.CopyPixels(new PixelRect(0, 0, VgaScreen.Width, VgaScreen.Height),
                handle.AddrOfPinnedObject(), _presenter.Stride, _presenter.Stride);
        }
        finally
        {
            handle.Free();
        }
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