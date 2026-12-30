# Dune Demo (DUNEDEM.EXE) — Program Anatomy

This document is about the **demo program itself**: how it boots, the memory layout it
gives itself, the hooks it installs, the state it keeps, and the assets it loads.
For the emulator plumbing that makes it run (Spice86 wiring, byte-signature guards,
the provided BIOS environment, generated global views, dump artifacts) see
[SPICE86.md](SPICE86.md).

Conventions: addresses are segment:offset within the demo's own segments;
linear = segment×16 + offset. Names like `DsGlobals.Word0002` are the typed C# views
over the demo's RAM (explained in SPICE86.md) — the bytes behind them are the demo's.

---

## 1. The demo at a glance

- **What it is.** The demo of the 1992 original *Dune* (made by Cryo; not Dune II):
  a 66,404-byte 16-bit real-mode DOS `.EXE`, SHA256
  `5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293`.
  Non-interactive: Esc resets the demo loop, Ctrl-C exits.
- **How it is launched.** `dunedemo\DUNE.BAT` runs `dunedem FRA VGA ADL EMS 386`.
- **What the switches mean.** The demo parses its command line itself: it reads the PSP
  command-line tail at `DS:0x80` and runs it through its own case-insensitive keyword
  matcher (`MatchKeywordTable`, 017E:B0A5, fed by the character lexer
  `NextUpperCharMinus20`, 017E:B136) against a 15-entry table of 3-character keywords
  with mask words at **017E:B02D** (file offsets 0xB22D–0xB2A4, immediately before the
  matcher code): `VGA`, `EGA`, `TDY`, `386`, `MON`, `JOY`, `NOM`, `"REC "`, `DEM`,
  `ADL`, `NOS`, `XMS`, `EMS`, `EM4`, `HIM`. Despite its name, `386` does **not** put
  the CPU into protected mode — it is just one keyword like the others; both the demo
  and the full game are plain real-mode programs. (Language keywords such as `FRA` are
  not in this table — they are matched elsewhere.)
- **What it is made of.** Three code segments:
  - **017E** — the main engine: event loop, scene-change state machines, script
    interpreter, RNG trio, RLE/heap resource loading, EMS block manager, PIT/IRQ timer
    chain, keyword parser, main init.
  - **1CFC** — a self-contained VGA blitter library (RLE + nibble decode, 2x/4x/8x
    scaling, row/frame blits, DAC palette, vsync pacing), reached through a sorted
    far-pointer veneer at 1CFC:0100–017B (§4).
  - **209E** — a 9-voice AdLib/OPL2 FM music driver (module player, semitone tables,
    per-voice state), reached through four far pointers at 209E:0100–010C (§4).
  Plus one data+stack segment **0D48** and an ES scratch area (§3).

---

## 2. Startup: what the demo does to itself

### 2.1 The entry switch (017E:0000)

The demo's single entry point performs the classic self-relocation dance:

1. `AX = 0xFC3C` — the initial "magic" value the demo carries in AX — then transfers to
   `017E:0006`.
2. Saves the **old DS** (the segment DOS gave the program) into `CsGlobals.Word0079`
   so it can be restored later.
3. `DS = 0x0D48; SS = 0x0D48; SP = 0x47C4` — the demo **relocates its own data segment
   and stack to segment `0x0D48`**, with the stack growing *down* from offset `0x47C4`
   (linear `0xD480 + 0x47C4 = 0x11C44`, ~72 KiB into the machine).

The entry function is mostly a trampoline; the interesting startup work happens in its
callees — notably `unknown_017E_04E3`, which initializes the scene/table sizes
(`Word0002 = DX`, `Word0004 = BX`, `Byte0006 = DH`, `Word10BE = 0x1D*BH + 0xB8`, and
zeroes `Byte53E6`/`Byte11D7`). The runtime state this produces is confirmed by the
mid-run CPU dump: `CS=0x17E, DS=SS=0xD48, ES=0x96EB, SP=0x47B2`.

### 2.2 Command-line keywords

See §1 for the keyword table at 017E:B02D. The matcher (`MatchKeywordTable`,
017E:B0A5) walks the string, uppercases each character, folds it to a 0-based alphabet
index, and ORs the mask words of every keyword that matched into BX; CF set = no match.
It is called from the demo's first executed code at 017E:0006 — command-line parsing
happens before anything else the demo does.

### 2.3 Main init and the mode switch

