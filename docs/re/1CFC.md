# Segment 1CFC — VGA Graphics Engine Library

Documentation of every function declared in `CfgGeneratedOverrides.1CFC.1.cs` and
`CfgGeneratedOverrides.1CFC.2.cs` (Spice86 CFG-generated pseudocode of real-mode code
segment 1CFC from `dunedemo\DUNEDEM.EXE`, the 1992 Cryo-published original *Dune* demo).

## Segment role

- **Address range:** 1CFC:0100 through 1CFC:3115 (the segment's low 0x3200 bytes are
  code; everything else is data — jump tables, code-segment lookup tables that several
  routines read via `UInt16[CS, ...]`, and the memory image this code manipulates).
- **Function count:** 108 total `public virtual` declarations = **69 unique functions**
  (bodies) + **39 `*_Asm` boilerplate wrappers**. File 1 holds 59 unique functions
  (89 declarations: 59 bodies + 30 wrappers); file 2 holds 10 unique functions
  (19 declarations: 10 bodies + 9 wrappers).
- **Subsystem hypothesis:** 1CFC is the demo's **VGA graphics engine / blitter
  library**: RLE and nibble-decode of packed 4-color art, image scaling (2x/4x/8x),
  row-block and full-frame buffer copies, Bresenham-style scaled raster drawing,
  palette/DAC output (port 0x3C9) with vsync gating, and frame-pacing waits against the
  VGA input-status port (0x3DA). It is a library, not a director: segment 017E (main
  demo logic / event loop / scene scripts, per `c-re\src\funcs.h`) calls into it almost
  exclusively through the tiny public entry points at 0100–017B (a contiguous, sorted
  dispatch table — the classic "API veneer" pattern where each entry is a FarCall thunk
  into the real implementation elsewhere in the segment). Segment 209E is another code
  segment in the binary; it does not reference 1CFC functions by generated name (it
  links via FarCall addresses), and its role remains to be confirmed by its own
  documentation pass.
- **Key recurring state:** `CsGlobals.Word0194` = VGA input status port number
  (0x3DA); `Byte0196`/`Byte0197` = vsync polling enable/expected-bit state;
  `Byte0198`?? no — `CsGlobals.Word0198` = screen-buffer base *row/offset* used by
  every blit; `EsGlobals.Word0063` = BIOS equip word; ES points at the 64 KB planar
  scratch buffer whose off-screen areas sit at ES:0x01B4 / ES:0x02B4 / ES:0x05B4;
  `Word018B`/`Word018D`/`Word018F` = fixed-point Bresenham accumulators;
  `Word2097`/`Word2099`/`Word209B` = scene buffer segment pair being swapped;
  `Byte252D` + `Word238B` = pixel-primitive dispatch state (see `PixelPrimitiveDispatch`).
- **Recurring constants:** 0x140 = 320 (row pitch in bytes for 320x200 mode 13h);
  0x05B4 / 0x02B4 / 0x01B4 = scratch sub-buffers; 0x3C9 = DAC palette/mask port.

Conventions: "N/A" omitted; `_Asm` wrappers are noted in one line inside their
function's entry. FarCall/NearCall targets are given as 1CFC:offset.

---

## CfgGeneratedOverrides.1CFC.1.cs

### unknown_1CFC_0100_1D0C0 — candidate name: `SetVideoMode320x200`
- Address: 1CFC:0100 (linear 0x1D0C0). `_Asm` wrapper at line 25 of file 1: boilerplate adapter, no logic.
- What it is: Switches the VGA to video mode 13h (320x200, 256 colors).
- Purpose / why it exists: The demo's very first graphics operation; segment 017E
  FarCalls this entry (seen at 017E caller offset 0xB1DA) when it starts a scene.
- How it works: Issues a single BIOS-style service: `ServiceCall(Video,
  SetVideoMode(0x13))`, then `FarReturn`.
- Inputs/outputs: No inputs used beyond call overhead.
- Callers/callees: Called from 017E.3 via FarCall; callee = BIOS video service.
- Untested paths: None observed.
- Confidence: high.

### unknown_1CFC_0103_1D0C3 — candidate name: `QueryBufferGeometry`
- Address: 1CFC:0103 (linear 0x1D0C3). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: A tiny constant-return helper: loads CX with 0xFA00 (64000, the full
  scratch-buffer size in bytes), BP with 0, and FarReturns; the CFG tuple suggests AX
  ends up 0xA000.
- Purpose / why it exists: Supplies buffer-size constants to callers in 017E (FarCall
  seen at 017E offset 0xB1B8) instead of hard-coding them at each call site.
