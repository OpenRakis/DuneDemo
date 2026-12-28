// BrowserPump — the master real-time pump for the single-threaded browser-wasm
// host (plan step 3).
//
// Why this exists: browser-wasm is single-threaded — Thread.Start throws
// PlatformNotSupportedException, which crashed the demo at startup (three thread
// producers were in the active path: the vendored SoftwareMixer, DemoClock, and
// DemoRuntime's main loop). All three now degrade to host-driven pumping on the
// browser; this class is the UI-thread heartbeat that replaces them.
//
// Pacing model (tempo stays exact, by construction):
//   * DemoClock emits ticks from an elapsed-time accumulator, so however this
//     timer fires (8 ms foreground, ~1 s when a background tab throttles it),
//     the long-run INT 8 rate equals 1193182/5957 Hz; only burst size varies.
//   * The mixer is pumped at the audio rate: elapsed wall time is converted to
//     block counts (frames = ms * SampleRateHz / 1000) and PumpMixer runs that
//     many MixerThreadLoop iterations. BrowserAudioPlayer.TryWriteData provides
//     back-pressure: when its queue is full the extra blocks are dropped rather
//     than blocking — the same "dropped IRQs on an overloaded machine" semantics
//     DemoClock already applies to a stalled host.
//   * The engine-clock pacing gates (017E:A92D/A924) wait real time per clock
//     word via DemoRuntime.WaitForEngineClock's synchronous browser branch, so
//     the driver loop runs at the demo's intended cadence even though everything
//     shares one thread.
//   * A background tab throttles this timer; the accumulator model discards the
//     excess elapsed time (burst cap + anchor re-base), so the demo resumes from
//     a consistent state instead of bursting hundreds of ticks.
using System;
using System.Diagnostics;
using System.Linq;
using Avalonia.Threading;
using DuneRepro.Engine.Audio;
using Spice86.Core.Emulator.Devices.Sound;

namespace DuneRepro.Engine.Runtime;

/// <summary>
/// UI-thread timer that replaces the three background threads the demo's
/// desktop build uses (mixer, INT 8 clock, main loop) when running under
/// browser-wasm. Instantiated only when <see
/// cref="OperatingSystem.IsBrowser()"/> is true.
/// </summary>
public sealed class BrowserPump : IDisposable
{
    private readonly DispatcherTimer _timer;
    private readonly DemoRuntime _runtime;
    private readonly SoftwareMixer _mixer;
    private readonly Stopwatch _watch = Stopwatch.StartNew();
    private readonly TimeSpan _loopBudget;
    private double _lastMixerPumpMs;
    private bool _disposed;
    private long _ticks;
    private double _lastTickMs;
    private long _framesEmitted;
    private Engine.Video.FramePresenter? _presenter;

    // Palette-mapped RGB24 (320x200x3) of the current framebuffer, reusing the
    // presenter's scratch buffer. Only called from the frame-export branch.
    private byte[] Rgb24()
    {
        _presenter ??= new Engine.Video.FramePresenter(_runtime.Video.Screen);
        _presenter.Render();
        var src = _presenter.BgraArray;
        var dst = _rgbScratch ??= new byte[Engine.Video.VgaScreen.Width * Engine.Video.VgaScreen.Height * 3];
        for (int i = 0, o = 0; i < src.Length; i += 4, o += 3)
        {
            dst[o + 0] = src[i + 2];
            dst[o + 1] = src[i + 1];
            dst[o + 2] = src[i + 0];
        }
        return dst;
    }

    private byte[]? _rgbScratch;

    // Ke alive for the app lifetime (the timer's event handler would keep it
    // alive anyway; this makes ownership explicit and idempotent).
    private static BrowserPump? _instance;

