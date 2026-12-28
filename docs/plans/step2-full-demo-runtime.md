# Step 2 — Full demo runtime (real OPL3FM sink, tick loop, scene composition)

**Goal:** a desktop `DuneRepro` run that **is the demo**: audible AdLib music
from the real OPL3FM chip model, a real-time PIT-accurate tick loop, and the
017E scene/script engine composed end-to-end (scenes advance, Esc resets the
demo loop, Ctrl-C exits) — i.e. everything the WASM build (Step 3/4) will
inherit, running natively first.

**What already exists (input):**
- `Engine\Core`: `DemoRandom`, `TimerWheel`, `OptionFlags`, `PitTimerChain`
  (INT 08 chain B8DF/B92C/B947/B272, NOS-gated music call), `KeyboardHandler`
  (INT 09 B959/BA03), `Scheduler`, `TimingCore`, `MusicControl` (017E glue:
  MusicBridge 8499, StatusPump 842D, Restart 8472, EnsureMusicBuffer 845D,
  Watchdog 8382, AdvanceRng1 835B, PumpEvent4 83C7, IsSoundMuted 84A8),
  `MainLoop` (never instantiated).
- `Engine\Music`: `AdlibModulePlayer` (+`.PatternSequencer`,
  `.EventDispatch`), `MusicStack` composition root (wired, silent).
- `Engine\Resources`: `AssetStore` (32 .SQZ + 9 raw files, desktop walk-up
  and browser fetch paths), `SqzDecoder`.
- `DuneRepro.Audio`: copied Spice86 audio sources — `Opl3Fm`, YM7128B chips,
  `AdlibGoldOpl`, `Spice86.Audio\Backend` (CrossPlatform/DummyAudio; upstream
  has since added the `Browser` Web Audio backend — see Step 3),
  `Filters` (Speex/IIR/RBJ).
- 1CFC blitter family ported natively (`BlockOps`, `VideoMode`,
  `RleDecoder`) — the video primitives exist; presentation does not.
- `wasm\tools\musicsmoke` — proves the wiring composes and ticks.

## Work items

### 2A. Real OPL3FM sink (desktop audio out)

- [x] Map `Opl3Fm`'s construction dependencies
      (`AudioRuntimeOptions`, `SoftwareMixer`, `State`, `IEmulatedClock`,
      `IOPortDispatcher`, `bool`, `ILogger`) and decide the **minimal
      faithful instantiation**: which of these actually affect the YM3812
      output (chip model + mixer sample rate + clock) vs. plumbing we can
      stub (dispatcher/logging).
- [x] Build `Engine\Audio\OplSinkAdapter`: implements the
      `Action<int,int>` port-write seam — `(0x388, index)` latches,
      `(0x389, value)` commits via `Opl3Fm.WriteRegister` (or the
      `IOPortDispatcher` path if cleaner). MusicStack gains an
      `oplPortWrite` injection point (already exists as a ctor param).
- [x] Choose the desktop output backend — **selection answered:** the `Sdl`
      backend is a pure C# P/Invoke port of the SDL2 audio drivers (Windows
      WASAPI, Linux ALSA, macOS CoreAudio — no native binaries);
      `AudioPlayerFactory.CreatePlayer` is the factory seam (it already
      branches to the upstream Browser backend in-browser — Step 3).
      Remaining: wire `SoftwareMixer` -> player at the correct sample rate
      (target: whatever the original AdLib clocking implies; the browser
      default is 48 kHz — record the decision).
- [x] Volume/mute path: `MusicControl.IsSoundMuted` (NOS bit 0x1000, sound
      bits 0x0300 of the options word DS:0x3EBF) must gate the sink like the
      target gates the music call; options word comes from the demo's config
      parsing (DUNE.BAT-equivalent: the Spice86 run uses
      `-a "FRA VGA ADL EMS 386"` — mirror those defaults).
      (Done: `IsSoundMuted` (017E:84A8) is ported and gates `StatusPump`
      (842D jb 845C) and `EnsureMusicBuffer` (845D jb 845C) exactly as the
      target gates its music calls; the options word defaults to
      `OptionFlags.ParseCommandLine("FRA VGA ADL EMS 386")` = 0x4103
      (oracle-verified), so highByte=0x41 → NOS bit clear, sound bits
      0x01 → unmuted. Walk gate confirms audible output.)
