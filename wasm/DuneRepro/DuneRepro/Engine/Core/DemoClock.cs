// DemoClock — the host-side real-time driver for the demo's PIT heartbeat
// (plan step 2B).
//
// What the target does, and what this replaces:
//   * The demo programs PIT channel 0 for mode 3, divisor 5957 (017E:B272),
//     so the 8253 raises INT 8 at 1193182/5957 Hz ~= 200.299 Hz; the demo's
//     own INT 8 handler (017E:B8DF, modelled by PitTimerChain.Tick) consumes
//     every interrupt. The physical PIT is the clock; DemoClock IS the clock
//     for the port: a dedicated host thread emits Chain.Tick() at the same
//     average rate.
//   * Tempo is exact by construction, not by calibration: each wake emits
//     floor(elapsed_real_seconds * TicksPerSecond) - emitted ticks, so the
//     long-run rate equals the target's 200.299... Hz regardless of sleep
//     granularity; Sleep jitter only changes burst size, never the rate.
//   * Batched catch-up with a burst cap (MaxBurstPerWake, default one 60 Hz
//     frame): if the host stalls (debugger, GC pause, busy system), the
//     backlog is capped and the excess elapsed time is DISCARDED (the anchor
//     re-base) — the engine clock falls behind wall time exactly like dropped
//     IRQs on an overloaded real machine, instead of bursting hundreds of
//     ticks at once. Normal-operation backlog is <= 1-2 ticks per wake
//     (Windows: timeBeginPeriod(1) makes Sleep(1) ~1 ms), so the cap never
//     engages and no time is ever discarded.
//   * Pause()/Resume() is a HOST-side pause (window hidden, app deactivated):
//     it stops tick emission entirely and excludes the paused interval from
//     the achieved-rate telemetry. It is NOT the target's pause gate: the
//     demo's Ctrl+C gate (DS:0x54BA, KeyboardHandler -> PitTimerChain) lives
//     inside PitTimerChain.Tick — while that gate is positive the INT 8
//     handler still fires at 200.3 Hz and still decrements the loop countdown
//     (DS:0x54B7), it only skips the engine-clock/beat/music section. Both
//     layers are modelled and independent, exactly as in the target.
//   * Threading: ticks run on a dedicated background thread; the OPL port
//     writes they induce reach Opl3Fm from that thread, the same producer/
//     consumer shape Spice86 itself uses (CPU thread writes ports, the audio
//     backend thread renders). The UI thread never ticks — it only renders
//     (step 2C).
//   * Deterministic mode for A/B tests: do not call Start(); drive
//     StepTicks(n) from the test instead — fixed tick counts, no wall clock
//     involved (this is what the oplsink/mcpcompare stream harnesses use,
//     directly against Chain.Tick).
using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace DuneRepro.Engine.Core;

/// <summary>
/// Emits <see cref="PitTimerChain.Tick"/> at the demo's true INT 8 rate
/// (1193182/5957 Hz ~= 200.299 Hz) from a dedicated host thread, with
/// batched catch-up, host-side pause/resume, and a deterministic
/// caller-driven mode.
/// </summary>
public sealed class DemoClock : IDisposable
{
    /// <summary>INT 8 rate: PIT channel 0 mode 3, divisor 5957 against the
    /// 1193182 Hz clock base — 200.299... Hz (017E:B272).</summary>
    public const double TicksPerSecond = PitTimerChain.TicksPerSecond;

    /// <summary>One 60 Hz frame worth of ticks — the default catch-up burst
    /// cap (<see cref="MaxBurstPerWake"/>).</summary>
    public const double TicksPerFrame60 = TicksPerSecond / 60.0;

    private readonly PitTimerChain _chain;
    private readonly System.Diagnostics.Stopwatch _stopwatch = new();
    private readonly object _lifecycleLock = new();

    private Thread? _thread;
    private volatile bool _threadRunning;
    private volatile bool _pauseRequested;
    // DuneRepro browser adaptation (plan step 3): browser-wasm is single-
    // threaded (Thread.Start throws PlatformNotSupportedException), so the clock
    // has no thread of its own there; the host drives Pump() from its UI timer.
    private volatile bool _browserPumpMode;

    // Accumulator state — touched only by the clock thread (realtime mode) or
    // the caller (deterministic mode), never concurrently with itself.
    private long _ticksEmitted;
    private double _anchorSeconds;     // stopwatch seconds at the last re-base
    private double _pausedSeconds;     // total host-paused time (telemetry)
    private double _pauseStartedAt;    // stopwatch seconds when Pause was called
    private double _frozenRunningSeconds; // RunningSeconds snapshot taken at Stop

