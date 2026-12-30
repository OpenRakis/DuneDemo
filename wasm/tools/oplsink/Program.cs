// OPL sink verification harness (plan step 2A gate).
//
// Modes:
//   stream <ticks> <outFile> [--dummy] [refFile]
//       Drives the INT-08 chain exactly like mcpcompare's `model` mode
//       (AssetStore -> MusicStack.FromLoadedAssets -> StartMusic ->
//       Player.Pump(0) -> N ticks), but routes every OPL port write through
//       the real OplSinkAdapter (Opl3Fm chip + software mixer) instead of a
//       bare capture list. Dumps the write stream in the same `XX:XX`
//       (index:value) format mcpcompare uses, so the two files must be
//       byte-identical for the same tick count. If refFile is given, performs
//       a line-by-line comparison and reports the first divergence.
//       --dummy swaps the WASAPI backend for AudioEngine.Dummy (headless
//       write-stream capture; no device needed).
//
//   samples [seconds]
//       Real-backend run: drives the chain at the demo's true tempo
//       (PitTimerChain.TicksPerSecond ~ 200.30 Hz) for the requested duration
//       and probes the audio pipeline (SoftwareMixer._audioPlayer ->
//       CrossPlatformAudioPlayer.QueuedSamples, backend State) to prove
//       non-zero samples actually flow to the host device. The two private
//       field probes are reflection-only because the copied Spice86 sources
//       must stay verbatim; production code never touches them.
//
//   loop [seconds]
//       Headless step-2C verification: composes the full DemoRuntime engine
//       graph (music on a real OPL3 sink, DemoClock INT 8, the 017E:0749
//       main-loop driver thread) and reports driver-loop telemetry —
//       completed iterations, script-cursor travel, scheduler callback count,
//       and the same audio-pipeline probes samples mode uses — so the walk
//       is observably progressing rather than hung.
//       NOTE: the first iteration legitimately takes ~90 s. The busy-pacing
//       gates (017E:A937) wait for the music row word ([5FE4], target-verified
//       ~0.5 row/s) to climb past the script's W2 pacing words (up to 0x470),
//       exactly as the live target does; use >= 120 s for a PASS.
//
//   vshot [seconds] [outPng]
//       Step 2C video-presentation verification: runs the DemoRuntime for the
//       requested duration, then converts the live Mode 13h framebuffer
//       (320x200 packed DAC-index pixels + 6-bit DAC palette) through
//       FramePresenter and dumps it as an RGB PNG (default framebuffer.png).
//       The first iteration legitimately takes ~90 s; use >= 130 s to catch a
//       full demo iteration.
//
// Usage: dotnet run --project wasm\tools\oplsink -c Release -- <mode> ...

