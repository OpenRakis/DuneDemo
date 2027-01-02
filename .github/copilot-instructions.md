# DuneDemo

Reverse-engineering workspace for the original *Dune* demo (1992, made by Cryo —
not Dune II itself). Goal: a bit-for-bit exact
replica of the target `DUNEDEM.EXE` (SHA256 `5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293`, 66,404 bytes), reproduced from hand-annotated NASM sources.

## The four reconstructions

1. **`asm-re\` — the deliverable.** Hand-annotated NASM sources that assemble, in
   `asm-re\order.txt` order, to a byte-identical copy of the target. `build.bat` proves it.
2. **`c-re\` — functional C reconstruction.** Every ported function named by its target
   address; compiled with the real-mode OpenWatcom 2.0 toolchain inside DOSBox. Byte-identity
   from C was proven impossible (OWCC codegen differs); this tree exists to walk the target's
   call tree and report what remains unported.
3. **`docs\re\` — documentation.** Plain-language entry per function (392/392 documented,
   machine-checked). Start at `docs\re\INDEX.md`.
4. **`wasm\DuneRepro\` — the active working tree: faithful managed port.** A C# re-implementation
   of the demo engine: flat 1 MB real-mode 8086 state (`Engine\Virtual8086\Machine16.cs`), VGA
   blitter, OPL music, scene/script logic. Ported routines transcribe the Spice86 CFG-generated
   override bodies operation-for-operation and cite their target address. Half-ported functions
   are allowed; approximations are forbidden — every line of ported code must come from ground
   truth (live oracle disasm/CFG or `asm-re\`), never from plausible invention. Solution
   `wasm\DuneRepro\DuneRepro.slnx` = `DuneRepro` (Avalonia desktop,
   net11.0) + `DuneRepro.Browser` (WebAssembly) + `DuneRepro.Audio`. Engine subsystems live under
   `wasm\DuneRepro\DuneRepro\Engine\{Core,Runtime,Video,Audio,Music,Resources}`.

## Commands

| Task | Command |
|---|---|
| Assemble + verify ASM reconstruction | `build.bat` (needs `nasm` on PATH). Success = prints `BYTE-EXACT MATCH`. **Every asm-re change must keep this green — it is the test suite.** |
| Run the reconstructed demo | `run.bat` (Spice86 via `dotnet Spice86\Spice86.dll -e build\DUNEDEM.EXE -a "FRA VGA ADL" -c dunedemo`) |
| Build C reconstruction | `dosbox -exit -conf c-re\t.conf` (OWCC 16-bit cannot run on 64-bit Windows directly; output `bldout\DUNEDEM.EXE`) |
| Run C reconstruction | `dosbox -exit -conf c-re\run.conf` |
| Verify doc coverage | `python tools\verify_re_docs.py` (exit 0 = no gaps) |
| Rebuild inventory / glossary | `python tools\build_re_inventory.py` → `tools\re_inventory.db`; `python tools\build_glossary.py` → `docs\re\GLOSSARY.md` |
| Regenerate ASM from binary | `python tools\nasmgen.py` → raw `zone_NN.asm` tiles → `python tools\semanticize.py` + `tools\annotations\zone_NN.py` → maintained semantic sources |
| Build the DuneRepro port | `dotnet build wasm\DuneRepro\DuneRepro.slnx` |
| Publish the browser app | `dotnet publish wasm\DuneRepro\DuneRepro.Browser -c Release -o publish` (GitHub Pages site root: `publish\wwwroot`) |
| Check scene/script dispatch (single focused check) | `python -X utf8 wasm\tools\verify_scene_script_dispatch.py` |
| Check SQZ decoding | `dotnet run --project wasm\tools\sqzcheck -c Release`, then `python -X utf8 wasm\tools\compare_sqz.py` |
| Capture browser telemetry/screenshot | `node wasm\tools\capture\visprobe.mjs [url] [waitMs]` |
| Start the oracle | `python wasm\tools\capture\restart_oracle_py.py` — kills old oracle/Chrome, launches Spice86 on the target with `--McpHttpPort 3778` (no EMS/XMS tokens), waits for `/health`, resumes via MCP |
| Sample oracle IP + fb nz | `python -X utf8 wasm\tools\capture\sample_ip_poll.py <port> <seconds> <out.jsonl> [hz] [fbHz]` — 10Hz IP poll + 2s framebuffer nz sampler; used to map demo phases over full loops |
| Capture WASM frames (visible Chrome) | `node wasm\tools\capture\framegrab.mjs <url> [durationSec] [outDir] [--single]` — the second arg is **SECONDS**, not ms (a stale `[waitMs]` doc once caused a 16.7-hour capture); fb_*/pal_* files are written only AFTER the window elapses. All `wasm\tools\capture\*.mjs` probes are patched `headless:false`; NEVER run headless |

There is no conventional unit-test project or lint config. Run focused checks individually;
the dispatch checker above is a single targeted regression check. Other useful checks include
the byte-exact build, documentation coverage, and SQZ decoder comparison. There is no general
`dotnet test` or lint command. The generated
`D6B6CFC5…\GeneratedProject\Spice86.Generated.csproj` (net10.0) is a dotnet-build byproduct
scaffolded by `dump_all` with a NuGet `Spice86` 16.1.0 package reference that **fails to
compile** (`GeneratedStackFrame` not found) — the master generator emits APIs the published
package lacks. Per owner directive the DLL/API source of truth is the local `Spice86-master`
clone: run `python -X utf8 wasm\tools\capture\sync_generated_project.py` after every
`dump_all` to copy the fresh sources in, rewrite the csproj to a ProjectReference into the
master clone, and build. The generated overrides then compile and run DUNEDEM.EXE directly
(no EMS) with zero FailAsUntested throws over full demo loops.

## Architecture (big picture)

- **Target layout.** Three code segments: **017E** = main engine (event loop, scenes, script
  interpreter, RNG, heap/RLE resource loading, EMS manager, PIT/IRQ timer chain); **1CFC** =
  self-contained VGA blitter library reached through a sorted far-pointer veneer at
  1CFC:0100–017B; **209E** = 9-voice AdLib/OPL2 module player reached through four far
  pointers at 209E:0100–010C. F000-segment BIOS handlers are provided by the Spice86
  emulator, not the demo; the demo installs its own INT 1Ch hook (`TimerIrqHandler`, 017E:B300).
- **Managed rendering path.** `SceneSystem` and the resource/set runtime feed the shared
  `VideoFarBridge`/`Blitter` path. `VgaScreen` holds the full 64 KiB `A000` segment: packed
  320x200 palette-index pixels in `A000:0000–A000:F9FF`, the demo's video-tail scratch region in
  `A000:FA00–A000:FFFF`, and a 256-entry, 6-bit-per-channel DAC palette. Desktop and browser
  frontends present this shared screen state; visual fixes belong in the asset, palette,
  blitter, or presentation path that first diverges, not in a parallel renderer.
- **Visual assets are SQZ files.** Each scene visual is a file (or part of one) in
  `dunedemo\` — e.g. PAUL, FEYD, STARS — decoded through the heap/RLE resource loader;
  palette/DAC information may live in the assets themselves, so a wrong palette can be an
  unported loader/DAC-write path, not a blitter bug. Check the asset side first when a scene
  renders black or with wrong colors.
- **File-offset mapping.** For the 017E segment, file offset = 0x200 + segment offset. Each
  `asm-re\NN_tile.asm` covers one contiguous file-offset-aligned range (its `org` equals its
  first file offset), and concatenating them in `order.txt` order reproduces the target exactly.
- **Ground truths cross-referenced.** Spice86's CFG-generated C# overrides
  (`A43A6F7F…\spice86dumpCfgGeneratedOverrides\`, primary source),
  `spice86dumpGhidraSymbols.txt`, and the `docs\re\` entries. The A43A6F7F… folder name is
  Spice86's dump identity hash for `dunedemo\DUNE.BAT`.
- **Directories not worth reading closely:** `dunedemo\` (original game data — reference
  only, never modify), `logs\` (Spice86 runtime logs), `session-state\`, `c-re\exp\`,
  `c-re\scratch\`, `bldout\`, `tools\WATCOM\` (all gitignored scratch). `mzdiff\` is a git
  submodule.

## Conventions

- **Porting rule (owner directive):** half-ported functions are allowed — port incrementally and
  keep unported callees as explicit reporting stubs (`Seam()` in the WASM tree, address-printing
  stubs in `c-re\`) — but approximations are forbidden: never write code that was not read from
  ground truth (live oracle disasm/CFG, `asm-re\`, the dump). Every ported routine cites its
  target `SSSS:OOOO`; the live oracle wins on any disagreement with static bytes or docs.
- **Byte-exact invariant:** comments, NASM labels, and `org`/`bits` directives never affect
  emitted bytes; operand encodings, `db` content, and concat order do.
- **Function naming:** `f_017E_<offset>` until a semantic name is proven; the address stays
  in the comment so a wrong guess loses nothing. Semantic names are layered on per tranche as
  ground truth confirms them (see `asm-re\00_mz_header_entry.asm` for tranche 1).
- **Data naming:** `d_<name>` for strings/tables/slots; memory-mapped globals reuse the
  Spice86 names (`DsGlobals.Word0002`) so C# and ASM cross-reference.
- **Inline comments:** `; SSSS:OOOO  (bytes)` per instruction, as in `asm-re\0D50.asm`.
- **Docs symbols:** `unknown_<segment>_<offset>_<linear>` (linear = segment*16 + offset);
  addresses in comments and `FailAsUntested` messages are segment:offset.
- **Address notes and 16-bit behavior:** write target addresses as `SSSS:OOOO` (for example,
  `017E:0915`), not EXE file offsets or linear addresses. DOS loads `DUNEDEM` consistently with
  main code segment `017E`; do not rebase addresses between runs. Use the live oracle's
  segment:offset state. Preserve 16-bit register widths, segment selection, offset wrap, and
  relevant flags. Check live code/data before trusting static bytes when runtime writes or
  self-modification could change them.
- **Spice86 generated overrides:** `partial class CfgGeneratedOverrides` in namespace
  `Spice86.Generated`; each emulated function is a `virtual Action` using
  `NearCall`/`FarCall`/`CheckExternalEvents`; untested paths throw `FailAsUntested`.
- **c-re stubs:** every unported callee is a reporting stub that prints its target address and
  exits, so a run walks the target's call tree and reports precisely what remains.
- The demo is non-interactive: Esc resets the demo loop, Ctrl-C exits.
- `docs\re\_namemap-*.csv` and `docs\re\GLOSSARY.md` are generated — edit the sources
  (`tools\annotations\`, the override files), never the generated tables.
- **Oracle workflow:** the "oracle" is Spice86 running the target exe with its MCP HTTP server
  enabled — the live ground truth for the DuneRepro port. Talk to it with the existing clients
  (`wasm\tools\mcpcompare\mcpcall.py`, `wasm\tools\capture\mcpcli.py`/`resume_oracle.py`);
  canary trace files (`m-canary.txt`, `oracle-canary.txt`) feed the trace-diff scripts in
  `wasm\tools\capture\` and `wasm\tools\mcpcompare\`. MCP port varies by launch script (3777 in
  older clients, 3778 in `restart_oracle_py.py`) — read the launcher, don't hardcode.
- **Paused-oracle gate (recurred twice — treat as hard):** a freshly launched oracle sits
  PAUSED at reset. After EVERY launch/resume, verify IP actually moves (sample twice) before
  ANY analysis. Any "this code never executes / is dead weight" conclusion is INVALID until
  that check is done — a paused oracle produces exactly those false negatives.
- **Tooling quirks:** `_mcp_json_call.py` prints spurious `HTTP 500:` lines on success paths,
  and its remove_breakpoint fails server-side — use the direct `oracle-*` MCP tools for
  breakpoint add/remove. Session-store queries: full session UUIDs are required (8-char
  prefixes match nothing); cloud backend is DuckDB (ILIKE), `source:"local"` is SQLite (LIKE).
- **No EMS/XMS (owner directive):** the DuneRepro engine must not emulate or even implement
  XMS or EMS; never launch the demo or oracle with `EMS 386`;
  the option-word table in `OptionFlags.cs` deliberately omits the EMS/XMS keywords.
  The target's own EMS-manager code stays byte-exact in `asm-re\` and documented in
  `docs\re\` — only usage and EMS/XMS-specific tooling are removed.
- **Python-first analysis:** use python (not PowerShell) for all analysis/probing
  (`python -X utf8`). Before writing a new script, scan `wasm\tools\` for an existing
  one to reuse or extend (`mcpcompare\mcpcall.py` = MCP client on port 3777,
  `capture\restart_oracle_py.py` / `resume_oracle.py` = oracle lifecycle,
  `capture\visprobe.mjs` = wasm page probe, `kill_chrome.py`).
- **Oracle launch flags (owner directive):** always add `--Cycles 3000`; never `EMS 386`;
  use `--ReloadCfgGraph false`. A freshly launched oracle sits PAUSED at reset until
  explicitly resumed via MCP (`resume_emulator`) — always resume and verify IP moves.
  An 8081-port oracle with EMS may exist from earlier work: DO NOT TOUCH it.
- **CFG population:** the CFG graph is only populated by a full run; one demo loop is
  ~300 seconds (clear-to-clear periods observed ≈154 s, space-to-space ≈178 s). Sample
  the whole loop including startup (sample_ip_poll) before concluding code never runs.
  Beware self-modifying code: check live memory/disasm before trusting static bytes.
- **Visible Chrome only (owner directive):** every capture/probe `.mjs` is patched
  `headless:false`; the user watches the browser. Never revert to headless.

## Installed MCP servers (user scope, `~\.copilot\mcp-config.json`)
- **`oracle`** (http, `http://127.0.0.1:3778/mcp`): the Spice86 MCP server of the running
  oracle. Available only while the oracle runs — start it with
  `python wasm\tools\capture\restart_oracle_py.py` (port 3778), then `resume_emulator`.
