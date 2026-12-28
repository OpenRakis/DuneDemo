# Step 4 — Fully finished demo on GitHub Pages, 100% faithful to the original

**Goal:** the public URL (`https://openrakis.github.io/DuneDemo/`) serves the
**complete original Dune demo (Cryo, 1992)** running in the browser: video,
AdLib music, timing, input and the demo loop, indistinguishable in behaviour
from the original `DUNEDEM.EXE` (SHA256
`5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293`) running
under a real emulator — and provably so, via the harnesses from Steps 1–3.

**Prerequisites:** Steps 1–3 complete (oracle harness, desktop runtime with
scene composition + video presentation, browser audio backend). Step 4 is
integration, deployment, and the fidelity verdict.

## Work items

### 4A. Video completeness in the browser

- [ ] Enumerate every VGA mode/state the demo actually uses (from the ported
      1CFC `VideoMode` init family + scene scripts) and confirm each renders
      in the WASM framebuffer path (Steps 2C presentation -> browser canvas).
- [ ] Font/character fidelity: `DUNECHAR`/`DUNEPCS` assets through the
      ported RLE family — glyph-exact vs. original capture.
- [ ] Frame-exactness harness: run N seconds of the demo in (a) Spice86 with
      the real exe and (b) the browser build; capture framebuffers at fixed
      tick counts; diff. Any divergence traced to a specific ported primitive
      (`BlockOps` blits, palette, mode init) or an emulator quirk (document).
- [ ] Performance budget: >= 30 fps scene transitions on a mid-range laptop;
      preload strategy for the 41 asset files (32 .SQZ + 9 raw) — progress
      UI, caching (`wwwroot\assets` static + browser cache), optional
      service-worker precache.

### 4B. Deployment pipeline

- [x] GitHub Actions workflow `.github\workflows\pages.yml`: on push to
      `main` (and `v*` tag) + `workflow_dispatch`, sets up the .NET 11 SDK
      (pinned `11.0.101`, matching the local build SDK), `dotnet publish`
      `DuneRepro.Browser` Release, then uploads the static site to Pages via
      `actions/upload-pages-artifact` + `actions/deploy-pages`. **DONE** —
      YAML validated; the WebAssembly SDK nests the self-contained site under
      `<publish>/wwwroot` (index.html, main.js, `_framework/`, `assets/`),
      which is the uploaded artifact root (a "Verify site layout" step fails
      loudly if that ever changes). The audio JS bridge is embedded in the
      managed assembly, so nothing audio-related ships separately unless a
      site CSP blocks `data:` imports (then set `ScriptBaseUrl`). *Not yet
      exercised end-to-end:* the first push to `main` is the real test of
      CI SDK availability (`.NET 11` is preview) and the Pages environment.
- [ ] Host page: `wwwroot\index.html` shell (canvas + loading progress; the
      "click for sound" affordance from Step 3B is now optional — upstream
      resumes audio on the first trusted input automatically). *Currently the
      default Avalonia template splash (canvas via `#out`); a loading-progress
      UI + attribution footer is outstanding (ties to the licensing decision
      below).*
