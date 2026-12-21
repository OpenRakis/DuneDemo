# Dune Demo (DUNEDEM.EXE) — Support Infrastructure & Memory Map

This document explains the *support* code that Spice86 generated for the Dune II demo:
how the emulator hands control to the game, what the "guard" and "stub" files do, and what
every memory-mapped global variable means. It is written for readers who are new to 16-bit
DOS reverse engineering; every concept is explained before it is used.

All file references are to files under
`A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89\spice86dumpCfgGeneratedOverrides\`
(the folder name is the SHA-256 of `dunedemo\DUNE.BAT`; Spice86 keys its data folder that way).

---

## 0. Thirty-second primer: real mode, segments, and memory-mapped globals

- **Real mode** is the mode an 8088/80286 boots into and the mode a DOS `.EXE` runs in.
  Memory is addressed as `segment:offset`, where the *linear* address = `segment × 16 + offset`.
  A segment register (CS, DS, SS, ES, …) holds a 16-bit segment; together they can reach the
  full 1 MiB address space.
- **Segments are 64 KiB windows.** The demo spreads its code over several segments
  (`0x017E`, `0x1CFC`, `0x209E`) and uses `0x0D48` for data + stack. A far call
  (`CS:IP`) crosses between code segments; a near call stays inside one.
- **Memory-mapped globals**: the demo keeps state in fixed memory locations inside its data
  segment. The generated `*Globals.cs` classes are just typed C# *views* over the same byte
  array the emulator uses as emulated RAM (`spice86dumpMemoryDump.bin` is 1,114,095 bytes).
  Writing `DsGlobals.Word0002` in C# is exactly writing the 16-bit word at
  linear `DS×16 + 0x0002` in the emulated machine — no magic, just aliasing.
- **Naming convention** (repo-wide): `unknown_<segment>_<offset>_<linear>` where
  `linear = segment×16 + offset`. E.g. `unknown_017E_04E3_01CC3`: segment `0x017E`,
  offset `0x04E3`, linear `0x1CC3`.

---

## 1. How the demo starts

### 1.1 From the batch file to the emulator

`dunedemo\DUNE.BAT` runs:

```
dunedem FRA VGA ADL EMS 386
```

i.e. language = French, graphics = VGA, sound = ADL (AdLib), memory = EMS, and the `386`
switch (the real Dune II used a 386-mode extender; the demo binary is 16-bit real mode and
Spice86 runs it entirely in real-mode emulation).

Spice86 loads `DUNEDEM.EXE` (66,404 bytes) the way DOS would: PSP first, then the program.
The generated overrides are wired in through `CfgGeneratedOverrideSupplier.cs`, which
implements `IOverrideSupplier.GenerateFunctionInformations` and constructs
`CfgGeneratedOverrides` (see its constructor signature: it receives
`programStartSegment` — the segment the OS placed the program's first code segment at).

### 1.2 The segment constants (`CfgGeneratedOverrides.Support.Wiring.cs`)

The `CfgGeneratedOverrides` constructor (line ~436) pins down the five segments the demo
uses (lines 437–442):

| Constant  | Value   | Role |
|-----------|---------|------|
| `programStartSegment` | `0x0170` (inferred) | where DOS/DOS-box placed the loaded program; `cs1 = programStartSegment + 0x000E` |
| `cs1` | `0x017E` | **main game code** — 297 generated methods across `CfgGeneratedOverrides.017E.1/2/3.cs`; CS at dump time |
| `cs2` | `0x1CFC` | **second code segment** — 69 methods in `CfgGeneratedOverrides.1CFC.1/2.cs`; called via far pointers stored in data globals |
| `cs3` | `0x209E` | **third code segment** — 25 methods in `CfgGeneratedOverrides.209E.cs`; table-driven decoder/dispatcher |
| `biosSegment` | `0xF000` | the "BIOS ROM" region — *provided by Spice86 itself*, not by the demo (see §1.5) |
| `cs4` | `0xF100` | EMS page — hosts the INT 67h EMS handler at `F100:0000` |

Immediately after (lines 443–448) the constructor instantiates the five `*Globals` views
over emulated memory (see §3.3).

### 1.3 The entry point: the demo switches its own world

The single entry point registered for the whole program is
`entry_017E_0000_017E0` (`CfgGeneratedOverrides.017E.1.cs`, line 19 — address
`017E:0000`). Its opening lines perform the classic real-mode environment switch:

1. `AX = 0xFC3C` then `NearCall` into `017E:0006` — the initial "magic" value the demo
   carries in AX.
2. `CX = DS; CsGlobals.Word0079 = CX;` — **saves the old DS** (the PSP-adjacent segment DOS
   gave the program) into a global so it can be restored later.
3. `BP = DsGlobals.Word0002; AX = 0x0D48; DS = 0x0D48; Segment0D48Globals.Word3EBF = BX;`
   then `SS = 0x0D48; SP = 0x47C4;` — the demo **relocates its own data segment and stack to
   segment `0x0D48`**, with the stack growing *down* from offset `0x47C4`
   (linear `0xD480 + 0x47C4 = 0x11C44`, ~72 KiB into the machine).

After that it issues a handful of `NearCall`s and finally hits `FailAsUntested` at
`017E:0031` — the entry function itself is mostly a trampoline; the interesting startup work
happens in the callees (notably `unknown_017E_04E3` at `017E:04E3`, 017E.1.cs ~line 47,
which initializes scene/table sizes: `Word0002 = DX`, `Word0004 = BX`, `Byte0006 = DH`,
`Word10BE = 0x1D*BH + 0xB8`, and zeroes `Byte53E6`/`Byte11D7`).

The CPU-register dump taken mid-run (`spice86dumpCpuRegisters.json`) confirms the runtime
state this produces: `CS=0x17E, DS=SS=0xD48, ES=0x96EB, SP=0x47B2, IP=0xA97A`.

### 1.4 The demo hijacks the timer interrupt

`unknown_017E_B229_0CA09` (`CfgGeneratedOverrides.017E.3.cs`, lines ~425–460) is the
demo's own INT 08h installation routine. In plain words:

- `Segment0000Globals.Word0020 = 0xB285;` — writes the *offset* half of the vector for
  INT 08h (timer tick, vector 8, lives at linear `0x0020 = 4×8` in the interrupt vector
  table at `0000:0000`). The new handler is `017E:B285`.
- It then spins `Alu8.Sub(CsGlobals.ByteB2A1, 0)` in a loop (017E.3.cs ~line 437) — a busy
  wait for the *next timer tick* so the new vector is definitely live — and finally writes
  `0xB8DF` to `[ES:DI]` with `ES=0, DI=0x20` (same slot, second value).
- The wiring file anticipates both offsets: `HardwareInterruptFunction` (Wiring.cs lines
  1278–1285) maps hardware INT 08h targets `(017E:0xB285)` → `unknown_017E_B285`,
  `(017E:0xB8DF)` → `unknown_017E_B8DF`, and `(F000:0006)` → Spice86's provided INT 8
  handler; anything else throws `FailAsUntested`.

The demo also supplies its own **INT 1Ch** handler, `interrupt_handler_0x1C_017E_B300_0CAE0`
(017E.3.cs line 547), which is trivial: `AX = AX XOR AX; InterruptRet();` — the demo keeps
the classic "tick" hook but does nothing with it. And `unknown_017E_B337` (017E.3.cs line
554) probes for a mouse via `Dos.ReadInterruptVector(0x33)` / `InterruptCall(0x33)`.

### 1.5 How Spice86 models the DOS environment (the "provided" handlers)

There is no real BIOS here. The `F000` segment and the device services are **C# callbacks
inside the emulator**, generated as `provided_*` members of
`CfgGeneratedOverrides.Support.Stubs.cs` (despite the filename, this is where the
environment lives):

| Interrupt | Vector slot | Provided handler | What it does |
|-----------|-------------|------------------|--------------|
| INT 10h (video) | `F000:0000` | `provided_interrupt_handler_10` | `Callback(INT10)` into Spice86's VGA emulation, then `InterruptRet` |
| INT 1Ch (tick) | `F000:0005` | `provided_interrupt_handler_1C` | near-empty; the *game's* INT 1Ch is separate (§1.4) |
| INT 08h (timer) | `F000:0006` | `provided_interrupt_handler_8` | `Callback(TimerInt8Handler.IncTickCounterValue)`, then pushes DS/AX/DX and `InterruptCall(0x1C)` — chaining into whatever INT 1Ch the game installed — then `AfterInt8Execution` callback |
| INT 09h (keyboard) | `F000:0017` | `provided_interrupt_handler_9` | `BiosKeyboardInt9Handler` |
| INT 70h–73h, B/C/D/F | `F000` | `provided_*` | all route to `DefaultIrqHandler.HandleIrq` |
| INT 21h (DOS) | — | `provided_interrupt_handler_21` | filters `AH = 7/8/0Ah` (keyboard-input DOS calls) through an `Alu8.Sub` chain; everything else goes to `DosInt21Handler`, with a stdin-ready check (`CallbackCheckStdinReady`) and a speculative path (`SpeculativeRun_00B3`) for buffered input |
| INT 33h (mouse) | — | `provided_interrupt_handler_33` | mouse services |
| INT 67h (EMS) | `F100:0000` | `provided_interrupt_handler_67` | `Callback(cs4, 0, 0x67)` — EMS manager, matching the `EMS` argument in `DUNE.BAT` |
| mouse driver | `F000:00ED` | `provided_mouse_driver_F000_00ED` | driver entry |
| misc | `F000:00EC` | `unknown_F000_00EC` | `FarReturn` stub |

Every provided handler is wrapped in the same three-piece machinery:
`CheckExternalEvents` (lets the emulator pause/inspect), `VerifySpeculativeEntryOrFail`
(see §2), and terminal `Callback`/`FarCall`/`InterruptRet` calls.

### 1.6 Indirect-call landings (`DefineCallLandings`)

Because the demo calls through function pointers (very common in DOS code), the generator
can't always know statically which address a call jumps to. Lines 1269–1275 of Wiring.cs
declare, for each *indirect call site*, the set of targets it was observed to take:

| Call site (CS:IP) | Allowed targets |
|-------------------|----------------|
| `017E:0ABC`, `017E:0BD5`, `017E:0C1B`, `017E:13CA`, `017E:2D28` | `017E:29F9`, `017E:2C6C`, … (shared landing set) |
| `017E:3FE3` | `017E:2C75`, `017E:2C6C`, … |
| `017E:940A` | ~32 targets (`017E:081B`, `017E:082A`, `017E:0847`, …) — a dispatch-by-pointer table |

If the game calls anything not in the declared set, the landing machinery raises
`FailAsUntested` instead of silently misbehaving.

### 1.7 The rest of the wiring file

Lines ~450–1260 are a wall of `entry_X = _ => method()` lambdas followed by
`DefineFunctionWithoutInterpreterFallback(segment, offset, entryFunc, "name")` — one per
observed entry point (~800 of them). These are the addresses Spice86 will *enter generated
C# code at*; the "without interpreter fallback" flag says: when one of these is reached,
run the generated override, never fall back to interpreting raw bytes. Finally,
`ObservedTransfersOnly => true` (line 1286) tells the base class that the generated code
only covers transfers that were observed during the dump run.

The `spice86dumpCpuRegisters.json` file and `spice86dumpCfgBlocks.json` /
`spice86dumpCfgPartitions.json` / `spice86dumpExecutionFlow.json` are the runtime evidence
the generator used: which addresses executed, which blocks formed, and how control flowed.

---

## 2. Guard and stub machinery

### 2.1 `CfgGeneratedOverrides.Support.Guards.cs` (1,261 lines)

This file contains **no methods at all** — only `private static readonly byte?[]` arrays in
two families:

- `Signature_<offset>_<mnemonic>` — the exact raw machine-code bytes expected at a given
  address in the original `DUNEDEM.EXE` (e.g. the bytes of a `CALL` instruction the
  generator translated).
- `SpeculativeRun_<offset>` — arrays that group several signature refs per speculative run.

They are consumed by `VerifySpeculativeEntryOrFail` / `VerifySpeculativeRunOrFail` calls
inside the generated function bodies. **Why generated code needs them:** the C# overrides were
produced mechanically from one particular binary. If the binary changes — or an address
shifts, or you patch the exe — the byte signature no longer matches and the emulator throws
`FailAsUntested` *at the exact spot*, rather than running subtly wrong logic. The guards are
a tripwire that keeps "generated code matches original bytes" an enforced invariant instead
of a hope.

### 2.2 `CfgGeneratedOverrides.Support.Stubs.cs` (11.5 KB)

Misleading name: this file is the **emulator-provided DOS/BIOS environment** (table in
§1.5), plus the shared helper calls every handler uses. The genuinely "stubbed" pieces are
the ones whose behavior is delegated wholesale to host-side C# (`DosInt21Handler`,
`TimerInt8Handler`, `BiosKeyboardInt9Handler`, `DefaultIrqHandler`, the INT 10h video
callback) rather than being emulated instruction-by-instruction.

### 2.3 The common vocabulary of the generated code

| Call | Meaning |
|------|---------|
| `CheckExternalEvents(cs, offset)` | yield point: lets Spice86 check for breakpoints, loggers, etc. before executing this address |
| `VerifySpeculativeEntryOrFail` | byte-signature tripwire (§2.1) |
| `NearCall(cs, offset)` / `FarCall(cs1, off, cs2, target)` | control transfer; `FailAsUntested` if a target wasn't observed/declared |
| `Callback(...)` | invoke host C# (video, timer, DOS) |
| `InterruptCall` / `InterruptRet` / `FarReturn` / `NearRet` | interrupt and return semantics |
| `FailAsUntested("... at 017E:xxxx")` | throw — path never observed during the dump run |
| `Alu8/Alu16/Div16` | arithmetic helpers that also update CPU flags |

---

## 3. Memory map

### 3.1 The big picture

| Segment | Linear range | What it is | Generated view |
|---------|--------------|-----------|---------------|
| `0x0000` | `0x00000–0x016FF` | Interrupt vector table (`0000:0000`–`0000:03FF`) + BIOS-data-area-ish low memory. The demo writes its INT 08h vector here (§1.4) and reads linear `0x046C` (§3.3) | `Segment0000Globals` (fixed base `0x0000`) |
| `0x0170` | `0x01700–…` | `programStartSegment` — where DOS placed the program | passed into the override constructor |
| `0x017E` | `0x017E0–0x17EDF` | **main game code** (CS at dump time); 297 methods in `017E.1/2/3.cs` | `CsGlobals` (live CS base) |
| `0x0D48` | `0xD480–0x1D47F` | **data + stack segment**: DS = SS = `0x0D48` after the entry switch (§1.3); stack grows down from `0D48:47C4` | `DsGlobals` (live DS base) and `Segment0D48Globals` (fixed base `0xD480`) — two views of the same bytes |
| `0x1CFC` | `0x1CFC0–0x2CFCB` | **second code segment**: a "driver" of small helpers; the demo calls it through far pointers held in data globals (see §3.3) | `CsGlobals` when CS is switched there; 69 methods in `1CFC.1/2.cs` |
| `0x209E` | `0x209E0–0x309DF` | **third code segment**: table-driven decoder/dispatcher (25 methods in `209E.cs`) | — |
| `0x96EB` | `0x96EB0–…` | ES at dump time — a scratch/output buffer area the demo points ES at | `EsGlobals` (live ES base) |
| `0xF000` | `0xF0000–…` | "BIOS ROM" — entirely provided by Spice86 (`provided_*` handlers, §1.5) | — |
| `0xF100` | `0xF1000–…` | EMS: INT 67h handler at `F100:0000` | — |

`spice86dumpMemoryDump.bin` (1,114,095 bytes ≈ 1.06 MiB) is the flattened memory image the
`*Globals` classes mirror.

Note the deliberate duplication: `DsGlobals` resolves addresses against the *live* DS
register, while `Segment0D48Globals` uses the *fixed* linear base `0xD480`. They see the
same bytes when DS = `0x0D48`; the fixed view is what the generator used for addresses that
are only valid after the demo's entry switch. Similarly, `CsGlobals` (live CS) happens to
address words inside the code segment itself, because the demo reads/writes some of its own
code-segment data (e.g. `CsGlobals.ByteB2A1`, the timer wait-loop counter in §1.4;
`CsGlobals.WordB29F`; `CsGlobals.Word0079`, the saved old DS).

### 3.2 The five Globals classes

| Class | Base | Members | Notes |
|-------|------|---------|-------|
| `CsGlobals` | live CS register | ~150 words/bytes, `Word006D` … `WordB94B` | addresses both code and code-segment data |
| `DsGlobals` | live DS register | ~200 properties (`Word0000`, `Byte0002`, …) | the demo's main state block |
| `EsGlobals` | live ES register | only 5: `Word0063`, `Byte01B3`, `Word33E9`, `Word5E53`, `Word6033` | ES = `0x96EB` at dump time |
| `Segment0000Globals` | fixed `0x0000` | 2: `Word0020`, `Word046C` | IVT slot + one BDA-ish word |
| `Segment0D48Globals` | fixed `0xD480` | 10: `Word00CF`, `Byte00D3`, `Word143E`, `Word3EBF`, `Word51E4`, `Byte51E6`, `Byte53BA`, `Byte54BA`, `Word54BF`, `Word54C1` | the "late" animation/delay cluster (§3.3) |

### 3.3 Dictionary of important globals (grouped by subsystem)

Usage counts below were measured by grepping `DsGlobals.<Name>` across all override files
(`7E.x` = `017E`, `9E` = `209E`, `FC` = `1CFC`).

**Boot / environment**

| Global | Address (linear) | Type | Writers → Readers | Best guess |
|--------|------------------|------|-------------------|------------|
| `CsGlobals.Word0079` | `017E:0079` | word | entry function (§1.3) → restore path | saved original DS (PSP segment) |
| `Segment0000Globals.Word0020` | `0000:0020` | word | `unknown_017E_B229` (017E.3.cs ~432) | INT 08h vector offset — game's timer hook (§1.4) |
| `Segment0000Globals.Word046C` | `0000:046C` | word | read at `unknown_017E_0F51` (017E.1.cs ~1327): copied into `Word5E43/5E45/5E47` when `Byte3EBF & 0x60 == 0` | a low-memory/BDA-style parameter (size or table pointer); meaning open (§4) |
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
017E.3.cs lines 1225–1246; several also exist under different names in `DsGlobals` because
DS = 0x0D48 makes the two views overlap)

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

**1CFC far-pointer dispatch** — the demo stores segment:offset pairs of `1CFC` entry points
in data globals and calls them; the generated code validates them before every far call:

| Pointer pair | Checked target | Call site |
|--------------|----------------|-----------|
| `Word4474:Word4476` | `1CFC:0154` | `017E:B1FB` (017E.3.cs ~404) |
| `Word4488:Word448A` | `1CFC:0163` | main loop `unknown_017E_0749` |
| `Word449C:Word449E` | `1CFC:0172` | `017E:0F4C` (017E.1.cs ~1304) |
| `Word44AA:Word44A8` | `1CFC:017B` | main loop `unknown_017E_0749` |

Segment `0x1CFC` is therefore a **driver/callback segment**: its first ~0x80 bytes
(offsets `0x0100–0x017B`) are a row of 3-byte-spaced entry points
(`unknown_1CFC_0100`, `_0103`, `_0106`, … — see `CfgGeneratedOverrides.1CFC.1.cs` from
line 25) that the game reaches by pointer, exactly like a device-driver jump table; behind
them sit the real implementations (e.g. `_0103` sets `CX=0xFA00, BP=0` and far-returns —
an error/constant stub; `_0106` is a real block-copy routine with a `while (CX != 0)` loop).

**ES scratch area** (`EsGlobals`, base = live ES = `0x96EB` at dump time)

| Member | Best guess |
|--------|------------|
| `Word0063`, `Byte01B3` | flags near the ES base |
| `Word33E9`, `Word5E53`, `Word6033` | the same low offsets `33E9`/`5E53`/`6033` also appear as `DsGlobals`-style names elsewhere — the demo reuses one big scratch buffer with a stable internal layout |

### 3.4 `manifest.json` schema (structure only)

```
{ "methods":    [ 410 × { name, entries: [{segment, offset}], parameters, outputs, sites } ],
  "addressMap": [ 8685 × { address: "017E:0000", file, method, firstLine, lastLine } ] }
