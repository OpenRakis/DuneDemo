# Follow-up plan for the next session — WASM repro fidelity

Written 2026-12-29 as a handoff for a fresh session. Read this top to bottom once,
then use it as a reference. Every command below has been verified to work in this
repo as of this writing.

---

## 0. Mission (restated, do not drift)

Deliver a faithful WASM demo (`wasm\DuneRepro`) of the 1992 Cryo *Dune* demo —
**pixel-exact vs the original DOS `DUNEDEM.EXE`** (66,404 bytes, SHA256
`5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293`), with music
and video.

Standing user directives, in the user's own words, ranked by force:

1. **"repro must REPRODUCE, NOT BE 'IN RANGE'. IF THE CODE IS FAITHFUL AND
   UNDERSTOOD WITH CLEAR SEMANTIC NAMES FOR EVERYTHING, THEN THE REST FOLLOWS.
   ONLY THE CODE MATTERS. DO NOT DRIFT."**
2. Only emulation permitted is the **OPL3 music chip**. Nothing else may be
   emulated to paper over a porting gap. No "386", no EMS in program args.
3. **Never use headless Chrome.** Visible Chrome only; the user watches. Restart
   Chrome fresh each time the WASM demo is rebuilt.
4. **Use Python, not PowerShell**, for all analysis (token/context economy).
   Write small scripts to files under `wasm\tools\` and run
   `python -X utf8 script.py`.
5. The demo is non-interactive and loops forever: Esc resets the loop, Ctrl-C
   exits. The oracle's loop phase is arbitrary and **not resettable** — plan
   around that (see §8 phase-alignment blocker).
6. "Pre-existing issue" is irrelevant — everything is new. Do not go looking for
   archaeology; make the repro faithful.
7. Music underruns are known and deprioritized **for now**; focus is video. But
   the end state is video *and* music, so music stays on the backlog (§7).

Definition of done for the whole mission: repro runs in visible Chrome with
correct video and music, verified frame-comparable against the oracle, with
`build.bat` printing `BYTE-EXACT MATCH` and `python tools\verify_re_docs.py`
exiting 0.

---

## 1. Current state snapshot (2026-12-29)

* **Oracle Spice86 is RUNNING**: pid was 7316, MCP on **port 3778**, launched
  (from repo root) as:

  ```
  dotnet Spice86\Spice86.dll -e dunedemo\DUNEDEM.EXE -a "FRA VGA ADL" -c dunedemo --Debug --McpHttpPort 3778 --HttpApiPort 0 --GdbPort 0
  ```

  No `-o` override supplier, **no EMS 386** in `-a`. Started with `--Debug` so
  it begins paused; it was left running with all MCP breakpoints cleared.
  Check it with §5.1 before anything else. **Prefer keeping it alive** — killing
  it destroys the explored CFG and the (arbitrary, unrecoverable) loop phase.
  Only restart via `wasm\tools\capture\restart_oracle_py.py` if it dies or you
  explicitly need a fresh state.

* **Repro bug status (the active investigation):**
  * Symptom A (pinned root cause): vertical-stripe noise bands interleaved with
    correct bands. Cause: some heap set-element blocks in the repro remain
    **zero-filled** (a bump-model stopgap is leaking), so `f_017E_9594`
    (`DispatchWordListPair`) `lodsw` header reads at 95AA/95B2 return zero →
    per-pixel addend 0 → raw-nibble stripe bands. Evidence: oracle header word1
    CH addends are all ≥ 0x7F (A314, 9614, 7F0F, BF32) while the repro had
    3030/0000 garbage headers. **This is the #1 thing to fix (§6).**
  * Symptom B (open): late-run sparse/black frames. Candidate: palette/DAC state
    (pal=652 observed) diverging from oracle late in the loop.
  * Symptom C (noted): a spurious "VIR GAMES" text band appeared in a repro FB
    dump. The user confirmed **the original demo does not display text** — so
    that band is a repro bug, not authentic content. Hunt it after A.
  * Verified faithful, do NOT re-litigate: `Rle0CF7` nibble unpacker (`xlat`
    with AL=DH>>1), FB stride slots Word0D80/Word0BC5/Word0C50 default 0x0140
    (320), `stosb` writes to visible FB pages, presenter row-major mapping,
    `Dispatch0D99` routing, far-pointer veneer (SS:440C→1CFC:0106/0109,
    SS:4418→1CFC:010F, SS:4490→1CFC:0169 — blitter runtime segment 0x1CFC).
  * The old "0CF7 BP never fires" mystery is resolved: the oracle's current
    phase has DI=8028 (bits 13–14 clear) → routes to the `Rle12BC` (0DAA)
    decoder variant, not 0CF7. Not a bug.
* **Git tree**: 13 tracked product files modified uncommitted (the in-flight
  repro work: MainLoop, BrowserPump, DemoRuntime, DriverSeams, HeapManager,
  SceneSystem, Blitter, BlockOps, RleDecoder, VgaScreen, VideoFarBridge,
  wasmsnap.mjs, oplsink/Program.cs) + ~284 untracked analysis scripts.
  Triage per §9 before committing. Commit style: `RE: <what and why>` +
  `Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>`
  trailer.
* **Known tooling breakage**: `search_code_subagent` returns 402 (monthly quota
  exceeded). Use direct grep/glob/view instead.
* **servepub** was serving `bldout\browserpub\wwwroot` on 127.0.0.1:**5235**
  (it 404s on `/health` — a TCP connect is the liveness check).

---

## 2. Environment map

| Thing | Where |
|---|---|
| Oracle MCP endpoint | `http://localhost:3778/mcp` (health: `/health`) |
| Static server for repro | `wasm\tools\capture\servepub.py` → 127.0.0.1:5235, root `bldout\browserpub\wwwroot` |
| Screenshotter | `wasm\tools\capture\wasmsnap.mjs` (launches **visible** chrome.exe) |
| Oracle restart | `wasm\tools\capture\restart_oracle_py.py` (kills oracle+chrome, relaunches, resumes) |
| MCP client | `wasm\tools\capture\mcpcli.py` |
| Oracle probes | `wasm\tools\capture\ora_*.py` (farptr, statekeys, hdr_words, shot, diag …) |
| FB analysis | `wasm\tools\capture\fbview.py`, `fbrawcheck*.py`, `analyze_fb*.py`, `align_*.py` |
| Repro FB telemetry | `BrowserPump.cs:173` writes `[fbdump] clock=… sec=… part=n/16 <8000 hex chars>` to **Console.Error**; 16 parts/sec; 128,000 hex chars/sec = 64,000 bytes = 320×200 @ stride 320 |
| ASM byte-exact gate | `build.bat` (must print `BYTE-EXACT MATCH`) |
| Docs gate | `python tools\verify_re_docs.py` (exit 0) |
| Repro engine code | `wasm\DuneRepro\DuneRepro\Engine\**` |
| Target disassembly | `asm-re\NN_tile.asm` (file offset = 0x200 + segment offset for segment 017E) |
| Ground truth | `A43A6F7F…\spice86dumpCfgGeneratedOverrides\`, `spice86dumpGhidraSymbols.txt`, `docs\re\` |

---

## 3. How-tos

### 3.1 Check the oracle is alive (always first)

```
python -X utf8 wasm\tools\capture\mcpcli.py 3778 read_cpu_state
```

Register keys come back **E-prefixed** (EAX, ESI, EDI, ESP, CS, DS, ES, IP).
`AX`/`SI`/`DI` return None — that is normal, not a bug. If the connection is
refused, the oracle died: run §3.2.

### 3.2 Restart the oracle (only if dead / explicitly needed)

```
python -X utf8 wasm\tools\capture\restart_oracle_py.py
```

It kills every `dotnet … Spice86` process and every chrome process, relaunches
the oracle with the exact command line from §1, waits for MCP health, then
resumes the emulator. Costs you: the explored CFG and the old loop phase.

### 3.3 MCP calls, generally

`mcpcli.py` does the mandatory handshake (initialize +
notifications/initialized on the same connection) for you:

```
python wasm\tools\capture\mcpcli.py 3778 <tool_name> '{"arg":value}'
python wasm\tools\capture\mcpcli.py 3778 raw "{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"tools/call\",\"params\":{\"name\":\"read_memory\",\"arguments\":{\"segment\":430,\"offset\":0,\"length\":64}}}"
```

Tool names that exist: `read_cpu_state`, `read_memory`, `write_memory`,
`search_memory`, `read_disassembly`, `read_cfg_cpu_graph`, `list_functions`,
`add_breakpoint`, `remove_breakpoint`, `clear_breakpoints`, `list_breakpoints`,
`pause_emulator`, `resume_emulator`, `step`, `step_over`, `go`, `screenshot`,
`read_video_state`, `read_opl_state`, `read_dos_state`, EMS/XMS readers.
Address rules: memory tools take `segment`+`offset`; `add_breakpoint` takes ONE
**linear** address (`segment*16 + offset`), type
`CPU_EXECUTION_ADDRESS` / `MEMORY_WRITE` / `MEMORY_READ` / `MEMORY_ACCESS` /
`IO_*`. Breakpoint checks: `pause_emulator` returning "Already paused" means a
BP hit; do **not** poll with `read_cpu_state` (it auto-pauses).

Useful linear addresses from this session:

| Target | Segment:offset | Linear |
|---|---|---|
| 9594 body (header lodsws at 95AA/95B2) | 017E:95B3 | 44435 |
| Rle0CF7 nibble unpacker | 1CFC:0CF7 | 122039 |

### 3.4 The rebuild → serve → visible-Chrome capture loop

This is the inner loop for every repro change. **Chrome must be visible and
fresh per rebuild.**

1. Rebuild + publish (from repo root):

   ```
   dotnet publish wasm\DuneRepro\DuneRepro.Browser -c Release -o bldout\browserpub
   ```

   (Same command the Pages workflow uses; the site root is
   `bldout\browserpub\wwwroot`.)

2. Make sure the server is up (it 404s on `/health`; connect = alive):

   ```
   python -X utf8 wasm\tools\capture\servepub.py        # if not already running
   ```

3. Kill any stale Chrome, then capture with **visible** Chrome:

   ```
   python -X utf8 wasm\tools\capture\kill_chrome.py     # or killchrome.py in capture\
   node wasm\tools\capture\wasmsnap.mjs http://127.0.0.1:5235/ 3 400 logs\captures\wasm 9334
   ```

   `wasmsnap.mjs` args: `[url] [intervalSec] [durationSec] [outDir] [cdpPort]`.
   It spawns the real `C:\Program Files\Google\Chrome\Application\chrome.exe`
   (first candidate in its list) with throttling disabled and a fresh
   per-PID user-data-dir — i.e., fresh + visible by construction. Do not add
   `--headless` anywhere; do not "optimize" this to headless.
   `ESC_ON_BOOT=1 node wasmsnap.mjs …` sends one Escape as soon as the first
   `[fbdump]` line arrives, which is the only repro-side loop-sync lever we
   have (see §8 phase blocker).

4. Grab the FB dumps: the `[fbdump]` telemetry lines go to the browser's
   console stderr; the capture/extract tooling in `wasm\tools\capture\`
   (`fbgrab.py`, `fbdump_extract.py`, `analyze_fbdump.py`, `fbview.py`) turns
   them into rows/PNGs. 16 parts/sec, 8000 hex chars per part, 64,000 bytes per
   second = one 320×200 frame.

5. Compare against the oracle: `ora_shot.py` / `oracle_shot_now.py` for oracle
   screenshots, `fbview.py` to render repro FB rows, `ora_hdr_words.py` to dump
   the 9594 header words the repro is reading.

### 3.5 Gates (run before every commit that touches asm-re or docs)

```
build.bat                            # must print BYTE-EXACT MATCH
python tools\verify_re_docs.py         # exit 0 = no doc gaps
```

`build.bat` is the test suite for `asm-re\`. Any change there must keep it green.

### 3.6 Committing

* Message style: `RE: <root cause / what changed>` (see `git log --oneline`).
* Always include the trailer:
  `Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>`
* Commit product changes and tool-keeper changes deliberately; do not sweep the
  ~284 untracked analysis scripts in blindly (§9).

---

## 4. The primary bug: zero-filled heap blocks → stripe noise

### 4.1 Evidence chain (already established — trust it)

1. Repro FB rows 80/85/90 show values splitting into two populations: {0–12}
   and {65–90}. The {0–12} bands are raw RLE **nibbles** reaching the FB
   without the per-pixel addend being applied.
2. `f_017E_9594` (`DispatchWordListPair`, `SceneSystem.cs:560`) reads the RLE
   header with two `lodsw`s at 95AA/95B2 (`SceneSystem.cs:571,575`). The
   header words select the addend table; **zero header → zero addend → raw
   nibbles on screen**.
3. Oracle headers at the same dispatch points are all sensible (word1 CH
   addends ≥ 0x7F: A314, 9614, 7F0F, BF32). The repro showed 3030/0000
   garbage → its set-element blocks were zero-filled at dispatch time.
4. Therefore: **some set elements never get real payload content in the
   repro.** The bump-model stopgap in `HeapAllocate` (`SceneSystem.cs:380`,
   hook wired in `DemoRuntime.cs:136`) hands out zeroed memory for ids whose
   real content was never loaded, and/or `HeapManager.LoadResourceEntry`
   returns zero/missing payloads for some directory ids.

### 4.2 Code map

| Piece | File | Notes |
|---|---|---|
| 9594 port | `wasm\DuneRepro\DuneRepro\Engine\Runtime\SceneSystem.cs` | `DispatchWordListPair` at :560; header reads :571/:575; `HeapAllocate` stopgap :380; hook :378 |
| asm reference | `asm-re\09_tile.asm:1422` | `f_017E_9594` — 95AA lodsw word0, 95B2 lodsw word1, 95C3 `and ax,0x1C00` |
| Heap/resource loading | `wasm\DuneRepro\DuneRepro\Engine\Runtime\HeapManager.cs` | faithful BA15..BBCE port, `LoadResourceEntry`, B55D/B47A hooks, BB58 open/read — **coverage gap suspected here** |
| Wiring | `wasm\DuneRepro\DuneRepro\Engine\Runtime\DemoRuntime.cs:136` | `Scenes.HeapAllocateHook = id => Heap.LoadResourceEntry(id)` |
| RLE decoders | `wasm\DuneRepro\DuneRepro\Engine\Video\RleDecoder.cs` | Rle0CF7 (:535–660), Dispatch0D99 (:659–700) — verified faithful, leave alone |

### 4.3 Experiment sequence (do these in order)

1. **Inventory what the repro allocates vs what the oracle serves.** Run the
   repro with the `[dbg]` telemetry on (`SceneSystem.cs` `Dbg($"9594 hdr …")`
   already prints header words) and dump, for every set-element id dispatched:
   id, header word0/word1, block offset/segment. Do the same on the oracle by
   breakpointing linear 44435 (017E:95B3) and reading ES:SI + the two header
   words per hit. Diff the id sets. The missing/zero ids are the bug surface.
   (Oracle phase is arbitrary, so compare *sets and invariants* — e.g. "every
   dispatched block's header word1 ≥ 0x7F" — not exact frame alignment.)
2. **Find where zero payloads originate.** In `HeapManager.LoadResourceEntry`,
   log every id: found-in-directory? bytes read? BB58 open/read path exercised?
   The 42A7 resource directory coverage is the suspect: every id the demo asks
   for must resolve to real bytes from the embedded directory, never to a
   zero-filled bump allocation.
3. **Fix at the source, faithfully.** The correct end state is that the
   bump-model stopgap in `SceneSystem.HeapAllocate` is either removed or made
   unreachable for real content — every element carries the payload the DOS
   program would have. No masking at the decoder or presenter; if a band is
   wrong, the *data* is wrong. Semantic names for everything you touch
   (`d_<name>` data, `f_017E_<offset>` until proven).
4. **Verify**: rebuild (§3.4), fresh visible Chrome, capture ≥ 60 s, confirm
   stripe bands are gone across a full loop, and that the {0–12} value
   population disappears from FB row histograms (`fbhist.py` /
   `noiserows.py` pattern). Keep `build.bat` green throughout.

### 4.4 What "fixed" looks like

* No raw-nibble stripe bands in any captured frame of a full loop.
* FB row-value histograms match the oracle's band structure (compressed
  populations, header addends applied everywhere).
* The `Dbg` 9594 header trace shows plausible headers for every dispatch.

---

## 5. Secondary open items (priority order, after §4)

1. **Late-run sparse/black frames.** Candidate: palette/DAC state divergence
   late in the loop (repro showed pal=652 vs oracle). Method: capture both
   timelines for ≥ 2 full loops; compare DAC palette writes over time (the
   repro's VgaScreen/DAC path vs oracle `read_video_state`); find the first
   frame where they diverge and bisect the writer. Remember the phase blocker
   (§8) — compare *events*, not frames.
2. **Spurious "VIR GAMES" text band.** User: the original displays no text.
   This is repro-only content; find its writer once §4 lands (it may share the
   zero-block root cause).
3. **Music underruns (395 count) / slow playback.** Deprioritized per
   "focus on video for now", but required for the final mission. Earlier
   commits (4274ebf, 3cc1592, 5ec9e36) already fixed pacing/remainder bugs;
   what remains is OPL timing/throughput. Do not reintroduce an external music
   executable (oplsink) as a dependency — the user rejected that.
4. **Heap walk cursor divergence** (repro 134 vs oracle 194 walk positions).
   Likely resolves with §4; re-measure after.
5. **Cleanup** (§9) and final commit hygiene.

---

## 6. Known quirks / knowledge base (don't rediscover these)

* MCP register keys are E-prefixed; `AX`/`SI`/`DI` → None is expected.
* MCP requires the initialize+initialized handshake on the same connection
  before `tools/call`; `Accept` must list `application/json,
  text/event-stream`; payload lives under `result.structuredContent`.
  (`mcpcli.py` handles all of it.)
* `/health` and `tools/list` work without a handshake — they are NOT a valid
  canary for `tools/call`.
* `add_breakpoint` takes one linear address; memory tools take seg+offset.
* File offset mapping for segment 017E: `file offset = 0x200 + segment
  offset`; each `asm-re\NN_tile.asm` `org` equals its first file offset;
  concat order = `asm-re\order.txt`.
* Blitter library segment is 0x1CFC (veneer at 1CFC:0100–017B); AdLib player
  segment 0x209E (four far pointers at 209E:0100–010C).
* The demo loops forever; Esc resets the loop. Oracle loop phase is arbitrary
  and not resettable → **exact repro/oracle frame-phase alignment is currently
  impossible**; verify with invariants and event timelines instead. The only
  sync lever is `ESC_ON_BOOT=1` on the repro side plus timing coincidence.
* Chrome throttling: never launch without the `--disable-*backgrounding*`
  flags wasmsnap.mjs already passes; a hidden/occluded page pins timers to
  1 Hz and starves the demo.
* `search_code_subagent` is quota-dead (402) this month — use grep/glob/view.
* The generated `A43A6F7F…\GeneratedProject\Spice86.Generated.csproj` failing
  against NuGet Spice86 16.1.0 (`GeneratedStackFrame` not found) is expected
  and not our bug.
* Do not add EMS 386 to emulated program args, ever. Do not add `-o` to the
  oracle launch.

---

## 7. Cleanup list (before the mission-complete commit)

Untracked junk to delete or triage (do not commit as-is):

* Repo root: `3778`, `resp.txt`, `resp2.txt`, `D6B6CFC5…\`, `OUT`, `OUT2.LOG`,
  `m-canary.txt`, `oracle-canary.txt`, `build.bat.old` — check each against
  `.gitignore`; delete what is scratch.
* `wasm\tools\_args.json`, `wasm\tools\_ls_caps.py`, and the ~270 untracked
  analysis scripts under `wasm\tools\` — keep the reusable ones (mcpcli.py,
  ora_*.py, fbview.py, align_*.py, servepub.py, wasmsnap.mjs, kill_chrome.py,
  restart_oracle_py.py) by `git add`-ing them deliberately; delete one-shot
  probes.
* `wasm\tools\__pycache__\`, `wasm\tools\capture\__pycache__\`,
  `wasm-probe-tmp\`, `node_modules\` — gitignore, never commit.
* The 13 modified tracked product files are the in-flight repro work; commit
  them together with the §4 fix once the stripe bands are gone, with an
  `RE:` message explaining the root cause.

---

## 8. First hour of the new session, concretely

1. `python -X utf8 wasm\tools\capture\mcpcli.py 3778 read_cpu_state` — confirm
   oracle alive (§3.1). If dead: `restart_oracle_py.py` (§3.2).
2. `build.bat` — confirm `BYTE-EXACT MATCH` baseline is green before touching
   anything.
3. Rebuild + publish the repro (§3.4 step 1), start servepub if needed, take a
   fresh visible-Chrome capture, and confirm Symptom A (stripe bands) still
   reproduces. **Never fix what you cannot first reproduce.**
4. Start §4.3 experiment 1 (allocation/header inventory diff). Log findings
   as you go; the fix must land in `HeapManager`/`SceneSystem` with semantic
   names, not in a decoder workaround.
