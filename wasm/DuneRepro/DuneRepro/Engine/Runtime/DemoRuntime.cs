// Plan step 2C composition root: assembles the whole 017E engine and drives
// it the way the original does.
//
//   PitTimerChain (017E:B8DF, INT 8 model)   <- DemoClock thread @ 200.30 Hz
//   DemoRandom (B005/AFF2)                    (two LCG generators)
//   KeyboardHandler (B959/BA03, INT 9 model)   (input arrives via 2C wiring)
//   Scheduler/TimerWheel (A53F pump)            (scene-pump callbacks)
//   TimingCore (A88D activity + pacing gates)  (busy/idle wait loops)
//   MusicStack -> AdlibModulePlayer (209E)     (OPL3 sink audible)
//   MainLoop (0749-07D5 driver loop)           <- dedicated loop thread
//
// Threading: the loop thread runs MainLoop.RunIteration() back-to-back — the
// target's outer loop has no external timer; its pacing comes from the script
// words' busy/idle gates (TimingCore.PaceWhileMusicBusy/Idle), which spin
// waiting for the engine clock word to advance, i.e. for DemoClock's INT 8
// ticks. The UI thread never ticks (2C renders).
using System;
using System.Diagnostics;
using System.Threading;
using DuneRepro.Engine.Audio;
using DuneRepro.Engine.Core;
using DuneRepro.Engine.Music;
using DuneRepro.Engine.Resources;
using DuneRepro.Engine.Video;

namespace DuneRepro.Engine.Runtime;

/// <summary>
/// The demo's runtime: owns the engine object graph and the two production
/// threads (DemoClock + the 017E:0749 main-loop driver).
/// </summary>
public sealed class DemoRuntime : IDisposable
{
    public PitTimerChain Chain { get; }
    public KeyboardHandler Keyboard { get; }
    public DemoRandom Random { get; }
    public Scheduler Scheduler { get; }
    public TimingCore Timing { get; }
    public MusicStack Music { get; }
    public MainLoop Loop { get; }
    public DemoClock Clock { get; }

    /// <summary>The 017E scene system (94A7/950F/9580/9594 + the W1 family).
    /// Owns the DS=SS=0xD48 page model and the ES set-block page.</summary>
    public SceneSystem Scenes { get; }

    /// <summary>The SS far-table (0x44xx) -> native 1CFC video bridge. Owns
    /// the VgaScreen/CsGlobals the wired far handlers write through.</summary>
    public VideoFarBridge Video { get; }

    /// <summary>The 017E heap/RLE loader family (BA15..BBCE), reachable via
    /// <see cref="SceneSystem.Heap"/>. Dormant until the resource-loading
    /// tranche wires real scene/script data through it.</summary>
    public HeapManager Heap => Scenes.Heap;

    /// <summary>The OPL sink this runtime created (null when one was injected).</summary>
    public OplSinkAdapter? OwnedSink { get; }

    private Thread? _loopThread;
    private volatile bool _stopRequested;
    private long _browserClockWaits; // breadcrumb counter (browser branch only)
    private long _yieldTraces; // diagnostics: first N yield stack traces
    private long _walkSliceDeadline; // Stopwatch timestamp; set per RunIteration call by PumpLoop (browser only)
    private long _iterations; // DS-side analogue: completed 0749-loop iterations

    /// <summary>Completed iterations of the 017E:0749 driver loop.</summary>
    public long Iterations => Interlocked.Read(ref _iterations);

    private readonly System.Collections.Generic.Dictionary<ushort, int> _unhandledSceneWords = new();
    private long _pumpEvent4Calls;

    /// <summary>Times the walk dispatched W1=0x084F (music-start trigger).</summary>
    public long PumpEvent4Calls => Interlocked.Read(ref _pumpEvent4Calls);

    /// <summary>Count of each unported W1 scene-handler word seen so far
    /// (word → occurrences). Diagnostic surface for the 2C scene tranche.</summary>
    public System.Collections.Generic.IReadOnlyDictionary<ushort, int> UnhandledSceneWords
    {
        get { lock (_unhandledSceneWords) { return new System.Collections.Generic.Dictionary<ushort, int>(_unhandledSceneWords); } }
    }