    public BrowserPump(DemoRuntime runtime, SoftwareMixer mixer,
        TimeSpan? timerInterval = null, TimeSpan? loopBudget = null)
    {
        _runtime = runtime;
        _mixer = mixer;
        _loopBudget = loopBudget ?? TimeSpan.FromMilliseconds(4);
        _timer = new DispatcherTimer { Interval = timerInterval ?? TimeSpan.FromMilliseconds(8) };
        _timer.Tick += OnTick;
        _timer.Start();
        // Break the single-threaded pacing deadlock: engine pacing spins drive
        // the mixer (see DemoRuntime.WaitForEngineClock's browser branch).
        _runtime.BrowserWaitHook = PumpMixerToWallClock;
        _instance = this;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (_disposed)
        {
            return;
        }
        try
        {
            // Breadcrumb: prove the pump is alive and report engine progress.
            // Stall attribution: log any tick whose gap since the previous tick
            // exceeds 250 ms, with a per-stage time breakdown (timer throttling
            // vs in-stage blocking).
            _ticks++;
            double nowMs = _watch.Elapsed.TotalMilliseconds;
            double gapMs = nowMs - _lastTickMs;
            _lastTickMs = nowMs;
            bool slow = gapMs > 250;
            if (_ticks == 1 || _ticks % 256 == 0 || slow)
            {
                Console.Error.WriteLine($"[BrowserPump] tick={_ticks} gap={gapMs:F0}ms iterations={_runtime.Iterations} " +
                    $"engineClock=0x{_runtime.Chain.EngineClockLow:X4} clockTicks={_runtime.Clock.TotalTicksEmitted} " +
                    $"phase={_runtime.Loop.Phase} cursor={_runtime.Loop.PhaseCursor} musicStatus=0x{_runtime.Chain.MusicStatus:X2} " +
                    $"mv1=0x{_runtime.Chain.MusicValue1:X4} mv2=0x{_runtime.Chain.MusicValue2:X4} pacing={_runtime.Timing.PacingDiag}");
                var scenes = _runtime.Scenes;
                Console.Error.WriteLine($"[BrowserPump] telem fetchSet={scenes.FetchSetElementCalls} earlyRet={scenes.FetchEarlyRet} swap={scenes.FetchSwapPath} " +
                    $"tableAWrites={scenes.TableAWrites} walkWordList={scenes.WalkWordListCalls} dispatchPair={scenes.DispatchPairCalls} " +
                    $"expandSet={scenes.ExpandSetEntriesCalls} rleToScratch={scenes.DecodeRleToScratchCalls} heapOpen={_runtime.Heap.OpenAttempts} " +
                    $"compact={_runtime.Heap.CompactHeapCalls} tableA={_runtime.Heap.TableAOccupancy()} unhandledW1={_runtime.UnhandledSceneWords.Count} " +
                    $"load={_runtime.Heap.LoadResourceEntryCalls} size0={_runtime.Heap.LoadSizeZeroCalls} rleDisp={_runtime.Heap.RleDispatchCalls} " +
                    $"open={_runtime.Heap.Int21OpenCalls} openOK={_runtime.Heap.Int21OpenSuccesses} " +
                    $"videoHandler={_runtime.Video.HandlerCalls} rleSwallow={_runtime.Video.RleDispatchGuardSwallows} " +
                    $"cmp={Engine.Video.Blitter.CompareCalls}/{Engine.Video.Blitter.CompareMismatches} " +
                    $"scanRuns={Engine.Video.Blitter.ScanRunsRunWrites} dac={Engine.Video.Blitter.DacCalls}/{Engine.Video.Blitter.DacNonZero} fb={_runtime.Video.FramebufferStats().NonZero} " +
                    $"pal={_runtime.Video.Screen.Palette.Count(b => b != 0)} underruns={_mixer.AudioUnderruns} " +
                    $"heapNZ={_runtime.Heap.Mem.Raw.Count(b => b != 0)} scan=[{SceneSystem.LastScanDiag}] openReq={string.Join(",", DuneRepro.Engine.Resources.AssetStore.OpenRawRequests.Select(kv => kv.Key + ":" + kv.Value))} " +
                    $"heapTrace=[{string.Join(" | ", _runtime.Heap.HeapTrace.Take(_runtime.Heap.HeapTrace.Count))}] " +
                    $"far={FarTelemetry(scenes)}");
            }

            // 0. Frame export for the headless capture loop. Headless Chrome in
            //    this environment never composites the Avalonia canvas (the DOM
            //    canvas stays blank in every launch mode), so the vdiff timeline
            //    is fed from the engine framebuffer itself instead of screenshots:
            //    every 375 ticks (~3 s) the palette-mapped Mode 13h screen is
            //    emitted as one base64 RGB24 line. Capped so a long-running page
            //    does not grow the console without bound.
            if (_ticks % 375 == 1 && _framesEmitted < 2000)
            {
                _framesEmitted++;
                Console.Error.WriteLine($"[frame] t={(int)(_watch.Elapsed.TotalMilliseconds / 1000)} {Convert.ToBase64String(Rgb24())}");
            }

            // 1. INT 8 heartbeat: emit every due tick (burst-capped accumulator;
            //    tempo exact in elapsed time regardless of timer granularity).
            bool trace = _ticks <= 4000;
            double t0 = _watch.Elapsed.TotalMilliseconds;
            if (trace) Console.Error.WriteLine($"[stage] t={_ticks} [+{Engine.Core.TraceClock.Ms}ms] s1>");
            _runtime.Clock.Pump();
            double t1 = _watch.Elapsed.TotalMilliseconds;
            if (trace) Console.Error.WriteLine($"[stage] t={_ticks} [+{Engine.Core.TraceClock.Ms}ms] s1< clockTicks={_runtime.Clock.TotalTicksEmitted}");

            // 2. Mixer: render the blocks of audio that elapsed wall time asks
            //    for. Partial acceptance (queue full) is back-pressure, not an
            //    error — the mixed samples for those blocks are dropped, exactly
            //    like dropped IRQs on an overloaded machine.
            if (trace) Console.Error.WriteLine($"[stage] t={_ticks} s2>");
            PumpMixerToWallClock();
            double t2 = _watch.Elapsed.TotalMilliseconds;
            if (trace) Console.Error.WriteLine($"[stage] t={_ticks} s2<");

            // 3. The 017E:0749 driver loop, bounded by a wall-clock budget so the
            //    browser's event loop (rendering, audio callbacks) still gets runs.
            if (trace) Console.Error.WriteLine($"[stage] t={_ticks} s3>");
            _runtime.PumpLoop(_loopBudget);
            if (trace) Console.Error.WriteLine($"[stage] t={_ticks} s3< iterations={_runtime.Iterations}");
            if (slow)
            {
                Console.Error.WriteLine($"[BrowserPump] slow tick={_ticks} gap={gapMs:F0}ms clockPump={t1 - t0:F0}ms mixer={t2 - t1:F0}ms pumpLoop={_watch.Elapsed.TotalMilliseconds - t2:F0}ms");
            }
        }
        catch (Exception ex)
        {
            // Never let an exception escape into the Avalonia dispatcher loop.
            _timer.Stop();
            Console.Error.WriteLine($"BrowserPump stopped: {ex}");
        }
    }