- **`wasm`** (local stdio, `wasm\tools\mcp\wasm-mcp-server.mjs`): wraps the capture probes —
  tools `wasm_page_probe` (visprobe.mjs), `wasm_capture_frames` (framegrab.mjs, visible
  Chrome), `wasm_serve_status` (servepub.py on 5235).

## Next focus: post-desert scene cascade — the 39 triplets
Settled ground truth (2027-01-01, MCP BP probes + dump analysis):
- **The space-scene starfield (oracle fb nz≈2906; windows t≈131–139, 309–319, 489–497 s)
  is the `dunedemo\STARS.SQZ` resource**: a loaded set element staged into heap 30D4 and
  row-copied to the framebuffer by the 1CFC:1822 family (`rep movsw`, ES=A000).
  Disproven theories, do not resurrect: `LfsrFill.cs` (1CFC:39AE–39C9) is the *desert
  dither* generator (dense output), not the sparse stars; 1CFC:0B12 (WriteDacPixels)
  writes DAC ports only and is invisible to FB watchpoints; far slots 0x4410/0x4414 are
  never called during the space window. WriteDacPixels still needs porting — for DAC
  palette animation correctness — but it is not the star producer.
- **The WASM's post-desert rendering diverges** because the scene cascade
  (`wasm\DuneRepro\DuneRepro\Engine\Runtime\SceneCascade.cs`, a faithful port) depends on
  ~23 unported `Seam()` callees (98AE, 22DE, 7C9B, 9F40, 21BC, 2218, 2354, 22CD, A30F,
  44D4, 16F8, 893E, 567E, BA15, 83C7, 99FB, 9439, 2C7E, 805A, 51F4, 202E, W1, far…).
  That is why WASM emits over-full frames (nz 49138/49860/50184) and never reaches the
  oracle's purple (48723) / space (2906) states. The palette divergence (green maxG 243
  vs oracle 186) is a symptom of the same divergence, not a separate bug.
