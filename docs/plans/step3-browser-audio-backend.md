# Step 3 — Spice86.Audio JS browser audio backend (P/Invoke/JS interop)

**Goal:** audible, correctly-clocked AdLib output in the browser WASM build:
the copied Spice86 audio pipeline (`DuneRepro.Audio`) delivers its mixed
samples to the **Web Audio API** through a JS interop layer (the browser
equivalent of "P/Invoke" — `[SupportedOSPlatform("browser")]` JS interop /
 JSImport proxies over the .NET-for-WASM runtime), replacing the desktop
device backend from Step 2A without touching engine code.

**Status: the browser backend itself is DONE upstream.** OpenRakis/
Spice86.Audio (PR #7 `browser-audio-backend`, merged; local clone
`C:\Users\noalm\source\repos\Spice86.Audio` @ `a13cb48`) ships the full Web
Audio path. Per repo owner: "consider Spice86.Audio wasm port done ... you
only need to clone it and copy the source code locally." Remaining local work
is copy + wiring + gates (3C/3D); the design questions in 3A/3B are answered
by the upstream implementation (citations below).

**Context (input):**
- Upstream seam (answers 3A): `AudioPlayerFactory.CreatePlayer(sampleRate,
  framesPerBuffer, prebufferMs, allowNegotiate)` -> browser:
  `BrowserAudioPlayer` (Web Audio AudioWorklet); desktop:
  `CrossPlatformAudioPlayer` via `AudioBackendFactory.Create()` (Windows
  WASAPI, Linux ALSA, macOS CoreAudio — pure C# P/Invoke ports, no native
  binaries); fallback `DummyAudioPlayer`. Samples are interleaved
  `IeeeFloat32`, 2 channels; in-browser every player runs at
  `BrowserAudioOptions.SampleRate` (48000 default) — the ctor `sampleRate`
  is ignored there; read the actual rate from `player.Format.SampleRate`.
- Upstream JS (answers 3B): `Backend\Audio\CrossPlatform\Browser\
  spice86-audio.js` (PageHost: AudioContext creation, autoplay resume on the
  first *trusted* click/keydown/touchend, worker support via port handshake,
  `serve()` shutdown) + `spice86-audio-worklet.js` (AudioWorkletProcessor,
  ring buffer over **MessagePort — no SharedArrayBuffer needed**), imported by
  `BrowserAudioInterop.cs` (JSImport surface: createHost, getSampleRate,
  resume, openStream, write, control) from embedded resources named
  `Spice86.Audio.spice86-audio.js` / `Spice86.Audio.spice86-audio-worklet.js`
  (data:/blob: URLs), or from `BrowserAudioOptions.ScriptBaseUrl` if the
  site's CSP blocks data:. Clocking option (a) is what upstream implements:
  the worklet posts `[consumed, underruns]` back over the port
  (`openStream(host, channels, capacity, reportSamples, onReport, onFailure)`).
- Startup contract: `await BrowserAudio.InitializeAsync(options?)` once before
  any `CreatePlayer`; `BrowserAudio.ResumeAsync()` optional (the JS side
  already resumes on trusted input).