    private static string FarTelemetry(SceneSystem scenes)
    {
        var parts = new System.Collections.Generic.List<string>();
        foreach (var kv in scenes.FarCallCounts)
        {
            parts.Add(kv.Key.ToString("X4") + ":" + kv.Value);
        }
        parts.Sort(StringComparer.Ordinal);
        return string.Join(",", parts);
    }

    /// <summary>Renders the number of mixer blocks that elapsed wall time
    /// asks for. Also installed as DemoRuntime.BrowserWaitHook so the engine's
    /// pacing-gate spins drive the mixer too (single-threaded deadlock break —
    /// see DemoRuntime.WaitForEngineClock).</summary>
    public void PumpMixerToWallClock()
    {
        double nowMs = _watch.Elapsed.TotalMilliseconds;
        // Carry the sub-block remainder across calls: truncating every tick
        // drops up to a blocksize of frames per tick, so the mixer is fed at
        // floor(tickMs * rate / 1000 / blocksize) blocks per tick — e.g. an
        // 8 ms tick at 48 kHz with blocksize 512 yields 384 frames → 0 blocks
        // forever, and a 16.7 ms tick yields 1 block per tick = 64 % of
        // real time (slow, underrunning music). The remainder makes the long-run
        // supply exactly rate-accurate regardless of tick granularity.
        double dueFrames = (nowMs - _lastMixerPumpMs) * _mixer.SampleRateHz / 1000.0 + _mixerPumpRemainder;
        _lastMixerPumpMs = nowMs;
        int blocks = (int)(dueFrames / _mixer.Blocksize);
        _mixerPumpRemainder = dueFrames - blocks * _mixer.Blocksize;
        for (int i = 0; i < blocks; i++)
        {
            _mixer.PumpMixer();
        }
    }

    private double _mixerPumpRemainder;

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        _timer.Stop();
        _timer.Tick -= OnTick;
        if (ReferenceEquals(_instance, this))
        {
            _instance = null;
        }
    }
}