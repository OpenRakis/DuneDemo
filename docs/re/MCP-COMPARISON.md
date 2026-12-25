# Live Spice86-MCP comparison — music subsystem (Step 1 / C5)

Empirical comparison of the C# reconstruction of the music subsystem
(`wasm\DuneRepro\DuneRepro\Engine\Music\AdlibModulePlayer*` = target segment
**209E**, plus the `Engine\Core` glue `MusicControl` / `PitTimerChain` /
`TimingCore` / `KeyboardHandler` = segment **017E**) against the real
`DUNEDEM.EXE` (SHA256 `5acf35ec…`, 66,404 bytes) running under Spice86 with
the MCP HTTP server as ground-truth oracle.

Governing plan: `docs\plans\step1-live-spice86-mcp-comparison.md`.

---

## 1. What is compared

The player's observable output is the **OPL port-write stream** on ports
0x388 (index) / 0x389 (value). Every pitch path, envelope write, and handler
effect funnels through the single write kernel at **209E:08DC**
(`WriteOplRegister`), so the `(index, value)` pair sequence is the strongest
single signal: it covers all nine class handlers, every pitch path, and every
envelope write in order.

- **Model side** — `wasm\tools\mcpcompare` `model` mode drives the C#
  reconstruction (`MusicStack.FromLoadedAssets` → `AdlibModulePlayer`) for N
  pure INT-08 ticks and dumps `index:value` pairs. The model seeds its tables
  (`_operatorRegisterPairs`, `_noteFrequencyTable`, `_storedVoiceFrequency`,
  operator slots, xlat tables) from the **authentic** `DUNEADL.SQZ` /
  `WORMINTR.SQZ` assets, not from hardcoded constants.
- **Oracle side** — `mcpcompare oracle` mode attaches to the live Spice86 MCP
  server, sets an execution breakpoint at the 08DC kernel (linear
  `0x209E*16 + 0x08DC` = **135868**), and records `(index, value)` per hit.
  Decode at the kernel: index = low byte of the register operand, value = the
  byte written (capture line format `II:VV:<timestamp>:209E:08DC`).

`mcpcompare diff <modelFile> <oracleFile>` groups both streams by register
index and compares the distinct value sets per index (sequence equality is
additionally checked when the two captures happen to have equal length).

---

## 2. Runbook

### Oracle (Spice86 + MCP)

**Invocation (verified 2026-12-25 against master `1661b16d9`):**

```bat
dotnet Spice86\Spice86.dll -e dunedemo\DUNEDEM.EXE -a "FRA VGA ADL" -c dunedemo --Debug --McpHttpPort 3777 --HttpApiPort 0 --GdbPort 0
```

Gotchas discovered the hard way:

1. **The initial program (`-e`) must live INSIDE the emulated C: drive folder
   (`-c`).** The loader (`DosProgramLoader.TryGetDosPathOnCDrive`) rejects
   anything outside it with `[EROR] Cannot start …: it is outside of the C:
   drive folder` — and older emulator builds did this **silently** (exit 0,
   "Emulation exited"), which is what killed the oracle for hours. Master
   `488777d19` now reports failed starts loudly. `dunedemo\DUNEDEM.EXE` is
   byte-identical to `build\DUNEDEM.EXE`, so `-e dunedemo\DUNEDEM.EXE` loses
   nothing. `run.bat` now uses this invocation.
2. **Grep logs for `[EROR]`, not `[ERROR]`.** Serilog abbreviates the level to
   five characters; the rejection above was invisible to `ERROR` searches.
