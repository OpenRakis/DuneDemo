\## Dune Demo reverse engineering



Contains Spice86 binary from latest master at https://github.com/OpenRakis/Spice86



a94b97fc1842fac0e6579a2522f3e52555cf0e57



Contains the Dune Demo. The Dune Demo is non-interactive. Esc resets the demo loop. Ctrl-C exits the demo.



Contains generated code in A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89 (Spice86 dump identity; not the SHA256 of DUNE.BAT, verified)

Will contain commented ASM regenerated binary, thanks to the generated code, https://github.com/nmlgc/mzdiff usage, and nasm usage.

The goal is to have a sh script that generates a bit for bit exact replica (same SHA256, same content) of the DUNEDEM.EXE executable.

## Locations (SHA256)

| Location | SHA256 | Description |
|---|---|---|
| `build\unpacked.exe` | `5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293` | Original UNCOMPRESSED exe (UNLZEXE output of the compressed original) — the reference target, 66,404 bytes |
| `build\DUNEDEM.EXE` | `5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293` | REFORMED exe assembled from `asm\zone_*.asm` by `build.bat` — byte-for-bit identical to the target |
| `dunedemo\DUNEDEM.EXE` | `5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293` | Copy of the uncompressed exe launched by `DUNE.BAT` through Spice86 |
| `dunedemo\DUNE.BAT` | `87a50cb41b749579d1777160c6f22cafd992a10e07633909665ccbdf59b1d1d9` | Demo launcher (`dunedem FRA VGA ADL EMS 386`), original game data |
| `A43A6F7F…A89_ORIG\spice86dumpCfgGeneratedOverrides\manifest.json` | `c9b3d9bddee0f59d556ae09f9876325d32568b46ca0869b6c63bd5fe75ede440` | Spice86-generated code, 1.5e10-cycle (~10 min) run of the UNCOMPRESSED exe via DUNE.BAT (410 methods) |
| `A43A6F7F…A89_REFORMED\spice86dumpCfgGeneratedOverrides\manifest.json` | `b22a03710026f8933c938af5a2128a486c71ca5a8a69e7e8816c6dc52a5cc7b9` | Spice86-generated code, 1.5e10-cycle (~10 min) run of the REFORMED exe via DUNE.BAT (410 methods; identical method set to _ORIG) |
| git history: `HEAD:dunedemo/DUNEDEM.EXE` | `363c91bf7009bb653fa49bcac45affd47678f596b991f5a23431d52ce38a8c61` | LZEXE-COMPRESSED original (48,823 bytes), no longer on disk; restore with `git checkout HEAD -- dunedemo/DUNEDEM.EXE` |



