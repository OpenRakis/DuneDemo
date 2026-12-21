# DUNEDEM.EXE — Reverse-Engineering Documentation Index

Complete per-function documentation of the original Dune demo (`dunedemo\DUNEDEM.EXE`,
66,404 bytes, SHA256 `5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293`),
a 16-bit real-mode DOS executable from Westwood, the 1992 original *Dune* (not Dune II).

**Status: every function is documented.** 392/392 CFG-discovered functions have full
entries, plus the 172 `_Asm` calling-convention wrappers (one-liners) and the demo's
self-installed INT 1Ch timer handler. Coverage is machine-checked by
`tools\verify_re_docs.py` (exit 0 = no gaps).

## Documents

| File | Contents | Functions |
|---|---|---|
| [017E-part1.md](017E-part1.md) | Code segment 017E offsets 0000–5092: main event loop, scene-change state machines, wobble/LCG animation engine, script interpreter | 162 decls (161 + entry point) |
| [017E-part2.md](017E-part2.md) | 017E offsets 509A–AE77: 10 subsystem regions, far-call veneer | 169 decls |
| [017E-part3.md](017E-part3.md) | 017E tail: RNG trio, keyword parser, `DemoMainInit`, PIT/IRQ timer chain, mouse init, EMS block manager, RLE resource loader/heap | 92 decls + INT 1Ch handler |
| [1CFC.md](1CFC.md) | Segment 1CFC: the VGA graphics engine / blitter library (RLE + nibble decode, 2x/4x/8x scaling, row/frame blits, DAC palette, vsync pacing) | 69 unique + 39 wrappers |
| [209E.md](209E.md) | Segment 209E: the 9-voice AdLib (OPL2) FM music driver (module player, semitone tables, per-voice state) | 25 real + 9 wrappers |
| [INFRASTRUCTURE.md](INFRASTRUCTURE.md) | The demo itself: startup sequence, command-line keyword parsing, memory layout, inter-segment calling conventions, globals dictionary, data assets | — |
| [SPICE86.md](SPICE86.md) | Emulator plumbing: real-mode primer, Spice86 wiring, guard/stub machinery, provided BIOS handlers, generated globals views, manifest schema | — |
| [GLOSSARY.md](GLOSSARY.md) | All 526 proposed semantic names in one table (generated from `_namemap-*.csv`) | 488 distinct names |

## Architecture in one paragraph

The demo is three code segments plus emulator-provided BIOS. **017E** is the main engine
(event loop, scenes, script interpreter, RNG, heap/RLE resource loading, EMS management,
timer chain). It drives **1CFC**, a self-contained VGA blitter library reached through a
sorted far-pointer veneer at 1CFC:0100–017B, and **209E**, a 9-voice AdLib/OPL2 module
player reached through four far pointers at 209E:0100–010C. The F000-segment interrupt
handlers (INT 8/9/10/21h/33h/67h …) are *provided by the Spice86 emulator*, not part of
the demo binary; the demo installs its own INT 1Ch hook (`TimerIrqHandler`, 017E:B300).
See [INFRASTRUCTURE.md](INFRASTRUCTURE.md) §3 for the demo's memory layout and
[SPICE86.md](SPICE86.md) for the emulator-provided environment.

## Method & tooling

- **Primary source of truth:** Spice86's CFG-generated C# overrides
  (`A43A6F7F…\spice86dumpCfgGeneratedOverrides\`) — CFG-based pseudocode of every
  function, one file per code segment, with `/// <summary>` input/output register notes.
- Cross-checked against `spice86dumpGhidraSymbols.txt` (1,243 labels: 363 functions incl.
  34 emulator/BIOS ones, 880 data labels), `spice86dumpListing.asm`, the prior
  `c-re\src\funcs.h` tentative notes, and `tools\annotations\zone_*.py`.
- `tools\build_re_inventory.py` builds `tools\re_inventory.db` (functions, calls,
  untested paths, manifest outputs) from those sources.
- `tools\verify_re_docs.py` proves namemap coverage against the DB (currently 0 missing).
- `tools\build_glossary.py` regenerates GLOSSARY.md from the five `_namemap-*.csv`.

## Naming conventions

- Generated names: `unknown_<segment>_<offset>_<linear>`; linear = segment×16 + offset.
- Candidate semantic names are PascalCase behavior descriptions; confidence per function
  is recorded in the entries and in `_namemap-*.csv` (high 227, medium 211+, low 85+).
  Names are *candidates* — refining them is the point of the reconstruction effort.

## Note on zword

The zword MCP server (`C:\Jeux\Outils\zword-mcp.exe`, wired in `.mcp.json`, store at
`C:\Users\noalm\zword\store`) is connected and its tools work, but zword only decodes
32/64-bit targets (PE/ELF/Mach-O/XBE/DEX/WASM/CIL): importing `DUNEDEM.EXE` fails with
"Unknown MS-DOS file" because the demo is 16-bit real mode, and a flat memory image
(`spice86dumpMemoryDump.bin`) is not an analyzable image either. The CFG decompilation
used for this documentation therefore comes from Spice86's own CFG generator; zword
remains available for any 32-bit targets (e.g. analyzing a protected-mode stub).