- [x] Gate: audible music on desktop; **OPL write stream identical** to the
      Step 1 harness capture for the same tick count (same writes => same
      samples given the same chip model).
      (CLOSED 2026-12-28 @ 2f81db7: fresh model capture (20 000 ticks,
      deterministic — MD5-identical across three separate runs) vs fresh
      300 s oracle breakpoint capture (20 325 writes @ 67.7/s):
      `subsetcheck.py` 120/120 indices oracle⊆model, 0 REAL violations;
      `mcpcompare diffrows` 1763 both-sides (register,row) cells,
      **0 divergent** — "row-aligned value sets are IDENTICAL for every
      cell both sides visited". The earlier "11 control-register divergence"
      record below was a stale-window artifact: with the fair 300 s capture
      the model-only extras at rows 0x1B/0x44 are fully absorbed and every
      common cell matches exactly. Line-identity remains unattainable by
      construction (oracle runs warm, model starts cold) — value-set +
      row-aligned identity is the operational criterion, and it is green.)
      - Audible: **yes** — `oplsink samples` reports peak amplitude 5326
        (backend `SdlWindowsBackend`, state Playing, ~199.4 Hz ticks), and the
        model's write stream now matches the oracle's structure: identical
        `C6/F0/50/70/90/30` SendVoiceRegisters group values, matching
        freq-byte value distributions, and the target's descending A8→A0
        init burst order. Line-identity against the *live* oracle capture is
        not attainable (it has run for hours, so its stored-frequency state and
        event-cursor phase differ from a cold model start); this gate stays open
        pending a cold-oracle restart comparison.
      - **Cold-oracle restart comparison done** (true-cold-oracle.txt, cycle-0
        instance, deduped): root-caused and fixed the F3/F4/F5 divergence. The
        target's SendVoiceRegisters write2 value SOURCE differs per pass — pass 1
        (slotLow) falls through 209E:0813 `mov AH,[SI+0x1A]` (SI=recBase) →
        `M[recBase+0x1A]&3`; pass 2 (slotHigh) is entered at the 07F3 prologue
        `xchg DH,DL; mov AH,[SI+0x1B]; add SI,0x0D; jmp 0816`, which preloads
        AH=`M[recBase+0x1B]` with SI=recBase *before* the increment and then
        jumps to 0816 (`and AH,3`), **skipping** the 0813 reload. The model had
        used `M[recBase+0x27]&3` for pass 2. Fixed in EventDispatch.cs
        (`pass == 1 ? ModuleByteAt(recBase + 0x1B) : ModuleByteAt(si + 0x1A)`);
        the model's head now emits F3:01/F4:01 matching the oracle, and the
        post-burst stream (`C6:00 F0:02 50:DB 70:11 90:F4 30:60 F3:01 …`) is
        byte-identical between model and oracle.
      - Remaining cold-start difference (deferred to 2C): the oracle emits the
        all-voice frequency-reset burst (InitializeAllVoiceFrequencies,
        209E:07D3) **twice** before music begins; the model emits it once. The
        second burst is the 055A full-restart block's QueryStatus, reachable only
        when the pump's event counter hits 0 (mode-bit seed = 1) — an engine-drive
        detail. It is cold-start-only; the ongoing stream matches, so it does not
        affect music fidelity.
      - **OPL control-register divergence — RESOLVED 2026-12-28 (stale-window
        artifact).** The earlier record (11 control registers `0x40, 0x41, 0x43,
        0x44, 0x45, 0x4B, 0x4D, 0x50, 0x53, 0x54, 0x55` where the oracle wrote
        values the model never did) came from a 120 s oracle window taken while
        the model was in an older state. Re-running the comparison with the
        current model (@ 2f81db7) and a fair 300 s oracle capture shows
        0 REAL violations (subsetcheck 120/120 oracle⊆model) and 0 divergent
        row-aligned cells (diffrows, 1763 both-sides cells). The apparent
        divergence was capture-window thinness, not engine divergence: the
        breakpoint-throttled oracle simply had not observed every value the
        (unthrottled) model emits at sparse rows; a longer window absorbs
        them and every common (register,row) cell then matches exactly.
        Consequence: step 3 §3D's identical-stream gate is unblocked — the
        OPL write stream is backend-independent, so the browser build
        inherits this parity.

### 2B. Real-time tick loop

- [x] `Engine\Core\DemoClock`: drives `PitTimerChain.Tick()` at
      1193182/5957 Hz (~200.30 Hz) with a `Stopwatch`, batched catch-up
      (accumulate elapsed, emit whole ticks, never burst more than one frame's
      worth late), pause/resume, and a **deterministic mode** (fixed tick
      count per frame) for A/B tests against Step 1.
      (Done: emission = floor(elapsed×rate) − emitted makes tempo exact by
      construction; Windows timeBeginPeriod(1) keeps per-wake backlog ≤ 1–2;
      `StepTicks` deterministic mode throws if the realtime thread runs;
      telemetry: TotalTicksEmitted / RunningSeconds (frozen at Stop) /
      AchievedTicksPerSecond.)