- `DemoMainInit` (017E:B15F) is the startup routine; `FillFarTableSegments`
  (017E:B146) populates the runtime far-pointer tables the demo uses to reach the
  1CFC and 209E driver segments (§4).
- `unknown_017E_A806` runs a one-time mode-switch/init block, guarded by an
  8-byte state area that is still untouched the first time (idempotent init guard —
  the guard word is set nonzero by a callee).

### 2.4 Timer hijack

The demo owns the system timer:

- `unknown_017E_B229` installs the demo's own **INT 08h** (timer tick) handler: it
  writes the offset half of the vector (`0xB285`) into the IVT slot `0000:0020`,
  busy-waits for the *next tick* (a spin loop on `CsGlobals.ByteB2A1`) so the new
  vector is definitely live, and then writes a second value (`0xB8DF`) to the same
  slot. Why the vector is written twice is an open question (§7).
- The demo also supplies an **INT 1Ch** hook, `interrupt_handler_0x1C_017E_B300`
  (017E:B300), which is trivial: `AX = AX XOR AX; InterruptRet();` — it keeps the
  classic tick hook but does nothing with it.
- The PIT chain (017E:B229 / B285 / B2CE / B300) programs the 8253 at an ~18.2 Hz
  base and dispatches ticks; the main loop arms per-frame timers through
  `Arm9418Timer` (017E:2BEB).

### 2.5 Mouse probe

`unknown_017E_B337` probes for a mouse via INT 33h; the main loop moves the cursor
through the mouse-driver entry points when a mouse is present.

---

## 3. The demo's memory layout

| Segment | Linear range | What the demo keeps there |
|---------|--------------|--------------------------|
| `0x0000` | `0x00000–0x016FF` | Interrupt vector table. The demo writes its INT 08h vector at `0000:0020` (§2.4) and reads a BDA-style word at linear `0x46C` once, copying it into `Word5E43/5E45/5E47` (open question §7). |
| `0x017E` | `0x017E0–0x17EDF` | **Main engine code** (CS). The demo also reads/writes data *inside its own code segment*: `CsGlobals.ByteB2A1` (timer wait-loop counter), `WordB29F`, `Word0079` (saved old DS), and the keyword table at `B02D`. |
| `0x0D48` | `0xD480–0x1D47F` | **Data + stack segment**: DS = SS = `0x0D48` after the entry switch (§2.1); stack grows down from `0D48:47C4`. Holds the demo's whole state block — see the globals dictionary (§5). Note `Word47C8` sits 4 bytes *above* the initial SP (open question §7). |
| `0x1CFC` | `0x1CFC0–0x2CFCB` | **VGA blitter library code**. Its first ~0x80 bytes (offsets `0x0100–0x017B`) are a row of 3-byte-spaced entry points — a device-driver-style jump table the main engine reaches by pointer (§4). |
| `0x209E` | `0x209E0–0x309DF` | **AdLib music driver code**. Offsets `0x0100–0x0111` are six 3-byte `E9 jmp rel16` API thunks (`0100→02A8` init, `0106→02C8` play, `0109→02BA` stop, `010C→035C` tick); static tables (event-class dispatch, channel mapping, semitone ratios) sit behind them. |
| ES = `0x96EB` | `0x96EB0–…` | A scratch/output buffer area the demo points ES at: flags near the base (`Word0063`, `Byte01B3`), a stable internal layout (`Word33E9`, `Word5E53`, `Word6033`), and three 9-entry word tables built by the music driver at ES offsets `0x01BE/0x01D0/0x01F4`. Open question §7: heap, decompression workspace, or video-adjacent? |

The `0xF000`/`0xF100` regions (BIOS handlers, EMS page) are **not part of the demo** —
they are provided by the emulator; see SPICE86.md.

---

## 4. Crossing segments: the demo's own calling conventions

The demo treats its two library segments as **swappable drivers** and never calls them
directly: it keeps segment:offset pairs in data globals and far-calls through them.

**1CFC (VGA blitter).** The main engine calls the veneer row at 1CFC:0100–017B through
these pointer pairs:

| Pointer pair (DS offset) | Target | Used by |
|--------------------------|--------|---------|
| `Word4474:Word4476` | `1CFC:0154` | 017E:B1FB |
| `Word4488:Word448A` | `1CFC:0163` | main loop `unknown_017E_0749` |
| `Word449C:Word449E` | `1CFC:0172` | 017E:0F4C |
| `Word44AA:Word44A8` | `1CFC:017B` | main loop `unknown_017E_0749` |

