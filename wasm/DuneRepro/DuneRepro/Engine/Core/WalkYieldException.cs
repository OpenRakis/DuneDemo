namespace DuneRepro.Engine.Core;

using System;

/// <summary>
/// Cooperative-chunking signal for the single-threaded browser-wasm host
/// (plan step 3). The demo's pacing gates (017E:A92D/A924) consume real
/// time — one music pattern (~173 s) per script pass cycle — and on the
/// browser that whole span would run inside one UI-timer callback, starving
/// rendering, input, and the JS event loop. Instead, the browser branch of
/// DemoRuntime.WaitForEngineClock throws this exception once the per-iteration
/// wall-clock slice is exhausted; MainLoop/TimingCore save their walk state
/// (phase, pending script words, spin budget) and <see
/// cref="DuneRepro.Engine.Runtime.DemoRuntime.PumpLoop"/> catches the
/// exception so the Avalonia dispatcher regains control between slices.
///
/// Never thrown on desktop: the pacing gates' synchronous spin is unchanged
/// there, and the exception type is only referenced from browser-gated code.
/// </summary>
public sealed class WalkYieldException : Exception
{
    public WalkYieldException() : base("Browser walk slice exhausted — resuming next pump tick.")
    {
    }
}