- How it works: `CX = 0xFA00; BP = 0; FarReturn`.
- Inputs/outputs: Outputs CX (and apparently AX per the generator's type info).
- Callers/callees: Called from 017E.3.
- Untested paths: The exact return-register contract is a generator inference.
- Confidence: low — open question whether AX=0xA000 is real or a CFG artifact; verify
  against `spice86dumpListing.asm`.

### unknown_1CFC_0106_1D0C6 — candidate name: `CompareAndRepairRowBuffer`
- Address: 1CFC:0106 (linear 0x1D0C6). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Compares CX bytes of a source block (DS:SI) against the off-screen
  scratch copy at ES:0x05B4+BX; on mismatch it re-syncs the scratch buffer and marks it.
- Purpose / why it exists: Consistency check/repair for the ES:0x05B4 "current
  frame" scratch area that effects mutate; 017E calls it FarCall-style from several
  places (017E.1 and 017E.2 call sites) to decide whether a scene must redraw.
- How it works: Byte loop with DF stepping both pointers; compares
  `UInt8[DS,SI]` vs `UInt8[ES, 0x05B4+BX]`. Mismatch path: copies CX bytes from
  DS:DX into the ES scratch area, `NearCall`s `ConvertPixelCountToRows` (09E7) to turn
  the byte count into a row count, then fills 0x01 bytes into ES:0x01B4+BX (the
  "run-length bookkeeping" buffer written by `ScanRunsAndOutputDac`).
- Inputs/outputs: CX bytes, SI source, BX target offset; outputs CF/ZF-ish flags for caller.
- Callers/callees: 017E.1, 017E.2 (FarCall); callees: 09E7.
- Untested paths: None observed beyond the mismatch branch.
- Confidence: medium — exact meaning of the 0x01 fill is inferred.

### unknown_1CFC_010F_1D0CF — candidate name: `DecodeRleNibblesByteSource`
- Address: 1CFC:010F (linear 0x1D0CF). No `_Asm` wrapper.
- What it is: The RLE nibble-expansion decoder front-end: takes packed 4-color art
  (two pixels per byte) whose rows are described by RLE runs, and expands it into the
  ES scratch buffer at 3 bytes... actually 1 byte per pixel with 0x140 row stride.
- Purpose / why it exists: This is how the demo unpacks its compressed scene art; 017E
  FarCalls it with different BP selectors (0x131F, 0x1384, 0x1395, 0x13A1) to decode
  whole screens or sprites.
- How it works: Branches on DI>=0 vs DI<0 (forward/reverse layout). Computes row byte
  counts from packed sizes (`(DI & 0x1FF + 3) >> 2` style math), stores a cursor into
  `CsGlobals.Word12BD`, `NearCall`s `ScreenOffsetFromCoords` (0B99) to map (row,col) to
  the ES screen offset, then tail-jumps into the inlined decode loops at 12BC_Asm or
  0CF7_Asm (the real per-pixel expanders, documented below). Inner loops use nibble
  mask DL / palette-add DH, DF-aware stores, 0x140 strides, and
  `SelectorSignatureMatches` variants at 0C4E/0CA1/0CA5/0CB0 (the generator's way of
  saying "this byte store's segment selector varies").
- Inputs/outputs: Packed RLE source (DS), decode cursors in globals; writes ES frame buffer.
- Callers/callees: 017E.2 (FarCall); callees: 0B99, tail into 12BC/0CF7 decoders.
- Untested paths: `FailAsUntested` on unmodeled return variants of the tail jumps.
- Confidence: medium — the BP selector values map to distinct art formats we have not
  individually identified.

### unknown_1CFC_0112_1D0D2 — candidate name: `DecodeRleNibblesWordSource`
- Address: 1CFC:0112 (linear 0x1D0D2). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: The word-input variant of the same RLE nibble decoder: reads 16-bit
  pixels-per-word source data and expands nibbles into the ES frame buffer.
- Purpose / why it exists: Second art format used by the demo (larger sprites /
  full screens); 017E.2 FarCalls it from three sites.
- How it works: Big multi-way switch over BP (cases 0x131F, 0x1384, 0x1395, 0x13A1)
  implemented with near-jumps and jump tables read out of the code segment
  (`UInt16[CS, x+0x1227]`, `UInt16[CS, BX+0x12B4]`). Per word input: nibble mask DL
  and palette-add DH; writes with 0x140 stride; row cursors kept in `Word0E39`/`0E3B`/
  `0E3D`/`12BD`; `NearCall`s 0B99 for screen offsets; notably also *writes back into
  the code segment* (`UInt8[CS, index+2]` style) — the demo uses its own code area as
  scratch storage for decode tables.
- Inputs/outputs: Source words in DS, BP = format selector; writes ES frame buffer.
- Callers/callees: 017E.2 (FarCall x3); callees: 0B99.
- Untested paths: FailAsUntested on unmodeled jump-table variants.
- Confidence: medium.

### unknown_1CFC_0118_1D0D8 — candidate name: `ClearScratchBuffer`
- Address: 1CFC:0118 (linear 0x1D0D8). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Zeroes 0x7D00 words (64000 bytes) of the ES scratch buffer starting at
  the given index.
- Purpose / why it exists: Full-buffer clear before decoding a new frame.
- How it works: `stosw`-style loop writing zero words, DF-aware, indexed by caller.
- Inputs/outputs: index/length implied by globals; clears ES buffer.
- Callers/callees: 017E.2 (FarCall).
- Untested paths: None.
- Confidence: high.

### unknown_1CFC_011B_1D0DB — candidate name: `FillScratchBufferWithZero`
- Address: 1CFC:011B (linear 0x1D0DB). No `_Asm` wrapper.
- What it is: Sets AX=0 then tail-calls `FillPatternBuffer` (15B4).
- Purpose: Fills the buffer with palette index 0 (black).
- Callers/callees: 017E.2; callee 15B4.
- Confidence: high.

### unknown_1CFC_011E_1D0DE — candidate name: `FillScratchBufferWithColor`
- Address: 1CFC:011E (linear 0x1D0DE). No `_Asm` wrapper.
- What it is: Tail-calls `FillPatternBuffer` (15B4) with AL as the fill value.
- Callers/callees: 017E.1; callee 15B4.
- Confidence: high.

### unknown_1CFC_0121_1D0E1 — candidate name: `CopyFullFrame`
- Address: 1CFC:0121 (linear 0x1D0E1). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Calls `CopyFullScratchBuffer` (1759) — copies the whole 64000-byte
  scratch area DS:SI → ES:0.
- Callers/callees: 017E.2; callee 1759.
- Confidence: high.

### unknown_1CFC_0124_1D0E4 — candidate name: `CopyStridedRowsThunk`
- Address: 1CFC:0124 (linear 0x1D0E4). No `_Asm` wrapper. Tail-calls `CopyStridedRows` (176A).
- Confidence: high.

### unknown_1CFC_012A_1D0EA — candidate name: `CopyStridedRowsCall`
- Address: 1CFC:012A (linear 0x1D0EA). `_Asm` wrapper: boilerplate adapter, no logic.
- Calls `CopyStridedRows` (176A).
- Confidence: high.

### unknown_1CFC_012D_1D0ED — candidate name: `CopyFullFrameTailCall`
- Address: 1CFC:012D (linear 0x1D0ED). No `_Asm` wrapper. Tail-calls `CopyFullScratchBuffer` (1759).
- Confidence: high.

### unknown_1CFC_0130_1D0F0 — candidate name: `CopyStridedRowsCallVariant`
- Address: 1CFC:0130 (linear 0x1D0F0). `_Asm` wrapper: boilerplate adapter, no logic.
- Calls `CopyStridedRows` (176A) (second call convention used by 017E).
- Confidence: high.

### unknown_1CFC_0133_1D0F3 — candidate name: `CopyFixedBlockThunk`
- Address: 1CFC:0133 (linear 0x1D0F3). No `_Asm` wrapper. Tail-calls `CopyFixedBlock` (1804).
- Confidence: high.

### unknown_1CFC_0136_1D0F6 — candidate name: `CopyFixedBlockCall`
- Address: 1CFC:0136 (linear 0x1D0F6). `_Asm` wrapper: boilerplate adapter, no logic.
- Calls `CopyFixedBlock` (1804).
- Confidence: high.

### unknown_1CFC_0139_1D0F9 — candidate name: `SetupScaledRasterAndDraw`
- Address: 1CFC:0139 (linear 0x1D0F9). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Public wrapper that initializes the fixed-point Bresenham accumulators
  and then draws via `RasterizeScaledLine` (16D4).
- Purpose: Sets up `Word018F` (bit-rotation mask), `Byte0191` (fill value),
  `Word018B`/`Word018D` (x/y error accumulators) from arguments (BP, AL, DX, BX, CX),
  computes `DX -= DI`, `BX = -(BX-CX)`, `DX = -DX`, sets CF = (DX != 0) — i.e. the
  sign of the slope decides direction — then `NearCall`s 16D4 and restores registers.
- Callers/callees: 017E.1; callee 16D4.
- Untested paths: none observed.
- Confidence: medium — the exact geometric meaning (which axis is the "line") needs
  runtime confirmation.

### unknown_1CFC_013C_1D0FC — candidate name: `EmptyStub`
- Address: 1CFC:013C (linear 0x1D0FC). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: A bare `FarReturn` — a no-op public entry.
- Purpose: Presumably a placeholder for an effect that the final demo doesn't use (or
  a feature-flagged path); 017E still FarCalls it, so keeping it callable matters for
  byte-exactness of the call graph.
