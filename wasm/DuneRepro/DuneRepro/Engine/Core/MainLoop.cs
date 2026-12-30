using System;
using System.Threading;

namespace DuneRepro.Engine.Core;

/// <summary>
/// The demo's driver loop: 017E:0749-07D5 (the main-loop head), decoded
/// block-by-block against the live cfg graph (cfg_full.json blocks 4205…6166).
///
/// Structure of one outer iteration (0749 → … → 07CD → 0749):
///   0749  SetRowScale(24)            (mov AX,0x18; call far [4488])
///   0750  ConsumeEsc                 (call A989; 0753 je 07CD when Esc seen)
///   0755  CopyScratchToDisplay        (call far [44A8])
///   0759  MusicBridge                (call 8499)
///   075C  script cursor reset         (mov SI,0x567; call 0810)
///   0762… script walk: 40 passes of 6 words each (see <see cref="WalkScript"/>),
///         terminated by the 0xFFFF sentinel word at store index 240
///         (CS:0x747, EXE file 0x947) — the only 0xFFFF that lands in a
///         W0 slot (index ≡ 0 mod 6); the 0xFFFF at index 81 is a deliberate
///         negative W3 marker (sign test at 079C), not a terminator.
///   07CD  ScratchClear               (mov ES,[5FEE]; call far [4424] → 1CFC:1630)
///   07D5  jmp 0749                   (back edge, bytes EB 72 at file 0x9D5)
///
/// Script store contract: the driver seeds <see cref="ScriptStore"/> with the
/// 241 words at EXE file 0x767-0x948 (CS:0x567-0x748) — words 0..239 are the
/// 40 passes, word 240 is the 0xFFFF sentinel the walk tests in its W0 slot.
/// The fetcher (080A+0810, one function split in two: LODSW from CS:[SI] then
/// store SI back) reads the store strictly sequentially, six words per pass.
///
/// Slot roles within a pass (verified against the live cursor trajectory:
/// the running demo cycles words 0..240 and wraps):
///   W0  busy-pacing seed (0765 sentinel test; 0773 call A92D)
///   W1  scene handler address (0782 via 93F9: scene-DS juggle + call near BP)
///   W2  busy-pacing seed (0792 call A92D)
///   W3  sign-controlled group (079C js: negative → 93E7 only; else 944D/9439/2C7E)
///   W4  dispatch handler address (07BC clc; call near AX — CF selects exit)
///   W5  idle-pacing seed (07C4 test; 07C8 call A924 — CF selects exit)
/// </summary>
public sealed class MainLoop
{
    /// <summary>How a script walk ended: the two 0749-restart edges differ.</summary>
    private enum WalkOutcome
    {
        /// <summary>Exit via 07CD (ScratchClear runs, then 0749).</summary>
        ExitViaScratchClear,

        /// <summary>0768 jmp 0749 directly (sentinel word, Demo option clear — no ScratchClear).</summary>
        ExitDirect,
    }

    private readonly PitTimerChain _chain;
    private readonly TimingCore _timing;
    private readonly Scheduler _scheduler;
    private readonly MusicControl _music;

    // DS:0x547D — the script cursor (word index into ScriptStore; the target
    // keeps it as a CS offset starting at 0x567, reset by 075C each pass).
    private int _scriptCursor;

    // DS:0x5410 — scene-state flags: 0787 clears bit 7, 07AF sets it; the
    // scene handlers (7CC4/7C6E/7DF2/7D95) and the 7D3A countdown routine
    // read/write the rest. Ownership settles in the scene tranche.
    private byte _sceneStateFlags;

    /// <summary>
    /// The demo script: 241 words (40 six-word passes + the 0xFFFF terminator
    /// at index 240), seeded by the driver from the EXE image at file 0x767.
    /// </summary>
    public ushort[] ScriptStore { get; }

    /// <summary>DS:0x547D — words consumed so far this pass cycle (0 after each 075C reset).</summary>
    public int ScriptCursor => _scriptCursor;