- **Approved plan:** a loop-order 39-triplet port (scene+animation+transition triplets,
  each closed by paired-capture parity against the live oracle). Phase 0 freezes the
  triplet catalog from one full-loop paired sample; Phase 1 ports foundational seams
  (first: BP-probe `FetchSetElement` 017E:94A7 during the space window to identify the
  STARS set-element id); Phase 2 works the triplets in loop order; Phase 3 is full-loop
  regression. See `.agents\skills\dunededemo-visual-parity\SKILL.md`.

Do not add CPU/emulator functionality; the only emulated hardware in scope is the
OPL3FM chip. Leave already-matching logo/text/desk scenes intact (nz profiles match).

**Timing fidelity (owner directive):** all demo timings/animations must be the SAME CODE
as the original — port the original's wait/delay loops literally and let timing emerge from
ported code. There is NO emulation of PIT/PIC/CPU/clock/timers in the WASM engine, and no
invented pacing constants. Owner ceiling: no wait may exceed 15 seconds; if a ported wait
runs longer, the port is wrong, not the original.

## Project skills (`.agents\skills\`)
Load the matching skill before engine work: `dunededemo-repro` (mission, method, owner
directives), `dunededemo-visual-parity` (paired oracle-vs-WASM capture workflow + open
mismatch), `spice86-config` / `spice86-mcp-debug` / `spice86-mcp-iterate` /
`spice86-override` (oracle lifecycle, breakpoints, C# overrides).