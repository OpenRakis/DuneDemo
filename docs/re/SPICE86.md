# Spice86 Support Infrastructure for DUNEDEM.EXE

The emulator-side machinery that runs the demo: how Spice86 loads it, how the generated
C# overrides are wired, and what the guard/stub files are. The demo program itself is
documented in [INFRASTRUCTURE.md](INFRASTRUCTURE.md); this file is only about the
emulation plumbing.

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

## 1. Loading and wiring

### 1.1 From the batch file to the emulator

`dunedemo\DUNE.BAT` runs `dunedem FRA VGA ADL EMS 386` (what the switches mean to the
demo itself: INFRASTRUCTURE.md §1–2). Spice86 loads `DUNEDEM.EXE` (66,404 bytes) the way
DOS would: PSP first, then the program. The generated overrides are wired in through
`CfgGeneratedOverrideSupplier.cs`, which implements
`IOverrideSupplier.GenerateFunctionInformations` and constructs `CfgGeneratedOverrides`
(see its constructor signature: it receives `programStartSegment` — the segment the OS
placed the program's first code segment at).

### 1.2 The segment constants (`CfgGeneratedOverrides.Support.Wiring.cs`)

The `CfgGeneratedOverrides` constructor (line ~436) pins down the five segments the demo
uses (lines 437–442):

| Constant  | Value   | Role |
|-----------|---------|------|
| `programStartSegment` | `0x0170` (inferred) | where DOS/DOS-box placed the loaded program; `cs1 = programStartSegment + 0x000E` |
| `cs1` | `0x017E` | **main game code** — 297 generated methods across `CfgGeneratedOverrides.017E.1/2/3.cs`; CS at dump time |
| `cs2` | `0x1CFC` | **second code segment** — 69 methods in `CfgGeneratedOverrides.1CFC.1/2.cs`; called via far pointers stored in data globals |
| `cs3` | `0x209E` | **third code segment** — 25 methods in `CfgGeneratedOverrides.209E.cs`; table-driven decoder/dispatcher |
| `biosSegment` | `0xF000` | the "BIOS ROM" region — *provided by Spice86 itself*, not by the demo (see §2) |
| `cs4` | `0xF100` | EMS page — hosts the INT 67h EMS handler at `F100:0000` |

Immediately after (lines 443–448) the constructor instantiates the five `*Globals` views
over emulated memory (see §4).

### 1.3 Indirect-call landings (`DefineCallLandings`)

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

### 1.4 The rest of the wiring file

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

## 2. How Spice86 models the DOS environment (the "provided" handlers)

There is no real BIOS here. The `F000` segment and the device services are **C# callbacks
inside the emulator**, generated as `provided_*` members of
`CfgGeneratedOverrides.Support.Stubs.cs` (despite the filename, this is where the
environment lives):

| Interrupt | Vector slot | Provided handler | What it does |
|-----------|-------------|------------------|--------------|
| INT 10h (video) | `F000:0000` | `provided_interrupt_handler_10` | `Callback(INT10)` into Spice86's VGA emulation, then `InterruptRet` |
| INT 1Ch (tick) | `F000:0005` | `provided_interrupt_handler_1C` | near-empty; the *game's* INT 1Ch is separate (INFRASTRUCTURE.md §2.4) |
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
(see §3), and terminal `Callback`/`FarCall`/`InterruptRet` calls.

---

## 3. Guard and stub machinery

### 3.1 `CfgGeneratedOverrides.Support.Guards.cs` (1,261 lines)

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

### 3.2 `CfgGeneratedOverrides.Support.Stubs.cs` (11.5 KB)

Misleading name: this file is the **emulator-provided DOS/BIOS environment** (table in
§2), plus the shared helper calls every handler uses. The genuinely "stubbed" pieces are
the ones whose behavior is delegated wholesale to host-side C# (`DosInt21Handler`,
`TimerInt8Handler`, `BiosKeyboardInt9Handler`, `DefaultIrqHandler`, the INT 10h video
callback) rather than being emulated instruction-by-instruction.

### 3.3 The common vocabulary of the generated code

| Call | Meaning |
|------|---------|
| `CheckExternalEvents(cs, offset)` | yield point: lets Spice86 check for breakpoints, loggers, etc. before executing this address |
| `VerifySpeculativeEntryOrFail` | byte-signature tripwire (§3.1) |
| `NearCall(cs, offset)` / `FarCall(cs1, off, cs2, target)` | control transfer; `FailAsUntested` if a target wasn't observed/declared |
| `Callback(...)` | invoke host C# (video, timer, DOS) |
| `InterruptCall` / `InterruptRet` / `FarReturn` / `NearRet` | interrupt and return semantics |
| `FailAsUntested("... at 017E:xxxx")` | throw — path never observed during the dump run |
| `Alu8/Alu16/Div16` | arithmetic helpers that also update CPU flags |

---

## 4. The generated globals views

Note the deliberate duplication: `DsGlobals` resolves addresses against the *live* DS
register, while `Segment0D48Globals` uses the *fixed* linear base `0xD480`. They see the
same bytes when DS = `0x0D48`; the fixed view is what the generator used for addresses
that are only valid after the demo's entry switch (INFRASTRUCTURE.md §2.1). Similarly,
`CsGlobals` (live CS) happens to address words inside the code segment itself, because
the demo reads/writes some of its own code-segment data (e.g. `CsGlobals.ByteB2A1`, the
timer wait-loop counter; `CsGlobals.WordB29F`; `CsGlobals.Word0079`, the saved old DS).

| Class | Base | Members | Notes |
|-------|------|---------|-------|
| `CsGlobals` | live CS register | ~150 words/bytes, `Word006D` … `WordB94B` | addresses both code and code-segment data |
| `DsGlobals` | live DS register | ~200 properties (`Word0000`, `Byte0002`, …) | the demo's main state block |
| `EsGlobals` | live ES register | only 5: `Word0063`, `Byte01B3`, `Word33E9`, `Word5E53`, `Word6033` | ES = `0x96EB` at dump time |
| `Segment0000Globals` | fixed `0x0000` | 2: `Word0020`, `Word046C` | IVT slot + one BDA-ish word |
| `Segment0D48Globals` | fixed `0xD480` | 10: `Word00CF`, `Byte00D3`, `Word143E`, `Word3EBF`, `Word51E4`, `Byte51E6`, `Byte53BA`, `Byte54BA`, `Word54BF`, `Word54C1` | the "late" animation/delay cluster |

`spice86dumpMemoryDump.bin` (1,114,095 bytes ≈ 1.06 MiB) is the flattened memory image
the `*Globals` classes mirror.

---

## 5. `manifest.json` schema (structure only)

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

## 6. Open questions (tooling)

1. **`programStartSegment` exact value** — inferred as `0x0170` from `cs1 = 0x017E`; worth
   confirming against the loader/dump.
2. **Unused-in-override members** — several `Segment0D48Globals` members (`Word51E4`,
   `Word54C1`, `Byte00D3`) have zero direct `DsGlobals`-style hits; they're likely reached
   through computed offsets, which the generator can't statically name.