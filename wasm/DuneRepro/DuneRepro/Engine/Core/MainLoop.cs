using System;
using System.Threading;

namespace DuneRepro.Engine.Core;

/// <summary>
/// The demo's driver loop: 017E:0749-017E:07D5 (the main-loop head), decoded
/// block-by-block against the live cfg graph (cfg_full.json blocks 4205…6166).
///
/// Structure of one outer iteration (017E:0749 → … → 017E:07CD → 017E:0749):
///   017E:0749  SetRowScale(24)         (mov AX,0x18; call far [DS:4488])
///   017E:0750  ConsumeEsc              (call 017E:A989; 017E:0753 je 017E:07CD)
///   017E:0755  CopyScratchToDisplay    (call far [DS:44A8])
///   017E:0759  MusicBridge             (call 017E:8499)
///   017E:075C  script cursor reset     (mov SI,0x567; call 017E:0810)
///   017E:0762… script walk: 40 passes of 6 words each (see <see cref="WalkScript"/>),
///         terminated by the 0xFFFF sentinel word at store index 240
///         (017E:0747) — the only 0xFFFF that lands in a
///         W0 slot (index ≡ 0 mod 6); the 0xFFFF at index 81 is a deliberate
///         negative W3 marker (sign test at 017E:079C), not a terminator.
///   017E:07CD  ScratchClear           (mov ES,[DS:5FEE]; call far [DS:4424] → 1CFC:1630)
///   017E:07D5  jmp 017E:0749          (back edge, bytes EB 72)
///
/// Script store contract: the driver seeds <see cref="ScriptStore"/> with the
/// 241 words at 017E:0567-017E:0748 — words 0..239 are the
/// 40 passes, word 240 is the 0xFFFF sentinel the walk tests in its W0 slot.
/// The fetcher (017E:080A+017E:0810, one function split in two: LODSW from CS:[SI] then
/// store SI back) reads the store strictly sequentially, six words per pass.
///
/// Slot roles within a pass (verified against the live cursor trajectory:
/// the running demo cycles words 0..240 and wraps):
///   W0  busy-pacing seed (017E:0765 sentinel test; 017E:0773 call 017E:A92D)
///   W1  scene handler address (017E:0782 via 017E:93F9: scene-DS juggle + near call BP)
///   W2  busy-pacing seed (017E:0792 call 017E:A92D)
///   W3  sign-controlled group (017E:079C js: negative → 017E:93E7 only; else 017E:944D/017E:9439/017E:2C7E)
///   W4  dispatch handler address (017E:07BC clc; call near AX — CF selects exit)
///   W5  idle-pacing seed (017E:07C4 test; 017E:07C8 call 017E:A924 — CF selects exit)
/// </summary>
public sealed class MainLoop
{
    /// <summary>How a script walk ended: the two 017E:0749 restart edges differ.</summary>
    private enum WalkOutcome
    {
        /// <summary>Exit via 017E:07CD (ScratchClear runs, then 017E:0749).</summary>
        ExitViaScratchClear,

        /// <summary>017E:0768 jmp 017E:0749 directly (sentinel word, Demo option clear — no ScratchClear).</summary>
        ExitDirect,
    }

    private readonly PitTimerChain _chain;
    private readonly TimingCore _timing;
    private readonly Scheduler _scheduler;
    private readonly MusicControl _music;

    // DS:547D — the script cursor (word index into ScriptStore; the target
    // keeps it as a CS offset starting at 017E:0567, reset by 017E:075C each pass).
    private int _scriptCursor;

    // DS:5410 — scene-state flags: 017E:0787 clears bit 7, 017E:07AF sets it; the
    // scene handlers (017E:7CC4/017E:7C6E/017E:7DF2/017E:7D95) and 017E:7D3A
    // read/write the rest. Ownership settles in the scene tranche.
    private byte _sceneStateFlags;

    /// <summary>
    /// The demo script: 241 words (40 six-word passes + the 0xFFFF terminator
    /// at index 240), seeded by the driver from the EXE image at file 0x767.
    /// </summary>
    public ushort[] ScriptStore { get; }