    /// <summary>
    /// Maximum ticks emitted per clock-thread wake. Bounds the catch-up burst
    /// after a host stall: a backlog larger than this is capped and the excess
    /// elapsed time discarded (anchor re-base), mirroring dropped IRQs on an
    /// overloaded real machine. Default: one 60 Hz frame. Normal-operation
    /// backlog is <= 2 ticks per wake, so the cap never engages.
    /// </summary>
    public int MaxBurstPerWake { get; set; } = (int)Math.Ceiling(TicksPerFrame60);

    /// <summary>Total ticks emitted since <see cref="Start"/> (or since
    /// construction in deterministic mode).</summary>
    public long TotalTicksEmitted => Interlocked.Read(ref _ticksEmitted);

    /// <summary>True while the realtime thread is running.</summary>
    public bool IsRunning => _threadRunning;

    /// <summary>True while a host-side pause is in effect (emission stopped;
    /// the target's Ctrl+C gate is a separate layer inside PitTimerChain).</summary>
    public bool IsPaused => _pauseRequested;

    /// <summary>Wall seconds the clock has been emitting (excludes host-paused
    /// intervals). Frozen at <see cref="Stop"/> so callers can read the final
    /// telemetry after the clock is down.</summary>
    public double RunningSeconds
    {
        get
        {
            if (!_threadRunning)
            {
                return _frozenRunningSeconds;
            }
            double elapsed = _stopwatch.Elapsed.TotalSeconds;
            double paused = _pausedSeconds + (_pauseRequested ? elapsed - _pauseStartedAt : 0);
            return Math.Max(0, elapsed - paused);
        }
    }

    /// <summary>Achieved emission rate (ticks/second) over <see
    /// cref="RunningSeconds"/> — the tempo gate's measurement.</summary>
    public double AchievedTicksPerSecond
    {
        get
        {
            double seconds = RunningSeconds;
            return seconds > 0 ? TotalTicksEmitted / seconds : 0;
        }
    }

    public DemoClock(PitTimerChain chain)
    {
        _chain = chain ?? throw new ArgumentNullException(nameof(chain));
    }

    /// <summary>Start the dedicated realtime thread. Idempotent; resets the
    /// accumulator. Ticks begin immediately at ~<see cref="TicksPerSecond"/>
    /// Hz average.</summary>
    public void Start()
    {
        lock (_lifecycleLock)
        {
            if (_threadRunning)
            {
                return;
            }
            _stopwatch.Restart();
            _ticksEmitted = 0;
            _anchorSeconds = 0;
            _pausedSeconds = 0;
            _pauseStartedAt = 0;
            _frozenRunningSeconds = 0;
            _pauseRequested = false;
            _threadRunning = true;
            _browserPumpMode = OperatingSystem.IsBrowser();
            if (_browserPumpMode)
            {
                // Single-threaded host: no clock thread. The host drives Pump()
                // (-> PumpOnce) from a UI timer; tempo stays exact because
                // emission is an elapsed-time accumulator, not a sleep cadence.
                // The burst cap must not engage on foreground load: a busy UI
                // thread (real RLE decoding, GPU compositing) makes individual
                // timer wakes take tens of ms, and the desktop default cap
                // (one 60 Hz frame = 4 ticks) would DISCARD every tick beyond
                // it, so the engine clock — and with it the music tempo — ran
                // far slower than wall time. Two seconds of ticks covers any
                // foreground gap; only background-tab throttling (>1 s gaps)
                // still discards, which is the intended dropped-IRQ semantics.
                MaxBurstPerWake = (int)Math.Ceiling(TicksPerSecond * 2.0);
                return;
            }
            _thread = new Thread(RunLoop)
            {
                IsBackground = true,
                Name = "DemoClock",
            };
            _thread.Start();
        }
    }

    /// <summary>DuneRepro browser adaptation (plan step 3): synchronous pump
    /// for the browser-wasm host. No-op on desktop (the dedicated thread drives
    /// the accumulator) and while stopped. PumpOnce is pure computation off the
    /// stopwatch, so the tempo model is identical to the threaded path.</summary>
    public void Pump()
    {
        if (_browserPumpMode && _threadRunning)
        {
            PumpOnce();
        }
    }

    /// <summary>Stop the realtime thread and join it. Idempotent.</summary>
    public void Stop()
    {
        Thread? thread;
        lock (_lifecycleLock)
        {
            if (!_threadRunning)
            {
                return;
            }
            _frozenRunningSeconds = RunningSeconds;
            _threadRunning = false;
            thread = _thread;
            _thread = null;
        }
        thread?.Join(TimeSpan.FromSeconds(2));
        _stopwatch.Stop();
    }

    /// <summary>Host-side pause: stop emitting ticks (the thread keeps
    /// running but skips emission; the paused interval is excluded from
    /// <see cref="RunningSeconds"/>).</summary>
    public void Pause()
    {
        if (!_threadRunning || _pauseRequested)
        {
            return;
        }
        _pauseRequested = true;
        _pauseStartedAt = _stopwatch.Elapsed.TotalSeconds;
    }