    /// <summary>DS:0x5410 — scene-state flags (bit 7 set by 07AF, cleared by 0787).</summary>
    public byte SceneStateFlags => _sceneStateFlags;

    // ---- hooks for not-yet-ported callees (target address in each comment) ----

    /// <summary>0749 `call far [4488]` with AX=0x18 — far target unproven (row-scale setter; Blitter.SetRowScale is the natural wiring).</summary>
    public Action<int>? SetRowScaleHook { get; set; }

    /// <summary>0755/077B `call far [44A8]` — far target unproven (scratch→display copy; Blitter.CopyScratchToDisplay is the natural wiring).</summary>
    public Action? CopyScratchToDisplayHook { get; set; }

    /// <summary>07CD `mov ES,[5FEE]; call far [4424]` → 1CFC:1630 — Blitter.ScratchClear is the natural wiring.</summary>
    public Action? ScratchClearHook { get; set; }

    /// <summary>0782 W1 slot — scene handler called via 93F9 (`call near BP`, BP=W1 word, with scene-DS juggling). Argument: the W1 script word (handler address in CS).</summary>
    public Action<ushort>? SceneHandlerHook { get; set; }

    /// <summary>07AC `call 93E7` — scene-DS swap (`push [5FEC]; pop [5FF0]`).</summary>
    public Action? SceneDsSwapHook { get; set; }

    /// <summary>07A0 `mov BP,0x121C; call 944D` — argument: the W3 word (pushed as AX through the 944D→93F9→121C(empty)→[4470]→1CFC:2149 chain).</summary>
    public Action<ushort>? Handler944DHook { get; set; }

    /// <summary>07A6 `call 9439` — compares [5FEC]/[5FEE], conditionally `call far [4484]`.</summary>
    public Action? Handler9439Hook { get; set; }

    /// <summary>07EA `call 8D11` — teardown callee, purpose unproven (address-named).</summary>
    public Action? Teardown8D11Hook { get; set; }

    /// <summary>07ED `call 0D47` — teardown callee, purpose unproven (address-named).</summary>
    public Action? Teardown0D47Hook { get; set; }

    /// <summary>07F0 `call 7C9B` — teardown callee, purpose unproven (address-named).</summary>
    public Action? Teardown7C9BHook { get; set; }

    /// <summary>07BC W4 slot — `clc; call near AX` (AX=W4 word). Return value models CF after the handler: true → 07BF jb 07CD exit.</summary>
    public Func<ushort, bool>? DispatchHandlerHook { get; set; }

    /// <summary>07A9 `call 2C7E` — scene-pump reschedule (remove 0x9418, conditionally re-add {12, 0x9418}).</summary>
    public Action<SchedulerFireContext>? ScenePumpHandler { get; set; }

    public MainLoop(PitTimerChain chain, TimingCore timing, Scheduler scheduler, MusicControl music, ushort[] scriptStore)
    {
        _chain = chain;
        _timing = timing;
        _scheduler = scheduler;
        _music = music;
        ScriptStore = scriptStore;
    }