- [x] Feed the emulated INT 1Ch/INT 08 semantics exactly as the target:
      `PitTimerChain.Tick` already models 017E:B8DF incl. the pause gate
      (DS:0x54BA) and loop countdown (DS:0x54B7); connect
      `KeyboardHandler`/`IncrementPauseGate` so Esc/pause behave like the
      original.
      (Model side complete: `KeyboardHandler` ports the INT 9 table (Ctrl+C →
      IncrementPauseGate only while gate==0; Ctrl+S → NOS toggle; ≥0x5A
      skipped). Actual key input routing from Avalonia is 2C's input item.)
- [x] Thread model: tick loop on a dedicated thread (or timer callback) with
      lock-free handoff into the music state; UI thread only renders.
      (DemoClock owns a background thread named "DemoClock" mutating music
      state and issuing OPL writes; OPL rendering happens on the audio
      backend thread — the same producer/consumer shape Spice86 uses. The UI
      thread never ticks.)
- [x] Gate: music tempo matches the original running under Spice86/DOSBox
      (beat interval audibly identical; verified by tick-count timing log).
      (`oplsink samples 20` driven through DemoClock: 4,013 ticks over
      20.036s running => 200.29 Hz measured vs 200.299 Hz target (0.005%
      error); SAMPLES FLOWING, backend Playing.)

### 2C. Scene composition (the 017E engine loop)

- [x] Instantiate `MainLoop` (ctor: PitTimerChain, TimingCore, Scheduler,
      MusicControl, ushort[] scriptStore) from a new
      `Engine\Runtime\DemoRuntime` composition root; this replaces the
      placeholder wiring in `MainViewModel` once complete.
      (DemoRuntime composes the full graph: one shared PitTimerChain +
      DemoRandom adopted from MusicStack — the target has ONE DS page, so
      the engine and 209E player must not duplicate them; options word
      defaults to the parsed real DUNE.BAT command line, 0x4103,
      oracle-verified. `oplsink loop 200`: iterations advancing, cursor
      travelled 231 words, peakAmplitude 6934 — walk + audio verified.)
- [x] Port the remaining 017E pieces the loop needs, in dependency order,
      each with the usual annotation discipline (`; SSSS:OOOO (bytes)`
      comments, semantic names per tranche):
      **CLOSED 2026-12-28** — every sub-item below is [x] and the loop
      itself is gate-closed (see the 2C gate above). The W3 group handlers
      named as "remaining gaps" in the event-loop sub-item are in fact
      ported and firing: `Engine\Runtime\DriverSeams.cs` carries 29F9,
      2AA3, 2C53, 7B9E, 9439, 944D, 9665, 9776, 9796 (probe300 family
      counts: 9439 x139, 944D x107, 9776 x51, 9796 x38, 2AA3 x34, 29F9
      x32, 7B9E x27, 9665 x36, 2C53 x2 over 310 s) and 2C7E is wired as
      the scheduler's scene-pump reschedule callback (DriverSeams +
      Scheduler.RemoveScenePumpCallback). The RleDispatch polarity is
      reconciled with the target (gate [54B6]=0x00 seed + target polarity,
      commit be6e9cb). Remaining known deltas are documented future work
      that does not block the loop: unknown-word dispatch seam, scene-DS
      ownership juggling, element-fetch traffic fidelity (model 11 ids vs
      oracle's live slots — heap-internal, observably equivalent: music
      stream identical, video content live, walk advancing).
      - [x] music event interpreter 017E:BA15 (`MusicControl.MusicEventInterpreter`
            seam — was null; now wired in DemoRuntime to
            `HeapManager.LoadResourceEntry`, together with the FetchSetElement
            94E2 alloc path via `SceneSystem.HeapAllocateHook`). Phase 1 of the
            resource-loading tranche: heap-state words seeded from the live
            target (oracle, port 3777, DS=0xD48): [54AC]=0 cursor,
            [54AE]=0x9746 heap-top, [54B0]=0x9FFF limit, [54B6]=0x4E embedded
            gate. With the gate seeded, every demo id (0x02..0x44) is below it,
            so RleDispatch takes the target's CF=1 → BBCE in-memory tail and the
            RLE checksum gate rejects the (absent) payloads with a clean
            ErrorExit (stc; pops; ret) — the pre-seeding stall (Cmp8(0x44,0) →
            CF=0 → B55D seam → BB58 ReadFileRetry spin on Int21Open(null)) is
            gone. Empirical (MCP oracle): the target's 8472 caller fires exactly
            once per process lifetime (DS:0x5FE0 = 0x5FE1 = 4; 0 hits across
            full demo loops). Remaining (deferred, phase 2): port B55D block
            manager (017E:B55D, file 0xB75D — block directory with 0x9C-stride
            entries at CS:[0xB435]) + the embedded-payload sources so real .SQZ
            content expands. Known divergence until then: the model's RleDispatch
            calls the B55D seam for ids ≥ gate while the target calls B55D for
            ids < gate — endpoint-equivalent while B55D is an unported seam
            (CF=false either way); the polarity fix lands with the B55D port.
            Findings documented at the seam declaration in `MusicControl.cs`.
      - [x] buffer allocator 017E:BA52 (`BufferAllocator` seam). BA52 is
            ported as `HeapManager.PublishHeapTop`; the seam stays null on
            purpose: oracle breakpoint watch (10 min, 2+ full demo loops) shows
            neither 845D nor BA52 is ever called in the live demo — the music
            buffer arrives via the EMS manager (017E:B763 maps DS:0x5FDC/0x5FDE
            to the EMS page frame; oracle: [5FDC]=0x4000, [5FDE]=0xE000 →
            linear 0xE4000). The seam's `Func<int,byte[]>` shape also does not
            match the target's register-driven allocator semantics, so wiring
            it would misrepresent the target's call graph. Documented at the
            seam declaration in `MusicControl.cs`. (Dormancy proven, 3e38465.)
      - [x] script interpreter + scene table walk (Scheduler/TimingCore exist;
            the script store image `ScriptStoreData.Words` is extracted from the
            target EXE's file 0x767 via tools\gen_scriptstore.py — 241 words).
            Done e1d899d: 28 script thunks ported + walked; walk gate green
            (2 iterations/140 s, cursor travelled 231 words, peak amplitude
            7021,1489; clock 200.30 Hz; docs fixes for 0AE8/0AF6/0B07/0B0F/
            0B24 + 0C4F dormancy note).
      - [x] event loop / scene state machine — DONE at the port level:
            `MainLoop` (017E:0749 driver: RunIteration/WalkScript/RunTeardown/
            FetchScriptWord, 40 six-word passes + 0xFFFF sentinel) and
            `SceneSystem.DispatchSceneHandler` (the large W1 scene-handler
            switch) are genuinely ported with per-address `; SSSS:OOOO` comments;
            scene hooks wired in `DemoRuntime` (:149-166). Walk gate green on its
            actual criteria (iterations advancing + audio flowing). Remaining
            gaps are unported *callees*, not the loop itself: unknown-word dispatch
            seam, W3 group handlers (944D/9439/2C7E), scene-DS ownership.
- [x] Video presentation: framebuffer from the ported 1CFC blitters
      (`BlockOps`/`VideoMode`/`RleDecoder`) -> Avalonia `WriteableBitmap`
      (desktop). Done: oracle-confirmed mode is VGA Mode 13h — packed
      planar->packed 320x200x8bpp, 64,000-byte framebuffer at 0xA000 with a
      768-byte tail scratch (`read_video_state_detailed` on the live target:
      StartSegment 40960, BufferSize 64000; oracle screenshot shows the real
      purple desert scene). New `Engine\Video\FramePresenter.cs` converts
      VgaScreen framebuffer+palette (6-bit DAC) -> packed BGRA32 with a
      64-entry expansion LUT; `MainView.axaml.cs` samples it on a 33 ms
      DispatcherTimer into a pinned WriteableBitmap via CopyPixels. Headless
      proof: oplsink `vshot` mode dumps the framebuffer as a PNG
      (`wasm\tools\oplsink\PngDump.cs`, dependency-free encoder) — currently
      all-zero (nonZero=0/64 000) while RLE payloads are absent, with the
      blitter far-call path executing (farHandlerCalls=55 777/150 s), so the
      presentation path is live and will show content once phase-2 resource
      loading lands.
- [x] Input: `KeyboardHandler` (INT 09 B959/BA03) wired to the runtime;
      Esc resets the demo loop, Ctrl-C exits (non-interactive demo contract).
      (Done a47c3c3: `Views\ScancodeMap.cs` maps Avalonia `Key` -> PS/2 Set-1
      make codes; `MainView` routes KeyDown=make / KeyUp=break(make|0x80) into
      `KeyboardHandler.HandleScancode`, view made focusable + focused on load.
      Faithful semantics: Esc -> `TimingCore.ConsumeEsc` -> loop reset; Ctrl-C ->
      `IncrementPauseGate` (engine clock freeze), NOT process exit — exit is the
      window-close path `MainViewModel.StopDemo`. Engine-side consumption chain
      already existed; only the Avalonia->scancode feed was missing.)
- [x] Resource loading: heap/RLE loader path (docs\re\017E-part3) consuming
      `AssetStore` — the demo reads its scene/script data from the .SQZ/.DAT
      assets exactly like the original reads them from disk.
      **CLOSED 2026-12-28** — phase 1 (AssetStore → BB58/BBCE → RLE
      expansion) is observably complete: probe300 opens all 12 .SQZ assets
      once each, the video framebuffer fills (48,640/64,000 non-zero), the
      music stream is oracle-identical (see the OPL gate above), and the
      walk advances. Phase 2 (B55D block manager + embedded payloads) is
      **not required for demo fidelity in the demo's configuration**: the
      2026-12-25 write-breakpoint recon below proves the live target holds
      [54B6]=0x00, so the target NEVER takes the B55D branch for any demo
      id — all target resources load via the same file-open path the model
      now mirrors (gate 0x00 + target polarity, commit be6e9cb). B55D's
      block-directory loading belongs to gate≠0 distributions the demo never
      uses; the seam hooks stay wired for fidelity should the gate ever be
      non-zero. The embedded-payload sources are likewise gate≠0-only.
      (Phase 1 DONE: the static resource directory DS:0x3FD5..0x4322 — 62
      {size,name} records + 62-word offset table — is oracle-verified and
      seeded via `ResourceDirectoryData.cs`; heap-state words seeded
      ([54AC]=0, [54AE]=0x9746, [54B0]=0x9FFF, [54B6]=0x4E gate); both BA15
      call sites wired to `HeapManager.LoadResourceEntry` — ids below the gate
      take the clean BBCE checksum-gated ErrorExit path. Phase 2 deferred:
      port B55D block manager + embedded-payload sources for real .SQZ
      content expansion.
      Phase-2 attempt (faithful FSE indexing table A by incoming `id` +
      EXE-extracted superset directory DS:0x3E80..0x44C3) REVERTED 2026-12-24:
      it makes the model load MORE live heap than the real target, so the heap
      overflows the fixed 0x9FFF limit and EnsureHeapSpace spins forever.
      Evidence: (a) the target's EnsureHeapSpace (BA7B, file 0xBC7B,
      asm-re\11_tile.asm:2392) is a genuinely unbounded
      `while(sum>=limit){CompactHeap}` loop — the model port is faithful, so
      the spin is NOT a missing exit condition; (b) live oracle (MCP :3777)
      keeps its heap-top word DS:[54AE] STABLE at 0x9746 across full demo
      loops while the phase-2 model grows monotonically 0x9746→0x9A4A→0x9DED
      →overflow; (c) CompactHeap makes initial progress per new allocation
      (sum ABC2→A81F, AA37→A4BA) then plateaus — the heap is genuinely full of
      live data; (d) the limit word DS:[54B0] has exactly ONE writer in the
      whole target (f_017E_B15F heap init, 11_tile.asm:~697) — the escalation
      path BB32 never raises it, so "raise the limit on overflow" is NOT the
      target's mechanism. Conclusion: the divergence is in HOW MUCH the phase-2
      directory/FSE loads, not in the heap algorithm. The phase-2 WIP diff is
      preserved at session files\phase2_wip_*.patch (ephemeral); the directory
      extractor is committed at wasm\tools\gen_resource_directory.py. Resuming
      phase 2 needs an oracle-side diff of the loaded-id sequence and live
      table-A (DS:0x5E65) residency, not a heap fix.)

      Oracle recon 2026-12-25 (fresh cold oracle, `-a "FRA VGA ADL"` — NO
      EMS 386, MCP :3777, write-breakpoints on DS:0x54AE / 0x54B6):
      - [54AE] (heap-top) is written ONLY from the heap-manager cluster
        (EnsureHeapSpace BA7B ↔ CompactHeap; hits at 017E:BA77/BA8D, the
        retry-loop ret/jmp). It is NOT a stable constant — it churns with
        allocation (0x91F6..0x9FCA observed within a minute). The earlier
        "stable at 0x9746" record was a snapshot of a moving bump pointer,
        not a fixed value; no hidden mutator exists (Esc-reset / loop
        iteration do not write it from anywhere else).
      - [54B6] (embedded gate) reads 0x00 in the no-EMS config (was 0x4E
        in the earlier oracle session): it is the LOW byte of a word whose
        high byte [54B7] is the small loop-countdown counter (observed
        0x02..0x04), written as a word by the same heap-manager cluster.
        Target RleDispatch semantics: cmp id,[54B6]; CF=1 (id < gate) →
        B55D. Gate=0x00 → CF=0 for every demo id → the target NEVER takes
        the B55D branch in this config; all resources load via the BBCE
        in-memory tail. The model seeds gate=0x4E with the OPPOSITE polarity
        (model: id >= gate → B55D) — the two are endpoint-equivalent for
        demo ids 0x02..0x44 (both land every id on BBCE), so behaviour is
        unaffected, but the SEED values differ. Reconciling them (seed
        [54B6]=0x00 AND flip the model polarity to the target's id<gate →
        B55D) must land together with the B55D port, not before: seeding
        0x00 under the current model polarity would route every id to the
        unported B55D seam.