Behind the veneer sit the real blitter implementations (e.g. `_0103` is a constant
stub; `_0106` is a real block-copy routine with a `while (CX != 0)` loop — one of the
mechanisms that moves archive data around).

**209E (music).** Four far pointers held at DS:0x44B0–0x44C2, populated at runtime by
`FillFarTableSegments` (017E:B146): `0100` driver init/reset, `0106` start playing a
track, `0109` stop music, `010C` tick/row query. No code in 1CFC or 209E calls back
into the others; all cross-segment traffic is 017E → library, via these pointers.

---

## 5. Globals dictionary (grouped by demo subsystem)

Usage counts below were measured by grepping `DsGlobals.<Name>` across the generated
overrides (`7E.x` = 017E, `9E` = 209E, `FC` = 1CFC). The typed view classes are
explained in SPICE86.md.

**Boot / environment**

| Global | Address (linear) | Type | Writers → Readers | Best guess |
|--------|------------------|------|-------------------|------------|
| `CsGlobals.Word0079` | `017E:0079` | word | entry function (§2.1) → restore path | saved original DS (PSP segment) |
| `Segment0000Globals.Word0020` | `0000:0020` | word | `unknown_017E_B229` | INT 08h vector offset — the demo's timer hook (§2.4) |
| `Segment0000Globals.Word046C` | `0000:046C` | word | read at `unknown_017E_0F51`: copied into `Word5E43/5E45/5E47` when `Byte3EBF & 0x60 == 0` | a low-memory/BDA-style parameter (size or table pointer); meaning open (§7) |
| `DsGlobals.Word0002` | `DS+0x0002` | word | `unknown_017E_04E3`, entry function (12 hits in 017E.1) | scene/table base offset used at startup |
| `DsGlobals.Word0004`, `Byte0006` | `DS+0x0004/6` | word/byte | `unknown_017E_04E3` | paired scene parameters (BX, DH) |
| `DsGlobals.Word10BE` | `DS+10BE` | word | `unknown_017E_04E3` (`= 0x1D*BH + 0xB8`) | computed table size (6 hits in 017E.1) |

**209E decoder/scan tables** (the `Word0112`–`Word011E` cluster is used *only* in
`209E.cs`, 26 hits total)

| Global | Writers → Readers (all in `CfgGeneratedOverrides.209E.cs`) | Best guess |
|--------|-------------------------------------------------------------|------------|
| `Word0112`, `Word0114`, `Word0116`, `Word0118` | set by `209E_0106` (`Word0112 = SI`, `Word0114 = ES`, …) | pointer pair + segment for a table being decoded |
| `Byte0197` | set `= 0x80` by `209E_0106`; read/tested by `209E_010C`; cleared via `CsGlobals` by `209E_02BA`; 1 hit in 1CFC.1 | "decoder active / high-bit flag" state byte |
| `Byte0198` | set `= AL` by `209E_0106` (5 hits) | current scan/record code |
| `Byte011B` | decremented by `209E_010C` | loop counter |
| `Word011C`, `Word011E` | used by `209E_010C` | cursor/limit pair for the table walk |
| ES-based tables | `209E_02FC` builds three 9-entry word tables at ES offsets `0x01BE`, `0x01D0`, `0x01F4` | dispatch tables (9 entries = 3×3? or 9 characters) |

**Animation / delay counters** (the `Segment0D48Globals` cluster, consumed at
017E.3.cs lines 1225–1246; several also exist under different names in `DsGlobals`
because DS = 0x0D48 makes the two views overlap)

| Global | Best guess |
|--------|------------|
| `Word54BF`, `Word54C1` (DsGlobals: 13 hits in 017E.1/2/3) | animation frame timer / delay pair |
| `Byte54BA`, `Byte53BA` | animation phase bytes |
| `Word3EBF` / `DsGlobals.Byte3EBF` | mode flags word: `& 4` tested near the INT 08 install; `& 0x60` tested in `unknown_017E_0F51`; `Byte3EBF` has 4 hits in 017E.2 | screen-mode / config flags |
| `Word51E4`, `Byte51E6` | sprite/animation state (017E.1/3) |
| `Word00CF`, `Byte00D3`, `Word143E` | low-offset state bytes/words (no direct hits — reached via computed offsets) |