    /// <summary>
    /// One outer iteration of the demo loop: 0749 … 07CD … back to 0749.
    /// The driver calls this in a loop (Esc resets the demo; Ctrl+C exits via
    /// the console/host — the loop itself has no exit path, matching the target).
    ///
    /// Browser-wasm cooperative chunking (plan step 3): a pacing gate may throw
    /// <see cref="WalkYieldException"/> when the host's wall-clock slice for
    /// this call is exhausted. The walk state (phase + pending words) lives in
    /// fields, so the next PumpLoop tick resumes the SAME pass mid-gate instead
    /// of restarting it — scene-handler side effects are never duplicated.
    /// Desktop never throws; the flow below is byte-for-byte the desktop path.
    /// </summary>
    public void RunIteration()
    {
        if (!_walkPending)
        {
            // 0749: mov AX,0x18; call far [4488] — row scale 24.
            SetRowScaleHook?.Invoke(0x18);

            // 0750: call A989 — consume the Esc latch; 0753 je 07CD when seen.
            if (_timing.ConsumeEsc())
            {
                _escResets++; // diagnostics: Esc-driven loop resets (input gate)
                ScratchClear(); // 07CD → 0749.
                return;
            }

            // 0755: call far [44A8] — present the scratch buffer.
            CopyScratchToDisplayHook?.Invoke();

            // 0759: call 8499 — music bridge (port of the 83xx/84xx glue).
            _music.MusicBridge();

            // 075C: mov SI,0x567; call 0810 — reset the script cursor.
            _scriptCursor = 0;
            _walkPhase = WalkPhase.PassStart;
        }

        WalkOutcome outcome;
        try
        {
            outcome = WalkScript();
        }
        catch (WalkYieldException)
        {
            // Browser slice exhausted inside a pacing gate: remember that the
            // walk is mid-pass (phase + words are already in fields) and let
            // the host pump return to the JS event loop.
            _walkPending = true;
            throw;
        }

        _walkPhase = WalkPhase.PassStart;
        _walkPending = false;
        if (outcome == WalkOutcome.ExitDirect)
        {
            return; // 0768-area jmp 0749 — the sentinel path with Demo option clear skips ScratchClear.
        }

        ScratchClear(); // 07CD → 0749.
    }

    /// <summary>
    /// The script walk: 0762-07CB, forty six-word passes terminated by the
    /// 0xFFFF sentinel word (store index 240) tested in the W0 slot at 0765.
    /// Early exits (pacing CF, dispatch CF, Esc) jump to 07CD; the walk then
    /// ends and the outer iteration restarts from word 0.
    /// </summary>
    // Diagnostics: which phase of the walk the loop thread is in (stall analysis).
    private volatile string _phase = "not-started";
    public string Phase => _phase + "|" + _walkPhase;
    public int PhaseCursor => _scriptCursor;

    // Diagnostics: Esc-driven loop resets (input gate test). Incremented at
    // every walk exit whose trigger is an Esc consumption: 0750 (iteration
    // boundary), 07AF (walk-level early exit), and the three pacing-gate
    // carry sites (0773/0792/07C8) — the pacing loops' ActivityCheck
    // (A88D→A989) is where a pending Esc is ACTUALLY consumed on real
    // hardware: it sets the 0x552C latch, returns CF=1, and the loop exits
    // via the gate carry, leaving nothing pending for 0750 to see. All five
    // sites jump to 07CD, i.e. "reset to loop start".
    private int _escResets;
    public int EscResets => Volatile.Read(ref _escResets);

    /// <summary>Browser walk resumption phases (see <see cref="RunIteration"/>).</summary>
    private enum WalkPhase
    {
        PassStart, // 0762: fetch W0
        W0Gate,    // 0773: call A92D (blocking)
        TearDown,  // 0778-078F: teardown, present, W1 scene handler, fetch W2
        W2Gate,    // 0792: call A92D (blocking)
        W3Group,   // 0799-07C4: W3 group, DS swap, Esc gate, W4 dispatch, fetch W5
        W5Gate,    // 07C8: call A924 (blocking)
    }

    // Walk resumption state: only meaningful while _walkPending is set (the
    // browser chunking path). Desktop keeps _walkPhase == PassStart throughout.
    private WalkPhase _walkPhase = WalkPhase.PassStart;
    private bool _walkPending;
    private ushort _w0, _w2, _w5; // pending script words for the blocking gates

    private int _traceCount;
    private void Trace(string msg)
    {
        if (_traceCount < 3000) { _traceCount++; Console.Error.WriteLine($"[walk] {_traceCount} [+{TraceClock.Ms}ms] {msg}"); }
    }

    // Walk-exit reasons are the one trace line that must never be capped away.
    private void ExitTrace(string msg)
    {
        Console.Error.WriteLine($"[walk-exit] [+{TraceClock.Ms}ms] {msg}");
    }

