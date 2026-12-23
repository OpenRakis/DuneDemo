// Music-stack smoke harness: proves the wiring composes and runs without
// throwing — asset load -> MusicStack.FromLoadedAssets -> InstallMusic ->
// PitTimerChain ticks (NOS gate open) -> 017E-side glue entry points.
//
// Usage: dotnet run --project wasm\tools\musicsmoke -c Release
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DuneRepro.Engine.Music;
using DuneRepro.Engine.Resources;

internal static class Program
{
    private static async Task Main()
    {
        await AssetStore.LoadAsync();
        Console.WriteLine($"assets: raw={AssetStore.Raw.Count} decoded={AssetStore.Decoded.Count}");
        Console.WriteLine($"DUNEADL decoded={AssetStore.Decoded["DUNEADL"].Length:N0} bytes, " +
                          $"WORMINTR decoded={AssetStore.Decoded["WORMINTR"].Length:N0} bytes");

        var writes = new List<(int Port, int Value)>();
        var stack = MusicStack.FromLoadedAssets((port, value) => writes.Add((port, value)));
        stack.StartMusic(); // 209E:02A8 veneer: OPL init + QueryStatus
        Console.WriteLine($"after InstallMusic: playerStatus={stack.PlayerStatus:X2} oplWrites={writes.Count}");
        foreach (var (port, value) in writes)
            Console.WriteLine($"  OUT {port:X3} <- {value:X2}");

        // Drive the INT 08 chain: NOS gate is open (options default = none),
        // so every tick calls the player's 035C through MusicControl.
        const int ticks = 20000;
        for (int i = 0; i < ticks; i++)
            stack.Chain.Tick();
        Console.WriteLine($"after {ticks:N0} ticks: musicStatus={stack.Chain.MusicStatus:X2} " +
                          $"v1={stack.Chain.MusicValue1} v2={stack.Chain.MusicValue2} " +
                          $"engineClock={stack.Chain.EngineClockLow:X4}:{stack.Chain.EngineClockHigh:X4} oplWrites={writes.Count}");

        // Exercise every public 017E-side glue entry point once.
        stack.Control.StatusPump(0);
        stack.Control.PumpEvent4();
        stack.Control.Watchdog();
        stack.Control.EnsureMusicBuffer();
        stack.Control.AdvanceRng1();
        byte bridge = stack.Control.MusicBridge();
        Console.WriteLine($"glue exercised: bridge={bridge:X2} prevEvent={stack.Control.PreviousMusicEvent:X2} " +
                          $"recorded={stack.Control.RecordedStatus:X2} modeFlag={stack.Control.ModeFlag} " +
                          $"muted={stack.Control.IsSoundMuted()} musicBuffer={(stack.Control.MusicBuffer?.Length ?? -1):N0} " +
                          $"oplWrites={writes.Count}");

        // Pump the player directly (modeBit is permanently 0 in the target):
        // status -> 0x80, voices restarted; then tick again and watch the
        // sequencer actually advance (countdowns drain, rows move).
        byte pumped = stack.Player.Pump(0);
        Console.WriteLine($"Player.Pump(0) -> {pumped:X2}; playerStatus={stack.PlayerStatus:X2}");
        for (int i = 0; i < ticks; i++)
            stack.Chain.Tick();
        Console.WriteLine($"after post-pump {ticks:N0} ticks: musicStatus={stack.Chain.MusicStatus:X2} " +
                          $"v1={stack.Chain.MusicValue1} v2={stack.Chain.MusicValue2} oplWrites={writes.Count}");

        Console.WriteLine("SMOKE OK");
    }
}