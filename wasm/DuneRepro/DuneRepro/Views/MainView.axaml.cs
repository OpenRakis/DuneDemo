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
        // Step 2C video presentation: sample the Mode 13h framebuffer at ~30 Hz.
        // The engine loop thread mutates it continuously (the target's VGA
        // scan-out does the same), so torn frames are expected and harmless.
        _frameTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        _frameTimer.Tick += OnFrameTick;
        Loaded += (_, _) => { Focus(); _frameTimer.Start(); };
        AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel | RoutingStrategies.Bubble);
        AddHandler(KeyUpEvent, OnKeyUp, RoutingStrategies.Tunnel | RoutingStrategies.Bubble);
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
    private long _tickCount;
    private void OnFrameTick(object? sender, EventArgs e)
    {
        _tickCount++;
        if (_tickCount <= 5 || _tickCount % 300 == 1)
        {
            var rt = ViewModel?.Runtime;
            Console.WriteLine($"[view] tick={_tickCount} runtime={(rt is null ? "null" : "ok")} presenter={(_presenter is null ? "null" : "ok")} imgSource={(VideoImage.Source is null ? "null" : "set")}");
        }
        try
        {
            OnFrameTickCore();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[view] tick={_tickCount} EXCEPTION: {ex}");
        }
    }

    private void OnFrameTickCore()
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
        PushToBitmap();
        // The browser compositor only re-uploads the WriteableBitmap texture on
        // a render pass; mutating it through Lock() does not schedule one by
        // itself (the surface stayed blank/black despite live pixels).
        VideoImage.InvalidateVisual();
        if (_tickCount % 300 == 1)
        {
            int mx = 0; long nz = 0;
            foreach (var b in _presenter.BgraArray) { if (b > mx) mx = b; if (b != 0) nz++; }
            var fbStats = runtime.Video.FramebufferStats();
            Console.WriteLine($"[view] tick={_tickCount} bgraLen={_presenter.BgraArray.Length} bgraMax={mx} bgraNZ={nz} fbNZ={fbStats.NonZero} first={fbStats.First} last={fbStats.Last}");
        }
    }

    // Copy the presenter's packed BGRA rows into the WriteableBitmap.
    // Lock() gives the bitmap's native row buffer; RowBytes may exceed the
    // packed stride (row padding). The padding bytes are never written and
    // stay zero (bitmap memory is zero-initialized on allocation).
    private void PushToBitmap()
    {
        var src = _presenter!.BgraArray;
        int srcStride = _presenter.Stride;
        using var locked = _videoBitmap!.Lock();
        int dstRow = locked.RowBytes;
        for (int y = 0; y < VgaScreen.Height; y++)
        {
            System.Runtime.InteropServices.Marshal.Copy(src, y * srcStride,
                locked.Address + y * dstRow, srcStride);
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