- Confidence: high.

### unknown_1CFC_0151_1D111 — candidate name: `SceneEffectDispatcher`
- Address: 1CFC:0151 (linear 0x1D111). No `_Asm` wrapper (the big one).
- What it is: The central per-frame scene-effect dispatcher: given an effect type in
  the low bits of AX (masked with 0xFE) and a repeat count, it repeatedly invokes the
  effect routine selected through a code-segment jump table.
- Purpose / why it exists: This is how 017E drives the demo's visual effects
  (dissolves, palette fades, wipes, zooms). 017E.2 FarCalls it once per effect step.
- How it works: Stores effect context: `Word230F = 8`, `Word2311 = 1`, `Word2097 = SI`,
  `Word2099 = DS`, `Word209B = ES`. Then `AX &= 0xFE`; loop: `AX -= 0x3E`; index into
  jump table `UInt16[CS, BX+0x210B]`; switch cases at 0x218A / 0x2212 / 0x2290 /
  0x22B9 / 0x2B41 / 0x2BC0 / 0x2D6E / 0x30D8 each call one of: `CallEffectHelper`
  (017B), `FadeRowsAndOutput` (2245), `CopyFullScratchBuffer` (1759),
  `ScreenOffsetFromCoords` (0B99), `CopySceneBufferFull` (20F8),
  `WaitVsyncPace`-family (09E7 / 20EA), `FramePacingGate` (217F), `ExpandBy8` (2E2E→
  2E44), `TableBlitExpand4x` (2DF6), `TableBlitExpand2x` (2DBE), `WaitFramePacing3`
  (20D4), and `WaitFramePacing5` (209F). The live jump-table entry for effect ID
  0x04 is 1CFC:3114: it copies the outgoing A000 frame to the SI segment, then
  interleaves paired rows from that buffer and the incoming DS segment. At CL=9,
  it clears 0x12C0 words at CS:[30FC], switches DS to the caller's original DS,
  and calls 0AA4 to scan dirty palette runs. See the note on the generated 3115
  boundary below; the current live path was observed at cursor 057B.
- Inputs/outputs: AX = effect id; SI/DS/ES = scene buffer segments; mutates globals 2097/2099/209B/230F/2311.
- Callers/callees: 017E.2; callees as listed.
- Untested paths: FailAsUntested for unmodeled jump-table targets (the table is read
  from code segment memory, so the generator could not fully resolve it).
- Confidence: medium — case→effect mapping is inferred from callee behavior.

### unknown_1CFC_0154_1D114 — candidate name: `InitVgaMode13AndStatusPort`
- Address: 1CFC:0154 (linear 0x1D114). No `_Asm` wrapper (big entry).
- What it is: Full video initialization: sets mode 13h, remembers the mode byte,
  primes the DAC/attribute state, records the VGA input-status port number, and
  initializes the vsync-polling state used by every pacing routine in this segment.
- How it works: `SetVideoMode(0x13)`; `Byte01B2 = AL` (6-bit color mode flag consumed
  later by `WriteDacPixels`); `NearCall`s `ScanRunsAndOutputDac` (0A98) at 0942;
  sets `InterruptFlag = true`; reads `EsGlobals.Word0063` (BIOS equip word), `DL += 6`
  → stores `CsGlobals.Word0194 = 0x3DA` (VGA input status port); polls `In8(DX) & 8`
  through `WaitVgaStatusBit` (097E) three times with CF chaining; sets `Byte0197 = AH`
  (expected status bit) and toggles `Byte0196` (poll enable).
- Callers/callees: 017E.3 (FarCall); callees: 0A98, 097E, BIOS video service.
- Confidence: high for structure; the `DL += 6` deriving port 0x3DA is an inference
  from the standard VGA port map.

### unknown_1CFC_015A_1D11A — candidate name: `AdvanceEffectSequencer`
- Address: 1CFC:015A (linear 0x1D11A). No `_Asm` wrapper.
- What it is: Animated-effect step sequencer: advances two counters and invokes the
  effect routine for the current step.
- How it works: Saves globals; `AX &= 0xFE`; loop `AX -= 0x16` indexes jump table
  `UInt16[CS, BX+0x318F]` (only case 0x2313 is modeled); calls `DrawPatternWithHighlight`
  (238D); then advances `Word230F` (+8, wrapping at 0x212 back to 8) and `Word2311`
  (+1) — the animation frame/state machine.
- Callers/callees: 017E.2 (FarCall); callee 238D.
- Untested paths: unmodeled jump-table targets.
- Confidence: medium.