    private WalkOutcome WalkScript()
    {
        while (true)
        {
            Trace($"phase={_walkPhase} cursor={_scriptCursor}");
            switch (_walkPhase)
            {
                case WalkPhase.PassStart:
                {
                    // 0762: fetch W0.
                    _phase = $"W0-fetch(cursor={_scriptCursor})";
                    _w0 = FetchScriptWord(); // 080A: mov SI,[547D]; lods AX,word CS:[SI] → 0810: mov [547D],SI; ret.

                    // 0765: mov BX,AX; inc AX; jne 0773 — W0 != 0xFFFF → busy pacing.
                    if (_w0 != 0xFFFF)
                    {
                        _walkPhase = WalkPhase.W0Gate;
                        break;
                    }

                    // 076A: test byte [3EBF],0x40; jne 07CD — Demo option set → ScratchClear exit; clear → jmp 0749.
                    if ((_chain.Options & DemoOptions.Demo) != 0)
                    {
                        return WalkOutcome.ExitViaScratchClear;
                    }

                    return WalkOutcome.ExitDirect;
                }

                case WalkPhase.W0Gate:
                {
                    // 0773: call A92D — pace while the music channel is busy; 0776 jb 07CD on CF (Esc seen).
                    if (_timing.PaceWhileMusicBusy(_w0))
                    {
                        _escResets++; // the pacing loop's ActivityCheck (A88D→A989) consumed the key
                        ExitTrace($"EXIT W0Gate-pace cursor={_scriptCursor}");
                        return WalkOutcome.ExitViaScratchClear;
                    }

                    _walkPhase = WalkPhase.TearDown;
                    break;
                }

                case WalkPhase.TearDown:
                {
                    // 0778: call 07E7 — teardown (see RunTeardown).
                    _phase = $"teardown(cursor={_scriptCursor})";
                    Trace("teardown>"); RunTeardown(); Trace("teardown<");

                    // 077B: call far [44A8] — present the scratch buffer.
                    _phase = $"present(cursor={_scriptCursor})";
                    Trace("present>"); CopyScratchToDisplayHook?.Invoke(); Trace("present<");

                    // 077F: fetch W1; 0782: mov BP,AX; call 93F9 — scene handler with DS juggling.
                    ushort w1 = FetchScriptWord();
                    _phase = $"W1(0x{w1:X4},cursor={_scriptCursor})";
                    Trace("W1>"); SceneHandlerHook?.Invoke(w1); Trace("W1<");

                    // 0787: and byte [5410],0x7F; call 2BEB — clear bit 7, remove the scene-pump callback.
                    _sceneStateFlags &= 0x7F;
                    _scheduler.RemoveScenePumpCallback();

                    // 078F: fetch W2 (the 0792 gate runs next).
                    _w2 = FetchScriptWord();
                    _walkPhase = WalkPhase.W2Gate;
                    break;
                }

                case WalkPhase.W2Gate:
                {
                    // 0792: mov BX,AX; call A92D; 0797 jb 07CD.
                    if (_timing.PaceWhileMusicBusy(_w2))
                    {
                        _escResets++; // pacing carry = Esc seen (see 0773 site)
                        ExitTrace($"EXIT W2Gate-pace cursor={_scriptCursor}");
                        return WalkOutcome.ExitViaScratchClear;
                    }

                    _walkPhase = WalkPhase.W3Group;
                    break;
                }

                case WalkPhase.W3Group:
                {
                    // 0799: fetch W3; 079C: or AX,AX; js 07AC — negative W3 skips the 944D group.
                    ushort w3 = FetchScriptWord();
                    _phase = $"W3(0x{w3:X4},cursor={_scriptCursor})";
                    if ((short)w3 >= 0)
                    {
                        // 07A0: mov BP,0x121C; call 944D — the W3 word rides AX through the veneer chain.
                        Trace("944D>"); Handler944DHook?.Invoke(w3); Trace("944D<");

                        // 07A6: call 9439 — conditional far [4484] when the scene DS differs.
                        Trace("9439>"); Handler9439Hook?.Invoke(); Trace("9439<");

                        // 07A9: call 2C7E — remove the scene-pump callback, conditionally re-add it.
                        Trace("2C7E>"); _scheduler.RescheduleScenePumpCallback(ScenePumpHandler); Trace("2C7E<");
                    }

                    // 07AC: call 93E7 — scene-DS swap (push [5FEC]; pop [5FF0]).
                    Trace("93E7>"); SceneDsSwapHook?.Invoke(); Trace("93E7<");

                    // 07AF: or byte [5410],0x80; call A989; 07B7 je 07CD — set bit 7, exit on Esc.
                    _sceneStateFlags |= 0x80;
                    if (_timing.ConsumeEsc())
                    {
                        _escResets++; // diagnostics: Esc-driven loop resets (input gate)
                        ExitTrace($"EXIT EscGate cursor={_scriptCursor}");
                        return WalkOutcome.ExitViaScratchClear;
                    }

                    // 07B9: fetch W4; 07BC: clc; call near AX — dispatch handler; 07BF jb 07CD on CF.
                    ushort w4 = FetchScriptWord();
                    bool dispatchCarry = DispatchHandlerHook?.Invoke(w4) ?? false;
                    if (dispatchCarry)
                    {
                        ExitTrace($"EXIT W4carry w4=0x{w4:X4} cursor={_scriptCursor}");
                        return WalkOutcome.ExitViaScratchClear;
                    }

                    // 07C1: fetch W5; 07C4: or AX,AX; je 0762 — W5 == 0 continues the walk.
                    _w5 = FetchScriptWord();
                    if (_w5 != 0)
                    {
                        _walkPhase = WalkPhase.W5Gate;
                    }
                    else
                    {
                        _walkPhase = WalkPhase.PassStart;
                    }

                    break;
                }

                case WalkPhase.W5Gate:
                {
                    // 07C8: call A924 — idle pacing; 07CB jae 0762 (CF=0 continues, CF=1 exits).
                    if (_timing.PaceWhileMusicIdle(_w5))
                    {
                        _escResets++; // pacing carry = Esc seen (see 0773 site)
                        ExitTrace($"EXIT W5Gate-idle cursor={_scriptCursor} w5=0x{_w5:X4}");
                        return WalkOutcome.ExitViaScratchClear;
                    }

                    _walkPhase = WalkPhase.PassStart;
                    break;
                }
            }
        }
    }