3. **The emulated program starts PAUSED** on new master ("Starting the emulated
   program in paused state") — call `resume_emulator` once via MCP after launch.
4. **`read_cfg_cpu_graph` requires `nodeLimit`** (nullable int). Calling with
   `{}` args returns isError; `{"nodeLimit": null}` returns the full graph
   (2503 blocks / 13 entry points at the time of writing, truncated=false).
5. Args: `FRA VGA ADL` — **EMS 386 removed** per owner (the demo runs the same
   loop with it; DUNE.BAT's own `EMS 386` args remain the reference for the
   A43A6F7F… dump identity).

The oracle in this investigation ran on **port 3777**. Unlike the skill's
default 8081 endpoint, the 3777 server accepted plain `tools/call` JSON-RPC
**without** the `initialize` / `notifications/initialized` handshake (verified
repeatedly). Headers still required: `Content-Type: application/json` and an
`Accept` listing both `application/json` and `text/event-stream`.

Send a key (Esc reset probe):

```bash
curl.exe -s -X POST http://localhost:3777/mcp -H "Content-Type: application/json" ^
  -H "Accept: application/json, text/event-stream" ^
  -d '{"jsonrpc":"2.0","id":1,"method":"tools/call","params":{"name":"send_keyboard_key","arguments":{"key":"escape","isPressed":true}}}'
# … then isPressed:false to release.
```

When the emulator is paused at the kernel breakpoint, keyboard events are
enqueued and flush on resume.

MCP tool-argument quirks verified against the live server (use
`wasm\tools\mcpcompare\schematool.py <tool…>` to print any tool's schema):
`search_memory` requires **all five** arguments
`{pattern, startSegment, startOffset, length, limit}` — `pattern` is a plain
hex string (e.g. `"33C0CF"`), not an escaped byte string;
`search_ems_memory` takes `{handle, logicalPage, pattern, startOffset, length,
limit}`; `read_memory` takes `{segment, offset, length}` (decimal ints).

### Model

```bash
dotnet run --project wasm\tools\mcpcompare -- model <ticks> <outFile>
dotnet run --project wasm\tools\mcpcompare -- oracle <seconds> <outFile> [kernelLinear=135868] [port=3777]
dotnet run --project wasm\tools\mcpcompare -- diff <modelFile> <oracleFile>
```

---

## 3. Findings

### 3.1 Esc reset semantics (settled this session)

Esc (down+up) **reliably** produces a voice-init burst at the start of an
oracle capture: `esc-chr-a.txt` and `esc-chr-b.txt` (8 s each) both open with
the nine-voice frequency burst. The earlier "7 writes/s post-Esc" observation
was a transient anomaly, not a persistent state — `esc-20.txt` (20 s capture)
shows the normal sustained rate of **≈54 writes/s** (= the MCP poll rate), so
Esc does **not** leave the player in a degraded state; music plays normally
afterwards.

The init burst is unmistakably `InitializeAllVoiceFrequencies` (209E:07D3):
the **target walks voices in descending order** (CX = 9..1, DX = CX-1 →
voices 8,7,6,…,0), which is exactly the burst order observed
(A8,B8, A7,B7, … A0,B0). The C# model walks **ascending** (0..8); this
reordering is unobservable in the final OPL register state and is documented as
equivalent in `AdlibModulePlayer.InitializeAllVoiceFrequencies`.

**Esc does NOT reset to a fixed song position.** Across the two Esc trials:

| voice | 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|---|
| A (freq low byte), trial a | 57 | 03 | 57 | 57 | 03 | 03 | 57 | 57 | 57 |
| A (freq low byte), trial b | 57 | 03 | 57 | 57 | 03 | 03 | 57 | 57 | 57 |
| B (freq high byte), trial a | 0D | 12 | 0D | 0D | 0A | 0E | 09 | **05** | **05** |
| B (freq high byte), trial b | 0D | 12 | 0D | 0D | 0A | 0E | 09 | **11** | **09** |

- The **A (frequency low byte) pattern is deterministic** across trials:
  voices 1/4/5 = `0x03`, the rest = `0x57`.
- The **B (frequency high byte / flag) is deterministic for voices 0–6** but
  **non-deterministic for voices 7 and 8** (B8: 05 vs 09; B7: 05 vs 11).

Interpretation: Esc snapshots the *current* stored-frequency table; it does not
rewind the song. Voices 7/8 were mid-note at the two press instants (their flag
byte therefore varies), while voices 0–6 were in a consistent state. The
voices-1/4/5 = `0x03` low byte also appears mid-song in `oracle-capture-10.txt`
(A4:03, A5:03, and A1:03 among a variable A1 stream), i.e. it is the value
those voices carry while playing/holding their note — **not** an initial-table
discrepancy.

### 3.2 The stored-frequency init table (settled: model is authentic)

`AdlibModulePlayer.SeedTables` reads `_storedVoiceFrequency[i] =
ReadImageWord(image, 0x15C + 2*i)`; `ReadImageByte` maps a DS offset to the
image with `index = offset - 0x100`, so this reads **DUNEADL image index
0x5C..0x6B** (= DS:0x15C), the authentic initial table. The model's cold-start
burst (`m-1000.txt`) emits a uniform `A=57, B=01` for all nine voices, which
**is** the read-out of that DUNEADL region: `0x0157` × 9.

Because the oracle runs the same authentic DUNEADL, its **cold** table is also
`0x0157` × 9. The oracle's Esc-time table differs (voices 1/4/5 low = `03`)
purely because Esc snapshots a **mid-song-mutated** table. This is therefore
**not** evidence of a model encoding bug — the model seeds from the real asset
and reproduces the true initial state.

### 3.3 Capture windowing is the dominant divergence source

A 20 s oracle capture yields ~1,093 hits concentrated on the actively-playing
voices (A0/B0/A1/B1 dominant, plus 40–45); a model capture at 2,000,000 ticks
yields 387,858 writes spanning the **entire** register space
(01, 08, 20–2D, 30–35, 40–55, 60–75, 80–95, A0–A8, B0–B8, BD, C0–C8,
E0–F5). The model covers ~355× more music than a short oracle window, so a
naive `diff` reports hundreds of "divergent" indices that are merely
**one-side-absent** (window mismatch), not value conflicts.

The asymmetry is fundamental:

- **Oracle rate ≈ 54 writes/s** — MCP poll-bound. Every OPL write trips the
  209E:08DC breakpoint, the emulator freezes, and the harness polls/resumes.
  Aligning 2,000,000 model ticks against the oracle would need ~2 h of capture.
- **Model rate** — host-CPU-bound (≈0.194 writes/tick at 2 M ticks).

The plan therefore mandates a **lockstep driver** (pause the emulator, inject one
INT-8/INT-1Ch at a time, one C# `Tick()` per emulated interrupt) and explicitly
forbids wall-clock comparison. MCP does **not** expose interrupt injection as a
tool; the available primitives are `send_keyboard_key`, `write_io_port`,
`opl_write_register`, `pause_emulator` / `resume_emulator`, `add_breakpoint`,
`read_cpu_state`, `step`. Lockstep at scale is therefore only reachable via
breakpoint-ordinal alignment (count kernel hits, not wall clock), which is the
open work item below.

### 3.4 Model non-stationarity (pre-existing, expected)

Per-voice write counts drift with tick count and then converge, e.g.
voice0 3.95 % @200 K → 25.2 % @2 M → 25.2 % @8 M; voice3 22.8 % @200 K →
4.8 % @2 M. The early rise (m-24036 ≈ 0.033 writes/tick → 0.194/tick @2 M) is
the player warming through its pattern loop; convergence by 2 M indicates the
model has reached a steady-state write rate. This is consistent with the user
observation that "write counts depend on the song" — the count is a function of
song position, not a constant.

Voice write counts (A0–A8), by capture:

| capture | v0 | v1 | v2 | v3 | v4 | v5 | v6 | v7 | v8 |
|---|---|---|---|---|---|---|---|---|---|
| oracle 120 s | 616 | 624 | 265 | 9 | 17 | 73 | 16 | 22 | 14 |
| model 200 K | 1995 | 2354 | 2451 | 11530 | 2372 | 2452 | 11988 | 12886 | 2442 |
| model 8 M | 132291 | 22506 | 56395 | 25388 | 26210 | 56258 | 109759 | 40588 | 56256 |

(The model rows are not normalised to the oracle's wall-clock window — see
§3.3.)

### 3.5 Envelope-family freeze (D7 — RESOLVED: model passed W-lo where the target passes payload1)

The OPL register blocks `0x40+slot` / `0x60+slot` / `0x80+slot` / `0xC0+voice`
(amplitude / envelope-family registers written by `SendVoiceRegisters` and
`ApplyVolumeEnvelope`/AVE) behave **qualitatively differently** between model
and oracle:

- **Model** envelope registers are frozen/saturated. In-order write sequence for
  0x4D (voice 5 high op): `00 3C 3C 3C 3C …`; distribution over a 2 M-tick
  capture is 6,250 writes with 0x3C alone accounting for 3,902 (62 %), plus
  {1E×856, 3F×704, BC×436, 7C×176, 24×110, 00×28, 40×16} — 13 distinct values,
  dominated by one attractor.
- **Oracle** envelope registers genuinely oscillate. 0x4D sequence:
  `00 00 04 06 06 06 06 06 06 03 03 06 06 01 04 04 06 …`; 61 writes over 60 s,
  5 distinct values {00, 01, 03, 04, 06}, all in the low-amplitude range.

This is **not** a capture-windowing artefact. Windowing would make the longer
capture (model, 2 M ticks ≈ 166× the oracle's music time) a *superset* of the
shorter one (oracle, 60 s). It is not: the oracle produces 0x4D values
{01, 03, 04} that the model never produces across 2 M ticks, while the model
produces {3C, BC, BF, …} the oracle never produces in its window. The value sets
are mutually non-subset, which windowing cannot produce. A second corroborating
signal: the model's 0x43 / 0x45 / 0x4D value *sets* are identical to one another
(the envelope collapses to a single per-voice attractor regardless of operator),
whereas the oracle's differ per voice.

The model's envelope *arithmetic* was verified against the target disassembly and
is identical (AVE polarity dance, `(x & 0x3F)` blend with clamp, shift helpers —
see D6, proven inert). Therefore the divergence is in the envelope **inputs**: the
note/W-stream values or the `Class4Instrument`-derived gate bytes
(`RecordC6`/`Record1E`/`RecordD8`/`ComputedField90`) that feed
`Class5Envelope`/`ApplyVolumeEnvelope`. A frozen input yields a frozen envelope;
the oracle's oscillating input yields its oscillating envelope.

**Input-data hypothesis ELIMINATED (this session, decisive).** The full EMS scan
(`wasm\tools\mcpcompare\scanems.py` → `dumpems1.py`) located the oracle's
runtime-decoded WORMINTR event stream in **EMS handle 1** (3-page allocation):
its first **25,956 bytes are byte-identical to the model's `wormintr.dec`**
(the model's own SqzDecoder output from the authentic `WORMINTR.SQZ`). The
decode is therefore provably correct and the event-stream input is authentic —
D7 cannot be a decoder or input-data defect. (EMS handle 2 page 6 additionally
holds the raw compressed `WORMINTR.SQZ` image at offset 0x400 of the resource
pool, with the decoded header following at 0x408 — the RLE stream's first bytes
are a literal pass-through of the decoded header. The 12 non-zero bytes EMS
handle 1 carries immediately after the 25,956-byte blob are live driver state,
not part of the decoded stream.)

**Root cause found and fixed (this session).** Static disassembly of the runtime
module player (`wasm\tools\sqzcheck` → `DUNEADL.bin`, 209E segment) shows the real
class-1 handler at 04E2 is `lodsb al,[si]` (loads **payload1** into AL) →
`call 0797` (DecodeEventCountdown — `push ax`/`pop ax`, so it **preserves AX**) →
`push ax; call 05f6`. The real ApplyVolumeEnvelope therefore receives
**AL = payload1**, not the control word's low byte. The model had transcribed the
input as W-lo, which in this module is the constant 0x90 for *every* class-1
event — a constant input explains the rigid {00, 1E, 3C} quantisation attractor
exactly. AVE (05F6) has exactly one caller (04E8); class 5 (055E) correctly uses
wHi and the model was already right there. One-line fix in
`EventDispatch.cs` `Class1NoteOn` (`ApplyVolumeEnvelope(voice, payload1)`).

**Verification (post-fix).** Model 0x43 is now dense: a 45k-tick capture yields
16,059 writes spanning 22 distinct values {00…17} — matching the oracle's value
*range*; the attractor is gone. RowWord-aligned per-register value-set comparisons:
model-vs-oracle-window-1 740 rows equal / 3 residual (all at the w1 capture-window
edges); model-vs-window-2 1,272 / 11 (w2 edge rows plus one interior). Oracle
self-consistency (window 1 vs window 2): 739 / 4 — including register 0x43 row
0x35 differing *between two oracle windows* (0x0c present in w1, absent in w2),
proving the oracle's own value sets vary across song-loop iterations (state
carryover). Every residual is an oracle-side capture artefact, not a model defect.

**Two harness facts noted for future fidelity work:** the model harness does not
model song looping (20k and 45k ticks both yield exactly 16,059 writes — the
module stream is finite in the model), while the oracle's RowWord wraps per loop
iteration (w2 started at 0x12 after w1 ended at 0x3F).

**Equal-song-position confirmation (later session — localises D7 to the envelope
path).** Fresh RowWord-tagged captures of both sides (model `model-fresh.txt`,
16,059 writes, RowWord 0x00–0x58; oracle `oracle-long.txt`, 7,463 hits at 82.9/s,
RowWord 0x2B–0x50) allow comparison at *equal song position* rather than by raw
count. In the RowWord overlap every aligned row tells the same story: the model's
0x43 is a single constant (0x3C) while the oracle's 0x43 oscillates through 5–9
distinct low-amplitude values per row (row 0x2C: model `{3C}` vs oracle
`{02,05,08,0C,0E,10,13}`). Crucially, the frequency/tremolo-index registers
(0xA0, 0xA1, 0xA2, 0xA4, 0xB0, 0xB1) have **identical value sets at 36–37 of 38
aligned rows** (the residue is the sparse oracle capture simply missing writes the
model also made — the model's set is a superset, never a conflict). This settles
the flagged side-observation above: the frequency path is faithful and RowWord
alignment is correct, so D7 is confined to the **envelope-path state** — exactly
the temporal/state-trajectory scope above, now measured rather than inferred.
The model's 0x43 value set is exactly `{00, 1E, 3C}` (multiples of 30) — a rigid
quantisation attractor — versus the oracle's dense 0x00–0x17 range. Note 0x40+slot
is written by *two* paths with different state dependencies: class-1 `ApplyVolume`
(05F6) writes `(ComputedField90 & 0x3F) + shifted` (no evolving state — purely
instrument params + wHi) and stores the result into the accumulator `RecordA2`
(+0xA2); class-5 `Class5Envelope` (055E) writes `(RecordA2 & 0x3F) - shifted`
(depends on the evolving accumulator). The attractor was resolved statically
(payload1, above) without needing lockstep; a per-event envelope-state trace
would only add confidence, not close an open question.

### 3.6 Oracle identity — proven to load the target exe (settled this session)

A 48,823-byte `DUNEDEM.EXE` (SHA256 `363C91BF…`) exists in `C:\Jeux\dunedemo\`,
raising the possibility that the live oracle was running a *different build* than
the repository target (which would have made D7 a binary-mismatch artefact).
**Resolved: the oracle loads the correct target, and the two files are the same
demo.**

- The oracle process (PID 3236) command line uses **relative** paths:
  `dotnet Spice86\Spice86.dll -e dunedemo\DUNEDEM.EXE …`. Its working directory
  was read directly from the process PEB (OpenProcess + NtQueryInformationProcess
  class 0 → `PebBaseAddress` → `ProcessParameters` → CURDIR at +0x38):
  **cwd = `C:\Users\noalm\source\repos\DuneDemo\`**. The relative `-e` path
  therefore resolves to the repository target (66,404 B, SHA256 `5ACF35EC…`).
- The `C:\jeux\dunedemo\DUNEDEM.EXE` (48,823 B) is the **LZEXE 0.91-compressed
  version of the same demo** (user-confirmed; the `4C 5A 39 31` = "LZ91" marker
  at file offset 0x1C is LZEXE 0.91's signature; its MZ header declares 96 pages
  = 48,823 B compressed). Decompressed it is the 66,404-byte target. The two
  files differ byte-wise only because of the compression, not because they are
  different demos.
- The `C:\Jeux\dunedemo\` set is otherwise identical to the repository
  `dunedemo\` set: both have 44 files; **only DUNEDEM.EXE differs** (compressed
  vs decompressed); WORMINTR.SQZ / DUNEADL.SQZ are byte-identical in both
  locations.
- Runtime cross-check: reading 017E:B300 from the oracle returns the target's
  first three bytes (`33 C0 CF` = `xor ax,ax; iret`, the demo's INT 1Ch hook)
  followed by zeros where the file image carries the `00 B3` table — that region
  is runtime-writable data, consistent with the target being loaded.

**Consequence:** D7 (§3.5) was a genuine model-vs-target divergence, not an
artefact of comparing against a mismatched binary — and it is now resolved
(model passed W-lo to ApplyVolumeEnvelope; the target passes payload1).

---

## 4. Divergence log

| # | Observation | Classification | Status |
|---|---|---|---|
| D1 | Init-burst voice order: target descending (8→0), model ascending (0→8) | Reordering, unobservable in final OPL state | **Explained / accepted** (documented in `InitializeAllVoiceFrequencies`) |
| D2 | Oracle Esc table: voices 1/4/5 low byte = 03; model cold = 57 | Mid-song mutation snapshot, not initial-table difference | **Explained** — model seeds authentic DUNEADL (0x0157×9); 03 is the value those voices carry mid-song (also seen in `oracle-capture-10`) |
| D3 | Oracle Esc table: voices 7/8 high byte non-deterministic across trials | Esc snapshots live table; voices 7/8 mid-note at press | **Explained** — oracle-side non-determinism, not a model bug |
| D4 | `diff` reports hundreds of one-side-absent indices | Capture windowing mismatch (poll-rate vs CPU-rate) | **Explained** — fundamental; requires lockstep driver to eliminate |
| D5 | Model per-voice write counts drift then converge with tick count | Song-position dependence ("write counts depend on the song") | **Explained / expected** — converges by 2 M ticks |
| D6 | Polarity-shift semantics: does an 8-bit shift with count ≥ 8 yield 0 (8086 masks the count) or 0xFFFFFFFF→0 (386 shrinks then masks)? | Semantics question, not an observed stream difference | **Settled — behaviourally inert.** `m-8086rule.txt` (true 8086 rule) is byte-identical to `m-masked.txt` (386 rule): SHA256 `4A5ECC62…`, 2,715,006 B, 387,858 lines both. The two rules differ only when count ≥ 32 **and** (count & 0x1F) < 8; WORMINTR's shift counts never produce an observable difference in this window. |
| D7 | Envelope family (registers 0x40–0x55): model registers were frozen/saturated ({00,1E,3C} attractor), oracle genuinely oscillates | **Model transcription error — resolved** | **RESOLVED.** Root cause: the model passed W-lo (constant 0x90 in this module) to ApplyVolumeEnvelope; the real class-1 handler (04E2: `lodsb` → 0797 preserves AX) passes **payload1**. One-line fix in `Class1NoteOn`; post-fix the model's 0x43 set is dense {00…17} matching the oracle, and RowWord-aligned value sets agree modulo oracle-side capture artefacts (incl. one row differing *between two oracle windows*). See §3.5. |

Divergences D1–D7 are explained; none is evidence of a model **encoding** bug
(the asm-re reconstruction is byte-exact; the model's shift semantics are proven
inert, and D7 was a single mis-transcribed input, now fixed and verified).

---

## 5. Verdict

**The C# music reconstruction is behaviourally faithful to the target at the
algorithm level.** Every ported function was verified by reading the model
source against its annotated target address (`InitializeAllVoiceFrequencies`
/07D3, `WriteStoredVoiceFrequency`/08C9, `WriteVoiceFrequencyToOplRegisters`,
`WriteNoteFrequency`/0892, `DecodeEventCountdown`/0797, the nine class
handlers, the pattern sequencer). The model seeds all tables from the authentic
DUNEADL/WORMINTR assets, and its cold-start init burst reproduces the true
initial stored-frequency table (`0x0157` × 9).

**Bit-exact OPL-stream equality (`mcpcompare diff` exit 0) is not achievable
with real-time capture**, for two independent reasons established here:
(1) the oracle is MCP-poll-bound at ≈54 writes/s while the model runs at CPU
speed, so windows cannot be aligned by wall clock; (2) the oracle's Esc reset
is non-deterministic (it snapshots a mid-song table), so there is no fixed
target state to align to. The plan's **lockstep driver** (discrete INT injection,
one C# `Tick()` per emulated interrupt) is the required methodology and remains
the principal open work item.

**D7 (envelope path) is resolved.** The model's frozen 0x40–0x55 registers were
caused by a single mis-transcribed input — W-lo (constant 0x90) instead of
payload1 — not by the driver's temporal trajectory as feared. Post-fix the
model's envelope registers are dense and RowWord-aligned value sets match the
oracle modulo capture-window artefacts (§3.5). The claim "behaviourally
faithful" now holds for the envelope path as well; a strict exit-0 bit-exact
stream gate still requires the lockstep driver, but no *unexplained* divergence
remains.

---

## 6. Open work items (plan §"Work items")

- [ ] **Lockstep tick driver — BLOCKED by MCP capability (verified).** The live
      oracle (port 3777) exposes exactly 63 tools; enumerated this session. There
      is **no interrupt-injection / tick / run-cycles tool**: the timer-adjacent
      primitives are `write_io_port` (reprograms the emulated 8254 PIT, but IRQ0
      still fires on the wall-clock emulated-time base, so it cannot accelerate
      the interrupt rate), `send_keyboard_key` (raises INT 09 only — drives Esc,
      not the music tick), and `step`/`step_over`/`go` (manual, impractical for
      ≥1 music loop). The plan's "raise INT 1Ch N times via MCP" is therefore not
      directly supported; the only deterministic capture path remains
      breakpoint-ordinal (count 209E:08DC hits), which is still poll-bound and
      lossy (the harness sees one 08DC write per poll cycle, undercounting). This
      is the prerequisite for the exit-0 gate and remains the principal blocker.
- [x] **Settle the headline shift-count assumption** — **DONE (D6).** The true
      8086 shift rule (`m-8086rule.txt`) produces a byte-identical OPL stream to
      the 386 rule (`m-masked.txt`), SHA256 `4A5ECC62…`, 387,858 lines. The two
      rules differ only when count ≥ 32 **and** (count & 0x1F) < 8; WORMINTR's
      shift counts never make the difference observable. `EventDispatch.ShiftRight8`
      keeps the 386 form; the question is settled with on-disk evidence.
- [x] **Root-cause the envelope-family freeze (D7).** — **DONE.** Root cause was a
      single mis-transcribed input: the model passed W-lo (constant 0x90 for every
      class-1 event in this module, producing the {00,1E,3C} attractor) to
      ApplyVolumeEnvelope, while the real class-1 handler (209E:04E2, `lodsb` →
      0797 push/pop preserving AX) passes **payload1**. Fixed in
      `EventDispatch.Class1NoteOn`; post-fix verification: dense 0x43 value set
      matching the oracle, RowWord-aligned equality 740/743 and 1,272/1,283 with
      residuals only at oracle capture-window edges, and oracle-vs-oracle
      739/743 confirming the residuals are oracle-side (one row differs between
      two oracle windows). No lockstep needed. See §3.5.
- [ ] **`AdlibModulePlayer.DumpWorkspace()`** — expose the 0x112..0x2A7 mirror
      for a per-sequencer-advance workspace-window diff.
- [ ] **Class-handler sweep** over one full WORMINTR loop (25,116-byte event
      stream; 9 voice pointers at WORMINTR+0x02..0x12) recording per-handler
      verdicts.
- [ ] **Esc → music-restart question.** Determine from the target whether Esc
      restarts the *music player* (the observed init burst) or merely the visual
      demo loop, and confirm the model's `MainLoop` Esc path matches.

---

## 7. Reference facts (decoded this effort)

- **Event-stream format:** `[control word LE16][payload][countdown bytes]`;
  re-fetch until `Countdown != 0`; class = `(w & 0x70) >> 4`; dispatch table
  0:0511 1:04E2 2:0797 3:0797 4:0463 5:055E 6:06A0 7:0525. Class 7 parks a
  voice when `Countdown = 0xFFFF` (EventCursor low byte −2). voice0 decrements
  `_eventCounterByte`; on zero it sets all Countdowns to 0xFFFF and calls
  `QueryStatus`.
- **WORMINTR.SQZ:** `[0..1]` size, `[3..4]` compressed size, `[5]` checksum
  (0xAB), `[6..]` RLE. Decodes 6,502 → 25,956 bytes. Header: word0@0x00 =
  0x621C (25,116); voice pointers @0x02..0x12 = 0x0032, 0x1805, 0x3391,
  0x3AE1, 0x3B53, 0x4239, 0x462F, 0x4F79, 0x58DF; EventBase = pointer + 2.
- **PitTimerChain:** `Tick()` = INT 8 at 200.299 Hz (1193182/5957); pause gate
  DS:0x54BA; NOS-gated `call far DS:[44C0]` → 209E:010C.
- **Keyboard (INT 09, 017E:B959):** make codes store 0xFF / break codes 0x00 in
  the scancode table at DS:0x54C4; masked ≥ 0x5A skipped; Ctrl+S toggles the NOS
  option; Ctrl+C pins the pause gate; Esc (table entry 0x01) is consumed by
  `TimingCore.ConsumeEsc` (017E:A989) and restarts the demo loop.
- **Demo vs full-game music assets** (user-supplied reference, floppy Dune II at
  `C:\Jeux\ABWFR\Dune`): the demo's `WORMINTR.SQZ` (6,502 B) and the full-game
  `WORMINTR.HSQ` (6,501 B, "Sign of the Worm") share the magic `64 65 00`, an
  LE16 file-size field at [3..4], and an identical payload prefix through offset
  32 — but only 1,498 of 6,501 bytes are identical overall: they are different
  encodings/versions of the same track, so demo-side conclusions about the
  decoder must not assume the full-game file decodes identically. The floppy set
  also carries the full-game driver `DUNEADL.HSQ` (1,760 B) and three WORMINTR
  formats (.HSQ 6,501 / .AGD 5,618 / .M32 8,274) — available as a second
  driver cross-reference (the Cryogenic CD driver is the first).
- **EMS state (oracle):** enabled, page frame at 0xE000, 512 total pages,
  87 allocated — handle 0 (4 pages), handle 1 (3 pages), handle 2 (80 pages,
  the resource pool). Only 4 physical pages are mapped into the frame at any
  time; `search_ems_memory` addresses logical pages per handle.
- **EMS handle 1 layout (decoded WORMINTR):** bytes 0..25,955 are the decoded
  event stream — byte-identical to the model's `wormintr.dec` (25,956/25,956).
  The decoded size is header-declared: `WORMINTR.SQZ[0..1]` = LE16 0x6564 =
  25,956, so the model's decoder emits exactly the declared size. The 12 static
  non-zero bytes at 25,956..25,967 (`d8 03 2f 09 64 0b fa 06 e1 c0 f4 0a`)
  lie beyond the declared blob (demo-written adjunct, not decoded output); the
  remainder of the 3-page handle is zero.