### unknown_1CFC_015D_1D11D — candidate name: `BlitRowBlock`
- Address: 1CFC:015D (linear 0x1D11D). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Copies a block of BX rows of DX bytes each from DS:SI into the ES screen
  buffer, one row at a time, with 0x140 stride.
- How it works: Reads row length `DX = [BP]` and row count `BX = [BP+2]`; computes the
  ES destination via `NearCall` `ScreenOffsetFromCoords` (0B99) → DI; per row copies CX
  = DX bytes then advances DI by 0x140.
- Callers/callees: 017E.2; callee 0B99.
- Confidence: high.

### unknown_1CFC_0160_1D120 — candidate name: `ScanRowsToDacThunk`
- Address: 1CFC:0160 (linear 0x1D120). No `_Asm` wrapper.
- What it is: Thin entry that calls `ScanRunsAndOutputDac` (0A98).
- Callers/callees: 017E.2; callee 0A98.
- Confidence: high.

### unknown_1CFC_0163_1D123 — candidate name: `SetScreenBufferBase`
- Address: 1CFC:0163 (linear 0x1D123). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Computes the screen-buffer base offset: `AX = AX * 0x140` (row index →
  byte offset) and stores it in `CsGlobals.Word0198`, the base every blit in this
  segment adds to.
- Callers/callees: 017E.1.
- Confidence: high.

### unknown_1CFC_0169_1D129 — candidate name: `DecodeRleLineThunk`
- Address: 1CFC:0169 (linear 0x1D129). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Thin entry that calls the RLE nibble line decoder `DecodeRleNibbleLine`
  (0CF7).
- Callers/callees: 017E.1, 017E.2; callee 0CF7.
- Confidence: high.

### unknown_1CFC_016C_1D12C — candidate name: `ExpandTwoBitPixels`
- Address: 1CFC:016C (linear 0x1D12C). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Expands a packed 2-bits-per-pixel source into one byte per pixel with a
  palette add and a run-toggling twist.
- How it works: `NearCall`s `ScreenOffsetFromCoords` (0B99) for the destination; then
  per CX iteration: tests the low bit of BP (`flag1 = BP & 1; BP >>= 1; if set, BP ^=
  SI` — an LFSR-ish toggle consuming the packed bits), writes pixel value
  `(BP & 3) - 1 + DH` to ES:DI, advances DI by DF, and advances DX by BX (row-pitch
  accumulator).
- Inputs/outputs: BP = packed source bit reservoir, SI = toggle mask, DH = palette add;
  writes ES frame buffer.
- Callers/callees: 017E.1; callee 0B99.
- Untested paths: none observed.
- Confidence: medium — exact bit-consumption order should be checked against
  `spice86dumpListing.asm` for byte-exactness.

### unknown_1CFC_016F_1D12F — candidate name: `ScaleImageDouble`
- Address: 1CFC:016F (linear 0x1D12F). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: 2x upscale of a region: each source pixel becomes 2 (byte), each source
  row appears twice, several granularities selectable via BP.
- How it works: Computes ES destination via 0B99; then a switch (cases 0x39AD,
  0x39F1, 0x3A25, 0x3A61, 0x3A7E, 0x3ACE, 0x3AF5) selected by `BP*2` indexing the
  code-segment table `UInt16[CS, BP+0x398C]` implements per-case loops that duplicate
  pixels/words with 0x140 row strides and 0x28/0x50/0x6A/0xA0-pixel row segments.
- Callers/callees: 017E.1, 017E.2; callee 0B99.
- Untested paths: unmodeled table variants.
- Confidence: medium.

### unknown_1CFC_0172_1D132 — candidate name: `CopyBytesToScratch`
- Address: 1CFC:0172 (linear 0x1D132). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Copies CX bytes from DS:DX to ES:0x02B4+BX with a DS/ES push-pop shuffle.
- Callers/callees: 017E.1.
- Confidence: high.

### unknown_1CFC_0175_1D135 — candidate name: `QuantizePixelsDivide`
- Address: 1CFC:0175 (linear 0x1D135). No `_Asm` wrapper.
- What it is: Signed-division quantization filter over a pixel row: each stored byte is
  adjusted by `(value - source) / DL`, degrading/averaging pixel values.
- How it works: `DL = AL` (divisor; +1 if 0 to avoid div-by-zero); loop over CX bytes:
  `word2 = (sbyte)(byte1 - [DS:DI])`, `IDiv8` by DL, add result back to the stored
  byte, DF-stride; then `NearCall`s `ConvertPixelCountToRows` (09E7) and `WriteDacPixels`
  (0AE8), tail-calls `PopDsEpilogue` (0A95).
- Callers/callees: 017E.1; callees: 09E7, 0AE8, 0A95.
- Confidence: medium.

### unknown_1CFC_0178_1D138 — candidate name: `CopyBlockAndMarkDirty`
- Address: 1CFC:0178 (linear 0x1D138). No `_Asm` wrapper.
- What it is: Copies CX bytes from DS:index into the ES scratch at index-0x300, zeroes
  the remainder, sets the dirty flag `EsGlobals.Byte01B3 = 1`, fills 1s into the
  bookkeeping area, then runs the standard 09E7 → 0A95 epilogue.
- Callers/callees: 017E.1; callees: 09E7 (indirectly), 0A95→0AE5 chain.
- Confidence: medium.

### unknown_1CFC_017B_1D13B — candidate name: `CallEffectHelperSaveRestore`
- Address: 1CFC:017B (linear 0x1D13B). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Saves CX/SI/DI, pushes DS/ES, `NearCall`s `CallEffectHelper`-equivalent
  entry `0A1E` path (`CopyScratchToDisplay`), restores, FarReturns.
- Callers/callees: 017E.2 (via SceneEffectDispatcher).
- Confidence: medium.

### unknown_1CFC_097E_1D93E — candidate name: `WaitVgaStatusBit`
- Address: 1CFC:097E (linear 0x1D93E). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Waits for VGA input-status port bit 3 (display latch / vertical retrace
  active) to reach an expected state, with a timeout.
- How it works: Polls `In8(DX) & 8` against the expected value carried in AH; SI counts
  iterations; timeout compares `[BP] - BX - 0x100`; exits with CF=true on timeout else
  CF cleared via NearReturn.
