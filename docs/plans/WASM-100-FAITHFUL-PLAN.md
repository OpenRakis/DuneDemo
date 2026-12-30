# WASM Demo 100% Faithful — Master Plan (written fresh, 2026-12-30)

Mission: `wasm\DuneRepro` reproduces the original 1992 Cryo *Dune* demo
(`DUNEDEM.EXE`, 66,404 bytes, SHA256 `5acf35ec…e50293`) with **bit-exact
video** and **faithful OPL3 music**. The only permitted emulation is the
OPL3 chip itself — everything else (CPU, timing, video, script logic) is
native C# transcribed from the byte-exact NASM sources in `asm-re\`.

Standing user orders (non-negotiable):

- **The repro must REPRODUCE.** Clear semantic names for everything; only the
  code matters; no drift, no "in range" hand-waving, no stopgap fakes left in.
- **No EMS 386** in emulated program args. Oracle launch: same args as
  `Dune.bat` for `-e`, plus `--Debug` (starts paused).
- **No headless Chrome.** Every wasm rebuild is followed by a fresh, visible
  Chrome restart. Kill/restart Chrome and the Spice86 oracle freely — the agent
  controls both.
- **Use python, not PowerShell**, for analysis/automation (token cost).
- Don't wait on background shells too long; don't search for "pre-existing
  issues" — everything is new, the target is the original demo.
- Commits: `RE:` prefix + `Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>` trailer.

---

## 1. Ground truths and how to use them

