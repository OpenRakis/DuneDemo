### Dune Demo reverse engineering

Contains Spice86 binary from latest master at https://github.com/OpenRakis/Spice86

a94b97fc1842fac0e6579a2522f3e52555cf0e57

Contains the Dune Demo. The Dune Demo is non-interactive. Esc resets the demo loop. Ctrl-C exits the demo.

Contains generated code in A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89 (Spice86 dump identity; not the SHA256 of DUNE.BAT, verified)

Will contain commented ASM regenerated binary, thanks to the generated code, https://github.com/nmlgc/mzdiff usage, and nasm usage.

The goal is to have a sh script that generates a bit for bit exact replica (same SHA256, same content) of the DUNEDEM.EXE executable.

## ASM reconstruction (`asm-re\`) — semantic, byte-exact

The deliverable is a tree of hand-annotated NASM sources that assembles, in
`asm-re\order.txt` order, to a byte-for-bit identical copy of the target. The
hard invariant: `build.bat` must print `BYTE-EXACT MATCH` after every change.
Comments, NASM labels and `org`/`bits` directives never affect the emitted
bytes; operand encodings, `db` content and concat order do.

### Pipeline (all regenerable from the binary)

```
build\unpacked.exe  (target, SHA256 5acf35ec…50293)
   │  tools\nasmgen.py            (linear disassembly -> raw zone tiles)
   ▼
asm-re\zone_NN.asm  (+ .bin)      (anonymous intermediates, file order)
   │  tools\semanticize.py + tools\annotations\zone_NN.py
   ▼
asm-re\<semantic>.asm             (the maintained, commented sources)
   │  build.bat  (nasm -f bin, concat per order.txt, fc /b + SHA256)
   ▼
build\DUNEDEM.EXE                (verified == target)
```