**Scene/render mode & buffers**

| Global | Usage | Best guess |
|--------|-------|------------|
| `DsGlobals.Word5E43/5E45/5E47` | written from `Segment0000Globals.Word046C` in `unknown_017E_0F51` | three parallel copies of a low-memory parameter |
| `DsGlobals.Word5FD7` | 15 hits (017E.1/2) | frequently-updated state (frame/score counter?) |
| `DsGlobals.Word3ACB` | 8 hits in 017E.1 | scene parameter |
| `DsGlobals.Word47C8` | 9 hits (017E.1/2) | near the top of the stack region (`SP` starts at `0x47C4`!) — likely stack-adjacent state |
| `DsGlobals.Word3E0C`, `Byte3C10`, `Word5377`, `Word539D`, `Word51E0`, `Word504A`, `Word3BF0`, `WordACF5`, `WordDE8A`, `WordC416`, `Word1FB7`, `Word33E3`, `Word4404` | 1–4 hits each | scene-specific flags/buffers |

**ES scratch area** (base = live ES = `0x96EB` at dump time)

| Member | Best guess |
|--------|------------|
| `Word0063`, `Byte01B3` | flags near the ES base |
| `Word33E9`, `Word5E53`, `Word6033` | the same low offsets `33E9`/`5E53`/`6033` also appear as `DsGlobals`-style names elsewhere — the demo reuses one big scratch buffer with a stable internal layout |

---

## 6. Data assets

- On disk (`dunedemo\`): the demo unpacks a family of compressed archives at startup —
  `.SQZ` files hold sprite/cursor art per character and feature
  (`CHAN`, `CHANKISS`, `KYNE`, `PAUL`, `LETO`, `JESS`, `FEYD`, `STARS`, `SHAI`, `SKY`,
  `STIL`, `SUNRS`, …), `.DAT` files hold text/table data (`CONDIT.DAT`, `DIALOGUE.DAT`,
  `PHRASES.DAT` — the biggest at 46 KB), `.SAL` (palette/scenario: `PALACE.SQZ`,
  `SIET.SAL`), `.HIF` (icon/audio bank: `ICONES.HIF`, `SIET0.HIF`), and `.BIN`
  tables (`TABLAT.BIN`, `VER.BIN`). `INSTALL.EXE` is the installer, not part of the
  demo.
- In memory: decompressed tiles/strings land in the demo's data segment (`0D48`) and the
  ES scratch area (`0x96EB0`); the ES table triple built by `209E_02FC` (offsets
  `0x01BE/0x01D0/0x01F4`) are working buffers, not persistent assets. The 1CFC
  block-copy routine (`unknown_1CFC_0106`) is one of the mechanisms that moves archive
  data around.
- The disassembly listing `spice86dumpListing.asm` (225 KB) and Ghidra import
  `spice86dumpGhidraSymbols.txt` (48 KB) cover the whole image and are the fastest way
  to find string literals and tables; `docs\re\017E-part2.md` / `017E-part3.md` and
  `_namemap-017E-part2.csv` in this folder track the ongoing naming effort for `017E`.

---

## 7. Open questions (demo behavior)

1. **Why `unknown_017E_B229` writes `[0000:0020]` twice** (first `0xB285`, then
   `0xB8DF`) — a vector swap after confirming the tick fires, or something else?
2. ~~**What the word at linear `0x46C` is**~~ — **answered (T2 tranche):** `0000:046C`
   is the standard PC BDA *timer tick counter* (low word). The demo reads it once in
   `unknown_017E_0F51` as RNG entropy and copies it into `Word5E43/5E45/5E47`. The
   WASM repro has no BDA, so the read yields 0 at boot — accepted divergence; the
   entropy slots still refill from the repro's tick source during the run.
3. **ES = `0x96EB`** — heap buffer, decompression workspace, or video-adjacent? The
   five `EsGlobals` members suggest a structured scratch area.
4. **1CFC entry-table semantics** — whether the game ever computes an entry by
   *arithmetic* (index × 3) versus fixed pointers is unverified.
5. **The 209E `Word0112` cluster** — the exact record format (the three 9-entry ES
   tables) needs a pass over `209E_02FC`.
6. **`DsGlobals.Word47C8`** sits 4 bytes above the initial `SP` (`0x47C4`) — is it
   truly global state, or stack usage?