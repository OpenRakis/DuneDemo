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
using DuneRepro.Engine.Video;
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
    private int _lastDumpSec = -1;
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
                    $"fbwHist=[{FbWriterHist()}] esHeap=[{EsHeapHistTop()}] present={Engine.Video.VideoFarBridge.PresentCalls} psrc=[{Engine.Video.VideoFarBridge.LastPresentSrc}] p512=[{HeapP512(_runtime.Heap.Mem.Raw)}] " +
                    $"cmp={Engine.Video.Blitter.CompareCalls}/{Engine.Video.Blitter.CompareMismatches} " +
                    $"scanRuns={Engine.Video.Blitter.ScanRunsRunWrites} dac={Engine.Video.Blitter.DacCalls}/{Engine.Video.Blitter.DacNonZero} fb={_runtime.Video.FramebufferStats().NonZero} " +
                    $"fbw=[stosb={Engine.Video.RleDecoder.FbStosbWrites} stosbOr={Engine.Video.RleDecoder.FbStosbOr:X8} stosbNZ={Engine.Video.RleDecoder.FbStosbNonZero} repstosw={Engine.Video.RleDecoder.FbRepStoswWrites} direct={Engine.Video.RleDecoder.FbDirectWrites} plot={Engine.Video.Blitter.FbPlotPixelWrites} w16={Engine.Video.Blitter.FbWord16Writes} w32={Engine.Video.Blitter.FbDword32Writes}] " +
                    $"dihist=[{DiPageHistTop()}] " +
                    $"mixBlocks={_mixerBlocksLastCall} " +
                    $"pal={_runtime.Video.Screen.Palette.Count(b => b != 0)} underruns={_mixer.AudioUnderruns} " +
                    $"heapNZ={_runtime.Heap.Mem.Raw.Count(b => b != 0)} heapHist=[{HeapBlockHist(_runtime.Heap.Mem.Raw)}] scan=[{SceneSystem.LastScanDiag}] openReq={string.Join(",", DuneRepro.Engine.Resources.AssetStore.OpenRawRequests.Select(kv => kv.Key + ":" + kv.Value))} " +
                    $"ds5FD7={scenes.Ds.W(0x5FD7):X4} ds5FD9={scenes.Ds.W(0x5FD9):X4} " +
                    $"t1=[541F:{scenes.Ds.W(0x541F):X4} 5411:{scenes.Ds.W(0x5411):X4} 5413:{scenes.Ds.W(0x5413):X4} 3ACB:{scenes.Ds.W(0x3ACB):X4}] " +
                    $"t2=[54AE:{scenes.Ds.W(0x54AE):X4} 54AC:{scenes.Ds.W(0x54AC):X4} 5E43:{scenes.Ds.W(0x5E43):X4} 5E53:{scenes.Ds.W(0x5E53):X4} 60DA:{scenes.Ds.W(0x60DA):X4} 60C7:{scenes.Ds.W(0x60C7):X4} 60C9:{scenes.Ds.W(0x60C9):X4} 600F:{scenes.Ds.B(0x600F):X2} 6010:{scenes.Ds.B(0x6010):X2} esc:{_runtime.Heap.EscalationsFromGrow} seam805a:{(scenes.SeamCounts.TryGetValue("805A@805A", out var _s805a) ? _s805a : 0)}] " +
                    $"gate=[0006:{scenes.Ds.B(0x0006):X2} 0002:{scenes.Ds.W(0x0002):X4} 11D2:{scenes.Ds.B(0x11D2):X2} 53E6:{scenes.Ds.B(0x53E6):X2}] " +
                    "fams=" + string.Join(",", scenes.FamilyCalls.OrderBy(kv => kv.Key, StringComparer.Ordinal).Select(kv => $"{kv.Key}:{kv.Value}")) + " " +
                    "w1=[" + string.Join(",", scenes.W1WordHistogram.OrderBy(kv => kv.Key).Select(kv => $"{kv.Key:X4}:{kv.Value}")) + "] " +
                    $"heapEs={_runtime.Heap.EsSegment:X4} " +
                    $"clears={Engine.Video.Blitter.ScratchClearCalls} srcls=[wZ/wA/wO={Engine.Video.VideoFarBridge.WinZero}/{Engine.Video.VideoFarBridge.WinAsset}/{Engine.Video.VideoFarBridge.WinOther} hZ/hA/hO={Engine.Video.VideoFarBridge.HeapZero}/{Engine.Video.VideoFarBridge.HeapAsset}/{Engine.Video.VideoFarBridge.HeapOther}] " +
                    $"rleSrc=[{string.Join(" | ", Engine.Video.VideoFarBridge.RleSrcDiag.Take(12))}] " +
                    $"heapTrace=[{string.Join(" | ", _runtime.Heap.HeapTrace.Take(_runtime.Heap.HeapTrace.Count))}] " +
                    $"far={FarTelemetry(scenes)}");
            _mixerBlocksLastCall = 0;
            }

            // TEMP FB profiler: per-row non-zero count + max-x of the engine FB.
            if (_ticks % 32 == 0 && _ticks <= 20000)
            {
                var fb = _runtime.Video.Screen.Framebuffer;
                var sb = new System.Text.StringBuilder(2048);
                for (int y = 0; y < 200; y++)
                {
                    int cnt = 0, mx = -1;
                    int row = y * 320;
                    for (int x = 0; x < 320; x++)
                    {
                        if (fb[row + x] != 0) { cnt++; mx = x; }
                    }
                    sb.Append(y).Append(':').Append(cnt).Append(':').Append(mx).Append(';');
                }
                Console.Error.WriteLine($"[fbprof] t={_ticks} clock={Engine.Core.TraceClock.Ms} {sb}");
            }

            // TEMP full-FB index dump every emulated-clock second (reliable ring-buffer
            // channel): 16 lines of 8000 hex chars = 64000 FB bytes, for an exact diff
            // vs the oracle ground-truth FB. Captures the fill oscillation over time.
            {
                int sec = (int)(Engine.Core.TraceClock.Ms / 1000);
                if (sec != _lastDumpSec)
                {
                    _lastDumpSec = sec;
                    var fb = _runtime.Video.Screen.Framebuffer;
                    var pal = _runtime.Video.Screen.Palette;
                    var hex = Convert.ToHexString(fb, 0, VgaScreen.FramebufferSize);
                    for (int part = 0; part < 16; part++)
                        Console.Error.WriteLine($"[fbdump] clock={Engine.Core.TraceClock.Ms} sec={sec} part={part}/16 {hex.Substring(part * 8000, 8000)}");
                    var phex = Convert.ToHexString(pal, 0, pal.Length);
                    Console.Error.WriteLine($"[fbpal] clock={Engine.Core.TraceClock.Ms} sec={sec} len={pal.Length} {phex}");
                }
            }

            // 0. Frame export for the headless capture loop. Headless Chrome in
            //    this environment never composites the Avalonia canvas (the DOM
            //    canvas stays blank in every launch mode), so the vdiff timeline
            //    is fed from the engine framebuffer itself instead of screenshots:
            //    every pump tick the palette-mapped Mode 13h screen is emitted as
            //    one base64 RGB24 line. Capped so a long-running page does not
            //    grow the console without bound.
            if (_framesEmitted < 2000)
            {
                _framesEmitted++;
                Console.Error.WriteLine($"[frame] t={(int)_watch.Elapsed.TotalMilliseconds} {Convert.ToBase64String(Rgb24())}");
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

    // DIAG: top stosb DI pages by write count — reveals where the RLE decoder's
    // ES:[DI] writes land (visible FB pages 0x00-0xF9 vs tail scratch 0xFA-0xFF).
    // DIAG: per-writer FB write value histograms — attributes every FB byte
    // stored through VgaScreen.RecordFbWrite to its producer and value.
    private static string FbWriterHist()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var kv in VgaScreen.FbValHist)
        {
            long total = 0;
            foreach (var c in kv.Value) total += c;
            var top = kv.Value.Select((c, v) => (v, c)).Where(t => t.c > 0)
                .OrderByDescending(t => t.c).Take(6)
                .Select(t => $"{t.v:X2}:{t.c}");
            sb.Append(kv.Key).Append('=').Append(total).Append(" [").Append(string.Join(",", top)).Append("] ");
        }
        return sb.ToString();
    }

    // DIAG: maximal runs inside the 1 MB heap image where raw[i]==raw[i+512]
    // (linear-address runs), rendered as base:linear-range pairs. Reveals which
    // heap windows carry the 512-periodic corruption.
    private static string HeapP512(byte[] raw)
    {
        if (raw == null || raw.Length < 1024) return "-";
        const int P = 512;
        int runStart = -1; int runEnd = -1; // inclusive linear range of periodic bytes
        var runs = new System.Collections.Generic.List<(int, int)>();
        for (int i = 0; i + P < raw.Length; i++)
        {
            bool per = raw[i] == raw[i + P];
            if (per && runStart < 0) runStart = i;
            else if (!per && runStart >= 0) { runs.Add((runStart, i)); runStart = -1; }
        }
        if (runStart >= 0) runs.Add((runStart, raw.Length - 1));
        if (runs.Count == 0) return "none";
        var sb = new System.Text.StringBuilder();
        int shown = 0;
        foreach (var (a, b) in runs)
        {
            long len = b - a + 1;
            if (len >= 1024) { if (shown++ < 8) sb.Append($"{a:X6}+{len:X6} "); }
        }
        if (shown == 0) sb.Append($"only-short runs={runs.Count}");
        else sb.Append($"runs={runs.Count}");
        return sb.ToString();
    }

    // DIAG: per-(writer, ES-segment) heap store histogram — who fills which window.
    private static string EsHeapHistTop()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var kv in Engine.Runtime.EsStore.EsHeapHist)
        {
            long total = 0;
            foreach (var c in kv.Value) total += c;
            var top = kv.Value.Select((c, v) => (v, c)).Where(t => t.c > 0)
                .OrderByDescending(t => t.c).Take(4)
                .Select(t => $"{t.v:X2}:{t.c}");
            sb.Append(kv.Key).Append('=').Append(total).Append(" [").Append(string.Join(",", top)).Append("] ");
        }
        return sb.ToString();
    }

    private static string DiPageHistTop()
    {
        var hist = Engine.Video.RleDecoder.StosbDiPageHist;
        var idx = new int[hist.Length];
        for (int i = 0; i < idx.Length; i++) idx[i] = i;
        Array.Sort(idx, (a, b) => hist[b].CompareTo(hist[a]));
        var parts = new System.Collections.Generic.List<string>();
        for (int i = 0; i < 8 && idx[i] < hist.Length; i++)
        {
            if (hist[idx[i]] == 0) break;
            parts.Add($"{idx[i]:X2}:{hist[idx[i]]}");
        }
        return string.Join(",", parts);
    }

    /// <summary>DIAG: nonzero-byte count per 64 KiB block of the 1 MiB heap
    /// image, as "blockIndex:count" for blocks with content. Shows WHERE the
    /// loaded resources actually live vs the staged block segment [5FD9].</summary>
    private static string HeapBlockHist(byte[] raw)
    {
        var parts = new System.Collections.Generic.List<string>();
        int blocks = raw.Length >> 16;
        for (int b = 0; b < blocks; b++)
        {
            long nz = 0;
            int start = b << 16, end = start + 0x10000;
            for (int i = start; i < end; i++) if (raw[i] != 0) nz++;
            if (nz != 0) parts.Add($"{b:X2}:{nz}");
        }
        return string.Join(",", parts);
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
        // Burst cap (same semantics DemoClock applies to INT 8 ticks): the
        // single-threaded browser host renders mixer blocks SYNCHRONOUSLY on
        // the UI thread. Without a cap this is a runaway feedback loop — a
        // slower tick asks for more blocks next tick (blocks = elapsed *
        // rate), and when the per-block cost exceeds one block per tick of
        // wall time (0.094 blocks/ms * cost > 1) every hiccup compounds
        // exponentially until the page freezes. Capping the per-tick block
        // count breaks the loop: excess elapsed time is dropped, exactly the
        // "dropped IRQs on an overloaded machine" semantics the desktop
        // mixer thread exhibits when the CPU cannot keep up.
        if (blocks > _maxBlocksPerTick)
        {
            blocks = _maxBlocksPerTick;
            _mixerPumpRemainder = 0;
        }

        _mixerBlocksLastCall += blocks;
        for (int i = 0; i < blocks; i++)
        {
            _mixer.PumpMixer();
        }
    }

    // Hard cap on mixer blocks rendered per PumpMixerToWallClock call (runaway
    // feedback-loop breaker; see the burst-cap comment in that method). 64
    // blocks = 32768 frames = ~683 ms of audio at 48 kHz — far above the
    // ~0.8 blocks an 8 ms timer tick asks for, yet bounded so a throttled or
    // saturated page cannot snowball.
    private const int _maxBlocksPerTick = 64;
    private long _mixerBlocksLastCall;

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