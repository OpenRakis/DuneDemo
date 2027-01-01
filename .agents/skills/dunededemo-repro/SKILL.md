---
name: dunededemo-repro
description: "Mission and method for the DuneDemo WASM reconstruction (wasm\\DuneRepro faithful managed port of the 1992 Cryo Dune demo). Use when: porting or verifying any engine routine, deciding what code to write for an unported region, choosing build/validation gates, or committing reconstruction changes. Encodes the owner's standing directives and the only porting loop that works."
---

# DuneDemo WASM Reconstruction — Mission & Method

Target: a faithful managed port of `dunedemo\DUNEDEM.EXE` (66,404 bytes,
SHA256 `5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293`)
living in `wasm\DuneRepro\` (flat 1 MB real-mode 8086 state in
`Engine\Virtual8086\Machine16.cs`; subsystems under `Engine\{Core,Runtime,Video,Audio,Music,Resources}`).

## Owner standing directives (non-negotiable)

1. **The repro must REPRODUCE — not be "in range."** Literal transcription only.
   Clear semantic names for everything. No drift, no stopgap fakes, no guessing:
   unported regions have no code until read from ground truth.
2. **No EMS/XMS ever.** Never launch the demo or oracle with `EMS 386` in `-a`.
   The DuneRepro engine gains no CPU/emulator functionality. The only emulated
   hardware in scope is the copied OPL3FM chip (music).
3. **`--Cycles 3000` on every Spice86 launch** (oracle and demo).
4. **Visible Chrome always.** All `wasm\tools\capture\*.mjs` are patched
   `headless:false`; never revert to headless. The user watches the browser.
5. **Python-first analysis** (`python -X utf8`), not PowerShell. Before writing
   a new script, scan `wasm\tools\` (and `wasm\tools\capture\`,
   `wasm\tools\mcpcompare\`) for an existing one to reuse or extend.
6. **Verify against CFG CPU MCP tools FIRST** for every runtime claim. Beware
   self-modifying code: check live memory/disasm before trusting static bytes.
7. **Sample the whole loop including startup.** The CFG graph is only populated
   by a full run; one demo loop is ~300 seconds (observed clear-to-clear ≈154 s,
   space-to-space ≈178 s). A freshly launched oracle sits PAUSED at reset until
   `resume_emulator` — always resume and verify IP moves before concluding
   anything about code paths.
8. **Never claim parity from a successful build.** Report exactly which
   scenes/frames/t-windows were actually compared.
9. **Commits:** `RE:` prefix + trailer
   `Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>`.
   Push to origin/main only when gates are green.

## The only porting loop that works (per function)

1. Read the target listing in `asm-re\` (file offset = runtime offset + 0x200
   for 017E; each `NN_tile.asm` org = its first file offset).
2. Transcribe literally into C# — same 16-bit wrap, same flag quirks, same
   do-while/`loop` semantics; keep dead reads with a comment. Cite the target
   address `SSSS:OOOO` in comments.
3. Cross-check runtime values (slots, counts, addresses, ES staging) against the
   live oracle; **the LIVE emulator wins** on any disagreement with
   comments/docs/static bytes.
4. Wire seams → real calls; delete the seam (grep for `Seam(` when done).
5. Gates (all must stay green):
   - `build.bat` → prints `BYTE-EXACT MATCH` (the asm-re test suite)
   - `python tools\verify_re_docs.py` → exit 0 (392/392 docs)
   - `python -X utf8 wasm\tools\verify_scene_script_dispatch.py`
   - `dotnet build wasm\DuneRepro\DuneRepro.slnx` (the generated
     `A43A6F7F…\GeneratedProject\Spice86.Generated.csproj` failure against the
     NuGet Spice86 16.1.0 package is expected — ignore it)
6. Paired visual verification (see skill `dunededemo-visual-parity`), then commit.

## Ground truths

| Truth | Where |
|---|---|
| Byte-exact spec | `asm-re\` + `build.bat` |
| Live runtime behavior | Spice86 MCP oracle (see `dunededemo-visual-parity`, skill `spice86-mcp-debug`) |
| Per-function docs | `docs\re\` (392/392, `INDEX.md`); docs symbols `unknown_<seg>_<off>_<linear>` |
| CFG-derived call structure | `51B8854C…\spice86dumpCfgGeneratedOverrides\` (primary source), `spice86dumpGhidraSymbols.txt` |

## Naming conventions

- Functions: `f_017E_<offset>` until a semantic name is proven; keep the address
  in comments. Addresses always written `SSSS:OOOO` (e.g. `017E:0915`), never
  EXE file offsets or linear.
- Data: `d_<name>`; memory-mapped globals reuse Spice86 names (`DsGlobals.Word0002`).
- asm-re inline comments: `; SSSS:OOOO  (bytes)` per instruction.
- Generated tables (`docs\re\_namemap-*.csv`, `GLOSSARY.md`): edit the sources,
  never the generated files.
- The demo is non-interactive: Esc resets the loop, Ctrl-C exits. It runs forever —
  use bounded capture windows and matching scene checkpoints, never expect exit.