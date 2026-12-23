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
// Usage: dotnet run --project wasm\tools\oplsink -c Release -- <mode> ...

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using DuneRepro.Engine.Audio;
using DuneRepro.Engine.Core;
using DuneRepro.Engine.Music;
using DuneRepro.Engine.Resources;
using Spice86.Core.Emulator.Devices.Sound;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("usage: oplsink stream <ticks> <outFile> [--dummy] [refFile]");
            Console.Error.WriteLine("       oplsink samples [seconds]");
            return 2;
        }
        switch (args[0])
        {
            case "stream": return StreamMode(args);
            case "samples": return await SamplesMode(args).ConfigureAwait(false);
            default:
                Console.Error.WriteLine($"unknown mode '{args[0]}'");
                return 2;
        }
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