using System;
using System.Collections.Generic;
using System.Threading;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using DuneRepro.Engine.Audio;
using DuneRepro.Engine.Core;
using DuneRepro.Engine.Music;
using DuneRepro.Engine.Resources;
using DuneRepro.Engine.Runtime;
using DuneRepro.Engine.Video;
using Spice86.Core.Emulator.Devices.Sound;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("usage: oplsink stream <ticks> <outFile> [--dummy] [refFile]");
            Console.Error.WriteLine("       oplsink rows [seconds]");
            Console.Error.WriteLine("       oplsink samples [seconds]");
            Console.Error.WriteLine("       oplsink loop [seconds]");
            Console.Error.WriteLine("       oplsink inputgate");
            Console.Error.WriteLine("       oplsink vshot [seconds] [outPng]");
            Console.Error.WriteLine("       oplsink dshot [seconds] [outDir]");
            return 2;
        }
        switch (args[0])
        {
            case "stream": return StreamMode(args);
            case "rows": return RowsMode(args);
            case "samples": return await SamplesMode(args).ConfigureAwait(false);
            case "loop": return await LoopMode(args).ConfigureAwait(false);
            case "inputgate": return await InputGateMode(args).ConfigureAwait(false);
            case "vshot": return await VShotMode(args).ConfigureAwait(false);
            case "dshot": return DesktopShot(args);
            case "watch": return WatchMode(args);
            case "findstr": return FindStr(args);
            default:
                Console.Error.WriteLine($"unknown mode '{args[0]}'");
                return 2;
        }
    }

    // watch <seconds> [needle]: runs DemoRuntime and, once per second, scans
    // every memory window (FB, video tail, Ds window, EsPage, BlockPage,
    // heap RealMem) for a needle (default "4th Fremen" — the phrase-table
    // text that corrupts FB rows 25-54). Reports first-seen second and the
    // window aliasing at detection time.
    private static int WatchMode(string[] args)
    {
        AssetStore.LoadAsync().GetAwaiter().GetResult();
        int duration = args.Length > 1 ? int.Parse(args[1]) : 60;
        string needle = args.Length > 2 ? args[2] : "4th Fremen";
        byte[] nb = System.Text.Encoding.ASCII.GetBytes(needle);

        using var runtime = new DemoRuntime();
        runtime.Start();
        var sw = System.Diagnostics.Stopwatch.StartNew();
        int t = 0;
        bool reported = false;
        while (sw.Elapsed.TotalSeconds < duration)
        {
            runtime.PumpLoop(TimeSpan.FromMilliseconds(250));
            var fb = runtime.Video.Screen.Framebuffer;
            int fbOff = IndexOf(fb, nb);
            int fbTail = IndexOfRange(fb, nb, 0xFA00, fb.Length);
            if (fbOff >= 0 && !reported)
            {
                reported = true;
                Console.WriteLine($"t={t}s needle '{needle}' FIRST SEEN in FB at {fbOff} (row {fbOff / 320})");
                Console.WriteLine($"  SceneSystem.HotSpot={DuneRepro.Engine.Runtime.SceneSystem.HotSpot}");
                Console.WriteLine($"  Loop phase={runtime.Loop.Phase} cursor={runtime.Loop.PhaseCursor}");
                // Where else does the needle live?
                void Probe(string name, byte[] win)
                {
                    int i = IndexOf(win, nb);
                    Console.WriteLine($"  {name,-12} len={win.Length,-9:N0} needle@{i}");
                }
                Probe("Ds.Image", runtime.Scenes.Ds.Image);
                Probe("EsPage.Image", runtime.Scenes.EsPage.Image);
                Probe("BlockPage.Image", runtime.Scenes.BlockPage.Image);
                Probe("Heap.Mem.Raw", runtime.Scenes.Heap.Mem.Raw);
                // Aliasing check: is Ds.Image the same object as Heap.Mem.Raw?
                Console.WriteLine($"  Ds.Image==Heap.Mem.Raw ? {ReferenceEquals(runtime.Scenes.Ds.Image, runtime.Scenes.Heap.Mem.Raw)}");
                Console.WriteLine($"  Ds.Image==FB ? {ReferenceEquals(runtime.Scenes.Ds.Image, fb)}");
                Console.WriteLine($"  EsPage.Image==FB ? {ReferenceEquals(runtime.Scenes.EsPage.Image, fb)}");
                Console.WriteLine($"  BlockPage.Image==FB ? {ReferenceEquals(runtime.Scenes.BlockPage.Image, fb)}");
                Console.WriteLine($"  fbStats={runtime.Video.FramebufferStats()}");
            }
            if (t % 5 == 0)
                Console.WriteLine($"t={t}s fb needle@{fbOff} tail needle@{fbTail} fbStats={runtime.Video.FramebufferStats()} phase={runtime.Loop.Phase}");
            double due = (t + 1) * 1.0;
            double elapsed = sw.Elapsed.TotalSeconds;
            if (elapsed < due) Thread.Sleep((int)((due - elapsed) * 1000));
            t++;
        }
        Console.WriteLine(reported ? "watch: corruption observed" : "watch: needle never appeared");
        return 0;
    }

    private static int IndexOfRange(byte[] hay, byte[] needle, int start, int end)
    {
        for (int i = start; i + needle.Length <= end; i++)
        {
            int j = 0;
            while (j < needle.Length && hay[i + j] == needle[j]) j++;
            if (j == needle.Length) return i;
        }
        return -1;
    }

    // Search every loaded asset (raw + SQZ-decoded) for a needle; finds which
    // asset holds the string table that leaks into the framebuffer.
    private static int FindStr(string[] args)
    {
        string needle = args.Length > 1 ? args[1] : "Searches for Equipment";
        AssetStore.LoadAsync().GetAwaiter().GetResult();
        var nb = System.Text.Encoding.ASCII.GetBytes(needle);
        foreach (var kv in AssetStore.Raw)
        {
            int i = IndexOf(kv.Value, nb);
            Console.WriteLine($"RAW  {kv.Key,-16} len={kv.Value.Length,-9:N0} needle@{i}");
        }
        foreach (var kv in AssetStore.Decoded)
        {
            int i = IndexOf(kv.Value, nb);
            Console.WriteLine($"DEC  {kv.Key,-16} len={kv.Value.Length,-9:N0} needle@{i}");
        }
        return 0;
    }

    private static int IndexOf(byte[] hay, byte[] needle)
    {
        for (int i = 0; i + needle.Length <= hay.Length; i++)
        {
            int j = 0;
            while (j < needle.Length && hay[i + j] == needle[j]) j++;
            if (j == needle.Length) return i;
        }
        return -1;
    }

    // Desktop twin of wasm\tools\capture\framegrab.mjs: drives DemoRuntime
    // headless and dumps the live Mode 13h framebuffer through the same
    // FramePresenter the browser uses, once per second, for <duration>s.
    // Proves whether video corruption is engine-side (reproduces here) or
    // browser-side (only in WASM). Desktop walk = synchronous spin (no
    // WalkYieldException chunking), so this isolates chunking from engine bugs.
    private static int DesktopShot(string[] args)
    {
        AssetStore.LoadAsync().GetAwaiter().GetResult();
        int duration = args.Length > 1 ? int.Parse(args[1]) : 60;
        string outDir = args.Length > 2 ? args[2] : "logs\\captures\\desktop-tranche";
        Directory.CreateDirectory(outDir);

        using var runtime = new DemoRuntime();
        runtime.Start();
        var presenter = new FramePresenter(runtime.Video.Screen);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var rgbScratch = new byte[VgaScreen.Width * VgaScreen.Height * 3];
        int t = 0;
        while (sw.Elapsed.TotalSeconds < duration)
        {
            runtime.PumpLoop(TimeSpan.FromMilliseconds(250));

            presenter.Render();
            var bgra = presenter.BgraArray;
            for (int i = 0, o = 0; i < bgra.Length; i += 4, o += 3)
            {
                rgbScratch[o + 0] = bgra[i + 2]; // R
                rgbScratch[o + 1] = bgra[i + 1]; // G
                rgbScratch[o + 2] = bgra[i + 0]; // B
            }
            File.WriteAllBytes(Path.Combine(outDir, $"t{t:D4}.rgb"), rgbScratch);
            File.WriteAllBytes(Path.Combine(outDir, $"t{t:D4}.idx"), runtime.Video.Screen.Framebuffer.ToArray());
            File.WriteAllBytes(Path.Combine(outDir, $"t{t:D4}.pal"), runtime.Video.Screen.Palette.ToArray());
            PngDump.WriteRgb24(Path.Combine(outDir, $"t{t:D4}.png"), bgra, VgaScreen.Width, VgaScreen.Height, presenter.Stride);
            if (t % 5 == 0)
                Console.WriteLine($"t={t} phase={runtime.Loop.Phase} cursor={runtime.Loop.PhaseCursor} playerStatus=0x{runtime.Music.PlayerStatus:X2} musicStatus=0x{runtime.Chain.MusicStatus:X2} engineClock=0x{runtime.Chain.EngineClockLow:X4} fetch={runtime.Scenes.FetchSetElementCalls} earlyRet={runtime.Scenes.FetchEarlyRet} fbStats={runtime.Video.FramebufferStats()} rleSrc={DuneRepro.Engine.Video.VideoFarBridge.RleSrcDiag.Count} last=[{string.Join(" | ", DuneRepro.Engine.Video.VideoFarBridge.RleSrcDiag.Skip(Math.Max(0, DuneRepro.Engine.Video.VideoFarBridge.RleSrcDiag.Count - 2)))}]");

            double due = (t + 1) * 1.0;
            double elapsed = sw.Elapsed.TotalSeconds;
            if (elapsed < due) Thread.Sleep((int)((due - elapsed) * 1000));
            t++;
        }
        Console.WriteLine($"dshot: {t} frames -> {outDir}");
        return 0;
    }

    // ------------------------------------------------------------------
    // rows mode: row-rate probe (tempo verification)
    // ------------------------------------------------------------------

    /// <summary>
    /// Drives the INT-8 chain for <c>seconds</c> worth of PIT ticks (200.30 Hz)
    /// and counts music-row-word transitions — the tempo the user hears. The
    /// chain and player are pure state machines per tick, so the count is
    /// deterministic; oracle ground truth: ~0.5 rows/s (20 rows in 40 s,
    /// re-measured twice) driven by the 0x11A accumulator whose HIGH byte is
    /// the 0x11B gate (advance adds the module's 0x32 tempo word, 0x0409 for
    /// WORMINTR -&gt; ~49.6 advances/s -&gt; 0.517 rows/s).
    /// </summary>
    private static int RowsMode(string[] args)
    {
        double seconds = args.Length > 1
            ? double.Parse(args[1], System.Globalization.CultureInfo.InvariantCulture)
            : 60.0;
        int ticks = (int)Math.Round(seconds * PitTimerChain.TicksPerSecond);
        return RunAsync(async () =>
        {
            await AssetStore.LoadAsync();
            using var sink = new OplSinkAdapter(realBackend: false);
            var stack = MusicStack.FromLoadedAssets(sink.PortWrite);
            stack.StartMusic();
            stack.Player.Pump(0);

            int row = stack.Chain.MusicValue1;
            int transitions = 0;
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < ticks; i++)
            {
                stack.Chain.Tick();
                int r = stack.Chain.MusicValue1;
                if (r != row)
                {
                    transitions++;
                    row = r;
                }
            }
            sw.Stop();

            // The tick count IS the time base (200.30 Hz): the chain is a pure
            // state machine, so 12,018 ticks = 60 s of demo time regardless of
            // wall-clock speed. Rate must use the simulated duration, not sw.
            double rate = transitions / seconds;
            bool pass = rate > 0.3 && rate < 0.8;
            Console.WriteLine($"rows: {ticks:N0} ticks ({seconds:F1}s @ {PitTimerChain.TicksPerSecond:F2} Hz) " +
                              $"-> {transitions} row transitions = {rate:F3} rows/s " +
                              $"(oracle ground truth ~0.5) [{(pass ? "PASS" : "FAIL")}]");
            Environment.ExitCode = pass ? 0 : 1;
        });
    }

    // ------------------------------------------------------------------
    // stream mode: write-stream capture through the real sink path
    // ------------------------------------------------------------------
    private static int StreamMode(string[] args)
    {
        if (args.Length < 3)
        {
            Console.Error.WriteLine("usage: oplsink stream <ticks> <outFile> [--dummy] [refFile]");
            return 2;
        }
        int ticks = int.Parse(args[1]);
        string outFile = args[2];
        bool dummy = args.Length > 3 && args[3] == "--dummy";
        string refFile = null;
        for (int i = 3; i < args.Length; i++)
            if (!args[i].StartsWith("--")) refFile = args[i];

        return RunAsync(async () =>
        {
            await AssetStore.LoadAsync();
            using var sink = new OplSinkAdapter(realBackend: !dummy);
            var writes = new List<(int Port, int Value)>();
            var stack = MusicStack.FromLoadedAssets((port, value) =>
            {
                writes.Add((port, value));
                sink.PortWrite(port, value);   // the real chip path under test
            });
            stack.StartMusic();
            stack.Player.Pump(0);   // same seeding as mcpcompare ModelMode
            for (int i = 0; i < ticks; i++)
                stack.Chain.Tick();

            using (var w = new StreamWriter(outFile))
            {
                int pairs = writes.Count / 2;
                for (int i = 0; i + 1 < writes.Count; i += 2)
                {
                    if (writes[i].Port != 0x388 || writes[i + 1].Port != 0x389)
                        throw new InvalidOperationException(
                            $"non-alternating write pair at {i}: {writes[i]} {writes[i + 1]}");
                    w.WriteLine($"{writes[i].Value:X2}:{writes[i + 1].Value:X2}");
                }
                Console.WriteLine($"sink stream: {ticks:N0} ticks -> {pairs:N0} OPL register writes -> {outFile}");
                Console.WriteLine($"  musicStatus={stack.Chain.MusicStatus:X2} playerStatus={stack.PlayerStatus:X2} backend={(dummy ? "dummy" : "CrossPlatform")}");
            }

            if (refFile != null)
            {
                if (!File.Exists(refFile))
                {
                    Console.Error.WriteLine($"ref file not found: {refFile}");
                    Environment.ExitCode = 2;
                    return;
                }
                var sinkLines = File.ReadAllLines(outFile);
                var refLines = File.ReadAllLines(refFile);
                int diffs = 0;
                int firstDiff = -1;
                int n = Math.Max(sinkLines.Length, refLines.Length);
                for (int i = 0; i < n; i++)
                {
                    string a = i < sinkLines.Length ? sinkLines[i] : "<eof>";
                    string b = i < refLines.Length ? refLines[i] : "<eof>";
                    if (a != b)
                    {
                        diffs++;
                        if (firstDiff < 0) firstDiff = i;
                    }
                }
                if (diffs == 0 && sinkLines.Length == refLines.Length)
                {
                    Console.WriteLine($"STREAM IDENTICAL to {refFile} ({sinkLines.Length:N0} lines)");
                }
                else
                {
                    Console.Error.WriteLine($"STREAM DIVERGENCE: {diffs} differing lines (first at line {firstDiff:N0}); sink={sinkLines.Length:N0} ref={refLines.Length:N0}");
                    Environment.ExitCode = 1;
                }
            }
        });
    }

    // ------------------------------------------------------------------
    // samples mode: prove non-zero samples flow to the host device
    // ------------------------------------------------------------------
    private static async Task<int> SamplesMode(string[] args)
    {
        double seconds = args.Length > 1 ? double.Parse(args[1]) : 5.0;

        await AssetStore.LoadAsync();
        using var sink = new OplSinkAdapter(realBackend: true);
        var stack = MusicStack.FromLoadedAssets(sink.PortWrite);
        stack.StartMusic();
        stack.Player.Pump(0);

        // Test-only probes into the copied (verbatim) Spice86 sources.
        var player = typeof(SoftwareMixer)
            .GetField("_audioPlayer", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.GetValue(sink.Mixer);
        var queuedProp = player?.GetType().GetProperty("QueuedSamples");
        var backend = player?.GetType()
            .GetField("_backend", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.GetValue(player);
        var stateProp = backend?.GetType().GetProperty("State");

        Console.WriteLine($"player={player?.GetType().Name ?? "<null>"} backend={backend?.GetType().Name ?? "<null>"}");
        if (queuedProp == null)
        {
            Console.Error.WriteLine("FAIL: no QueuedSamples probe (unexpected backend)");
            return 1;
        }

        var sw = Stopwatch.StartNew();
        // Drive the chain through the production clock (plan step 2B):
        // DemoClock emits PitTimerChain.Tick at the demo's true INT 8 rate
        // (1193182/5957 Hz) on its own thread; its telemetry is the tempo
        // gate's measurement.
        using var clock = new DemoClock(stack.Chain);
        clock.Start();
        int maxQueued = 0;
        long samplesObserved = 0;
        int probes = 0;
        float peakAmplitude = 0f;
        string lastState = "<n/a>";
        while (sw.Elapsed.TotalSeconds < seconds)
        {
            int queued = (int)queuedProp.GetValue(player);
            maxQueued = Math.Max(maxQueued, queued);
            samplesObserved += queued;
            probes++;
            if (stateProp != null) lastState = stateProp.GetValue(backend)?.ToString() ?? "<null>";

            // Non-invasive amplitude tap: the mixer's public channel list and
            // the channel's public AudioFrames buffer (torn reads are harmless
            // for an amplitude probe; this is a verification harness only).
            foreach (var channel in sink.Mixer.AllChannels)
            {
                int count = channel.AudioFrames.Count;
                for (int i = 0; i < count; i++)
                {
                    var frame = channel.AudioFrames[i];
                    peakAmplitude = Math.Max(peakAmplitude, Math.Max(Math.Abs(frame.Left), Math.Abs(frame.Right)));
                }
            }

            await Task.Delay(250);
        }

        clock.Stop();

        Console.WriteLine($"clock: {clock.TotalTicksEmitted:N0} ticks over {clock.RunningSeconds:F3}s running " +
                          $"=> {clock.AchievedTicksPerSecond:F2} Hz (target {DemoClock.TicksPerSecond:F3} Hz)");
        Console.WriteLine($"probes={probes} maxQueuedSamples={maxQueued:N0} peakAmplitude={peakAmplitude:F4} state={lastState}");

        bool flowing = maxQueued > 0 && peakAmplitude > 0f;
        Console.WriteLine(flowing
            ? $"SAMPLES FLOWING (peak queue {maxQueued:N0} frames, peak amplitude {peakAmplitude:F4}; backend state {lastState})"
            : "FAIL: no non-zero samples ever observed — audio pipeline dead");
        return flowing ? 0 : 1;
    }

    // ------------------------------------------------------------------
    // loop mode: headless 2C verification — is the 017E:0749 driver loop
    // actually walking its script store while the music plays?
    // ------------------------------------------------------------------
    private static async Task<int> LoopMode(string[] args)
    {
        double seconds = args.Length > 1 ? double.Parse(args[1]) : 15.0;

        await AssetStore.LoadAsync();
        using var runtime = new DemoRuntime();
        var sw = Stopwatch.StartNew();
        runtime.Start();

        int minIterations = int.MaxValue;
        int cursorMin = int.MaxValue;
        int cursorMax = int.MinValue;
        int maxCallbacks = 0;
        int maxTickWord1 = 0;
        var rowSeries = new List<int>();
        int musicStatusSamples = 0;
        float peakAmplitude = 0f;
        int probes = 0;
        long lastIterations = 0;
        int stallProbes = 0;

        while (sw.Elapsed.TotalSeconds < seconds)
        {
            await Task.Delay(250);
            probes++;

            long iterations = runtime.Iterations;
            if (iterations == lastIterations) stallProbes++;
            lastIterations = iterations;
            minIterations = Math.Min(minIterations, (int)iterations);

            int cursor = runtime.Loop.ScriptCursor;
            cursorMin = Math.Min(cursorMin, cursor);
            cursorMax = Math.Max(cursorMax, cursor);
            maxTickWord1 = Math.Max(maxTickWord1, runtime.Chain.MusicValue1);
            rowSeries.Add(runtime.Chain.MusicValue1);
            maxCallbacks = Math.Max(maxCallbacks, runtime.Scheduler.CallbackCount);
            if (runtime.Chain.MusicStatus >= 0x80) musicStatusSamples++;

            foreach (var channel in runtime.OwnedSink!.Mixer.AllChannels)
            {
                int count = channel.AudioFrames.Count;
                for (int i = 0; i < count; i++)
                {
                    var frame = channel.AudioFrames[i];
                    peakAmplitude = Math.Max(peakAmplitude, Math.Max(Math.Abs(frame.Left), Math.Abs(frame.Right)));
                }
            }
        }

        long finalIterations = runtime.Iterations;
        Console.WriteLine($"      stall phase: {runtime.Loop.Phase}");
        runtime.Stop();

        Console.WriteLine($"loop: {finalIterations:N0} iterations over {sw.Elapsed.TotalSeconds:F1}s " +
                          $"({finalIterations / Math.Max(sw.Elapsed.TotalSeconds, 1e-9):F1}/s; stall probes {stallProbes})");
        Console.WriteLine($"      script cursor range [{cursorMin}..{cursorMax}] (store has {ScriptStoreData.Words.Length} words), " +
                          $"scheduler callbacks max {maxCallbacks}, music busy in {musicStatusSamples}/{probes} probes");
        Console.WriteLine($"      clock: {runtime.Clock.TotalTicksEmitted:N0} ticks => {runtime.Clock.AchievedTicksPerSecond:F2} Hz " +
                          $"(target {DemoClock.TicksPerSecond:F3} Hz); peakAmplitude={peakAmplitude:F4}");
        Console.WriteLine($"      music: recordedStatus=0x{runtime.Music.Control.RecordedStatus:X2} chainMusicStatus=0x{runtime.Chain.MusicStatus:X2} " +
                          $"playerStatus=0x{runtime.Music.Player.QueryStatus():X2} pumpEvent4Calls={runtime.PumpEvent4Calls} " +
                          $"tickWords=[{runtime.Chain.MusicValue1:X4}/{runtime.Chain.MusicValue2:X4}] maxRowWord={maxTickWord1} series=[{string.Join(",", rowSeries)}]");
        foreach (var (word, count) in runtime.UnhandledSceneWords.OrderBy(kv => kv.Key))
        {
            Console.WriteLine($"      W1 0x{word:X4} x{count}");
        }
        foreach (var (word, count) in runtime.Scenes.W1WordHistogram.OrderBy(kv => kv.Key))
        {
            Console.WriteLine($"      W1word 0x{word:X4} x{count}");
        }
        foreach (var (seam, count) in runtime.SeamHistogram().OrderBy(kv => kv.Key))
        {
            Console.WriteLine($"      seam {seam} x{count}");
        }
        foreach (var (name, count) in runtime.Scenes.FamilyCalls.OrderBy(kv => kv.Key))
        {
            Console.WriteLine($"      family {name} x{count}");
        }
        Console.WriteLine($"      heap: growEscalations={runtime.Heap.EscalationsFromGrow:N0} compactZeroEscalations={runtime.Heap.EscalationsFromCompactZero:N0} " +
                          $"compactCalls={runtime.Heap.CompactHeapCalls:N0} ensureCalls={runtime.Heap.EnsureHeapSpaceCompacts:N0} " +
                          $"tableAoccupied={runtime.Heap.TableAOccupancy()}/61 spinState: {runtime.Heap.SpinState}");
        Console.WriteLine($"      fetch: calls={runtime.Scenes.FetchSetElementCalls:N0} earlyRet={runtime.Scenes.FetchEarlyRet:N0} swapPath={runtime.Scenes.FetchSwapPath:N0} tableAWrites={runtime.Scenes.TableAWrites:N0} " +
                          $"writes=[{string.Join(" ", runtime.Scenes.LastTableAWrites.Take(8).Select(x => $"Si=0x{x.Si:X4}(D=0x{x.Di:X4},ES=0x{x.Es:X4})"))}]");
        foreach (var line in runtime.Heap.HeapTrace)
        {
            Console.WriteLine($"      trace: {line}");
        }
        Console.WriteLine($"      rleSrc diag: {DuneRepro.Engine.Video.VideoFarBridge.RleSrcDiag.Count} entries");
        foreach (var line in DuneRepro.Engine.Video.VideoFarBridge.RleSrcDiag.Take(24))
        {
            Console.WriteLine($"      rleSrc: {line}");
        }
        foreach (var (name, count) in AssetStore.OpenRawRequests.OrderBy(kv => kv.Key))
        {
            Console.WriteLine($"      open {name} x{count}");
        }
        Console.WriteLine($"      seen element ids: {string.Join(" ", runtime.Scenes.SeenElementIds.Distinct().OrderBy(x => x).Select(x => "0x" + x.ToString("X2")))}");
        var (fbNonZero, fbFirst, fbLast, fbHash) = runtime.Video.FramebufferStats();
        Console.WriteLine($"      video: framebuffer nonZero={fbNonZero:N0}/{VgaScreen.FramebufferSize:N0} " +
                          $"first={fbFirst} last={fbLast} fnv1a={fbHash:X16}; farHandlerCalls={runtime.Video.HandlerCalls:N0}");

        bool progressing = finalIterations > 0 && cursorMax > cursorMin;
        bool audible = peakAmplitude > 0f;
        Console.WriteLine(progressing && audible
            ? $"LOOP WALKING + AUDIO FLOWING (iterations advancing, cursor travelled {cursorMax - cursorMin} words, peak amplitude {peakAmplitude:F4})"
            : $"FAIL: progressing={progressing} audible={audible}");
        return progressing && audible ? 0 : 1;
    }

    // ------------------------------------------------------------------
    // inputgate mode: the input-path half of the complete-demo-loop gate —
    // Esc resets the loop (017E:0750/07AF ConsumeEsc -> 07CD) and Ctrl+C
    // pins the pause gate (017E:B9E6 -> DS:0x54BA) which freezes the
    // engine-clock/music section of the INT 8 handler while the host clock
    // keeps running. Injects real scancodes through the INT 09 model.
    // ------------------------------------------------------------------
    private static async Task<int> InputGateMode(string[] args)
    {
        await AssetStore.LoadAsync();
        using var runtime = new DemoRuntime();
        runtime.Start();

        var failures = new List<string>();

        // -- phase A: baseline — engine clock advancing -----------------------
        await Task.Delay(3000);
        uint clockA = runtime.Chain.EngineClock;
        long ticksA = runtime.Clock.TotalTicksEmitted;
        await Task.Delay(2000);
        Console.WriteLine($"baseline: engineClock {clockA:N0} -> {runtime.Chain.EngineClock:N0} " +
                          $"(+{runtime.Chain.EngineClock - clockA:N0}); hostTicks +{runtime.Clock.TotalTicksEmitted - ticksA:N0}; iterations {runtime.Iterations:N0}");
        if (runtime.Chain.EngineClock <= clockA)
        {
            failures.Add("engine clock not advancing before Ctrl+C");
        }

        // -- phase B: Esc reset --------------------------------------------
        // Scancode 0x01 (Esc make) lands in the INT 09 last-key slot
        // (017E:B982). On real hardware the FIRST consumer is a pacing
        // loop's ActivityCheck (A88D -> A989): it sets the 0x552C latch,
        // returns CF=1, and the walk exits via the pacing-gate carry
        // (0773/0792/07C8) — usually before 0750/07AF ever see the key.
        // All five Esc-driven exits jump to 07CD, restarting the outer loop.
        var escSw = Stopwatch.StartNew();
        runtime.Keyboard.HandleScancode(0x01); // make
        runtime.Keyboard.HandleScancode(0x81); // break — real key press+release
        while (escSw.Elapsed.TotalSeconds < 90 && runtime.Loop.EscResets == 0)
        {
            await Task.Delay(250);
        }
        int escResets = runtime.Loop.EscResets;
        Console.WriteLine($"esc: injected scancode 0x01 -> EscResets={escResets} after {escSw.Elapsed.TotalSeconds:F1}s; loop still walking (iterations {runtime.Iterations:N0})");
        if (escResets == 0)
        {
            failures.Add("Esc scancode never consumed (EscResets stayed 0 for 90s)");
        }

        // -- phase C: Ctrl+C pause gate -------------------------------------
        // Left Ctrl (0x1D) then 'C' (0x2E): the 017E:B9B2 gate needs Left
        // Ctrl held; the 017E:B9DF guard means only the first press ever
        // increments DS:0x54BA, so a second press is a no-op.
        runtime.Keyboard.HandleScancode(0x1D);
        runtime.Keyboard.HandleScancode(0x2E);
        runtime.Keyboard.HandleScancode(0x2E); // must NOT raise the gate again
        if (runtime.Chain.PauseGate != 1)
        {
            failures.Add($"PauseGate={runtime.Chain.PauseGate} after Ctrl+C (expected 1)");
        }
        await Task.Delay(1000); // let the gate take effect mid-burst
        uint clockC = runtime.Chain.EngineClock;
        long ticksC = runtime.Clock.TotalTicksEmitted;
        ushort rowC = runtime.Chain.MusicValue1;
        await Task.Delay(3000);
        bool engineFrozen = runtime.Chain.EngineClock == clockC;
        bool hostClockAlive = runtime.Clock.TotalTicksEmitted > ticksC;
        bool musicFrozen = runtime.Chain.MusicValue1 == rowC;
        Console.WriteLine($"ctrl-c: PauseGate={runtime.Chain.PauseGate}; engineClock frozen={engineFrozen} " +
                          $"({clockC:N0} == {runtime.Chain.EngineClock:N0}); host clock alive={hostClockAlive} " +
                          $"(+{runtime.Clock.TotalTicksEmitted - ticksC:N0} ticks in 3s); music row frozen={musicFrozen} (0x{rowC:X4})");
        if (!engineFrozen)
        {
            failures.Add("engine clock kept advancing behind the pause gate");
        }
        if (!hostClockAlive)
        {
            failures.Add("host DemoClock stopped emitting (gate must not stop the INT 8 source)");
        }
        if (!musicFrozen)
        {
            failures.Add("music row word kept advancing behind the pause gate");
        }

        runtime.Stop();
        if (failures.Count == 0)
        {
            Console.WriteLine("INPUT GATE PASS: Esc resets the loop; Ctrl+C freezes the engine clock (host clock keeps running)");
            return 0;
        }
        foreach (var failure in failures)
        {
            Console.WriteLine($"INPUT GATE FAIL: {failure}");
        }
        return 1;
    }

    // ------------------------------------------------------------------
    // vshot mode: dump the live Mode 13h framebuffer as a PNG (2C video gate)
    // ------------------------------------------------------------------
    private static async Task<int> VShotMode(string[] args)
    {
        double seconds = args.Length > 1 ? double.Parse(args[1]) : 130.0;
        string outPath = args.Length > 2 ? args[2] : "framebuffer.png";

        await AssetStore.LoadAsync();
        using var runtime = new DemoRuntime();
        runtime.Start();
        await Task.Delay(TimeSpan.FromSeconds(seconds));
        long iterations = runtime.Iterations;
        var (fbNonZero, fbFirst, fbLast, fbHash) = runtime.Video.FramebufferStats();
        runtime.Stop();

        // The presenter applies the demo's DAC palette (6-bit -> 8-bit) —
        // the same conversion the Avalonia WriteableBitmap path uses.
        var presenter = new FramePresenter(runtime.Video.Screen);
        presenter.Render();
        PngDump.WriteRgb24(outPath, presenter.BgraArray, VgaScreen.Width, VgaScreen.Height, presenter.Stride);

        Console.WriteLine($"vshot: {iterations:N0} iterations over {seconds:F0}s; framebuffer nonZero={fbNonZero:N0}/{VgaScreen.FramebufferSize:N0} first={fbFirst} last={fbLast} fnv1a={fbHash:X16}; farHandlerCalls={runtime.Video.HandlerCalls:N0}");
        Console.WriteLine($"       PNG written: {Path.GetFullPath(outPath)} ({new FileInfo(outPath).Length:N0} bytes, {VgaScreen.Width}x{VgaScreen.Height})");
        return 0;
    }

    private static int RunAsync(Func<Task> body)
    {
        try
        {
            body().GetAwaiter().GetResult();
            return Environment.ExitCode;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"FAIL: {ex}");
            return 1;
        }
    }
}