```

- `methods`: one record per generated function. `entries` lists every address that can
  enter it (multi-entry functions are the norm — several entry offsets share one body).
  `parameters`/`outputs`/`sites` are almost always empty in this dump.
- `addressMap`: maps every dumped address range back to the C# file/lines implementing it
  — this is the index used to jump from `spice86dumpListing.asm` to generated source.
- Method distribution: 297 in `017E`, 69 in `1CFC`, 25 in `209E`, plus 18 `provided_*`
  handlers, 1 `interrupt_handler_0x1C`, 1 `entry_017E_0000_017E0`, 1 `"F000"`.

---

## 4. Data assets

- On disk (`dunedemo\`): the demo unpacks a family of compressed archives at startup —
  `.SQZ` files hold sprite/cursor art per character and feature
  (`CHAN`, `CHANKISS`, `KYNE`, `PAUL`, `LETO`, `JESS`, `FEYD`, `STARS`, `SHAI`, `SKY`,
  `STIL`, `SUNRS`, …), `.DAT` files hold text/table data (`CONDIT.DAT`, `DIALOGUE.DAT`,
  `PHRASES.DAT` — the biggest at 46 KB), `.SAL` (`.SAL` = palette/scenario, `PALACE.SQZ`,
  `SIET.SAL`), `.HIF` (`.HIF` = icon/audio bank: `ICONES.HIF`, `SIET0.HIF`), and `.BIN`
  tables (`TABLAT.BIN`, `VER.BIN`). `INSTALL.EXE` is the installer, not part of the demo.
- In memory: decompressed tiles/strings land in the emulator's RAM image
  (`spice86dumpMemoryDump.bin`), which is what the `*Globals` views address. The
  ES-based area at `0x96EB0` and the ES table triple built by `209E_02FC` (offsets
  `0x01BE/0x01D0/0x01F4`) are working buffers, not persistent assets. The `1CFC` segment's
  block-copy routine (`unknown_1CFC_0106`) is one of the mechanisms that moves archive
  data around.
- The disassembly listing `spice86dumpListing.asm` (225 KB) and Ghidra import
  `spice86dumpGhidraSymbols.txt` (48 KB) cover the whole image and are the fastest way to
  find string literals and tables; `docs\re\017E-part2.md` / `017E-part3.md` and
  `_namemap-017E-part2.csv` in this folder track the ongoing naming effort for `017E`.

---

## 5. Open questions

1. **`programStartSegment` exact value** — inferred as `0x0170` from `cs1 = 0x017E`; worth
   confirming against the loader/dump.
2. **Why `unknown_017E_B229` writes `[0000:0020]` twice** (first `0xB285`, then `0xB8DF`)
   — a vector swap after confirming the tick fires, or an emulation quirk? Both targets are
   mapped in `HardwareInterruptFunction`, so both execute.
3. **What `Segment0000Globals.Word046C` (linear `0x46C`) is** — read once and copied into
   `Word5E43/5E45/5E47`; in a real PC `0x400–0x4FF` is the BIOS data area, but here segment
   0 is whatever Spice86 emulates. Need to see who fills it.
4. **ES = `0x96EB`** — heap buffer, decompression workspace, or video-adjacent? The five
   `EsGlobals` members suggest a structured scratch area.
5. **`1CFC` entry table semantics** — the pointers stored in `Word4474/4488/449C/44AA`
   target entries `0154/0163/0172/017B`; whether the game ever computes an entry by
   *arithmetic* (index × 3) versus fixed pointers is unverified.
6. **The `209E` `Word0112` cluster** — the parent task calls it the "209E scan code" table;
   the exact record format (the three 9-entry ES tables) needs a pass over `209E_02FC`.
7. **`DsGlobals.Word47C8`** sits 4 bytes above the initial `SP` (`0x47C4`) — is it truly
   global state, or stack usage the generator mis-attributed?
8. **Unused-in-override members** — several `Segment0D48Globals` members (`Word51E4`,
   `Word54C1`, `Byte00D3`) have zero direct `DsGlobals`-style hits; they're likely reached
   through computed offsets, which the generator can't statically name.