    /// <summary>Resume after <see cref="Pause"/>: re-base the accumulator so
    /// the paused interval is not retroactively emitted as a burst. The re-base
    /// keeps the cumulative emitted counter in sync with the time base
    /// (anchor = now - emitted/rate), so due stays 0 across the resume —
    /// rebasing to anchor = now would silence the clock for emitted/rate
    /// seconds (see the PumpOnce re-base comment).</summary>
    public void Resume()
    {
        if (!_threadRunning || !_pauseRequested)
        {
            return;
        }
        _pausedSeconds += _stopwatch.Elapsed.TotalSeconds - _pauseStartedAt;
        _pauseRequested = false;
        _anchorSeconds = _stopwatch.Elapsed.TotalSeconds
            - Volatile.Read(ref _ticksEmitted) / TicksPerSecond;
    }

    /// <summary>
    /// Deterministic mode driver: emit exactly <paramref name="count"/> ticks
    /// synchronously on the calling thread — fixed tick counts for A/B tests
    /// against the Step 1 harnesses. Throws while the realtime thread is
    /// running (the two drivers must not interleave).
    /// </summary>
    public void StepTicks(long count)
    {
        if (_threadRunning)
        {
            throw new InvalidOperationException(
                "StepTicks is the deterministic-mode driver; Stop() the realtime clock first.");
        }
        for (long i = 0; i < count; i++)
        {
            _chain.Tick();
        }
        Interlocked.Add(ref _ticksEmitted, count);
    }

    public void Dispose() => Stop();

    // ------------------------------------------------------------------
    // Realtime thread
    // ------------------------------------------------------------------

    private void RunLoop()
    {
        bool timerPeriodRaised = RaiseTimerPeriod();
        try
        {
            while (_threadRunning)
            {
                Thread.Sleep(1);
                PumpOnce();
            }
        }
        finally
        {
            if (timerPeriodRaised)
            {
                LowerTimerPeriod();
            }
        }
    }

    /// <summary>One accumulator pass: emit every whole tick that has come due
    /// since the last re-base, capped at <see cref="MaxBurstPerWake"/>; a
    /// backlog above the cap is discarded (anchor re-base) so a host stall can
    /// never burst.</summary>
    private void PumpOnce()
    {
        if (_pauseRequested)
        {
            return;
        }

        double now = _stopwatch.Elapsed.TotalSeconds;
        double dueTotal = (now - _anchorSeconds) * TicksPerSecond;
        long due = (long)dueTotal - Volatile.Read(ref _ticksEmitted);
        if (due <= 0)
        {
            return;
        }

        int cap = MaxBurstPerWake;
        long emit = due > cap ? cap : due;
        for (long i = 0; i < emit; i++)
        {
            _chain.Tick();
        }
        Interlocked.Add(ref _ticksEmitted, emit);

        if (due > cap)
        {
            // Host stalled: discard the excess elapsed time (the engine clock
            // falls behind wall time, as dropped IRQs would on real hardware).
            // Re-anchor so the cumulative emitted counter and the time base stay
            // in sync: anchor = now - emitted/rate keeps due == 0 right after
            // the re-base. (Rebasing to anchor = now instead would reset
            // dueTotal to 0 while _ticksEmitted stays cumulative, silencing the
            // clock for emitted/rate seconds — a stall that GROWS with every
            // re-base. That was the browser "freeze at cursor 27".)
            _anchorSeconds = _stopwatch.Elapsed.TotalSeconds
                - Volatile.Read(ref _ticksEmitted) / TicksPerSecond;
        }
    }

    // ------------------------------------------------------------------
    // Sleep granularity: Windows timeBeginPeriod(1) makes Sleep(1) ~1 ms so
    // the per-wake backlog stays <= 1-2 ticks and the burst cap never engages.
    // Best-effort: any failure just leaves the default ~15.6 ms granularity
    // (still tempo-exact long-run; burst size grows to ~3-4 ticks/wake).
    // ------------------------------------------------------------------

    private static bool RaiseTimerPeriod()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return false;
        }
        try
        {
            return timeBeginPeriod(1) == 0;
        }
        catch (DllNotFoundException)
        {
            return false;
        }
        catch (EntryPointNotFoundException)
        {
            return false;
        }
    }

    private static void LowerTimerPeriod()
    {
        try
        {
            timeEndPeriod(1);
        }
        catch (Exception)
        {
            // Best-effort teardown; the period expires with the process anyway.
        }
    }

    [DllImport("winmm.dll", SetLastError = true)]
    private static extern uint timeBeginPeriod(uint uMilliseconds);

    [DllImport("winmm.dll", SetLastError = true)]
    private static extern uint timeEndPeriod(uint uMilliseconds);
}