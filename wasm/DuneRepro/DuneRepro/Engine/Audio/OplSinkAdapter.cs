// OplSinkAdapter — bridge from the demo's OPL port writes to Opl3Fm and audio output.
//
// Composes the real audio backend stack so the demo's AdLib output is
// audible on the host:
//
//   MusicStack/AdlibModulePlayer  --(port, value)-->  PortWrite
//        -> shim IOPortDispatcher  ->  Opl3Fm.WriteByte
//            (0x388 latches the register address, 0x389 writes data —
//            exactly the target's `out 0x388,dx; out 0x389,al` pair)
//        -> Opl3Fm.AudioCallback (mixer thread pull) -> Nuked OPL3 chip
//        -> SoftwareMixer -> AudioPlayerFactory -> host audio backend
//            (Web Audio in browser, SDL/WASAPI on desktop).
//
// Chip model: OplMode.Opl3, per the settled decision — the SB PRO 2 real
// hardware carries the OPL3 (YMF262), the Spice86 CLI default is OplMode.Opl3
// (so the MCP oracle on port 3777 synthesizes with the same chip model, which
// keeps A/B sample comparison meaningful), and the other OPL modes are out of
// scope for this demo.
//
// The shims in DuneRepro.Audio\Compat\BoundaryShims.cs provide the boundary
// contracts this adapter fills with real behaviour:
//   * AudioRuntimeOptions — fixed: Opl3 / SB base 0x220 / no SB mixer.
//   * State — marker only; no CPU state exists in this project.
//   * RealTimeClock — System.Stopwatch-backed IEmulatedClock. Opl3Fm paces
//     chip rendering off ElapsedTimeMs, so this MUST be a real-time clock,
//     not a synthetic one: the chip advances at its fixed OplSampleRateHz
//     (49716) and SoundChannel resamples to the mixer rate (48000).
//   * IPauseHandler — no-op; the demo never pauses the audio device.
//   * IOPortDispatcher — routes our (0x388/0x389) writes to the chip.

using System;
using System.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Spice86.Audio.Filters;
using Spice86.Core.CLI.RuntimeOptions;
using Spice86.Core.Emulator.CPU;
using Spice86.Core.Emulator.Devices.Sound;
using Spice86.Core.Emulator.IOPorts;
using Spice86.Core.Emulator.VM;
using Spice86.Core.Emulator.VM.Clock;

namespace DuneRepro.Engine.Audio;

/// <summary>
/// Owns the real OPL3 chip + software mixer + host audio backend for the
/// desktop demo runtime. The only seam the rest of the engine needs is
/// <see cref="PortWrite"/>, the (port, value) sink handed to
/// <see cref="Engine.Music.MusicStack"/>'s <c>oplPortWrite</c> parameter.
/// </summary>
public sealed class OplSinkAdapter : IDisposable
{
    private readonly SoftwareMixer _mixer;
    private readonly Opl3Fm _chip;
    private readonly IOPortDispatcher _dispatcher;
    private readonly RealTimeClock _clock;

    /// <param name="realBackend">
    /// true  — <see cref="AudioEngine.CrossPlatform"/> (Web Audio in browser,
    ///         SDL/WASAPI on desktop): audible output.
    /// false — <see cref="AudioEngine.Dummy"/>: silent, used by headless
    ///         verification harnesses that only need the write stream.
    /// </param>
    public OplSinkAdapter(bool realBackend = true)
    {
        var options = new AudioRuntimeOptions {
            OplMode = OplMode.Opl3,   // settled: SB PRO 2 hardware + Spice86 default
            SbBase = 0x220,            // standard SB base; inert — only 0x388/0x389 are written
            SbMixer = false,           // no AdLib Gold / SB mixer path in this demo
        };

        _clock = new RealTimeClock();
        _mixer = new SoftwareMixer(
            realBackend ? AudioEngine.CrossPlatform : AudioEngine.Dummy,
            new NoopPauseHandler());
        _dispatcher = new IOPortDispatcher();
        _chip = new Opl3Fm(
            options,
            _mixer,
            new State(),               // marker shim; the chip never reads it
            _clock,
            _dispatcher,
            failOnUnhandledPort: false,
            NullLogger.Instance);

        // The MusicStack seam: (port, value) with ports 0x388/0x389.
        PortWrite = (port, value) => _dispatcher.WriteByte((ushort)port, (byte)value);
    }

    /// <summary>OPL port-write sink for <c>MusicStack</c>'s
    /// <c>oplPortWrite</c> parameter: invoked as (port, value).</summary>
    public Action<int, int> PortWrite { get; }

    /// <summary>The chip model (diagnostics: RegisterCache exposes the
    /// last-written values per register).</summary>
    public Opl3Fm Chip => _chip;

    /// <summary>The mixer (diagnostics: AllChannels).</summary>
    public SoftwareMixer Mixer => _mixer;

    public void Dispose()
    {
        _chip.Dispose();
        _mixer.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>No-op pause handler shim (the demo never pauses the device).</summary>
    private sealed class NoopPauseHandler : IPauseHandler
    {
        public event Action? Pausing { add { } remove { } }
        public event Action? Resumed { add { } remove { } }
    }

    /// <summary>Real-time clock shim: Opl3Fm paces chip rendering off
    /// ElapsedTimeMs, so both members report true wall-clock milliseconds
    /// since construction.</summary>
    private sealed class RealTimeClock : IEmulatedClock
    {
        private readonly Stopwatch _stopwatch = Stopwatch.StartNew();

        public double ElapsedTimeMs => _stopwatch.Elapsed.TotalMilliseconds;

        public double ElapsedTimeMsWithoutJitter => _stopwatch.Elapsed.TotalMilliseconds;
    }
}