- Callers/callees: called internally by 0154 and pacing routines; ports via 0x3DA.
- Confidence: high.

### unknown_1CFC_09E7_1D9A7 — candidate name: `ConvertPixelCountToRows`
- Address: 1CFC:09E7 (linear 0x1D9A7). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Size math helper: converts a pixel/byte count to a row-oriented count for
  320-wide art (`BX /= 3`, then CX scaled against a 0x300 threshold).
- How it works: `Div8` BX by 3; `CX -= 0x300`; if `CX >= 0x300` → `CX = 0x100` else
  `CX = (CX - 0x300) / 3`; returns CX.
- Callers/callees: called from 0106, 0151 dispatcher effects, 0175, 0178.
- Confidence: medium — the 0x300/0x100 thresholds suggest a fixed sprite box; confirm
  with runtime values.

### unknown_1CFC_0A1E_1D9DE — candidate name: `CopyScratchToDisplay`
- Address: 1CFC:0A1E (linear 0x1D9DE). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Copies 0x180 words (480 pixels — one 320-wide row block plus margin)
  from the DS:0x05B4 scratch into the ES:0x02B4 display-side buffer; returns cursor
  registers SI/DI/CX.
- Callers/callees: 017E.1 via 017B thunk; called by SceneEffectDispatcher cases.
- Confidence: medium.

### unknown_1CFC_0A95_1DA55 — candidate name: `PopDsEpilogue`
- Address: 1CFC:0A95 (linear 0x1DA55). No `_Asm` wrapper (single line here).
- What it is: Epilogue trampoline: `DS = pop`, then tail-calls `PopEsEpilogue` (0AE5).
- Confidence: high.

### unknown_1CFC_0A98_1DA58 — candidate name: `ScanRunsAndOutputDac`
- Address: 1CFC:0A98 (linear 0x1DA58). No `_Asm` wrapper.
- What it is: Scans the ES:0x01B4 bookkeeping buffer for runs of non-zero entries, and
  for each run pushes the corresponding row/region to the VGA DAC via `WriteDacPixels`
  (0AE8); finally clears 0x80 words at 0x01B4.
- Purpose: The "present changed rows" pass — converts the dirty-map into actual DAC
  output. Guarded by `Byte01B3` (dirty flag set by `CopyBlockAndMarkDirty`).
- How it works: For each run length CX: `DX = 0x05B4 + CX*3`, `NearCall` 0AE8; then
  clears the map.
- Callers/callees: 017E.2 via 0160 thunk; 0154; callees: 0AE8.
- Confidence: medium.

### unknown_1CFC_0AE8_1DAA8 — candidate name: `WriteDacPixels`
- Address: 1CFC:0AE8 (linear 0x1DAA8). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: The DAC writer: outputs CX pixels (3 bytes each) to the VGA DAC at port
  0x3C9, optionally converting 8-bit → 6-bit color, with vsync gating so palette
  changes never tear the displayed frame.
- How it works: `VgaPorts.WriteDacWriteIndex(BL)`; port 0x3C9; when `Byte0196 != 0`
  it polls `In8(Word0194) & 8` against `Byte0197` (via the 097E wait) around each
  write; `InterruptFlag = false` during DAC writes. If `Byte01B2 == 0`: raw passthrough
  `Out8` x (CX*3); else 8→6-bit conversion using fixed-point multipliers 0x2666,
  0x4B85, 0x0E14, then `Out8` triple per pixel.
- Callers/callees: called from 0A98, 2245, 0175, 0151 effects.
- Untested paths: none observed in the modeled path.
- Confidence: high — this is the standard VGA DAC write pattern.

### unknown_1CFC_0B99_1DB59 — candidate name: `ScreenOffsetFromCoords`
- Address: 1CFC:0B99 (linear 0x1DB59). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: THE core addressing helper of the segment: converts (row, column) style
  coordinates into an ES screen-buffer offset.
- How it works: clamps `BX <= 0xC7`; swaps BH/BL byte order; `DI = (BX >> 2) + BX`
  (i.e. BX * 5/4); adds DX and `CsGlobals.Word0198` (base from `SetScreenBufferBase`).
  The 5/4 factor is the mode-13h → planar-offset transform for 320-wide art.
- Callers/callees: called via NearCall from ~20 functions in this segment and from
  017E through the wrappers.
- Confidence: high.

### unknown_1CFC_0BC7_1DB87 — candidate name: `DecodeRleByteSource`
- Address: 1CFC:0BC7 (linear 0x1DB87). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Another RLE nibble decoder variant (byte source, RLE count byte then
  packed pixel nibbles), used for a second art layout.
- How it works: Outer loop over BX rows; control byte AL: if high bit set → run path
  (repeat `(0x101 - AX)` pixels); else nibble path: mask DL, palette add DH, per-nibble
  stores with the 0x08-bit test pattern; row advance reads the stride word from the
  absolute address 0x0001DB7D (self-referential: the stride lives in this segment's own
  data at 1CFC:0BBC+); `SelectorSignatureMatches` at 0BC3 picks +/- 0x140 direction;
  sets `Byte0BC4 = 0xC7` (a re-entry marker) before FarReturn.
- Callers/callees: called via wiring/010F family.
- Untested paths: unmodeled code variants at 0BC3.
- Confidence: medium.

### unknown_1CFC_16D4_1E694 — candidate name: `RasterizeScaledLine`
- Address: 1CFC:16D4 (linear 0x1E694). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Fixed-point Bresenham-style line/edge rasterizer with scaled source:
  walks DX steps, accumulating fractional error in the `Word018B`/`Word018D` global
  pair and the `Word018F` rotate mask, computing screen offsets via `ScreenOffsetFromCoords`
  (0B99) and writing bytes/steps accordingly.
- How it works: Two modes: (a) BX==0 → uses the global accumulators directly
  (`Word018D`/`Word018B` updated with sign of the slope); (b) full setup: pushes the
  slope/step pairs onto the stack as frame locals (`SsUInt16[BP]`.. `[BP+6]`), then a
  CX-iteration loop: per step selects source/dest pairs, `Rol Word018F, 1`, on carry
  calls 0B99 to recompute the destination offset and writes the pixel value; error
  accumulators advance by fixed-point deltas each step. Direction flags choose forward
  vs reverse traversal.