- `DuneRepro.Audio\Copied\Spice86.Audio\Backend\Audio\` holds the copied
  source trees; refresh path = `wasm\tools\copy_audio_sources.py` (today it
  copies `*.cs` only — extend it for the two Browser `*.js` files, since
  `BrowserAudioInterop.ReadResource` needs them embedded under the exact
  `Spice86.Audio.*` logical names).
- `DuneRepro.Browser` is a working Avalonia.Browser WASM host
  (`net11.0-browser`, `StartBrowserAppAsync("out")`, `wwwroot\main.js`,
  demo assets copied to `wwwroot\assets\` at build time).
- `AssetStore.IsBrowser` already routes asset fetches over HTTP in-browser.
- Step 2 defines `OplSinkAdapter` (the `(0x388/0x389)` -> chip seam); this
  step swaps only the **output device** underneath it.

## Work items

### 3A. Identify the backend seam — ANSWERED upstream

- [x] Inventory: the mixer pushes interleaved `IeeeFloat32` (2 ch) through
      `AudioPlayer.WriteData` (blocks when the `RWQueue<float>` is full) /
      `TryWriteData`+`WaitForSpaceAsync` (browser); players are created by
      `AudioPlayerFactory.CreatePlayer` (seam above). `IAudioBackend` is the
      desktop-native abstraction; the browser player sits beside it behind the
      same factory. Sample rate: `BrowserAudioOptions.SampleRate` (48 kHz
      default) in-browser; desktop players negotiate (`allowNegotiate`).
- [x] Integration shape: upstream already implements the "backend interface
      once for browser" option — engine code and `SoftwareMixer` stay
      untouched. Local decision that remains: embed the two Browser `*.js`
      files under the exact logical names `Spice86.Audio.spice86-audio.js` /
      `Spice86.Audio.spice86-audio-worklet.js` in `DuneRepro.Audio.csproj`
      (`<EmbeddedResource LogicalName="Spice86.Audio.%(Filename)%(Extension)">`,
      mirroring upstream `src\Spice86.Audio\Spice86.Audio.csproj`), since
      `BrowserAudioInterop.ReadResource` looks those names up in
      `typeof(BrowserAudioInterop).Assembly`.

### 3B. Web Audio output (the JS interop layer) — DONE upstream

Superseded by `Backend\Audio\CrossPlatform\Browser\` + the two `*.js` files
(see Context). What this section asked for maps to upstream as follows:

- [x] Autoplay policy: `spice86-audio.js` resumes the AudioContext on the
      first *trusted* click/keydown/touchend (listeners stay for later
      suspensions). The "click for sound" affordance is now optional UX, not
      a requirement.
- [x] Sample delivery: AudioWorklet ring buffer over MessagePort (no SAB, no
      ScriptProcessorNode fallback needed); underruns are counted in the
      worklet and reported to C# (`[consumed, underruns]`).
- [x] C#->JS push: `BrowserAudioInterop` JSImport bindings
      (createHost/getSampleRate/resume/openStream/write/control); samples
      marshalled as `Span<byte>` interleaved floats via
      `JSMarshalAs<JSType.MemoryView>`. No `globalThis.__dunePushSamples`
      bridge of our own.
- [x] Clocking: option (a) — the worklet reports consumed frames and C#
      chases; wire the `onReport` callback into the Step 2B DemoClock.
- [x] Sample rate: single rate = `BrowserAudioOptions.SampleRate`; generate
      audio at `player.Format.SampleRate` (record 48 kHz as the browser
      fidelity target vs. Step 1/2A desktop rate).

### 3C. Build & host integration

- [x] Local copy: extend `wasm\tools\copy_audio_sources.py` to also copy the
      two Browser `*.js` files (it copies `*.cs` only today), refresh
      `Copied\` + `manifest.json`, and record upstream commit `a13cb48`.
      `DuneRepro.Audio.csproj` embeds them with the `Spice86.Audio.*`
      logical names (3A) and gains whatever the Browser sources need to
      compile under `net11.0` (JSImport /
      `System.Runtime.InteropServices.JavaScript` — upstream gets it via the
      `Spice86.Shared` 11.1.0 package; verify at build).
      **DONE:** copy_audio_sources.py now copies `*.js`; `Copied\` refreshed
      (98 files, `--verify` green); manifest.json records upstream provenance
      (`_manifest.upstream`: Spice86.Audio `a13cb48`, Spice86.Core.Sound
      `4eb927c`); browser app builds 0 errors / 0 warnings under plain
      `net11.0-browser` (JSImport resolves without the extra package).
- [x] Host wiring: nothing to load before app start anymore — the JS module
      is imported dynamically by `BrowserAudioInterop` (data:/blob: URLs).
      Only the worker scenario needs the documented port handshake in
      `main.js` (see the `spice86-audio.js` header comment); call
      `await BrowserAudio.InitializeAsync()` once at startup.
      **DONE:** `DuneRepro.Browser\Program.cs` `Main` is `async Task` and
      best-effort `await BrowserAudio.InitializeAsync()` before
      `StartBrowserAppAsync`. `main.js` runs .NET on the page (not a worker),
      so the PageHost path applies and no worker handshake is needed.
- [x] Runtime selection: already handled upstream — `AudioPlayerFactory`
      branches on `OperatingSystem.IsBrowser()`; engine code
      (`MusicStack`, `OplSinkAdapter`) stays backend-agnostic.
- [ ] Mute/NOS options word (DS:0x3EBF equivalents) honoured in-browser
      exactly as on desktop (Step 2A gate applies to both).
      **Inherited by construction** (engine is backend-agnostic, so mute/NOS
      behave identically in-browser); browser-side audible confirmation folds
      into the 3D audible gate below.

### 3D. Gates

- [ ] **Identical-stream gate:** the browser build's OPL write stream and
      the Step 1 harness capture match for the same tick counts (the write
      stream is backend-independent; this proves engine parity, not audio).
      **Status: inherits step 2's open 2A gate.** The write stream is captured
      via callback in `mcpcompare` model mode and never touches the audio
      backend, so the browser build inherits desktop parity exactly — this gate
      cannot pass until engine parity is complete. A fresh model-vs-live-oracle
      comparison (`subsetcheck.py`: model 20 000 ticks = 16 059 writes; oracle
      120 s = 6 862 writes, breakpoint-throttled) shows **109/120 registers
      oracle⊆model** (throttling-consistent) and **11 true-divergence control
      registers** where the oracle writes values the model never does:
      `0x40-0x45, 0x4B, 0x4D, 0x50, 0x53-0x55`. These are engine-parity work
      (step 2 §2A), **not** a step-3 regression. The walk gate
      (`oplsink loop 140`) passes — audio flows (peak amplitude 7136/1768).
- [ ] **Audible gate:** music plays in Chrome and Firefox (resume is
      automatic on the first trusted input);
      no clicks/dropouts over a 5-minute loop; tempo matches desktop.
      *(Manual browser gate — pending.)*
- [ ] **Waveform gate (spot check):** capture `AudioContext` output (e.g.
      MediaStreamRecorder or worklet tap) for a fixed tick window; compare
      against the desktop capture — differences explained by resampling only.
      *(Manual browser gate — pending.)*
- [ ] Memory/perf: no unbounded JS-side buffers (ring buffer capped);
      audio survives tab suspend/resume (visibilitychange -> suspend/resume).
      *(Manual browser gate — pending.)*

### 3E. Browser main-thread starvation — cooperative walk chunking — DONE

Symptom: the page booted (AudioContext running @48 kHz, engine clock
advancing) but Avalonia never composited — the canvas stayed blank and
CDP `Runtime.evaluate` timed out in deterministic ~173.3 s blocks (= one
music pattern period; the script walk's W0/W2/W5 pacing gates consume real
time by design, and on the single-threaded browser host one `RunIteration`
owned the UI thread for the whole span).

Fix — cooperative chunking, browser-only, desktop untouched:

- [x] `Engine\Core\WalkYieldException.cs` (new): the yield signal.
- [x] `MainLoop.RunIteration`/`WalkScript`: the walk is a resumable phase
      state machine (`WalkPhase`: PassStart/W0Gate/TearDown/W2Gate/W3Group/
      W5Gate) with pending script words in fields; `RunIteration` skips the
      0749 preamble while a walk is pending, so resumption never duplicates
      scene-handler side effects.
- [x] `TimingCore.BusyPacingLoop`/`IdlePacingLoop`: resumable — the spin
      position (`clockAtHead`, idle budget) is saved on yield and the entry
      side effects (A983/A214 equivalents) run once per gate, not per resume.
- [x] `DemoRuntime`: `PumpLoop` grants each `RunIteration` a wall slice
      (`_walkSliceDeadline`); the browser branch of `WaitForEngineClock`
      throws `WalkYieldException` when the slice is exhausted; the catch in
      `PumpLoop` RETURNS to the JS event loop (an exception alone doesn't
      yield — the first version caught-and-continued inside the tick and the
      173 s block persisted until this distinction was fixed).
- [x] Verified (cdpcheck, Chrome 120 s + 300 s): BrowserPump ticks flow at
      a steady 12-15 ms with no multi-second blocks, `iterations` advances
      (2 by 300 s), and the composited screenshot shows the demo's VGA
      output (file-listing screen, matching the desktop demo). Note: the
      in-page canvas `drawImage` readback still reports zeros (Avalonia
      browser canvas lacks `preserveDrawingBuffer`) — use CDP
      `Page.captureScreenshot` as the pixel check, not canvas readback.
- [x] Desktop regression: `abcheck 300` — rate ratio 1.03 [PASS], verdict
      LOOP WALKING; both repo gates green (build.bat BYTE-EXACT MATCH,
      verify_re_docs exit 0).

## Dependencies

- Step 2A defines the sink seam and the desktop reference capture this step
  must match. Step 1 supplies the oracle stream for the identical-stream gate.

## Risks

- **Autoplay policy:** handled upstream (trusted-gesture resume listeners);
  the original had no gesture gate — still document the delta as the one
  behavioural difference. Upstream notes WebKit gaps when the page is busy
  (the worker->audio-thread path is gap-free elsewhere).
- ~~**SharedArrayBuffer requires cross-origin isolation**~~ — **moot:** the
  upstream worklet moves samples over MessagePort, so no COOP/COEP and no
  cross-origin isolation are needed; GitHub Pages' header limits don't affect
  audio. (If a site CSP blocks `data:` module imports, set
  `BrowserAudioOptions.ScriptBaseUrl` to a static copy of the two JS files —
  they run with page rights, never derive the URL from user input.)
- **Thread affinity:** .NET browser runtime is single-threaded-ish (no real
  background threads without runtime support); the "audio thread" is really
  the JS event loop — design the clock chase (3B) accordingly.
- **Copied-source drift:** `DuneRepro.Audio` sources are copies of Spice86 /
  Spice86.Audio upstream; keep `wasm\tools\copy_audio_sources.py` as the
  refresh path (it writes `Copied\manifest.json` with per-file SHA256 and
  has a `--verify` mode) and note the upstream commit — Spice86.Audio @
  `a13cb48` (PR #7) for the browser backend.