    /// <summary>Merged seam histogram (scene-system + heap-manager unported-callee
    /// reports) for the 2C diagnostics: "name@addr" -> occurrences.</summary>
    public System.Collections.Generic.Dictionary<string, int> SeamHistogram()
    {
        var merged = new System.Collections.Generic.Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var (k, v) in Scenes.SeamCounts) merged[k] = v;
        foreach (var (k, v) in Heap.SeamCounts) merged[k] = v;
        return merged;
    }

    /// <param name="oplPortWrite">Injected OPL port-write sink; when null the
    /// runtime creates its own real-backend <see cref="OplSinkAdapter"/>.</param>
    /// <param name="options">Initial option word (DS:0x3EBF). Default: the
    /// no-EMS config ("FRA VGA ADL" — DUNE.BAT's line minus "EMS 386", per
    /// owner directive) parsed through the faithful 017E:B0A5 model. The
    /// original DUNE.BAT line ("FRA VGA ADL EMS 386") yields 0x4103; the
    /// no-EMS default yields 0x0100 (ADL only — VGA/FRA add no bits).</param>
    public DemoRuntime(Action<int, int>? oplPortWrite = null, DemoOptions? options = null)
    {
        OwnedSink = oplPortWrite is null ? new OplSinkAdapter(realBackend: true) : null;
        ushort optionsWord = options.HasValue ? (ushort)options.Value : OptionFlags.ParseCommandLine("FRA VGA ADL"u8);

        // The target has ONE DS page: the engine and the 209E player share a
        // single PitTimerChain (DS:0x5FE3 music status, 0x3EC0 options) and a
        // single LCG state (835B and B005 write the same words). MusicStack
        // owns both; this runtime adopts them rather than duplicating them.
        Music = MusicStack.FromLoadedAssets(oplPortWrite ?? OwnedSink!.PortWrite);
        Chain = Music.Chain;
        Chain.Options = (DemoOptions)optionsWord;
        Keyboard = new KeyboardHandler(Chain);
        Random = Music.Random;
        Scheduler = new Scheduler();
        Timing = new TimingCore(Chain, Keyboard, Scheduler, Random);
        Loop = new MainLoop(Chain, Timing, Scheduler, Music.Control, ScriptStoreData.Words);
        Scenes = new SceneSystem();
        Scenes.Random = Random;
        Scenes.Timing = Timing;
        Video = new VideoFarBridge(Scenes);
        // Scene-data seam (resource-loading tranche, plan line 136): the loader
        // family's int 21 AH=3D opens (BB58/BB8D -> HeapManager.Int21Open) are
        // served by AssetStore.OpenRaw. The faithful BA15 loader consumes raw
        // packed .SQZ bytes and expands the RLE itself (017E:BBCE), so OpenRaw
        // returns the compressed input, not the decoded set.
        Scenes.Heap.FileOpener = AssetStore.OpenRaw;
        // Resource-loading tranche (phase 1): both BA15 call sites now run the
        // real 017E:BA15 loader family instead of the bump stopgap / null seam.
        //   * FetchSetElement's 94E2 alloc path (HeapAllocateHook) — returns the
        //     live heap pair {cursor [54AC], heap-top [54AE]} the way the bump
        //     model shaped it, so the 94E5 caller sees the same state either way.
        //   * The music-event one-shot (8472 -> event+0x44 -> BA15).
        // Phase 2 (gate polarity fixed, seed [54B6]=0x00 per oracle write-BP
        // recon): every demo id (0x02..0x44) is >= the gate, so RleDispatch
        // takes CF=0 -> skips both the B55D and B47A seams and opens the real
        // file via BB58 -> Int21Open -> AssetStore.OpenRaw (compressed .SQZ),
        // which BBCE then RLE-expands into the heap. The B55D block manager is
        // dead code in the no-EMS config (gate 0x00); the seams stay wired for
        // fidelity. The oracle exec-BP capture confirms the 1:1 BB58↔BA15
        // alternation with lowercase directory names.
        Scenes.HeapAllocateHook = id =>
        {
            Heap.LoadResourceEntry(id);
            // The target's BA15 contract at 94E5: ES:DI = the RLE payload
            // header inside the heap buffer. LoadResourceEntry leaves exactly
            // that pair in the heap register file (ES = the [54AE]-derived
            // heap segment, DI = the BB58 read offset BBCE restores), so the
            // 94EF/9503 staging sees the true {W0, block segment} descriptor
            // the live target stages (oracle: [5FD7]=0x6A/0x144, ES alternating).
            // A/B 2026-12-28: HEAD form ((Ds.W(54AC),Ds.W(54AE))) stalls the
            // walk at W1 0x0AE8/cursor 134 vs 0x0CF2/cursor 194 with this — kept.
            return Heap.LastPayload;
        };
        Music.Control.MusicEventInterpreter = id => Heap.LoadResourceEntry((ushort)id);
        // The W1 084F path keeps its music-start trigger through the scene
        // system's PumpEvent4 seam hook (counted for the 2C diagnostics).
        Scenes.PumpEvent4Hook = () =>
        {
            Interlocked.Increment(ref _pumpEvent4Calls);
            Music.Control.PumpEvent4();
        };
        Scenes.SeamCalled += OnSceneSeam;
        Loop.SceneHandlerHook = DispatchSceneHandler;
        // W3 driver family (017E:944D/9439 + the 29F9 scene-change family):
        // MainLoop's W3 group invokes all three hooks; the scene-pump reschedule
        // hook gives the Region2 2C7E path a real scheduler route (gate
        // {low==4 && high<0x20} → period-12 ScenePumpRoutine callback).
        Loop.Handler944DHook = w3 => Scenes.DriverSequence944D(w3);
        Loop.Handler9439Hook = () => Scenes.DriverCall9439();
        Loop.ScenePumpHandler = _ => Scenes.ScenePump9418();
        Scenes.ScenePumpRescheduleHook = () => Scheduler.RescheduleScenePumpCallback(Loop.ScenePumpHandler);
        // 017E:A590 — every wheel registration site (086D→0x0896, 0A22/0B37→0x09F1,
        // 0C21→0x0C4F, 0CF2→0x0D5A) appends {period=BP, id=SI}; firing dispatches the
        // target's callback body (ported cases run; unported ids seam+count).
        Scenes.SchedulerRegisterHook = (id, period) => Scheduler.Add(period, id, _ => Scenes.DispatchSceneHandler(id));
        Scenes.SchedulerRemoveHook = id => Scheduler.RemoveById(id);
        // MainLoop 07AC `call 93E7` (scene-DS juggle) and 07CD ScratchClear
        // (`mov ES,[5FEE]; call far [4424]`) now run through the scene model.
        Loop.SceneDsSwapHook = Scenes.SceneDsJuggle;
        Loop.ScratchClearHook = Scenes.ScratchClearStaged;
        // MainLoop 0749 `mov AX,0x18; call far [4488]` (row-scale setter) and
        // 0755/077B `call far [44A8]` (scratch->display present): the far
        // targets are unproven; the natural native wirings are attached here.
        // The 64000-byte present (CopyFullScratchBuffer) lands with the
        // memory-model reconciliation tranche — see VideoFarBridge's header.
        Loop.SetRowScaleHook = ax => Blitter.SetRowScale(Video.Globals, ax);
        Loop.CopyScratchToDisplayHook = () => Blitter.CopyScratchToDisplay(Video.Globals);
        // MainLoop 07BC `clc; call near AX` (W4 dispatch): a direct near call —
        // no 93F9 DS juggle and no 5FEE staging (unlike the W1 path). The
        // target clears CF before every W4 call and every W4 body rets with
        // CF=0 (explicit clc, or 121C's bare ret inheriting it), so the jb at
        // 07BF never fires and the walk always continues.
        Loop.DispatchHandlerHook = w4 =>
        {
            Scenes.Carry = false; // 07BC: clc
            Scenes.DispatchW4Handler(w4);
            return Scenes.Carry;  // 07BF: jb — CF passes through the body's ret
        };
        Clock = new DemoClock(Chain);

        // The pacing loops' clock spin (017E:A97A/A900): the target waits for
        // the next INT 8 tick to change the engine clock word. DemoClock's
        // thread provides that; the managed spin yields the processor and,
        // after 2 s, proceeds anyway (the documented deviation TimingCore
        // documents for a stalled clock — the demo keeps running instead of
        // hanging).
        Timing.ClockWaitHook = WaitForEngineClock;

        // Scene-cascade clock hooks (SceneCascade.cs): the ported 3F8B/400E
        // bodies read the engine clock word directly, and the target's spin
        // waits (3F8B's countdown loop) yield through the same hook Timing uses.
        Scenes.EngineClockReader = () => Chain.EngineClockLow;
        Scenes.EngineClockWaitHook = WaitForEngineClock;
    }

    /// <summary>Start the demo: music, INT 8 clock, main-loop thread.</summary>
    public void Start()
    {
        Scenes.InitBootTables0F51();    // 017E:0F51 — boot table-init chain
        Music.StartMusic();            // 209E:02A8 veneer
        Clock.Start();                 // INT 8 @ 1193182/5957 Hz
        _stopRequested = false;
        if (OperatingSystem.IsBrowser())
        {
            // DuneRepro browser adaptation (plan step 3): browser-wasm is
            // single-threaded — Thread.Start throws PlatformNotSupportedException.
            // The host (BrowserPump) drives PumpLoop from a UI timer, and the
            // pacing gates advance the engine clock through WaitForEngineClock's
            // synchronous browser branch. Desktop keeps the dedicated thread.
            return;
        }
        _loopThread = new Thread(LoopThread) { IsBackground = true, Name = "DemoMainLoop" };
        _loopThread.Start();
    }

    /// <summary>DuneRepro browser adaptation (plan step 3): run the 017E:0749
    /// driver loop for a wall-clock budget on the calling thread. At least one
    /// iteration always runs. No-op on desktop (the dedicated LoopThread drives
    /// the loop there).</summary>
    public void PumpLoop(TimeSpan budget)
    {
        if (!OperatingSystem.IsBrowser())
        {
            return;
        }
        var sw = Stopwatch.StartNew();
        long n = 0;
        long yields = 0;
        while (!_stopRequested)
        {
            // Cooperative chunking (plan step 3): grant the walk a wall-clock
            // slice per RunIteration call. Exhausting it makes the pacing gates
            // throw WalkYieldException, unwinding to here; the walk resumes on
            // the next call from its saved phase (WalkScript / pacing loops).
            _walkSliceDeadline = Stopwatch.GetTimestamp() + (long)(Stopwatch.Frequency * budget.TotalMilliseconds / 1000.0);
            try
            {
                Loop.RunIteration();
            }
            catch (WalkYieldException yex)
            {
                // The walk is mid-pass (state saved in MainLoop/TimingCore).
                // Return to the JS event loop NOW — that is the whole point:
                // unwinding through this catch and back through the Avalonia
                // dispatcher timer gives the browser a rendering/input turn.
                _ = ++yields; // breadcrumb only
                if (++_yieldTraces <= 5) Console.Error.WriteLine($"[PumpLoop] yield #{_yieldTraces} phase={Loop.Phase} cursor={Loop.PhaseCursor}\n{yex.StackTrace}");
                return; // next DispatcherTimer tick resumes the walk
            }

            Interlocked.Increment(ref _iterations);
            if (++n % 65536 == 0) Console.Error.WriteLine($"[PumpLoop] heartbeat iterations={n} engineClock=0x{Chain.EngineClockLow:X4}");
            if (sw.Elapsed >= budget)
            {
                return;
            }
        }
    }

    /// <summary>Request a stop; blocks briefly for the loop thread to notice.</summary>
    public void Stop()
    {
        _stopRequested = true;
        try
        {
            _loopThread?.Join(TimeSpan.FromSeconds(10));
        }
        catch (ThreadStateException)
        {
            // not started — nothing to join
        }

        _loopThread = null;
        Clock.Stop();
    }

    public void Dispose()
    {
        Stop();
        OwnedSink?.Dispose();
    }

    // The 017E:0749 driver loop body: the target's outer loop never exits on
    // its own (Esc resets it, Ctrl+C kills the process), so this thread runs
    // RunIteration back-to-back until Stop is requested. Pacing is internal to
    // the walk (W0/W2/W5 script words); nothing here adds delay.
    private void LoopThread()
    {
        while (!_stopRequested)
        {
            Loop.RunIteration();
            Interlocked.Increment(ref _iterations);
        }
    }

    /// <summary>DuneRepro browser adaptation (plan step 3): invoked from the
    /// browser branch of <see cref="WaitForEngineClock"/> on every spin
    /// iteration. BrowserPump uses it to drive the audio mixer while the
    /// engine pacing gates spin, breaking the single-threaded deadlock
    /// (pacing waits for music tempo; music tempo advances only when the
    /// mixer pulls the OPL chip).</summary>
    public Action? BrowserWaitHook { get; set; }

    private void WaitForEngineClock(ushort observed)
    {
        if (OperatingSystem.IsBrowser())
        {
            // DuneRepro browser adaptation (plan step 3): single-threaded host —
            // nothing else advances the engine clock, so advance it synchronously
            // here. DemoClock.Pump is a pure elapsed-time accumulator pass, so
            // the tempo model is identical to the desktop thread; the pacing
            // gates still wait real time per clock word, keeping the demo's
            // cadence exact. The 2 s escape matches the desktop branch.
            //
            // BrowserWaitHook (set by BrowserPump) additionally drives the audio
            // mixer while this spin runs: the engine's pacing gates pace against
            // the MUSIC tempo words, which only advance when the mixer pulls the
            // OPL chip. On desktop the mixer thread provides that progress
            // concurrently; on the single-threaded browser host the spin would
            // otherwise deadlock (pacing waits for music, music needs mixer
            // pumps, mixer pumps need the event loop, the event loop needs this
            // spin to return).
            //
            // Cooperative chunking (plan step 3 starvation fix): when the wall
            // slice granted to this RunIteration call (see PumpLoop) is
            // exhausted, throw WalkYieldException — the walk's phase state and
            // the pacing loops' spin positions are saved, the UI thread is
            // released to render, and the next pump tick resumes mid-gate.
            _ = ++_browserClockWaits;
            while (Chain.EngineClockLow == observed)
            {
                Clock.Pump();
                BrowserWaitHook?.Invoke();
                if (Stopwatch.GetTimestamp() - _walkSliceDeadline > 0)
                {
                    throw new WalkYieldException(); // yield to the host UI thread
                }
            }
            return;
        }

        long deadline2 = Stopwatch.GetTimestamp() + Stopwatch.Frequency * 2;
        _ = ++_browserClockWaits;
        while (Chain.EngineClockLow == observed)
        {
            Thread.SpinWait(64);
            Thread.Yield();
            if (Stopwatch.GetTimestamp() - deadline2 > 0)
            {
                return; // proceed anyway (documented deviation)
            }
        }
    }

    // W1 dispatch (077F fetch → 0782 `mov BP,AX; call 93F9`): the target
    // calls the CS-relative address carried in the W1 script word. Each word
    // is a real 017E code address. The 2C scene-system port (SceneSystem.cs)
    // owns the whole W1 family (081B..09D4); unknown words surface through
    // the SeamCalled event and are counted in UnhandledSceneWords.
    private void DispatchSceneHandler(ushort w1) => Scenes.Dispatch93F9(w1);

    // Scene-system seams: W1 misses are mirrored into the public diagnostic
    // dictionary; the rest (BA15 heap, 950F scan, ...) are logged once each.
    private void OnSceneSeam(string name, ushort address)
    {
        if (name != "W1") return;
        lock (_unhandledSceneWords)
        {
            _unhandledSceneWords[address] = _unhandledSceneWords.TryGetValue(address, out int n) ? n + 1 : 1;
        }
    }
}