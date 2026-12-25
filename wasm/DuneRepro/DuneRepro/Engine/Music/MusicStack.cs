// MusicStack — composition root for the demo's music subsystem.
//
// Ties together the two ported halves of the target's music architecture:
//
//   * Engine.Core.MusicControl  — the 017E-side glue (MusicBridge 8499,
//     StatusPump 842D, Restart 8472, Watchdog 8382, PumpEvent4 83C7,
//     IsSoundMuted 84A8) plus its PitTimerChain tick transport.
//   * Engine.Music.AdlibModulePlayer — the 209E-side OPL2 module player,
//     whose code image IS the decoded DUNEADL.SQZ asset (verified
//     byte-exact: the demo exe does not contain the 209E code; the demo
//     decodes DUNEADL.SQZ at runtime, loads it into a memory segment and
//     executes it — overlay architecture).
//
// The two remaining 017E-side callees of MusicControl:
//   * MusicEventInterpreter (017E:BA15) — the 017E event interpreter.
//     BA15 is ported as HeapManager.LoadResourceEntry; DemoRuntime wires
//     this seam to it. The heap-state seed (gate [54B6]=0x00, oracle write-
//     BP verified) keeps every demo id (0x02..0x44) on the target's CF=0 ->
//     BB58 file-open path, so the wired one-shot loads real content instead
//     of stalling the walk gate (see MusicControl's seam doc).
//   * BufferAllocator (017E:BA52) — MusicControl defaults to a zeroed array.
//     BA52 is ported as HeapManager.PublishHeapTop; the seam stays null
//     because neither 845D nor BA52 is ever called in the live demo (the
//     music buffer arrives via the EMS manager; oracle-verified).
//
// The OPL chip itself (DuneRepro.Audio's Opl3Fm) needs the full audio-backend
// stack (AudioRuntimeOptions/SoftwareMixer/emulated clock/port dispatcher),
// which is deferred; until then the OPL sink is the injected `oplPortWrite`
// Action (null = discard/silent). Wire it to a real OPL3Fm.WriteRegister when
// the audio backend lands.
//
// Nothing instantiates MusicStack yet: the demo runtime composition root is
// part of the deferred "full demo" work. This class is the seam it will use.

using System;
using DuneRepro.Engine.Core;
using DuneRepro.Engine.Resources;

namespace DuneRepro.Engine.Music;

/// <summary>
/// Owns and wires the music subsystem: PIT timer chain, demo RNG, the
/// 017E-side MusicControl glue, and the 209E-side AdLib module player.
/// </summary>
public sealed class MusicStack
{
    /// <summary>The INT 08 music tick chain (Pit/IRQ timer model).</summary>
    public PitTimerChain Chain { get; }

    /// <summary>The demo's LCG (music event RNG; AdvanceRng1 835B).</summary>
    public DemoRandom Random { get; }

    /// <summary>The 017E-side glue (DS:0x5FE0-page state).</summary>
    public MusicControl Control { get; }

    /// <summary>The 209E-side OPL2 module player.</summary>
    public AdlibModulePlayer Player { get; }

    /// <param name="duneAdlImage">Decoded DUNEADL.SQZ (the 209E player
    /// segment image, 2065 bytes; index = segment offset - 0x100).</param>
    /// <param name="moduleImage">Decoded WORMINTR.SQZ (the AdLib module
    /// data, 25,956 bytes).</param>
    /// <param name="oplPortWrite">OPL port-write sink, invoked as
    /// (port, value) with ports 0x388/0x389. Null = discard (silent).</param>
    public MusicStack(byte[] duneAdlImage, byte[] moduleImage, Action<int, int>? oplPortWrite = null)
    {
        Chain = new PitTimerChain();
        Random = new DemoRandom();
        Control = new MusicControl(Chain, Random);
        Player = new AdlibModulePlayer(duneAdlImage, moduleImage);

        Player.OplPortWrite = oplPortWrite;

        // Fixed target wiring (see MusicControl's ctor comment): the INT 08
        // handler calls 209E:035C every tick; MusicControl already routed
        // Chain.MusicTickHook -> its MusicTick -> PlayerTick. Complete the
        // remaining player hooks:
        //   017E:842D StatusPump queries/pumps the player status byte
        //   (DS:0x5FE2 modeBit is permanently 0 — graph-proven no writers).
        Control.PlayerStatusQuery = Player.QueryStatus;
        Control.PlayerStatusPumpHook = Player.Pump;
        Control.PlayerTick = Player.Tick;

        // Control.MusicEventInterpreter (017E:BA15) and
        // Control.BufferAllocator (017E:BA52) are intentionally left null
        // until the 017E-side interpreter/buffer manager are ported.
    }

    /// <summary>Convenience factory: builds the stack from the loaded
    /// DUNEADL/WORMINTR assets. Call after <see cref="AssetStore.LoadAsync"/>
    /// has completed.</summary>
    /// <param name="oplPortWrite">OPL port-write sink (null = silent).</param>
    public static MusicStack FromLoadedAssets(Action<int, int>? oplPortWrite = null)
    {
        var decoded = AssetStore.Decoded;
        if (!decoded.TryGetValue("DUNEADL", out var duneAdl) ||
            !decoded.TryGetValue("WORMINTR", out var module))
        {
            throw new InvalidOperationException(
                "MusicStack.FromLoadedAssets: DUNEADL/WORMINTR assets are not loaded; " +
                "await AssetStore.LoadAsync() first.");
        }

        return new MusicStack(duneAdl, module, oplPortWrite);
    }

    /// <summary>The 209E:02A8 InstallMusic veneer (OPL register init
    /// 0x01&lt;-0x20, 0xBD&lt;-0x00, 0x08&lt;-0x40, then QueryStatus).
    /// The deferred demo runtime calls this once at startup.</summary>
    public void StartMusic() => Player.InstallMusic();

    /// <summary>DS:0x197-equivalent player status byte (ReadPlayerStatus),
    /// exposed for the C5 verification harness.</summary>
    public byte PlayerStatus => Player.ReadPlayerStatus();
}