    /// <summary>DS:547D — words consumed so far this pass cycle (0 after each 017E:075C reset).</summary>
    public int ScriptCursor => _scriptCursor;

    /// <summary>DS:5410 — scene-state flags (bit 7 set by 017E:07AF, cleared by 017E:0787).</summary>
    public byte SceneStateFlags => _sceneStateFlags;

    // ---- hooks for not-yet-ported callees (target address in each comment) ----

    /// <summary>017E:0749 `call far [DS:4488]` with AX=0x18 — far target unproven (row-scale setter; Blitter.SetRowScale is the natural wiring).</summary>
    public Action<int>? SetRowScaleHook { get; set; }

    /// <summary>017E:0755/017E:077B `call far [DS:44A8]` — far target unproven (scratch→display copy; Blitter.CopyScratchToDisplay is the natural wiring).</summary>
    public Action? CopyScratchToDisplayHook { get; set; }

    /// <summary>017E:07CD `mov ES,[DS:5FEE]; call far [DS:4424]` → 1CFC:1630 — Blitter.ScratchClear is the natural wiring.</summary>
    public Action? ScratchClearHook { get; set; }

    /// <summary>017E:0782 W1 slot — scene handler called via 017E:93F9 (`call near BP`, BP=W1 word, with scene-DS juggling). Argument: the W1 script word (handler address in CS).</summary>
    public Action<ushort>? SceneHandlerHook { get; set; }

    /// <summary>017E:07AC `call 017E:93E7` — scene-DS swap (`push [DS:5FEC]; pop [DS:5FF0]`).</summary>
    public Action? SceneDsSwapHook { get; set; }

    /// <summary>017E:07A0 `mov BP,0x121C; call 017E:944D` — argument: the W3 word (pushed as AX through the 017E:944D→017E:93F9→017E:121C(empty)→[DS:4470]→1CFC:2149 chain).</summary>
    public Action<ushort>? Handler944DHook { get; set; }

    /// <summary>017E:07A6 `call 017E:9439` — compares [DS:5FEC]/[DS:5FEE], conditionally `call far [DS:4484]`.</summary>
    public Action? Handler9439Hook { get; set; }

    /// <summary>017E:07EA `call 017E:8D11` — teardown callee, purpose unproven (address-named).</summary>
    public Action? Teardown8D11Hook { get; set; }

    /// <summary>017E:07ED `call 017E:0D47` — teardown callee, purpose unproven (address-named).</summary>
    public Action? Teardown0D47Hook { get; set; }

    /// <summary>017E:07F0 `call 017E:7C9B` — teardown callee, purpose unproven (address-named).</summary>
    public Action? Teardown7C9BHook { get; set; }

    /// <summary>017E:07BC W4 slot — `clc; call near AX` (AX=W4 word). Return value models CF after the handler: true → 017E:07BF jb 017E:07CD exit.</summary>
    public Func<ushort, bool>? DispatchHandlerHook { get; set; }

    /// <summary>017E:07A9 `call 017E:2C7E` — scene-pump reschedule (remove 0x9418, conditionally re-add {12, 0x9418}).</summary>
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
    /// One outer iteration of the demo loop: 017E:0749 … 017E:07CD … back to 017E:0749.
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
            // 017E:0749 mov AX,0x18; call far [DS:4488] — row scale 24.
            SetRowScaleHook?.Invoke(0x18);

            // 017E:0750 call 017E:A989 — consume Esc; 017E:0753 je 017E:07CD.
            if (_timing.ConsumeEsc())
            {
                _escResets++; // diagnostics: Esc-driven loop resets (input gate)
                ScratchClear(); // 017E:07CD → 017E:0749.
                return;
            }

            // 017E:0755 call far [DS:44A8] — present the scratch buffer.
            CopyScratchToDisplayHook?.Invoke();

            // 017E:0759 call 017E:8499 — music bridge (port of the 017E:83xx/017E:84xx glue).
            _music.MusicBridge();