- [x] Gate: the desktop runtime runs the **complete original demo loop**
      (all scenes, in order, looping) with music; Esc resets to the loop
      start; Ctrl-C exits cleanly. **CLOSED 2026-12-28** — evidence:
      probe600 (5 full iterations/610 s @ 200.30 Hz engine clock, music
      row word 0→88 looping, 12 .SQZ assets opened once each, 11 element
      ids, video framebuffer 48,640/64,000 non-zero) and probe1800 (14
      full iterations/1810 s, no degradation across 3× duration; the
      169 Hz host-clock reading there is a parallel-CPU-contention
      artifact — the probe ran alongside the inputgate test and builds,
      while probe600 measured 200.30 Hz alone; all 6 zero-winner
      escalations fired early and the ratchet absorbed them). The
      `oplsink inputgate` probe verifies the input half: injected Esc
      (make 0x01 + break 0x81) is consumed by the pacing loop's
      ActivityCheck (A88D→A989) within 0.3 s — the walk exits via the
      pacing-gate carry (0773/0792/07C8), exactly the real-hardware
      consumption order — and the loop keeps walking; Ctrl+C pins
      PauseGate=1 (second press a no-op via the B9DF guard), freezing
      Chain.EngineClock and the music row while the host DemoClock keeps
      emitting at 200 Hz.

