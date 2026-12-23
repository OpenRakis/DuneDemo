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

    /// <summary>The OPL sink this runtime created (null when one was injected).</summary>
    public OplSinkAdapter? OwnedSink { get; }

    private Thread? _loopThread;
    private volatile bool _stopRequested;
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

    /// <param name="oplPortWrite">Injected OPL port-write sink; when null the
    /// runtime creates its own real-backend <see cref="OplSinkAdapter"/>.</param>
    /// <param name="options">Initial option word (DS:0x3EBF). Default: the
    /// original DUNE.BAT command line ("FRA VGA ADL EMS 386") parsed through
    /// the faithful 017E:B0A5 model — oracle-verified live value 0x4103.</param>
    public DemoRuntime(Action<int, int>? oplPortWrite = null, DemoOptions? options = null)
    {
        OwnedSink = oplPortWrite is null ? new OplSinkAdapter(realBackend: true) : null;
        ushort optionsWord = options.HasValue ? (ushort)options.Value : OptionFlags.ParseCommandLine("FRA VGA ADL EMS 386"u8);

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
        Loop.SceneHandlerHook = DispatchSceneHandler;
        Clock = new DemoClock(Chain);

        // The pacing loops' clock spin (017E:A97A/A900): the target waits for
        // the next INT 8 tick to change the engine clock word. DemoClock's
        // thread provides that; the managed spin yields the processor and,
        // after 2 s, proceeds anyway (the documented deviation TimingCore
        // documents for a stalled clock — the demo keeps running instead of
        // hanging).
        Timing.ClockWaitHook = WaitForEngineClock;
    }

    /// <summary>Start the demo: music, INT 8 clock, main-loop thread.</summary>
    public void Start()
    {
        Music.StartMusic();            // 209E:02A8 veneer
        Clock.Start();                 // INT 8 @ 1193182/5957 Hz
        _stopRequested = false;
        _loopThread = new Thread(LoopThread) { IsBackground = true, Name = "DemoMainLoop" };
        _loopThread.Start();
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

    private void WaitForEngineClock(ushort observed)
    {
        long deadline = Stopwatch.GetTimestamp() + Stopwatch.Frequency * 2;
        while (Chain.EngineClockLow == observed)
        {
            Thread.SpinWait(64);
            Thread.Yield();
            if (Stopwatch.GetTimestamp() - deadline > 0)
            {
                return; // proceed anyway (documented deviation)
            }
        }
    }

    // W1 dispatch (077F fetch → 0782 `mov BP,AX; call 93F9`): the target
    // calls the CS-relative address carried in the W1 script word. Each word
    // is a real 017E code address; ported ones dispatch here, unported ones
    // are counted for the scene tranche.
    private void DispatchSceneHandler(ushort w1)
    {
        switch (w1)
        {
            case 0x084F:
                // 017E:084F — the demo's music-start trigger. Its first action
                // is `call 83C7` (MusicControl.PumpEvent4): MusicBridge +
                // StatusPump(4) → IsSoundMuted probe → far call [44B8] →
                // 209E:02C8 Pump: player status = 0x80, voices relocated &
                // restarted, sequencer advanced. The walk reaches 0x084F as the
                // W1 word of pass 3 (~first seconds of the loop). The tail of
                // 084F (BX+=7, call 940F, SI=0x14C2, tail call 0858) is scene
                // glue owned by the scene tranche.
                Interlocked.Increment(ref _pumpEvent4Calls);
                Music.Control.PumpEvent4();
                break;
            default:
                // Unported scene-handler family (940F/94A7/9580/9594/A590/
                // 0858/082A/0847/0861/086D/08BE/0913/09BA/09D2/0A4C/0A66...):
                // counted, not dispatched, until the scene tranche ports them.
                lock (_unhandledSceneWords)
                {
                    _unhandledSceneWords[w1] = _unhandledSceneWords.TryGetValue(w1, out int n) ? n + 1 : 1;
                }
                break;
        }
    }
}