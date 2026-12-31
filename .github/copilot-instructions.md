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
   override bodies operation-for-operation and cite their target address; unported regions have no
   code (never guess). Solution `wasm\DuneRepro\DuneRepro.slnx` = `DuneRepro` (Avalonia desktop,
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
| Start the oracle | `python wasm\tools\capture\restart_oracle_py.py` — kills old oracle/Chrome, launches Spice86 on the target with `--McpHttpPort 3778` (no EMS/XMS tokens), waits for `/health`, resumes via MCP |

There is no test framework and no lint config; the byte-exact check in `build.bat` and
`tools\verify_re_docs.py` are the only automated gates. The generated
`A43A6F7F…\GeneratedProject\Spice86.Generated.csproj` (net10.0) is a dotnet-build byproduct
that is expected to fail against the NuGet `Spice86` 16.1.0 package (`GeneratedStackFrame`
not found) — the generator comes from a newer Spice86 master than the published package.

## Architecture (big picture)

- **Target layout.** Three code segments: **017E** = main engine (event loop, scenes, script
  interpreter, RNG, heap/RLE resource loading, EMS manager, PIT/IRQ timer chain); **1CFC** =
  self-contained VGA blitter library reached through a sorted far-pointer veneer at
  1CFC:0100–017B; **209E** = 9-voice AdLib/OPL2 module player reached through four far
  pointers at 209E:0100–010C. F000-segment BIOS handlers are provided by the Spice86
  emulator, not the demo; the demo installs its own INT 1Ch hook (`TimerIrqHandler`, 017E:B300).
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