    /// <summary>
    /// 07E7-0804 — the per-pass teardown: remove the scene-pump callback
    /// (2BEB), call the three unported teardown callees, then remove the
    /// wheel records {0x0896, 0x0C4F, 0x09F1}. 0804 is a tail jmp into A5CA,
    /// whose ret pops the 0778 call's return address (back to 077B).
    /// </summary>
    private void RunTeardown()
    {
        // 07E7: call 2BEB — mov SI,0x9418; jmp A5CA.
        _scheduler.RemoveScenePumpCallback();

        // 07EA: call 8D11 — purpose unproven.
        Teardown8D11Hook?.Invoke();

        // 07ED: call 0D47 — purpose unproven.
        Teardown0D47Hook?.Invoke();

        // 07F0: call 7C9B — purpose unproven.
        Teardown7C9BHook?.Invoke();

        // 07F3: mov byte [51E1],0; mov SI,0x0896; call A5CA.
        _scheduler.Byte51E1 = 0;
        _scheduler.RemoveById(Scheduler.TeardownRoutine);

        // 07FE: mov SI,0x0C4F; call A5CA — routine 0x0C4F, purpose unproven.
        _scheduler.RemoveById(0x0C4F);

        // 0804: mov SI,0x09F1; jmp A5CA — tail jmp; the ret resumes at 077B.
        _scheduler.RemoveById(Scheduler.ScriptRoutine);
    }

    /// <summary>07CD: mov ES,[5FEE]; call far [4424] → 1CFC:1630 — clear the scratch screen.</summary>
    private void ScratchClear()
    {
        ScratchClearHook?.Invoke();
    }

    /// <summary>
    /// 080A+0810 (one function split in two): mov SI,[547D]; lods AX,word
    /// CS:[SI]; mov [547D],SI; ret — the sequential script fetcher.
    /// </summary>
    private ushort FetchScriptWord()
    {
        return ScriptStore[_scriptCursor++];
    }
}