- Callers/callees: 017E.1 via 0139 wrapper; callee 0B99.
- Untested paths: FailAsUntested at 1CFC:16BA ("Untested return from call at
  1CFC:16BA") — the BX==0 mode's call return path.
- Confidence: medium — the exact primitive drawn (line vs scaled edge) needs runtime
  confirmation; the accumulator layout is classic Bresenham.

### unknown_1CFC_1759_1E719 — candidate name: `CopyFullScratchBuffer`
- Address: 1CFC:1759 (linear 0x1E719). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Copies 0x3E80 dwords = 64000 bytes (the entire scratch buffer) from
  DS:SI to ES:[0], DF-aware.
- Purpose: Whole-frame swap between the two scene buffers (double buffering).
- Callers/callees: 017E.2 via 0121/012D thunks; 20F8.
- Confidence: high.

### unknown_1CFC_209F_1F05F — candidate name: `WaitFramePacing5`
- Address: 1CFC:209F (linear 0x1F05F). No `_Asm` wrapper.
- What it is: Frame-pacing wait: blocks until the pacing counter at SS:[BP] has
  advanced within 5 of BX — either by polling vsync (`WaitVsyncPace`, 20B1) when
  `Byte0196 != 0`, or by a raw spin loop otherwise.
- How it works: If poll enabled: loop while `SS:[BP] - BX - 5 >= 5` → tail-call 20B1;
  else spin `AX = SS:[BP] - BX - 6` while `< 6`; finally `BX = SS:[BP]`.
- Callers/callees: called from SceneEffectDispatcher cases; callee 20B1.
- Confidence: medium.

### unknown_1CFC_20D4_1F094 — candidate name: `WaitFramePacing3`
- Address: 1CFC:20D4 (linear 0x1F094). No `_Asm` wrapper.
- What it is: Same pacing wait as 209F but with a threshold of 3.
- How it works: If `Byte0196 != 0` tail-calls 20B1; else spins until
  `SS:[BP] - BX >= 3`; `BX = SS:[BP]`.
- Callers/callees: 217F, SceneEffectDispatcher.
- Confidence: medium.

### unknown_1CFC_20EA_1F0AA — candidate name: `SwapSceneBufferPair`
- Address: 1CFC:20EA (linear 0x1F0AA). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Swaps `Word2097` and `Word2099` — the two scene-buffer segment selectors.
- Purpose: Double-buffer page flip at the segment level.
- Callers/callees: SceneEffectDispatcher.
- Confidence: high.

### unknown_1CFC_20F8_1F0B8 — candidate name: `CopySceneBufferFull`
- Address: 1CFC:20F8 (linear 0x1F0B8). No `_Asm` wrapper.
- What it is: Sets `DS = Word209B`, `ES = Word2097` and calls `CopyFullScratchBuffer`
  (1759) — full-frame copy between the scene buffers using the stored selectors.
- Callers/callees: SceneEffectDispatcher; callee 1759.
- Confidence: high.

### unknown_1CFC_217F_1F13F — candidate name: `FramePacingGate`
- Address: 1CFC:217F (linear 0x1F13F). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Pacing gate: if `DsGlobals.Byte0196 != 0` (poll enabled) returns
  immediately; otherwise falls into `WaitFramePacing3` (20D4) — the generator modeled
  the 20D4 call path as untested.
- Callers/callees: 2245; callee 20D4.
- Untested paths: FailAsUntested for the 20D4 call return at 1CFC:2186.
- Confidence: medium.

### unknown_1CFC_2245_1F205 — candidate name: `FadeRowsAndOutput`
- Address: 1CFC:2245 (linear 0x1F205). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Per-row clamped fade + DAC output: for DL rows, subtracts DH from each of
  AX=Word217D pixels in the DS:0x05B4 scratch (clamping at 0), outputs the row via
  `WriteDacPixels` (0AE8), and pacing-gates via `FramePacingGate` (217F).
- How it works: `Word217D = AX` (pixels per row); outer loop DL rows; inner loop over
  3*AX? — the scan uses `SI = 0x05B4 + 3*BX + i` byte offsets (3 bytes per pixel for
  the DAC write) clamping `AL - DH` at 0; per row calls 0AE8 then 217F.
- Callers/callees: SceneEffectDispatcher; callees 0AE8, 217F.
- Confidence: medium.

### unknown_1CFC_238D_1F34D — candidate name: `DrawPatternWithHighlight`
- Address: 1CFC:238D (linear 0x1F34D). No `_Asm` wrapper.
- What it is: Draws a pattern using the *highlight* pixel primitive: sets the primitive
  pointer `CsGlobals.Word238B = 0x23CA`, then runs the fixed-point raster loop
  (`FixedPointRasterLoop`, 2446) with DX=0xB0, BX=0x5B.
- Callers/callees: 015A; callees 23A9, 2446.
- Confidence: medium — "highlight" = the primitive that adds 0x10 to the palette value.

### unknown_1CFC_23A9_1F369 — candidate name: `DrawPatternPlainSetup`
- Address: 1CFC:23A9 (linear 0x1F369). No `_Asm` wrapper.
- What it is: Same shape as 238D but sets the primitive pointer to 0x240F (`DrawPlainColumn`)
  and is entered from 238D first.
- Callers/callees: 238D; callee 2446.
- Confidence: medium.

### unknown_1CFC_23CA_1F38A — candidate name: `DrawHighlightColumn`
- Address: 1CFC:23CA (linear 0x1F38A). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Pixel primitive selected through `PixelPrimitiveDispatch` (252E): draws
  one source pixel as a highlighted (value+0x10) 4x vertical run.
- How it works: Computes BX clamp `(0x5B - BX) >> 1`; validates `BX-0x47 < 0x4E` and
  `DX < 0x140` (else epilogue `PopBxEpilogue` 240D); gets screen offset via 0B99; reads
  `AL = [DS:DI]`, if `AL + 0x10` overflows signed → writes EAX dword 4 times per row
  with 0x13C stride (4 rows of the same dword).
- Callers/callees: dispatched by 252E.
- Confidence: medium.

### unknown_1CFC_240D_1F3CD — candidate name: `PopBxEpilogue`
- Address: 1CFC:240D (linear 0x1F3CD). No `_Asm` wrapper in file 1 (wrapper lives in
  file 2 as unknown_1CFC_240D — boilerplate adapter, no logic).
- What it is: `BX = pop; NearReturn` — the standard tail epilogue of the column
  primitives.
- Confidence: high.

### unknown_1CFC_240F_1F3CF — candidate name: `DrawPlainColumn`
- Address: 1CFC:240F (linear 0x1F3CF). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: The plain counterpart of 23CA: copies the source dword through unchanged
  (4x per row, 0x13C stride) with the same BX/DX validation.
- Callers/callees: dispatched by 252E.
- Confidence: medium.

### unknown_1CFC_2446_1F406 — candidate name: `FixedPointRasterLoop`
- Address: 1CFC:2446 (linear 0x1F406). No `_Asm` wrapper.
- What it is: The driver loop of the scaled-pattern drawing: a 32-bit fixed-point
  Bresenham walk over SI rows that calls the active pixel primitive once per column.
- How it works: Builds an 8-word frame: slope numerator/denominator pairs
  (Local20/18, Local16/14), a Div16-derived scale factor (Local12/10) and its double
  (Local8/6); loops SI = count times: `NearCall` `PixelPrimitiveDispatch` (252E) per
  column, advancing the fixed-point error accumulators in the frame (`SsUInt16[BP]`
  .. `[BP+0xE]`), borrowing rows when the fractional part overflows (the
  `Sub 0x0200 / Sbb` dance = subtracting 512/512ths). Ends by draining via 252E and
  restoring SP.
- Callers/callees: 238D, 23A9; callee 252E.
- Confidence: medium.

### unknown_1CFC_252E_1F4EE — candidate name: `PixelPrimitiveDispatch`
- Address: 1CFC:252E (linear 0x1F4EE). No `_Asm` wrapper.
- What it is: Virtual-primitive dispatcher: increments `Byte252D` (a phase counter),
  uses `Byte252D & 3` to choose argument shuffling, then calls the primitive whose
  address is stored in `CsGlobals.Word238B` (either `DrawHighlightColumn` 23CA or
  `DrawPlainColumn` 240F).
- Purpose: Lets 238D/23A9 swap the drawing primitive by simply writing a code address
  into a global — a software vtable inside the demo's own code segment.
- Untested paths: FailAsUntested for unexpected Word238B values at 1CFC:2545/2557/2561.
- Confidence: medium.

### unknown_1CFC_2DBE_1FD7E — candidate name: `TableBlitExpand2x`
- Address: 1CFC:2DBE (linear 0x1FD7E). No `_Asm` wrapper.
- What it is: Table-driven 2x expansion blit: reads a list of (source-offset) words from
  the code-segment table at 1CFC:2DB4 (walked from SI=0x2DB4 upward until a negative
  word), and for each entry calls `ExpandBy2` (2EC6) while CF is set.
- Callers/callees: SceneEffectDispatcher (0151); callee 2EC6.
- Confidence: medium.

### unknown_1CFC_2DF6_1FDB6 — candidate name: `TableBlitExpand4x`
- Address: 1CFC:2DF6 (linear 0x1FDB6). No `_Asm` wrapper.
- What it is: Same pattern as 2DBE but table at 1CFC:2DD4 → per-entry calls
  `ExpandBy4` (2E8E).
- Callers/callees: SceneEffectDispatcher; callee 2E8E.
- Confidence: medium.

### unknown_1CFC_2E2E_1FDEE — candidate name: `TableBlitExpand8x`
- Address: 1CFC:2E2E (linear 0x1FDEE). No `_Asm` wrapper.
- What it is: Same pattern; table at 1CFC:2E0C → per-entry calls `ExpandBy8` (2E44).
- Callers/callees: SceneEffectDispatcher; callee 2E44.
- Confidence: medium.

### unknown_1CFC_2E44_1FE04 — candidate name: `ExpandBy8`
- Address: 1CFC:2E44 (linear 0x1FE04). No `_Asm` wrapper.
- What it is: Expands CX bytes of source into an 8x-magnified ES image: per source byte
  writes the value as an EAX dword 8 times down 8 rows (0x138-stride stores), outer
  loop CX>>3 row-groups advancing SI/DI by 0x0A00.
- Callers/callees: 2E2E; epilogue via `PopCxEpilogue` (2E84).
- Confidence: medium.

### unknown_1CFC_2E84_1FE44 — candidate name: `PopCxEpilogue`
- Address: 1CFC:2E84 (linear 0x1FE44). `_Asm` wrapper lives in file 2: boilerplate adapter, no logic.
- What it is: `AX = SS:[BP] - BX - 0x24; CX = pop; NearReturn` — arithmetic epilogue
  shared as the tail of the expanders.
- Confidence: high.

### unknown_1CFC_2E8E_1FE4E — candidate name: `ExpandBy4`
- Address: 1CFC:2E8E (linear 0x1FE4E). No `_Asm` wrapper.
- What it is: 4x magnifier: per source byte writes AX word 4 times per row group
  (0x13C stride), CX>>2 outer groups advancing by 0x0500.
- Callers/callees: 2DF6; epilogue 2E84.
- Confidence: medium.

### unknown_1CFC_2EC6_1FE86 — candidate name: `ExpandBy2`
- Address: 1CFC:2EC6 (linear 0x1FE86). No `_Asm` wrapper.
- What it is: 2x magnifier: per source byte writes the word twice (at DI and
  DI+0x140), CX>>1 groups advancing by 0x0280.
- Callers/callees: 2DBE; epilogue 2E84.
- Confidence: medium.

### unknown_1CFC_3115_200D5 — generated boundary is misaligned for the live effect-4 path
- Address: 1CFC:3115 (linear 0x200D5), the second byte of the live near-call
  instruction at 1CFC:3114 (`E8 39 F0`); it is not an instruction boundary on
  the observed dispatcher path. The generated override's `unknown_1CFC_3115`
  body is not reliable ground truth for effect ID 0x04.
- Live effect entry: 1CFC:3114 copies 0x7D00 words from ES:0 to the SI segment,
  sets CS:[30FC] from CS:[0198], then processes CL from 0x11 down to 1 (or
  from 1 through 0x10 when DL is negative). The step word is read from
  CS:[30D4 + 2*CL].
- Live helper: 1CFC:3151 copies paired 0xA0-word rows between source offsets
  0x7BC0 and 0x7D00, stepping by 0x0280. It clears uncovered rows and updates
  CS:[30FC]. CL==9 instead enters 1CFC:30FE, clears 0x12C0 words from the
  current boundary, switches DS to the caller's original DS, and calls 1CFC:0AA4.
- Observed result: the effect transforms the Virgin Games frame into CRYO at
  script cursor 0x057B; its A000 framebuffer matches the Oracle capture exactly
  at the effect return and after the caller's full-frame present.
- Callers/callees: 1CFC:0151 effect ID 0x04; callees 2150, 3151, 20F7, 30FE,
  and 0AA4.
- Confidence: high for the observed positive-DL path; the negative-DL branch is
  decoded from live instructions but has not been visually checkpointed.

---

## CfgGeneratedOverrides.1CFC.2.cs

File 2 holds the second chunk of segment 1CFC's code (offsets 0AE5–2E84, plus the
high-offset 0CF7/12BC/15B4/176A/1804 bodies). These are mostly the "real"
implementations behind file 1's public entry points.

