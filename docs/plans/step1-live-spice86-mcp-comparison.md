# Step 1 — Live Spice86-MCP comparison harness (C5)

**Goal:** prove, empirically and repeatedly, that the C# reconstruction of the
music subsystem (`Engine\Music\AdlibModulePlayer*` = segment 209E, and the
`Engine\Core` glue `MusicControl`/`PitTimerChain`/`DemoRandom` = segment 017E)
is behaviourally identical to the real `DUNEDEM.EXE` running under Spice86,
with the Spice86 MCP HTTP server as the ground-truth oracle.

**Status of the port (input to this step):**
- All nine class handlers (0,1,2/3,4,5,6,7), the 0797 countdown kernel, SVR
  (07E5), CVP (06A5), WNF (0892), the 08DC write kernel, the pattern
  sequencer (035C/0388/040C/032D/02C8) and `DecodeEventCountdown` are ported
  and comment-annotated against the CFG graph (`209e_graph.txt` et al.).
- Provenance resolved: the 209E "segment" **is** the decoded `DUNEADL.SQZ`
  (byte-exact, 2065 bytes); the module data is the decoded `WORMINTR.SQZ`
  (25,956 bytes). The exe contains no 209E code (overlay architecture).
- Known open assumption: **8-bit shift count >= 8 yields 0** in the target
  (the 8086 masks the count to 5 bits; Spice86's emulated behaviour must be
  confirmed byte-for-byte through the polarity-shift paths). This is the
  headline question Step 1 must settle.

## Why a harness and not just "run it"

The demo is non-interactive and loops forever; the player's observable output
is (a) the OPL port-write stream on 0x388/0x389 and (b) the workspace state
words at 209E:0x112..0x2A7. Both are cheap to capture on both sides, so the
comparison can be **exact and automated** rather than "sounds right".

## Design

### Oracle side (Spice86 + MCP)

Use the existing MCP workflow (skills `spice86-mcp-debug`,
`spice86-mcp-iterate`):

1. Launch: `dotnet Spice86\Spice86.dll -e build\DUNEDEM.EXE -a "FRA VGA ADL
   EMS 386" -c dunedemo` with the MCP HTTP server enabled.
2. Wait for the demo to reach a deterministic state (music installed; the
   209E segment exists only after the demo decodes DUNEADL.SQZ and loads it —
   locate it via the CFG/segment list, don't assume 209E before first load).
3. Capture, per comparison window:
   - **OPL write stream:** breakpoint/hook on the 08DC kernel's two OUTs
     (209E:08DC region) or on port dispatch 0x388/0x389; record `(index,
     value)` pairs in order. This is the strongest single signal — it covers
     every handler, every pitch path, every envelope write.
   - **Workspace snapshot:** read 209E:0x112..0x2A7 (module-header ptr,
     instrument-table ptr, row, rows-remaining, backup count, dispatch table,
     status 0x197, event counter 0x198, countdowns 0x19A+, cursors 0x1AC+,
     EventBase table 0x1BE+) after each sequencer advance.
   - **Control points:** breakpoint at 209E:035C (Tick entry) and at the
     017E-side callers (MusicBridge 8499, StatusPump 842D, PumpEvent4 83C7)
     to compare return values (AL/BX/CX -> DS:0x5FE3/4/6).

### Model side (C#)

4. Extend `wasm\tools\musicsmoke` (or a new `wasm\tools\mcpcompare`) into a
   **lockstep driver**: for each oracle event, run the C# model the same
   number of `PitTimerChain.Tick()` calls and dump the identical views
   (`OplPortWrite` sink list, workspace mirror exposed via a new
   `DumpWorkspace()` on `AdlibModulePlayer`).
5. Tick-rate equivalence: the target's INT 1Ch handler (017E:B300) drives the
   PIT chain from the machine timer; the C# model is host-clock driven. For
   comparison, **pause Spice86 emulation** and advance it in discrete
   interrupts (call `TimerIrqHandler` / raise INT 1Ch N times via MCP, or use
   the MCP step/tick facilities), one C# `Tick()` per emulated INT 1Ch.
   Never compare against real-time wall clock — only against discrete tick
   counts.

### Diffing

6. Comparison unit = one sequencer advance (one 035C call that changes the
   row). For each unit compare: OPL writes appended since the previous unit,
   then the full workspace window. First divergence -> dump both sides'
   instruction context (MCP gives CPU state; the C# side has annotated
   sources) and classify: encoding-rule bug, table mismatch, timing/off-by-one,
   or emulator quirk (document the quirk, don't "fix" the model to match an
   emulator bug without evidence from the real hardware behaviour).
7. Output: `docs\re\MCP-COMPARISON.md` — per-function verdict table
   (392-function inventory as the coverage frame), divergence log, and the
   settled answers (e.g. shift-count semantics).

## Work items

- [ ] MCP launch/runbook doc snippet in this file's footer (exact commands).
- [ ] `AdlibModulePlayer.DumpWorkspace()` — expose 0x112..0x2A7 mirror.
- [ ] `wasm\tools\mcpcompare` driver (C#, HttpClient to the MCP server;
      reuse `spice86-mcp-debug` skill conventions).
- [ ] Deterministic tick pump on both sides (pause + discrete INT 1Ch).
- [ ] OPL-write stream capture + ordered diff.
- [ ] Workspace-window diff per sequencer advance.
- [ ] Settle the 8-bit shift count >= 8 assumption (polarity-shift paths:
      class 5 subs 1/2, AVE subs 1/2 with k=4; sub3s with k=6).
- [ ] Sweep all nine class handlers over a full module loop (WORMINTR) and
      record per-handler verdicts.
- [ ] Fix divergences in the engine code; keep `build.bat` and
      `verify_re_docs.py` green after every change.

## Gates

- `mcpcompare` exits 0 over >= 1 full music loop with zero unexplained
  divergences (documented emulator quirks aside).
- Divergence log in `docs\re\MCP-COMPARISON.md` shows every previously
  "assumed" behaviour as either confirmed or corrected.

## Risks / open questions

- **MCP server capabilities:** whether Spice86's MCP exposes port-write
  hooks and interrupt injection directly, or we must use breakpoints +
  memory reads. Fallback: breakpoint on the OUT instructions and read AL.
- **Segment discovery:** 209E only exists after the overlay loads; the
  harness must locate the segment by content (search for the DUNEADL decode
  output), not by hardcoding the number.
- **EMS/heap nondeterminism:** if any resource load order affects the music
  path, pin it (the demo is deterministic in DOSBox; verify once under
  Spice86 and record).
- **Shift semantics:** if Spice86 masks shift counts differently from real
  8086 behaviour in the >= 8 case, decide the canonical target (real
  hardware > emulator) and document.