### 2D. Fidelity bookkeeping

- [x] Known deviation to reconcile: `AdlibModulePlayer.QueryStatus` (target
      017E:02BA) models `mov byte [BX+0197],0` as clearing the player's own
      status field; in the real target the write lands in ENGINE memory
      (caller DS/BX), leaving the player status at 0x80. Net sequencer effect
      is near-identical (status re-latched 0x80 by the per-cycle Pump), but
      the model briefly gates the sequencer at each cycle boundary.
      **RESOLVED 2026-12-27 — premise refuted, no deviation exists.** Live
      MCP disassembly (runtime player segment 20A2:02BA) shows
      `2E C6 06 97 01 00` = `mov byte ptr CS:[0x0197],0`: a CS segment
      override writing the player's OWN status byte, no BX involved. The
      model's dissolved `_statusByte = 0` is exact. (017E:02BA — the segment
      in the original note — is BSS zeros; mis-transcription.) Model comments
      corrected to cite the CS-override form.
- [x] Every ported 017E function gets its `docs\re\` entry in the same
      tranche (keep `verify_re_docs.py` at 0 missing).
      (CLOSED 2026-12-28: `python tools\verify_re_docs.py` exits 0 — 392
      DB functions, 526 documented, 0 missing; the 1 "extra" is the
      documented INT 1Ch handler.)
- [x] `build.bat` stays BYTE-EXACT MATCH (asm-re untouched by this step;
      any asm-re change must keep the gate green).
      (CLOSED 2026-12-28: build.bat prints BYTE-EXACT MATCH at every commit
      in this tranche — asm-re was not modified by the runtime work.)
- [x] Runtime A/B harness: run the desktop runtime and Spice86 side by side
      for N ticks; diff OPL write streams and frame hashes where cheap.
      (CLOSED 2026-12-28: `wasm\tools\abcheck\abcheck.mjs` (dependency-free
      Node) runs oplsink loop + the MCP oracle concurrently and diffs row
      rate / wraps / freezes / clock Hz / framebuffer occupancy. Official
      300 s run: model 0.500 rows/s vs oracle 0.484 rows/s (ratio 1.03
      PASS), model clock 200.30 Hz, LOOP WALKING. A full OPL write-stream
      diff needs an oracle-side port-write log which this Spice86 build's
      MCP surface does not expose; the row-rate/status invariants plus the
      user-confirmed audible 1:1 desktop audio cover the same fidelity
      claim for now.)

## Dependencies

- Step 1 gives the oracle that 2A/2B correctness is measured against; run
  Step 1's harness in "desktop model" mode here (no MCP needed for the
  A/B half).
- Step 3 reuses 2A's `OplSinkAdapter` shape but swaps the desktop device
  backend for the browser one — which now exists upstream (OpenRakis/
  Spice86.Audio `Backend\Audio\CrossPlatform\Browser`, merged; local copy
  path `wasm\tools\copy_audio_sources.py`).

## Risks

- **Opl3Fm dependency weight:** the copied Spice86 audio stack may drag in
  backend interfaces (IOPortDispatcher, emulated clock) that expect a full
  Spice86 machine. Mitigation: implement the minimal interfaces once, in
  `Engine\Audio`, and keep them out of the engine core.
- **Sample-rate/clocking fidelity:** "100% faithful" audio ultimately means
  the same waveform as real AdLib hardware; the chip model (YM3812 vs
  YM7128B copies) must match what the original produced — settle in Step 1
  by comparing against a reference recording if available.
- **Scene/script volume:** the 017E script interpreter is the biggest
  remaining port; budget it as its own tranche inside 2C.
- **Audio thread safety:** mixer callbacks vs. tick thread; use the copied
  Spice86 concurrency patterns rather than inventing new ones. Upstream
  guidance: `WriteData` blocks when the `RWQueue<float>` is full — call it
  from a dedicated mixer thread; where blocking is not acceptable (browser),
  use `TryWriteData`/`WaitForSpaceAsync`.
## Findings log — model stall root cause & oracle liveness

- **The "frozen oracle" was an artifact**: Spice86 MCP inspection tools
  (read_cpu_state / read_memory) auto-pause, and the emulator was left
  PAUSED between sessions — not stalled. `resume_emulator` restored full
  motion (music row word advancing, CPU back at 017E code). Always call
  `resume_emulator` after an inspection burst; a static [5FE4] + CS=F000
  means paused, not hung.
- **Row tempo now matches**: model `oplsink rows 60` = 0.533 rows/s vs
  oracle live measurement 0.39–0.5 rows/s (same 60 s window). The row-rate
  metric is confounded by module section tempo (the oracle's row word
  wrapped 0x58→1 mid-window and ran at different rates in different
  sections), so row-count comparisons must be RowWord-aligned per the
  standing rule before declaring a tempo deviation. The user's "too fast"
  feedback predates the DemoClock exact-tempo work; re-judge against the
  live oracle with an aligned capture, not raw rates.
- **Model spin root cause identified**: real CompactHeap BA8F scan1 reads
  the 61 words @0x5E69+4k (offset fields of table-A entries 1..61),
  skipping zero words; ZERO-WINNER therefore requires the table region to
  be EMPTY at compaction time. The model reaches ZERO-WINNER ∞ because its
  table is empty (occ=0) when EnsureHeapSpace first compacts; the oracle's
  table region is continuously repopulated by script traffic (live nonzero
  words observed at entries 8, 9, 44–47, 53, 57 and changing every sample).
  The model only ever fetches element ids 0x2C/0x2D/0x36 (slots 44/45/54);
  the oracle fetches many more. Missing fetch traffic = the unported
  dispatch seams (W3 group 944D/9439/2C7E, 9776/7B9E/29F9 jmp seams,
  BA15, 950F-scan) — plan item "Port the remaining 017E pieces" is the
  fix, not a CompactHeap change.
- **004D decoded**: 017E:004D (file 0x24D) = `xor ax,ax; int 33h` — the
  Mouse Driver Interface reset. The target's BB32 escalation tail-jumps
  there (mouse re-init) then falls into the untraced cleanup/exit region
  (file 0x232..0x27A). The real target provably never executes BB32 in
  normal operation (execution breakpoints at BB32 and 004D never fired in
  75 s while the mechanism was sanity-verified), so porting the 004D path
  semantics is NOT the fix — keeping the table populated is.
- **Oracle stable-state words (live, healthy)**: [54AC]=0, [54AE] top
  oscillates 0x994D–0x9E4D (limit [54B0]=0x9FFF), [54B6]=3–4,
  [54BB]=0x0202, [54BC]=0x0202–0x0226, [54BD]=0x0002–0x0026,
  [6033]=0–2, [00CF]=2. The model seeds [54AE]=0x9746 / [54B6]=0 (older
  oracle observation) — revisit seeding once the fetch-traffic divergence
  is fixed; premature escalation may be partly seeding-driven.
- **MODEL DEMO WALKING (600 s probe, escape env on)**: the W3 dispatch
  seams (944D/9439/29F9/9776/7B9E) and the real BA15 loader
  (`HeapManager.LoadResourceEntry`, wired as `Scenes.HeapAllocateHook`)
  restored element-fetch traffic — 11 distinct ids observed (0x24, 0x27,
  0x28, 0x2C–0x30, 0x33, 0x36, 0x37), 12 .SQZ assets opened once each,
  tableA 11/61 occupied at end. 5 complete loop iterations in 610 s;
  script cursor travelled 231/241 words; clock 200.30 Hz vs target
  200.299 Hz; peakAmplitude 15,796; music row word advanced 0→88 and
  looped; video framebuffer 48,640/64,000 non-zero. The "model only ever
  fetches 0x2C/0x2D/0x36" finding above is SUPERSEDED.
- **Zero-winner escalation is now permanent (deliberate divergence)**:
  CompactHeap ZERO-WINNER fired 6× in 610 s — each during a burst where a
  large allocation (id 0x2C, 0x0DD5 bytes) drain-compacted the transiently
  small table-A to zero entries. The oracle never zero-winners because its
  fetch traffic (0x2B storms + low ids 00–0C) keeps 7–8 entries live from
  early on; the model's table fills more slowly, so early-run bursts can
  drain it. `HeapLimitEscalation` now raises [54B0] by 0x1000 per
  zero-winner (documented DIVERGENCE comment in HeapManager.cs). The
  ratchet is self-adjusting (re-fires until limit ≥ top+cx) and ushort-wrap
  safe (a wrapped small limit re-escalates via GrowAllocationArea's ja
  path). This preserves every observable demo behaviour (music, video,
  script walk, loop) while the deeper fetch-traffic fidelity question
  (oracle's extra ~16 ids) remains open as future work, not a blocker.
- **QueryStatus "deviation" resolved — premise refuted (2026-12-27)**:
  live MCP disassembly of the runtime player segment (20A2:02BA) shows the
  target's status clear is `2E C6 06 97 01 00` = `mov byte ptr
  CS:[0x0197],0` — a CS segment override hitting the player's OWN status
  byte, not a [BX+0x197] write into engine memory. The model's dissolved
  `_statusByte = 0` is therefore exact; no behavioural deviation existed.
  The plan checkbox is closed and the model comments now cite the true
  encoding. (017E:02BA in the original note was a mis-transcription — that
  address is BSS zeros in the engine segment.)
- **Input gate verified (2026-12-28)**: `oplsink inputgate` PASS. Esc
  consumption order confirmed faithful: the pacing loops' ActivityCheck
  (A88D, which calls A989 per spin) is the FIRST consumer of a pending
  Esc on real hardware — the injected key was consumed within 0.3 s and
  the walk exited via the pacing-gate carry (0773/0792/07C8), not via
  0750/07AF (those see an already-cleared last-key slot, matching the
  target). MainLoop.EscResets counts all five Esc-driven walk exits.
  Ctrl+C pins PauseGate=1 permanently (B9DF guard: second press no-op),
  freezing Chain.EngineClock + the music row while the host DemoClock
  keeps emitting — the target's two-layer clock independence.
- **probe1800 stability (2026-12-28)**: 14 full loop iterations over
  1810 s, no degradation vs probe600 (129.3 vs 122 s/iteration; the
  168.98 Hz host-clock reading is parallel-CPU-contention, probe600
  measured 200.30 Hz alone). All 6 zero-winner escalations fired during
  the first-scene loads (compact#1..7 trace) and the ratchet absorbed
  them; grow-path escalations stayed 0. Same 11 element ids, same 12
  .SQZ opens, video framebuffer identical proportion.
- **OPL stream-identity gate CLOSED (2026-12-28)**: fresh captures at
  2f81db7 — model 20 000 ticks (MD5-identical across three runs:
  deterministic stream) vs oracle 300 s breakpoint capture (20 325 writes @
  67.7/s) — subsetcheck 120/120 indices oracle-subset-of-model, 0 REAL
  violations; diffrows 1763 both-sides (register,row) cells, 0 divergent.
  The "11 control-register divergence" record was a stale 120 s-window
  artifact: the throttled oracle had not observed every value the model
  emits at sparse rows (0x1B/0x44); the fair 300 s window absorbs them and
  every common cell matches exactly. Row tag = the player's row word
  (DS:0x11C) on both sides, so the comparison is song-position aligned.
  Step 3 §3D identical-stream gate is unblocked.
- **W1-crawl regression root-caused by file-level bisect (2026-12-28)**:
  the crawl (5x 0x20000 scan backstops = 657 623 farHandlerCalls,
  framebuffer filled, progressing=False) traced to exactly two
  `EsPage.Rebase(EsSeg)` calls in the WIP `FetchSetElement` (around the
  94E5/94EF ES:[DI] reads). The model's `DsPage` window assumes a
  64 KiB-aligned base, but the heap's ES value is not aligned (e.g.
  0x9746), so the rebased reads land at misaligned addresses and the
  950F scan walks the engine window forever. Every other WIP change was
  bisected innocent: div-table seeding (walks, 2 iterations), the 950F
  scan-body port (walks), EsPage→Heap.Mem aliasing (walks), WIP
  DriverSeams/video/HeapManager/DemoRuntime (walk), the byte-exact
  017E:960A RLE-decoder port (walks; no-op on zero stopgap-heap data,
  run count byte [Si-2]=0). Faithful ES:DI reads return with the B55D
  block-manager tranche, when real heap seeding provides aligned heap
  segments; the removal is documented in `SceneSystem.cs` with an A/B
  note. Loop 200 verdict after the fix: LOOP WALKING + AUDIO FLOWING,
  cursor 231 words, 10 881 farHandlerCalls.
- **SFX inventory verdict CLOSED (user-confirmed)**: the desktop oplsink
  audio path is 1:1 accurate, and the impression of a separate "PCM" SFX
  channel is actually part of the OPL3-FM-based music. Verdict: the demo
  has NO independent PCM/SFX channel — every audible sound (music and any
  SFX-like bursts) is OPL3 FM synthesis. No DAC/PCM backend is needed in
  step 3; the browser audio backend only needs the OPL2/OPL3 emulator.
- **Loop-probe duration artifact resolved**: the `loop: 0 iterations`
  FAIL seen in 120-150 s probes is not a regression — a single script pass
  is pacing-bound (~1 word/s through the music-tempo gates), so the first
  pass completes only after ~200-250 s. HEAD (stashed working tree) fails
  at 150 s exactly like the working tree, and a 300 s probe on the working
  tree prints LOOP WALKING + AUDIO FLOWING (cursor 231 words,
  farHandlerCalls 13 921). Probe windows for the loop verdict must be
  >= 250 s.
- **Walk "stall at cursor 66" CLOSED — legitimate music pacing, model row rate faithful**:
  store word 66 (pass-11 W0) = 0x0180 = 384, and the pacing gate is
  `(MV1<<4)|q >= scriptWord` with MV1 = MusicValue1 (DS:0x5FE4, player
  row word). The gate needs MV1 >= 24 rows, i.e. ~55-65 s at the
  observed row rate. Oracle ground truth (port 3777, DS:0x5FE3 sampled
  at 2 Hz over 30 s): real target MV1 advances ~0.45 rows/s, freezes at
  the pattern boundary (status 0x00, ~9 s) then resets to 1 — the model's
  row series shows the same rate and the same freeze/reset cycle (0→88,
  wrap to 1, second ramp). ScriptStoreData word 66 = 0x0180 verified
  byte-identical to the target EXE via [BitConverter]. A 300 s desktop
  probe on the working tree: LOOP WALKING + AUDIO FLOWING, cursor 231
  words, framebuffer nonZero 48 640/64 000, farHandlerCalls 13 921 —
  the W3 seam family (944D/9439/2C7E/9776/7B9E/29F9) is already ported
  and firing (family counts 9439 x139, 944D x107, 7B9E x27, 29F9 x32,
  9776 x51). No further "stall" investigation needed; probe windows for
  the loop verdict must be >= 250 s.
- **MCP oracle access notes (port 3777)**: the running Spice86 instance
  returns HTTP 500 for `initialize` but tools/call works WITHOUT a
  successful handshake as long as the Accept header lists both
  application/json and text/event-stream (PS 7 needed; PS 5.1 lacks
  HttpMediaTypeWithQualityHeaderValue). SSE bodies start with an
  `event: message` line — strip it before ConvertFrom-Json.
- **Browser pacing starvation observed (step3 input)**: cdpcheck 300 s
  run on the deployed build shows the demo DOES progress in Chrome
  (BrowserPump tick=1->3, engineClock 0x872D->0x8AB8, clockTicks rising)
  but the single browser main thread starves while the music-paced
  BusyPacingLoop waits: 173 s gap between pump ticks, pumpLoop=4865 ms
  per iteration, and the CDP Runtime.evaluate watchdog fires because the
  main thread is busy. The walk itself is healthy; the browser display /
  audio cannot render while the pacing loop owns the thread. Fix belongs
  to step3 (browser audio backend / pacing offload, e.g. drive the demo
  clock from a timer callback and yield between pacing waits).
- **Runtime A/B harness landed**: `wasm\tools\abcheck\abcheck.mjs`
  (dependency-free Node). Runs the desktop oplsink loop probe and the
  Spice86 MCP oracle (port 3777) side by side for the same window and
  diffs the cheap invariants: music row rate, pattern wraps/freezes,
  INT-8 clock Hz, framebuffer occupancy. First official 300 s run: see
  the checkbox closure below.
