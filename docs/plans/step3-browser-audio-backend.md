# Step 3 — Spice86.Audio JS browser audio backend (P/Invoke/JS interop)

**Goal:** audible, correctly-clocked AdLib output in the browser WASM build:
the copied Spice86 audio pipeline (`DuneRepro.Audio`) delivers its mixed
samples to the **Web Audio API** through a JS interop layer (the browser
equivalent of "P/Invoke" — `[SupportedOSPlatform("browser")]` JS interop /
 JSImport proxies over the .NET-for-WASM runtime), replacing the desktop
device backend from Step 2A without touching engine code.

**Context (input):**
- `DuneRepro.Audio\Copied\Spice86.Audio\Backend\Audio\` already contains
  `CrossPlatform`, `DummyAudio` and `S*` backend source trees — the seam
  where samples leave managed code must be identified first (work item 3A).
- `DuneRepro.Browser` is a working Avalonia.Browser WASM host
  (`net11.0-browser`, `StartBrowserAppAsync("out")`, `wwwroot\main.js`,
  demo assets copied to `wwwroot\assets\` at build time).
- `AssetStore.IsBrowser` already routes asset fetches over HTTP in-browser.
- Step 2 defines `OplSinkAdapter` (the `(0x388/0x389)` -> chip seam); this
  step swaps only the **output device** underneath it.

## Work items

### 3A. Identify the backend seam

- [ ] Inventory `Copied\Spice86.Audio\Backend\Audio\CrossPlatform\*` and the
      `S*` backend: what interface does the mixer call to push samples
      (`IAudioBackend`/`IOutputDevice`/callback registration?), at what
      sample rate, in what buffer shape (interleaved 16-bit? float?).
- [ ] Decide the integration shape: implement the backend interface once for
      browser (preferred — keeps `SoftwareMixer` untouched) vs. hooking
      below the mixer. Record the decision with file/line citations.

### 3B. Web Audio output (the JS interop layer)

- [ ] `wwwroot\audio-bridge.js` (new, copied to output at build):
      - `AudioContext` creation deferred to a **user gesture** (autoplay
        policy): resume on first click/keydown; show a small "click for
        sound" affordance until then.
      - Sample delivery: prefer `AudioWorkletNode` (ring buffer via
        `SharedArrayBuffer`/`MessagePort` if COOP/COEP headers allow; else
        `ScriptProcessorNode` as the pragmatic fallback) pulling from a
        JS-side ring buffer that C# pushes into.
      - Expose the C#->JS push as a global function (`globalThis.__dunePush
        Samples`) called from managed code via JS interop; manage the
        underrun policy (silence on underflow, no clicks).
- [ ] Managed side: `Engine\Audio\BrowserAudioBackend` implementing the
      3A seam; `[SupportedOSPlatform("browser")]` interop calls
      (`JSRuntime.InvokeVoidAsync` / JSImport where the runtime allows),
      marshalling mixed samples (Int16 -> JS `Float32Array` transfer).
- [ ] Clocking: the emulated-clock interface (`IEmulatedClock`) must be
      driven by the **audio thread's actual consumption rate**, not wall
      clock, or music will drift/pitch-shift. Two options, decide in 3A:
      (a) JS worklet reports consumed frames back to C# on a timer and the
      DemoClock (Step 2B) chases it; (b) C# pushes on a fixed-rate timer and
      the worklet buffers. Prefer (a) for drift-free long runs.
- [ ] Sample rate: lock the whole chain to one rate (mixer, worklet,
      `AudioContext.sampleRate`); resampling in JS is the last resort —
      record the chosen rate and why (fidelity target from Step 1/2A).

### 3C. Build & host integration

- [ ] `DuneRepro.Browser.csproj`: copy `audio-bridge.js` (+ any worklet
      module) into the WASM output next to `main.js`; `main.js` loads it
      before app start.
- [ ] Runtime selection: `AssetStore.IsBrowser`-style guard picks
      `BrowserAudioBackend` vs. the Step 2A desktop backend; engine code
      (`MusicStack`, `OplSinkAdapter`) stays backend-agnostic.
- [ ] Mute/NOS options word (DS:0x3EBF equivalents) honoured in-browser
      exactly as on desktop (Step 2A gate applies to both).

### 3D. Gates

- [ ] **Identical-stream gate:** the browser build's OPL write stream and
      the Step 1 harness capture match for the same tick counts (the write
      stream is backend-independent; this proves engine parity, not audio).
- [ ] **Audible gate:** music plays in Chrome and Firefox after the gesture;
      no clicks/dropouts over a 5-minute loop; tempo matches desktop.
- [ ] **Waveform gate (spot check):** capture `AudioContext` output (e.g.
      MediaStreamRecorder or worklet tap) for a fixed tick window; compare
      against the desktop capture — differences explained by resampling only.
- [ ] Memory/perf: no unbounded JS-side buffers (ring buffer capped);
      audio survives tab suspend/resume (visibilitychange -> suspend/resume).

## Dependencies

- Step 2A defines the sink seam and the desktop reference capture this step
  must match. Step 1 supplies the oracle stream for the identical-stream gate.

## Risks

- **Autoplay policy:** unavoidable user-gesture requirement; design the UI
  affordance now (it also satisfies "100% faithful" input contract: the
  original had no gesture gate — document the delta).
- **SharedArrayBuffer requires cross-origin isolation** (COOP/COEP headers);
  GitHub Pages cannot set arbitrary headers without a custom 404/worker
  trick — if SAB is unavailable, fall back to message-passing ring buffer or
  ScriptProcessorNode. Decide in 3B after probing Pages behaviour in Step 4.
- **Thread affinity:** .NET browser runtime is single-threaded-ish (no real
  background threads without runtime support); the "audio thread" is really
  the JS event loop — design the clock chase (3B) accordingly.
- **Copied-source drift:** `DuneRepro.Audio` sources are copies of Spice86
  upstream; keep `wasm\tools\copy_audio_sources.py` as the refresh path and
  note the upstream commit in the file headers.