| Truth | Where | Role |
|---|---|---|
| Byte-exact reconstruction | `asm-re\` + `build.bat` (prints `BYTE-EXACT MATCH`) | **The spec.** File offset of 017E code = runtime offset + 0x200. `asm-re\NN_tile.asm` org = first file offset of the tile. |
| Live emulator oracle | Spice86 via MCP (skill `spice86-mcp-debug`; port 8081) | Ground truth for *runtime* behavior: slot values, call order, heap windows. Handshake (initialize + notifications/initialized) on one connection before every tools/call; payload in `result.structuredContent`. |
| Function docs | `docs\re\` (392/392 machine-checked; start `INDEX.md`) | Plain-language per function; coverage gate `python tools\verify_re_docs.py`. |
| Live 1CFC capture | `live_1cfc.bin` in session folder (64K, offset == segment offset) | Primary source for the blitter library (16EE/1782/171C/174A/39AE/0BB3 already dumped with capstone). |
| Generated overrides | `A43A6F7F…\GeneratedProject\spice86dumpCfgGeneratedOverrides\` | Spice86's CFG-derived call structure. |

**Method per function (the only loop that works):**
1. Read the target listing in `asm-re\` (file offset = runtime + 0x200 for 017E).
2. Transcribe literally into C# — same 16-bit wrap, same flag quirks, same
   do-while/`loop` semantics, dead reads included with a comment.
3. Cross-check runtime values (slots, counts, addresses) against the live
   oracle; the LIVE emulator wins on any disagreement with comments/docs.
4. Wire seams → real calls; delete the seam.
5. Gate: `build.bat` stays BYTE-EXACT; `python tools\verify_re_docs.py`
   exit 0; `dotnet build` the Browser project; fresh visible Chrome.
6. Commit `RE:`.

## 2. Current state (verified 2026-12-30)

- **Ported & working in the repro:** timing core (DemoClock/PitTimerChain/
  TimerWheel/TimingCore), RNG (DemoRandom), scene engine skeleton,
  FetchSetElement/DispatchWordListPair/div path, RLE decoder family,
  blitter 0BB3/16EE-wrapper math (ScaledLine.cs holds the 1782 family, but
  with stale 1640-era citations and `screen.Segment` plot targets instead of
  EsStore), heap manager, SqZ decoder, AdLib module player scaffolding.
- **Ready to write, model 100% verified (this tranche, do FIRST next session):**
  the RunScript/script-stream subsystem. Full verified model lives in session
  checkpoint 241 §4 + the corrections re-verified in the latest segment
  (LFSR 39AE body executes **exactly CX times**, not count−1). Files:
  - CREATE `wasm\DuneRepro\DuneRepro\Engine\Runtime\ScriptStream.cs`
    (partial SceneSystem): RunScript2D51 (ENTRY 2D51 + HEAD 2D7A loop),
    Special2F09, InsertSorted2F26, ClampByte129B, CursorFrame76AC,
    PreserveBXDX965D, ResetScriptStack2F6D, FindSentinel2FDE,
    AddPointSample2FFD (+EntryA 3019 / EntryB 303C / AppendToBuffer306A),
    FixedPointScriptStep2DE0 (FPS: prologue, LOOP1/LOOP2, MID 3068 block,
    LOOP3/LOOP4 with `CsGlobals.DirectionFlag` std/cld bracket around
    FarCall(0x4494)).
  - CREATE `wasm\DuneRepro\DuneRepro\Engine\Video\LfsrFill.cs` (1CFC:39AE):
    entry AX=seed, BX=W2+i, CX=count, DX=ensured word, SI=tap, DI=stride,
    BP=mask seed; di0 = Blitter.ScreenOffsetFromCoords(BX,DX,[0198]) ONCE;
    push di saves stride → pop bx; per-iter shr bp/xor tap/
    fill=((((bp&3)−1)&0xFF)+DH)&0xFF / es.Store / DF-aware advance /
    dxAcc+=stride; literal 8086 LOOP.
  - EDIT `ScaledLine.cs`: plot sites → `EsStore.Store`, DF-aware degenerate
    advances, citations 1640→16EE, 16D4→1782, 166E→171C, 169C→174A,
    0B99→0BB3; add `using DuneRepro.Engine.Runtime;`.
  - EDIT `VideoFarBridge.cs`: register far slots 0x4450→OnFillRun4450
    (Bp=mask seed 0xFFFF in, Bp=Globals.Word018F out) and 0x4494→
    OnFillFillLfsr4494; update header slot map; `EsStore.Who` tags.
  - EDIT `DriverSeams.cs` ~322: `Seam("2D51",…)` → `RunScript2D51(Ax);`.
  - EDIT `SceneSystem.cs` ctor: after `Ds.W(0x5FF4,0x2134);` seed
    E97C..FFFF from `DsScriptStreamImageData.Bytes` + `Ds.W(0x541F,0x47A8);`.
  - EDIT `BlockOps.cs`:16 citation 1640→16EE.
- **Unported (seams still live in the repro — 34 distinct targets, all 017E
  unless noted):** 04E3, 2B97, 2BAB, 2C7E, 2CFB, 3F8B, 400E, 411E, 41E5,
  4232, 4465, 446B, 4563, 4706, 4733, 4B66, 5092, 509A, 76FB, 7C9B, 7CB9,
  7E0B, 83C7, 94A4, 9559, 9691, 96D4, 9B88, 9BDC, 9C83, AAD6, AFA0, BA15
  (+ 2D51 this tranche). Several are one-line tail-jmp aliases — collapse
  them as their callees land.
- **Music:** `AdlibModulePlayer.cs` + PatternSequencer + EventDispatch exist
  but the 209E module player itself (9 voices, far veneer 209E:0100–010C) is
  NOT ported; docs complete in `docs\re\209E.md`. OPL3 synth chip itself is
  the copied MAME/YM7128B/OPL3 code (the ONLY permitted emulation).
- **Resources:** AssetStore/SqzDecoder/HeapManager ported but scene content
  still arrives via stopgap-empty pages in places (RLE guard swallows CX=0);
  the loader/B55D block-manager tranche is what turns those into real data.

## 3. Tranche order to 100% (each tranche = one or more commits, gated)

**T1 — RunScript/script-stream (model done; write it).**
Exactly the file list in §2. Success gate: no `Seam("2D51")`; demo renders the
scripted scenes with correct geometry; oracle slot cross-check
([541F]/[5411]/[5413]/[3ACB] evolution matches on a paused oracle trace).

**T2 — Remaining 017E scene engine seams, dependency order:**
  1. `2D51` family closure: 2C7E (reschedule), 2CFB, 2B97, 2BAB, 4B66,
     3F8B, 400E, 411E, 41E5, 4232, 4465, 446B, 4563, 4706, 4733 (scene
     cascade + block-manager B55D-adjacent callers).
  2. `76FB/76AC-adjacent` cursor/score family (76FB), 5092/509A projection,
     7C9B/7CB9/7E0B, 83C7, 9B88/9BDC/9C83, AAD6 (key probe), AFA0, BA15
     (heap alloc), 94A4/9559/9691/96D4 (set-manager tails).
  3. Element refresh cascade + B55D block manager (replaces stopgap-empty
     scene pages; kills the RLE CX=0 guard swallow paths for real).
For each: asm-re listing → literal transcription → oracle slot cross-check →
seam removal → gates. Update `docs\re\` entries as functions gain semantic
names; keep `verify_re_docs.py` at exit 0.

**T3 — Resource loading fidelity.**
Port the demo's heap/RLE resource loading (017E EMS/heap window juggle is
already modeled; the loader reads `.SQZ`/raw assets): AssetStore + SqzDecoder
exist — wire the real asset pipeline so HeapManager content equals the target
at every scene boundary. Gate: heap-window byte compare vs oracle
(`spice86dumpMemoryDump.bin` diff on deterministic clocks,
`--ReproducibleRun` + fixed `--ClockStartTime`).

**T4 — Music: 209E AdLib/OPL2 module player.**
Port the 9-voice player from `docs\re\209E.md` + `asm-re` 209E tiles
through the four far pointers (209E:0100–010C) into
`Engine\Music\AdlibModulePlayer*`. Register the far slots in a music-side
bridge mirroring VideoFarBridge. The OPL3 chip underneath is the copied
emulation (permitted). Gate: register-stream compare — log every OPL write
from the repro and from the Spice86 oracle (`read_opl_state` / IO trace) on
the deterministic clock and diff; music timing follows PitTimerChain.

**T5 — Full-demo fidelity sweep.**
- Deterministic A/B: run repro and oracle with `--ReproducibleRun`, fixed
  clock; dump framebuffer bytes at N checkpoints (scene boundaries), diff.
- Esc-resets-demo-loop and Ctrl-C-exit behaviors match.
- `python tools\verify_re_docs.py` exit 0; `build.bat` BYTE-EXACT;
  `docs\re\` coverage 392/392 with no gaps.
- Final visible-Chrome soak: full loop, video+music, no seams firing
  (add a debug assert that Seam() is unreachable once all ports land).

## 4. Validation loop (every tranche)

1. `build.bat` → must print `BYTE-EXACT MATCH` (ASM side untouched but kept green).
2. `python tools\verify_re_docs.py` → exit 0.
3. `dotnet build wasm\DuneRepro\DuneRepro.Browser` (known-good baseline; the
   A43A6F7F… GeneratedProject csproj is EXPECTED to fail — ignore it).
4. Kill Chrome, launch fresh **visible** Chrome against the rebuilt demo
   (no headless, ever). Watch ≥2 demo loops.
5. Oracle cross-check on the touched addresses: python MCP helper
   (handshake → tools/call → structuredContent), breakpoint at the new
   functions, compare register/slot state at matching points.
6. Commit `RE: …` with the Co-authored-by trailer.

## 5. Known pitfalls (do not rediscover)

- HEAD terminator ⇔ word==0xFFFF; "negative" ⇔ word∈[0x7FFF,0xFFFE]
  (`js` quirk on (word−0xFFFF)). Transcribe literally.
- LFSR 39AE runs the body **exactly CX times** (checkpoint's count−1 claim is
  wrong; literal 8086 LOOP wins). CX=0 → 65535 iters, but FPS gates skip.
- Only LOOP4 sets DF=1 (std/cld bracket around FarCall(0x4494)) → model via
  `CsGlobals.DirectionFlag`; DF=0 at rest everywhere else.
- Far-call contracts: 16EE wrapper is GPR-neutral except BP←[018F]; 39AE exits
  with AX=seed, BX=stride, CX=0, BP=final mask.
- [541F] is modeled as a plain Ds slot seeded 0x47A8 (live SS:SP); rep stosb
  writes 23×0xFF DF-aware — does not clobber the return-address region.
- FetchSetElement model deliberately does NOT reproduce the 94AA
  `xchg [3E0C],bx` BX-clobber (established decision); InsertSorted's `Bx+=0x35`
  is dead — transcribe with comment anyway.
- No EMS 386 in oracle args; oracle runs `--Debug` (paused); python not PowerShell.