### unknown_1CFC_0AE5_1DAA5 — candidate name: `PopEsEpilogue`
- Address: 1CFC:0AE5 (linear 0x1DAA5).
- What it is: Epilogue trampoline: `ES = pop`, `PopAll16`, tail-call
  `EmptyStub`-at-0AE7 (`_Asm` adapter). No logic of its own beyond register restore.
- Callers/callees: reached via `PopDsEpilogue` (0A95) and effect tails.
- Confidence: high.

### unknown_1CFC_0AE7_1DAA7 — candidate name: `EmptyStub`
- Address: 1CFC:0AE7 (linear 0x1DAA7). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: A bare `FarReturn` no-op (the segment's second placeholder entry).
- Confidence: high.

### unknown_1CFC_0CF7_1DCB7 — candidate name: `DecodeRleNibbleLine`
- Address: 1CFC:0CF7 (linear 0x1DCB7). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: The RLE nibble-expansion line decoder that 010F/0112 tail-jump into and
  that the 0169 thunk calls: expands packed 4-color RLE runs from DS:BX into the ES
  frame buffer, one pixel per byte.
- How it works: Reads RLE control/count bytes from the source; for each nibble applies
  mask DL and palette-add DH; stores are DF-aware with 0x140 row stride; row/source
  cursors live in `Byte0193`, `Word0CF3`, `Word0D4F`, `Byte0D7F`, `Byte0D92`; row
  destination offsets come from `ScreenOffsetFromCoords` (0B99).
- Callers/callees: 0169 thunk, 010F; callee 0B99.
- Untested paths: generator-flagged variants inside the loop family.
- Confidence: medium.

### unknown_1CFC_12BC_1E27C — candidate name: `DecodeNibblesWordInput`
- Address: 1CFC:12BC (linear 0x1DC7C). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: The word-input companion of 0CF7: reads 16-bit source words from DS:SI
  and expands each nibble into a pixel byte (mask DL, palette DH), 0x140 stride.
- How it works: Row count read from the absolute word at 0x0001E27D (this segment's own
  data area); inner loops peel dword/word/byte tails; DF-aware.
- Callers/callees: tail-jump target of 010F/0112 family.
- Confidence: medium.

### unknown_1CFC_15B4_1E574 — candidate name: `FillPatternBuffer`
- Address: 1CFC:15B4 (linear 0x1DF74). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Pattern fill: reads count words from a source descriptor, fills the ES
  buffer with the AX word via `stosw` loops with 0x140 row stride.
- Callers/callees: 011B, 011E, 0124 family; callee 0B99.
- Confidence: medium.

### unknown_1CFC_176A_1E72A — candidate name: `CopyStridedRows`
- Address: 1CFC:176A (linear 0x1DFCC). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Copies AX rows of BP bytes from DS:SI to ES:DI with 0x140 row stride,
  DF-aware (dword/word/byte tail variants for the row length).
- Callers/callees: 0124, 012A, 0130 thunks.
- Confidence: high.

### unknown_1CFC_1804_1E7C4 — candidate name: `CopyFixedBlock`
- Address: 1CFC:1804 (linear 0x1E024). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: Fixed-size block copy of 0x1AE0 dwords (27520 bytes = 320 x 86 pixels worth
  with BX=0x40 pre-set); calls 0B99 for the destination.
- Callers/callees: 0133, 0136 thunks; callee 0B99.
- Confidence: high.

### unknown_1CFC_20B1_1F071 — candidate name: `WaitVsyncPace`
- Address: 1CFC:20B1 (linear 0x1F071). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: The vsync polling loop: spins on `In8(Word0194) & 8 == Byte0197`
  (bit 3 of the VGA input status port = vertical retrace/display latch state),
  returning BX = SS:[BP].
- Callers/callees: 209F, 20D4, 217F.
- Confidence: medium.

### unknown_1CFC_240D_1F3CD — candidate name: `PopBxEpilogue`
- Address: 1CFC:240D (linear 0x1F3CD). Declared in file 2 (line 555) and again as the
  file-1 body; the `_Asm` wrapper (file 2 line 562): boilerplate adapter, no logic.
- What it is: `BX = pop; NearReturn` — tail epilogue of the column primitives.
- Confidence: high.

### unknown_1CFC_2E84_1FE44 — candidate name: `PopCxEpilogue`
- Address: 1CFC:2E84 (linear 0x1FE44). `_Asm` wrapper: boilerplate adapter, no logic.
- What it is: `AX = SS:[BP] - BX - 0x24; CX = pop; NearReturn` — arithmetic tail of the
  expanders (also referenced by file 1 as a call target).
- Confidence: high.

---

## Coverage

- Declarations found by scanning `public virtual` in both files: **108** (file 1: 89,
  file 2: 19) = **69 unique function bodies** (file 1: 59, file 2: 10) + **39
  `*_Asm` boilerplate wrappers** (file 1: 30, file 2: 9).
- Unique functions documented above: **69 / 69** — every offset from both files has an
  entry; wrappers are accounted for one line inside their parent function's entry.
- `_namemap-1CFC.csv` contains exactly 69 rows (one per unique function), no header.