            // 017E:075C mov SI,0x567; call 017E:0810 — reset the script cursor.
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
            return; // 017E:0768-area jmp 017E:0749 — sentinel path with Demo clear skips ScratchClear.
        }

        ScratchClear(); // 017E:07CD → 017E:0749.
    }

    /// <summary>
    /// The script walk: 017E:0762-017E:07CB, forty six-word passes terminated by the
    /// 0xFFFF sentinel word (store index 240) tested in the W0 slot at 017E:0765.
    /// Early exits (pacing CF, dispatch CF, Esc) jump to 017E:07CD; the walk then
    /// ends and the outer iteration restarts from word 0.
    /// </summary>
    // Diagnostics: which phase of the walk the loop thread is in (stall analysis).
    private volatile string _phase = "not-started";
    public string Phase => _phase + "|" + _walkPhase;
    public int PhaseCursor => _scriptCursor;

    // Diagnostics: Esc-driven loop resets (input gate test). Incremented at
    // every walk exit whose trigger is an Esc consumption: 017E:0750 (iteration
    // boundary), 017E:07AF (walk-level early exit), and the three pacing-gate
    // carry sites (017E:0773/017E:0792/017E:07C8) — the pacing loops' ActivityCheck
    // (017E:A88D→017E:A989) is where a pending Esc is ACTUALLY consumed on real
    // hardware: it sets the 0x552C latch, returns CF=1, and the loop exits
    // via the gate carry, leaving nothing pending for 017E:0750 to see. All five
    // sites jump to 017E:07CD, i.e. "reset to loop start".
    private int _escResets;
    public int EscResets => Volatile.Read(ref _escResets);

    /// <summary>Browser walk resumption phases (see <see cref="RunIteration"/>).</summary>
    private enum WalkPhase
    {
        PassStart, // 017E:0762 fetch W0
        W0Gate,    // 017E:0773 call 017E:A92D (blocking)
        TearDown,  // 017E:0778-017E:078F teardown, present, W1 scene handler, fetch W2
        W2Gate,    // 017E:0792 call 017E:A92D (blocking)
        W3Group,   // 017E:0799-017E:07C4 W3 group, DS swap, Esc gate, W4 dispatch, fetch W5
        W5Gate,    // 017E:07C8 call 017E:A924 (blocking)
    }

    // Walk resumption state: only meaningful while _walkPending is set (the
    // browser chunking path). Desktop keeps _walkPhase == PassStart throughout.
    private WalkPhase _walkPhase = WalkPhase.PassStart;
    private bool _walkPending;
    private ushort _w0, _w2, _w5; // pending script words for the blocking gates
    private int _walkYieldDeferralDepth;
    private bool _walkYieldRequested;

    internal void RequestWalkYield()
    {
        if (_walkYieldDeferralDepth == 0)
        {
            throw new WalkYieldException();
        }

        _walkYieldRequested = true;
    }

    private void YieldIfRequested()
    {
        if (_walkYieldDeferralDepth != 0 || !_walkYieldRequested)
        {
            return;
        }

        _walkYieldRequested = false;
        throw new WalkYieldException();
    }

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
                    // 017E:0762 fetch W0.
                    _phase = $"W0-fetch(cursor={_scriptCursor})";
                    _w0 = FetchScriptWord(); // 017E:080A mov SI,[DS:547D]; lods AX,word CS:[SI] → 017E:0810 mov [DS:547D],SI; ret.

                    // 017E:0765 mov BX,AX; inc AX; jne 017E:0773 — W0 != 0xFFFF → busy pacing.
                    if (_w0 != 0xFFFF)
                    {
                        _walkPhase = WalkPhase.W0Gate;
                        break;
                    }

                    // 017E:076A test byte [DS:3EBF],0x40; jne 017E:07CD — Demo option set → ScratchClear; clear → jmp 017E:0749.
                    if ((_chain.Options & DemoOptions.Demo) != 0)
                    {
                        return WalkOutcome.ExitViaScratchClear;
                    }

                    return WalkOutcome.ExitDirect;
                }

                case WalkPhase.W0Gate:
                {
                    // 017E:0773 call 017E:A92D — pace while music is busy; 017E:0776 jb 017E:07CD on CF (Esc seen).
                    if (_timing.PaceWhileMusicBusy(_w0))
                    {
                        _escResets++; // 017E:A88D→017E:A989 consumed the key in ActivityCheck
                        ExitTrace($"EXIT W0Gate-pace cursor={_scriptCursor}");
                        return WalkOutcome.ExitViaScratchClear;
                    }

                    _walkPhase = WalkPhase.TearDown;
                    break;
                }

                case WalkPhase.TearDown:
                {
                    _walkYieldDeferralDepth++;
                    try
                    {
                        // 017E:0778 call 017E:07E7 — teardown (see RunTeardown).
                        _phase = $"teardown(cursor={_scriptCursor})";
                        Trace("teardown>"); RunTeardown(); Trace("teardown<");

                        // 017E:077B call far [DS:44A8] — present the scratch buffer.
                        _phase = $"present(cursor={_scriptCursor})";
                        Trace("present>"); CopyScratchToDisplayHook?.Invoke(); Trace("present<");

                        // 017E:077F fetch W1; 017E:0782 mov BP,AX; call 017E:93F9 — scene handler with DS juggling.
                        ushort w1 = FetchScriptWord();
                        _phase = $"W1(0x{w1:X4},cursor={_scriptCursor})";
                        Trace("W1>"); SceneHandlerHook?.Invoke(w1); Trace("W1<");

                        // 017E:0787 and byte [DS:5410],0x7F; call 017E:2BEB — clear bit 7, remove scene-pump callback.
                        _sceneStateFlags &= 0x7F;
                        _scheduler.RemoveScenePumpCallback();

                        // 017E:078F fetch W2 (the 017E:0792 gate runs next).
                        _w2 = FetchScriptWord();
                        _walkPhase = WalkPhase.W2Gate;
                    }
                    finally
                    {
                        _walkYieldDeferralDepth--;
                    }
                    YieldIfRequested();
                    break;
                }

                case WalkPhase.W2Gate:
                {
                    // 017E:0792 mov BX,AX; call 017E:A92D; 017E:0797 jb 017E:07CD.
                    if (_timing.PaceWhileMusicBusy(_w2))
                    {
                        _escResets++; // pacing carry = Esc seen (see 017E:0773)
                        ExitTrace($"EXIT W2Gate-pace cursor={_scriptCursor}");
                        return WalkOutcome.ExitViaScratchClear;
                    }

                    _walkPhase = WalkPhase.W3Group;
                    break;
                }

                case WalkPhase.W3Group:
                {
                    _walkYieldDeferralDepth++;
                    try
                    {
                        // 017E:0799 fetch W3; 017E:079C or AX,AX; js 017E:07AC — negative W3 skips 017E:944D.
                        ushort w3 = FetchScriptWord();
                        _phase = $"W3(0x{w3:X4},cursor={_scriptCursor})";
                        if ((short)w3 >= 0)
                        {
                            // 017E:07A0 mov BP,0x121C; call 017E:944D — W3 rides AX through the veneer chain.
                            Trace("944D>"); Handler944DHook?.Invoke(w3); Trace("944D<");

                            // 017E:07A6 call 017E:9439 — conditional far [DS:4484] when scene DS differs.
                            Trace("9439>"); Handler9439Hook?.Invoke(); Trace("9439<");

                            // 017E:07A9 call 017E:2C7E — remove the scene-pump callback, conditionally re-add it.
                            Trace("2C7E>"); _scheduler.RescheduleScenePumpCallback(ScenePumpHandler); Trace("2C7E<");
                        }

                        // 017E:07AC call 017E:93E7 — scene-DS swap (push [DS:5FEC]; pop [DS:5FF0]).
                        Trace("93E7>"); SceneDsSwapHook?.Invoke(); Trace("93E7<");

                        // 017E:07AF or byte [DS:5410],0x80; call 017E:A989; 017E:07B7 je 017E:07CD.
                        _sceneStateFlags |= 0x80;
                        if (_timing.ConsumeEsc())
                        {
                            _escResets++; // diagnostics: Esc-driven loop exit
                            ExitTrace($"EXIT EscGate cursor={_scriptCursor}");
                            _walkYieldRequested = false;
                            return WalkOutcome.ExitViaScratchClear;
                        }

                        // 017E:07B9 fetch W4; 017E:07BC clc; call near AX — dispatch; 017E:07BF jb 017E:07CD on CF.
                        ushort w4 = FetchScriptWord();
                        bool dispatchCarry = DispatchHandlerHook?.Invoke(w4) ?? false;
                        if (dispatchCarry)
                        {
                            ExitTrace($"EXIT W4carry w4=0x{w4:X4} cursor={_scriptCursor}");
                            _walkYieldRequested = false;
                            return WalkOutcome.ExitViaScratchClear;
                        }

                        // 017E:07C1 fetch W5; 017E:07C4 or AX,AX; je 017E:0762 — W5 == 0 continues the walk.
                        _w5 = FetchScriptWord();
                        if (_w5 != 0)
                        {
                            _walkPhase = WalkPhase.W5Gate;
                        }
                        else
                        {
                            _walkPhase = WalkPhase.PassStart;
                        }
                    }
                    finally
                    {
                        _walkYieldDeferralDepth--;
                    }
                    YieldIfRequested();
                    break;
                }

                case WalkPhase.W5Gate:
                {
                    // 017E:07C8 call 017E:A924 — idle pacing; 017E:07CB jae 017E:0762 (CF=0 continues, CF=1 exits).
                    if (_timing.PaceWhileMusicIdle(_w5))
                    {
                        _escResets++; // pacing carry = Esc seen (see 017E:0773)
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
    /// 017E:07E7-017E:0804 — per-pass teardown: remove the scene-pump callback
    /// (017E:2BEB), call the three unported teardown callees, then remove the
    /// wheel records {0x0896, 0x0C4F, 0x09F1}. 017E:0804 tail-jumps into 017E:A5CA,
    /// whose ret pops the 017E:0778 call's return address (back to 017E:077B).
    /// </summary>
    private void RunTeardown()
    {
        // 017E:07E7 call 017E:2BEB — mov SI,0x9418; jmp 017E:A5CA.
        _scheduler.RemoveScenePumpCallback();

        // 017E:07EA call 017E:8D11 — purpose unproven.
        Teardown8D11Hook?.Invoke();

        // 017E:07ED call 017E:0D47 — purpose unproven.
        Teardown0D47Hook?.Invoke();

        // 017E:07F0 call 017E:7C9B — purpose unproven.
        Teardown7C9BHook?.Invoke();

        // 017E:07F3 mov byte [DS:51E1],0; mov SI,0x0896; call 017E:A5CA.
        _scheduler.Byte51E1 = 0;
        _scheduler.RemoveById(Scheduler.TeardownRoutine);

        // 017E:07FE mov SI,0x0C4F; call 017E:A5CA — routine 0x0C4F, purpose unproven.
        _scheduler.RemoveById(0x0C4F);

        // 017E:0804 mov SI,0x09F1; jmp 017E:A5CA — tail-jump; ret resumes at 017E:077B.
        _scheduler.RemoveById(Scheduler.ScriptRoutine);
    }

    /// <summary>017E:07CD mov ES,[DS:5FEE]; call far [DS:4424] → 1CFC:1630 — clear scratch.</summary>
    private void ScratchClear()
    {
        ScratchClearHook?.Invoke();
    }

    /// <summary>
    /// 017E:080A+017E:0810 (one function split in two): mov SI,[DS:547D]; lods AX,word
    /// CS:[SI]; mov [DS:547D],SI; ret — the sequential script fetcher.
    /// </summary>
    private ushort FetchScriptWord()
    {
        return ScriptStore[_scriptCursor++];
    }
}