`tools\gen_specs.py` bootstraps structural annotation specs (headers, region
banners, `f_017E_<offset>` entry labels) for zones 01–16; zone 00 is
hand-authored. Specs live in `tools\annotations\`; the semantic output file
names differ from the raw `zone_NN.asm` names on purpose (in-place rewrite of
a raw zone would corrupt the regen source).

### File layout (file offset = 0x200 + 017E-segment offset for the code segment)

| Source | File range | Content |
|---|---|---|
| `00_mz_header_entry.asm` | 0x00000–0x00FFF | MZ header + 017E:0000–0DFF (entry + tranche-1 event loop) |
| `01_tile.asm` … `11_tile.asm` | 0x01000–0x0BFFF | 017E code segment (0E00–BDFF) |
| `12_tile.asm` … `15_tile.asm` | 0x0C000–0x0FFFF | data record tables (017E BE00–FFFF) |
| `16_tile.asm` | 0x10000–0x10363 | 017E tail (FE00–FFFF) + 0x164 trailing bytes |

### Naming conventions

- **Functions**: `f_017E_<offset>` (project C convention) until a semantic name
  is proven; the address stays in the comment so a wrong guess loses nothing.
  Semantic names are layered on as each function is understood (tranche 1,
  017E:0749–0A2C, is done — see `00_mz_header_entry.asm`).
- **Data**: `d_<name>` for strings/tables/slots; globals reuse the Spice86
  names (`DsGlobals.Word0002`) so C# and ASM cross-reference.
- **Inline comments**: `; SSSS:OOOO  (bytes)` per instruction, as in `0D50.asm`.

### Status

Tranche 1 (the main demo event loop, 24 functions) carries semantic names and
block comments. The remaining code zones carry structural annotation (headers,
region banners, address-based entry labels); semantic enrichment proceeds zone
by zone as ground truth (Spice86 traces, the C port, the original game data)
confirms each name. Byte-exactness is verified on every build.

## Function documentation (`docs\re\`) — complete, machine-verified

Every function of DUNEDEM.EXE has a plain-language entry (candidate semantic name,
purpose, how/why, inputs/outputs, callers/callees, untested paths, confidence):
start at [docs\re\INDEX.md](docs\re\INDEX.md). Coverage (392/392 functions + wrappers
+ the INT 1Ch handler) is proven by `tools\verify_re_docs.py`; the inventory DB is
built by `tools\build_re_inventory.py` and the merged name table by
`tools\build_glossary.py`.

## Locations (SHA256)

| Location | SHA256 | Description |
|---|---|---|
| `build\unpacked.exe` | `5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293` | Original UNCOMPRESSED exe (UNLZEXE output of the compressed original) — the reference target, 66,404 bytes |
| `build\DUNEDEM.EXE` | `5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293` | REFORMED exe assembled from the semantic `asm-re\*.asm` sources (listed in `asm-re\order.txt`) by `build.bat` — byte-for-bit identical to the target |
| `dunedemo\DUNEDEM.EXE` | `5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293` | Copy of the uncompressed exe launched by `DUNE.BAT` through Spice86 |
| `dunedemo\DUNE.BAT` | `87a50cb41b749579d1777160c6f22cafd992a10e07633909665ccbdf59b1d1d9` | Demo launcher (`dunedem FRA VGA ADL EMS 386`), original game data |
| `A43A6F7F…A89_ORIG\spice86dumpCfgGeneratedOverrides\manifest.json` | `c9b3d9bddee0f59d556ae09f9876325d32568b46ca0869b6c63bd5fe75ede440` | Spice86-generated code, 1.5e10-cycle (~10 min) run of the UNCOMPRESSED exe via DUNE.BAT (410 methods) |
| `A43A6F7F…A89_REFORMED\spice86dumpCfgGeneratedOverrides\manifest.json` | `b22a03710026f8933c938af5a2128a486c71ca5a8a69e7e8816c6dc52a5cc7b9` | Spice86-generated code, 1.5e10-cycle (~10 min) run of the REFORMED exe via DUNE.BAT (410 methods; identical method set to _ORIG) |

## Third reconstruction: C, compiled by OpenWatcom 2.0 (DOS edition) inside DOSBox Staging

The `c-re\` tree is an independent reconstruction of `build\unpacked.exe` written in **C** (not ASM),
compiled by the real-mode OpenWatcom 2.0 DOS toolchain (`tools\WATCOM`) running inside DOSBox
Staging (the 16-bit compiler cannot run on 64-bit Windows directly).

### Byte-identity: proven impossible from pure C

A controlled codegen experiment (compiling the target's own instruction sequences as C with
OWCC 2.0) showed the target cannot be reproduced byte-for-byte from C:

- The target contains `mov AL,[g]; or AL,AL; jle` where OWCC emits `cmp byte ptr [g],0`.
- The target contains dead `mov BX,imm`/`mov CX,imm` stores (e.g. `017E:0896`) that no C
  expression can produce — they are artifacts of the original compiler's register allocator.

OWCC 2.0 has no codegen-compatibility mode for the original compiler. The byte-exact
reconstruction therefore remains the NASM pipeline (the semantic `asm-re\*.asm`
sources + root `build.bat`), which is untouched and still verifies byte-exact.

### What the C reconstruction is

A **functional** reconstruction: every ported function keeps its target address in its name
(`f_017E_<offset>`), each function carries a comment block describing the target's exact
instruction flow, and every unported callee is a reporting stub that prints its target address
and exits — so a run walks the target's call tree and reports precisely what remains.

| Path | Role |
|---|---|
| `c-re\src\code017e.c` | Ported tranche 1: target region `017E:0749`–`0x0A2C` (24 functions, the main demo event loop) |
| `c-re\src\stubs.c` | Reporting stubs for all 38 unported callees + 5 dispatch slots |
| `c-re\src\globals.c` | DS-segment globals, dispatch-slot pointers, placeholder action table |
| `c-re\src\memmap.h`, `c-re\src\funcs.h` | Conventions, register-convention notes, all declarations |
| `c-re\src\zone_*.c` | Data-only zone byte arrays (generated by `tools\zone_to_c.py`; must be REBUILT, not copied, when wiring data) |
| `c-re\bld.bat`, `c-re\t.conf` | In-DOSBox build (OWCC compile + WLINK `system dos` + CLIBS.LIB) |
| `c-re\run.conf` | Runs the reconstructed EXE non-interactively |

Build: `dosbox -exit -conf c-re\t.conf` (compiles inside DOSBox, output `BLDOUT\DUNEDEM.EXE`).
Run: `dosbox -exit -conf c-re\run.conf`. Current status: tranche 1 builds and runs, correctly
reporting the first unported dispatch slot (`DS:4488`, called at target `017E:074C`).