- [x] Repo hygiene: confirmed `DuneRepro.Browser/wwwroot/assets/` (generated)
      is gitignored (`wasm/DuneRepro/.gitignore:457`); the workflow's
      `CopyDemoAssets` target copies from the tracked `dunedemo\` source of
      truth (47 files: 32 .SQZ + raw .DAT/.HIF/.SAL/.BIN).
- [ ] **Licensing note (decide before going public):** the demo *data*
      (fonts, graphics, music module) is Cryo's. The repo already tracks
      `dunedemo\` as reference; publishing it on a public site should carry
      attribution and ideally the original's freeware/distribution terms.
      Record the decision (ATTRIBUTION.md + page footer) — this is a
      content-licensing question for the repo owner, not a code question.
      **Status: PENDING — owner decision required; deliberately not decided
      here.** The deployment pipeline (4B) is otherwise ready; this is the
      only item gating a public launch. Once decided, add `ATTRIBUTION.md`
      and the page footer, then flip this box.

### 4C. The "100% faithful" verdict checklist

Each line gets a recorded evidence link (harness output, capture, or doc):

- [ ] **Music:** OPL write stream identical to Spice86-run original over a
      full loop (Step 1 gate); audible waveform matches desktop (Step 3D).
- [ ] **Video:** frame diffs at fixed tick counts explainable only by
      documented emulator quirks (4A gate).
- [ ] **Timing:** demo pacing (scene durations, beat interval ~200.3 Hz
      chain) matches; long-run drift = 0 over 30 minutes (clock chase from
      Step 3B proven).
- [ ] **Input:** Esc resets the demo loop, Ctrl-C exits (desktop) / page
      unload handling (browser); keyboard layout quirks of the original
      INT 09 path preserved (`KeyboardHandler`).
- [ ] **Loop behaviour:** the demo loops exactly like the original (row
      wrap, voice restart, backup-count semantics — all sequencer paths
      covered by Step 1's per-handler sweep).
- [ ] **Byte-exactness of the reconstruction itself:** `build.bat` prints
      BYTE-EXACT MATCH (asm-re deliverable unchanged); `verify_re_docs.py`
      exit 0 (392/392 documented).
- [ ] **Determinism:** two browser runs produce identical OPL write streams
      and identical frame hashes at fixed tick counts.

### 4D. Launch

- [ ] Public URL live; README updated with the play link, the fidelity
      checklist summary, and the attribution/licensing note from 4B.
- [ ] Tag `v1.0-demo` (or owner's preference); release notes referencing
      the target exe hash and the harness evidence.
- [ ] Post-launch monitoring: Pages build badges green; a scheduled
      (monthly) workflow re-run that re-executes the determinism gate and
      fails loudly if the demo regresses.

### 4E. Visual fidelity: 100% faithful screenshots, pacing, scenes, music

**Principle (owner):** the engine code is the same logic as the target, so the
WASM demo's screenshots must be **pixel-identical** to the original running
under Spice86 — no file listing, no status text, nothing but the demo's own
video + music. The listing/status screen the WASM demo used to show was a
harness artifact (`MainViewModel.Status` TextBlock in `MainView.axaml`), now
removed from the view (diagnostics go to the console). Firefox is out of
scope; music is settled (Chrome).

Ground truth first — capture the ORIGINAL exe, then make the WASM demo match:

- [ ] **A. Ground-truth timeline:** `wasm\tools\capture\dossnap.mjs` (Node,
      MCP over one keep-alive connection) captures the Spice86 oracle's
      `screenshot` tool every 3 s through ≥2 full demo loops into
      `logs\captures\dos\` + `index.jsonl`. Establishes the scene timeline of
      record (what the demo really shows, in order).
- [ ] **B. WASM timeline + diff harness:** `wasm\tools\capture\wasmsnap.mjs`
      (headless Chrome, raw CDP, same cadence) captures the deployed browser
      build into `logs\captures\wasm\`; `wasm\tools\capture\vdiff.mjs`
      (pngjs) pairs frames by elapsed second, slides the WASM timeline to find
      the best global phase offset, and reports per-second diff scores + worst
      frames (`logs\captures\vdiff-report.csv`).
- [ ] **C. Divergence hunt:** every divergence class root-caused and fixed in
      `wasm\DuneRepro\DuneRepro\Engine` until vdiff converges (pixel-identical
      or documented-quirk only). Known candidate resolved: harness status text
      removed from the view.
- [ ] **D. Semantic-name sweep (WASM C# only):** rename ported members to
      semantic names as ground truth proves each one; memory-mapped globals
      keep Spice86 names; `; SSSS:OOOO` comments stay. Behavior-preserving —
      every step keeps all gates green.
- [ ] **E. Verdict:** vdiff report shows the WASM timeline matching the DOS
      timeline for a full loop; evidence linked here.

Findings log:

- **WASM black screen root-caused (not a browser bug).** BrowserPump phase
  breadcrumbs prove the engine walks correctly in the browser (script cursor
  advancing through W0/W1 gates at demo tempo, `musicStatus=0x80`, AudioWorklet
  receiving non-zero samples). The screen is black because the scene-data
  pipeline is data-starved by design: `SceneSystem` seeds empty stop-gap word
  lists (0xFFFF sentinels) until the resource-loading tranche lands —
  `WalkWordListToDriver` returns at the first sentinel, no elements are
  fetched, nothing RLE-decodes, nothing blits. The remaining step2 items
  (B55D block manager + embedded payloads, real BA15/BA52/BA7B allocator,
  heap seeding) are the gate for video, then vdiff can converge.
- **WASM music:** headless Chrome CDP probe confirms OPL samples flowing
  (`AudioWorkletNode` rms>0, 512 nonzero samples). In a visible Chrome the
  AudioContext obeys the autoplay policy — the JS unlock resumes it on the
  first trusted click/keydown/touchend, so one click is required after load.
- **Capture tooling:** `dossnap.mjs` (MCP screenshot loop, tolerates this
  build's initialize-500 quirk), `wasmsnap.mjs` (headless Chrome CDP),
  `vdiff.mjs` (time-aligned pngjs diff). Fresh-boot ground truth in
  `logs\captures\dos-fresh\` (t=0 starfield, t≈12 s blue dunes, t≈39 s purple
  sunset — content appears immediately under the oracle).

Gates per commit: `build.bat` BYTE-EXACT MATCH, `verify_re_docs.py` exit 0,
abcheck rate-ratio PASS, vdiff evidence committed with each milestone.

## Dependencies

- Step 1 (oracle + settled semantics), Step 2 (runtime, scenes, video,
  desktop audio reference), Step 3 (browser audio + gesture gate).

## Risks

- **"100% faithful" scope creep:** video fidelity is the largest remaining
  unknown (the 1CFC blitters are ported but never A/B'd at scale); 4A's
  frame-diff harness is the mitigation — run it early, not at launch.
- **GitHub Pages constraints:** no custom headers (COOP/COEP) — moot for
  audio: the upstream worklet moves samples over MessagePort, so no
  `SharedArrayBuffer`/cross-origin isolation is needed; no server-side
  logic; asset count/size affects first load (41 files; total size TBD from
  `dunedemo\`).
- **Browser variance:** Chrome/Firefox/Safari audio clocks differ; the
  drift-free design (Step 3B clock chase — the worklet reports consumed
  frames) must be validated on all three. Upstream notes WebKit gaps when
  the page is busy (the worker->audio-thread path is gap-free elsewhere).
- **Licensing:** see 4B — needs the owner's decision before the site is
  public; code is open, data may not be.