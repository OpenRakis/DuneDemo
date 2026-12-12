# DuneDemo

Reverse-engineering workspace for the Dune Demo. Goal (per README.md): produce a bit-for-bit exact replica of `dunedemo\DUNEDEM.EXE` (same SHA256, same content) from commented ASM regenerated with [mzdiff](https://github.com/nmlgc/mzdiff) and nasm. The deliverable is ASM, not a .NET project.

## Layout

- `dunedemo\` — original game data, reference only; never modify. Contains the target binary `DUNEDEM.EXE`, the launcher `DUNE.BAT` (runs `dunedem FRA VGA ADL EMS 386`), `.SQZ` compressed archives, and `.DAT`/`.SAL`/`.HIF`/`.BIN` assets.
- `Spice86\` — prebuilt Spice86 emulator binary from https://github.com/OpenRakis/Spice86 master at commit `a94b97fc1842fac0e6579a2522f3e52555cf0e57`, plus its native DLLs (SDL2, SkiaSharp, mt32emu).
- `A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89\` — Spice86 dump artifacts. The folder name is the SHA256 of `dunedemo\DUNE.BAT`; Spice86 keys its data folder by this dump identity hash (see `logs\`).
  - `spice86dumpCfgGeneratedOverrides\` — raw Spice86-generated C# overrides (one file per code segment: `CfgGeneratedOverrides.<SEGMENT>.cs`, plus `Support.Guards/Stubs/Wiring`, `CsGlobals`, `DsGlobals`, `EsGlobals`, `Segment*_Globals`, `Program.cs`, `manifest.json`).
  - `GeneratedProject\` — same files plus `Spice86.Generated.csproj`. A dotnet build byproduct of the generator, not the deliverable. It currently fails to build against the NuGet `Spice86` 16.1.0 package (`GeneratedStackFrame` not found): the generator comes from a newer Spice86 master than the published package.
  - `spice86dumpListing.asm` — disassembly listing; `spice86dumpGhidraSymbols.txt` — Ghidra symbol import file; `spice86dumpMemoryDump.bin` — memory image the generated globals mirror.
  - `spice86dumpCfgBlocks.json`, `spice86dumpCfgPartitions.json`, `spice86dumpCfgReload.json`, `spice86dumpExecutionFlow.json`, `spice86dumpCpuRegisters.json`, `Breakpoints.json` — CFG, execution-flow, and state dumps.
- `logs\` — Spice86 runtime logs, one dated file per run.

## Conventions

- Symbol naming: `unknown_<segment>_<offset>_<linear>`, e.g. `unknown_017E_04E3_01CC3` = segment `0x017E`, offset `0x04E3`, linear `0x1CC3` (linear = segment*16 + offset). Addresses in comments and `FailAsUntested` messages are segment:offset.
- Generated overrides are a `partial class CfgGeneratedOverrides` in namespace `Spice86.Generated`; each emulated function is a `virtual Action` using `NearCall`/`FarCall`/`CheckExternalEvents`, and untested paths throw `FailAsUntested`. Entry-point wiring lives in `CfgGeneratedOverrides.Support.Wiring.cs`.
- Memory-mapped globals are typed fields in `*Globals.cs` (e.g. `DsGlobals.Word0002`, `DsGlobals.Byte53E6`), mirroring `spice86dumpMemoryDump.bin`.
- The demo is non-interactive: Esc resets the demo loop, Ctrl-C exits.
- No test suite and no lint configuration exist in this repo.

## Commands

- Run the demo through the emulator: `Spice86\Spice86.exe -e dunedemo\DUNEDEM.EXE` (the generated `Program.cs` documents `-e <exe>`; the dump folder resolves from the working directory via the dump identity hash).
- There is no solution file; the only project is `A43A6F7F...\GeneratedProject\Spice86.Generated.csproj` (net10.0), and it is expected to fail against the NuGet Spice86 package until the package catches up with the generator.