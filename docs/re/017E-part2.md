# Reverse-engineered functions: segment 017E, part 2

Source file: `A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89\spice86dumpCfgGeneratedOverrides\CfgGeneratedOverrides.017E.2.cs`
(4000 lines; SHA256 of target `dunedemo\DUNEDEM.EXE`: 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293)

## Segment role

Code segment 017E holds the demo's main program code. This part-2 file covers the upper half of
that segment, offsets **0x509A through 0xAE77** (linear 0x0687A–0x0C657+). It contains 111 real
functions plus 58 one-line `_Asm` adapter wrappers (169 `public virtual` declarations total).

The subsystems in this region, roughly in address order:

1. **0x509A–0x6FC7** — small helpers: register presets, byte-threshold classification, chained-list
   walks, record-pointer arithmetic (stride 0x1B / 0x11 / 6-byte records).
2. **0x76AC–0x805A** — the *text/UI cursor engine*: scancode → cursor animation frame, text row
   updates (`Word3A98`, `Word53E2/53E4`), row fetch/append (`7CB9`), string skipping (`7D1D`),
   scene render routine (`7D37`), bounding-box min/max trackers (`7E91`, `7EBC`, `7EE2`).
3. **0x805A–0x86BB** — a *script/opcode interpreter* (`805A` = `ExecuteSceneScript`): walks
   0xFFFF-sentinel word tables, decodes variable-width words (`823B`), dispatches per opcode.
4. **0x8904–0x8997** — projection math helpers (table lookup at `0x63DE/0x63E0`, multiply/divide).
5. **0x93E7–0x9B47** — the *"set" element engine* and *scene-script dispatcher*: `93F9` is a big
   computed dispatch on BP into ~33 targets; `94A7` is the central set-element fetch (alloc/free via
   far calls into segment 1CFC); `960A` is an RLE decoder; `99FB`/`9B47` do queue/overlap batch work.
6. **0x9B7B–0xA214** — row-window state, text-row rendering, frame-pointer resolution.
7. **0xA53F–0xA5CA** — a *callback scheduler*: a table at `0x6039` of 6-byte records
   {segment?, offset?, param} dispatched by `A53F`; append/clear/remove by `A590`/`A5BE`/`A5CA`.
8. **0xA64E–0xA720** — mouse handling via `int 0x33` multiplex calls.
9. **0xA806–0xA989** — input polling: joystick read (ports `0x201`), keyboard/mouse pump loops.
10. **0xACFD–0xAE77** — DOS file I/O (`int 0x21` open/create/write) and a longjmp-style trampoline.

### Global-memory cheat sheet (DS unless noted)

| Symbol | Meaning (observed) |
|---|---|
| `Word53E2/53E4` | current scene/row cursor id, row sub-index |
| `Word53DC/53DE` | scene variant flags |
| `Word3A98` | text-row cursor position |
| `Word5FD7/5FD9` | current "set" data block offset/segment (DS-swap pair) |
| `Word5FEC/5FEE/5FF0/5FF4` | staged DS/ES segments for scene-script calls |
| `Word5E53/5E55/5E57/5E59` | bounding box (min x, min y, max x, max y) |
| `Word47C8` + `0x47CA` | FIFO queue: count + base of 0x11-byte entries |
| `Word6033` + `0x6039` | callback table: count + base of 6-byte records |
| `Word600F/6010`, `Word600B/600D`, `Word5FFF/6001` | scene window counters / mouse coords |
| `Byte3EBF` | input/mode flags (bit4 = mouse driven, bit5 = file mode) |
| `Byte540F` | cursor animation frame |
| `Byte5410` | row status bits (bit 7/6/4) |
| `SsUInt16[0x44xx]` | far-pointer dispatch table into segment 1CFC (driver library) |
| `SsUInt16[0x53EE/53F0/53F6]` | current stack-frame pointers |

Cross-segment note: most `FailAsUntested` messages in this file are *far calls into segment 1CFC*
(the graphics/RLE driver library documented in its own override file). Targets seen: 0106, 0109,
010F, 0112, 0118, 011B, 0121, 0124, 012A, 012D, 0130, 013C, 0151, 015A, 015D, 0160, 0169, 016F.

---

## Functions

### unknown_017E_509A_0687A — candidate name: `PresetBoxRegistersAndResolve`
- **Address:** 017E:509A (linear 0x0687A).
- **What it is:** A tiny register-preset stub: sets SI=0x1440, DI=0x5E53, then tail-jumps into
  `unknown_017E_508B_0686B` (in the part-1 file).
- **Purpose:** Lets several call sites share one body by preloading the standard "box" registers.
- **How it works:** `SI := 0x1440; DI := 0x5E53;` then `jmp` (tail call) to 508B.
- **Inputs/outputs:** no inputs; clobbers SI/DI before the tail call.
- **Callers/callees:** called from 017E.1.cs:461. Callee: 017E:508B (part 1).
- **Untested paths:** none (the tail target is modelled).
- **Confidence:** high.

  *unknown_017E_509A_0687A_Asm — boilerplate adapter, no logic.*

### unknown_017E_52AF_06A8F — candidate name: `ClassifyByteAgainstThresholds`
- **Address:** 017E:52AF (linear 0x06A8F).
- **What it is:** Compares the byte at `DS:[SI+8]` against a ladder of constants (0x20, 0x21, 0x28,
  0x30) and counts how many thresholds it passes.
- **Purpose:** Character-class test used when deciding how to treat a data byte (whitespace vs
  control vs printable ranges).
- **How it works:** CL = byte; AX counts signed comparisons; result AX is the class score.
- **Inputs/outputs:** in: SI (record pointer). out: AX = threshold-pass count, CL = byte.
- **Callers/callees:** no cross-file callers found; internal helper.
- **Untested paths:** none.
- **Confidence:** medium (name guessed from the comparison ladder only).

  *unknown_017E_52AF_06A8F_Asm — boilerplate adapter, no logic.*

### unknown_017E_58F7_070D7 — candidate name: `WalkChainedStringList`
- **Address:** 017E:58F7 (linear 0x070D7).
- **What it is:** Walks a linked chain of variable-length entries: reads the length byte at
  `DS:[DI+9]`, then per node calls `5B88` (record-pointer math) and a computed target at BP=0x10A6.
- **Purpose:** Enumerates a table of strings/records (the chain header lives in DS).
- **How it works:** loop: `AL := [DS:DI+9]` (count); per node `call 5B88` (turns index AL into
  AX=(AL-1)*0x1B+0x834) then indirect call through BP=0x10A6; reads `AL := [DS:SI+1]` per node.
- **Inputs/outputs:** in: DI (chain head), DS. out: side effects via the 0x10A6 callback.
- **Callers/callees:** callees 5B88 (017E:5B88), 017E:10A6 (part 1).
- **Untested paths:** none recorded in this function.
- **Confidence:** medium.

  *unknown_017E_58F7_070D7_Asm — boilerplate adapter, no logic.*

### unknown_017E_5B88_07368 — candidate name: `RecordIndexToPointer`
- **Address:** 017E:5B88 (linear 0x07368).
- **What it is:** Converts a 1-based record index AL into a byte pointer:
  `AX := (AL-1)*0x1B + 0x834`.
- **Purpose:** The fixed-stride (0x1B-byte) record array at offset 0x834 is indexed all over the demo;
  this is the shared index→address helper.
- **How it works:** SI := AX; AX = (AL−1)·27 + 0x834.
- **Inputs/outputs:** in: AL = index. out: AX = offset of the record.
- **Callers/callees:** called from 58F7 and elsewhere in segment 017E.
- **Untested paths:** none.
- **Confidence:** high.

  *unknown_017E_5B88_07368_Asm — boilerplate adapter, no logic.*

### unknown_017E_6FC7_087A7 — candidate name: `ConditionalFrameResolve`
- **Address:** 017E:6FC7 (linear 0x087A7).
- **What it is:** `if (AX != 0) { SI := AX; call 9C16 }` — resolve a frame pointer only when the
  caller passes a non-zero candidate.
- **Purpose:** Guarded call to the stack-frame resolver (`9C16` = `ResolveFramePointer`).
- **Inputs/outputs:** in: AX = candidate frame selector (0 = skip).
- **Callers/callees:** called from 805A (untested-return path at 017E:810E). Callee: 9C16.
- **Untested paths:** `FailAsUntested` on the return from the 9C16 call (0x6FCD region).
- **Confidence:** medium.

  *unknown_017E_6FC7_087A7_Asm — boilerplate adapter, no logic.*

### unknown_017E_76AC_08E8C — candidate name: `CursorFrameFromScancode`
- **Address:** 017E:76AC (linear 0x08E8C).
- **What it is:** Converts a keyboard scancode (codes ≥ 0x0D, i.e. extended/arrow keys) into a cursor
  animation frame number via tables (`Word539D/539F`, `Byte53B2`), a divide-by-3 with modulo
  correction loops, and `Byte10BE`.
- **Purpose:** Picks which cursor graphic frame to show for the currently held key.
- **How it works:** validates the scancode range, maps through the table pair, divides by 3
  (`Div8`) with remainder loops, result AH → `DsGlobals.Byte540F`.
- **Inputs/outputs:** in: keyboard state (scancode in AX/AL). out: `Byte540F` = frame index.
- **Callers/callees:** called from 76FB. Callees: `Div8`, table globals.
- **Untested paths:** none.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper exists for this function.

### unknown_017E_76F8_08ED8 — candidate name: `LoadCurrentSceneId`
- **Address:** 017E:76F8 (linear 0x08ED8).
- **What it is:** `AX := Word53E2;` then falls through into 76FB.
- **Purpose:** Loads the current scene id into AX for the text-row updater.
- **Inputs/outputs:** out: AX = scene id; then executes 76FB (`UpdateTextCursorRow`).
- **Callers/callees:** called from 7D37, 7E0B. No wrapper; no separate `_Asm`.
- **Untested paths:** none.
- **Confidence:** high.
- **Note:** no `_Asm` wrapper; this is a pure fall-through thunk into 76FB.

### unknown_017E_76FB_08EDB — candidate name: `UpdateTextCursorRow`
- **Address:** 017E:76FB (linear 0x08EDB).
- **What it is:** The text-row update routine: resets `Word53E4`, sets it to 0x000A under a scene
  condition (`(AX-0x000C)==0x000C && Byte1017&0x10`), calls `76AC` (cursor frame), compares AX with
  `Word3A98`, re-syncs via `7C6E`, stores the new row, walks to the next element (`7760` = 94A7 with
  AX+2), loads the row descriptor words `Word391D/3925/392D`, copies words DS→ES and updates the
  string-chain cursors `SsUInt16[0x540B]/[0x5409]`.
- **Purpose:** Moves the on-screen text cursor (label/row engine) to a new row and refreshes its
  derived state.
- **How it works:** see summary line — the row change triggers `7C6E` (`ResetRowCursorState`) and an
  element fetch through `94A7`.
- **Inputs/outputs:** in: AX = scene id (via 76F8). out: updates `Word3A98`, `Word53E4`, string cursors.
- **Callers/callees:** callees 76AC, 7C6E, 94A7 (7760). Called from 017E.1.cs:624 and internally.
- **Untested paths:** none recorded here.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper; called via `unknown_017E_76FB_08EDBEntry` thunks.

### unknown_017E_7760_08F40 — candidate name: `FetchElementSkippingTwo`
- **Address:** 017E:7760 (linear 0x08F40).
- **What it is:** `AX += 2;` then tail-jumps into `94A7` (`FetchSetElement`).
- **Purpose:** Skips the first word of the current element (fetches element #2) in one instruction.
- **Callers/callees:** called from 76FB; tail-calls 94A7. No wrapper.
- **Confidence:** high.

### unknown_017E_79B9_09199 — candidate name: `UpdateByte0014FromScene`
- **Address:** 017E:79B9 (linear 0x09199).
- **What it is:** If `(Word53E2 - 0x10) < 0x10`, reads the byte at
  `DS:[Word53E0 + 0x0F]` into `Byte0014`.
- **Purpose:** Publishes a per-scene flag byte (scene ids 0x10–0x1F) for other subsystems.
- **Inputs/outputs:** in: `Word53E2` scene id. out: `Byte0014`.
- **Callers/callees:** called from 805A (`ExecuteSceneScript`, line 936 region: `NearCall 79B9`).
- **Untested paths:** none.
- **Confidence:** medium.

  *unknown_017E_79B9_09199_Asm — boilerplate adapter, no logic.*

### unknown_017E_7AD2_092B2 — candidate name: `ScopedSceneModeGuard`
- **Address:** 017E:7AD2 (linear 0x092B2).
- **What it is:** Saves `Word53E2/5402`, forces scene = 0x10 and flag = 0x80, sets SI=0xDE8A
  (a word table in CS/DS), calls `805A` (`ExecuteSceneScript`), then restores the saved values.
- **Purpose:** Runs the script interpreter in a fixed "scene 0x10" mode without disturbing the
  caller's scene state.
- **Callers/callees:** called from 86BB. Callee: 805A.
- **Untested paths:** whatever 805A throws propagates.
- **Confidence:** medium.

  *unknown_017E_7AD2_092B2_Asm — boilerplate adapter, no logic.*

### unknown_017E_7B9E_0937E — candidate name: `RefreshSceneContent`
- **Address:** 017E:7B9E (linear 0x0937E).
- **What it is:** Calls `4232` (input/flush, part 1), then if `Word53E2 != -1`: calls `76FB`
  (`UpdateTextCursorRow`) and `7CB9` (`FetchRowAndAppend`); branches on `Word53DC`: zero → walks
  the `Word5407` row list (7E0B, 9439, tail 9836); else SI=0x33DB → `97D0` (box test → driver 0124).
- **Purpose:** Re-renders the current scene's text content after a state change.
- **Callers/callees:** called from 805A (untested-return path 017E:8185) and 017E.3.cs:1791 (tail).
- **Untested paths:** `FailAsUntested` return at 017E:7BB9.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_7C6E_0944E — candidate name: `ResetRowCursorState`
- **Address:** 017E:7C6E (linear 0x0944E).
- **What it is:** Clears `Word504A`, masks `Byte5410 &= 0x3F`, consumes (pops) `Word5407`; if the
  consumed pointer is 0 it returns early, otherwise sets SI=0x33E9, zeroes `Word33F1/33FF`, calls
  `97AA` (box test → driver 012A).
- **Purpose:** Reset helper run by `UpdateTextCursorRow` when the row cursor moved.
- **Callers/callees:** callee 97AA; called from 76FB.
- **Untested paths:** `FailAsUntested` return at 017E:7C8E.
- **Confidence:** medium.

  *unknown_017E_7C6E_0944E_Asm — boilerplate adapter, no logic.*

### unknown_017E_7C9B_0947B — candidate name: `ClearPendingRowState`
- **Address:** 017E:7C9B (linear 0x0947B).
- **What it is:** Clears 8 globals (the row/scene scratch state), consumes `Word5405`; if non-zero,
  SI=0x7D37 → `A5CA` (remove record from the callback table).
- **Purpose:** Full reset of the row-cursor state; also removes the pending scene render callback.
- **Callers/callees:** called from 017E.1.cs:194 (`0x07F3` region). Callee: A5CA.
- **Untested paths:** none recorded here.
- **Confidence:** medium.

  *unknown_017E_7C9B_0947B_Asm — boilerplate adapter, no logic.*

### unknown_017E_7CB9_09499 — candidate name: `FetchRowAndAppend`
- **Address:** 017E:7CB9 (linear 0x09499).
- **What it is:** Fetches the next text row: SI=Word5409, ES=Word5FD9; calls `7D00` (`GetRowOffset`)
  for the row's byte offset; sets `Byte5410=0xC0` and `Word540D = Byte53CA*4`; advances SI past the
  row's string data; calls `7D1D` (`SkipStrings`); stores `Word5407 = Word5405 = SI`; if the list is
  empty and `Byte00B6 <= 0`, calls `129B` (other file) and conditionally `A590` (`ScheduleCallback`).
- **Purpose:** Appends one row of text data to the pending row buffer and schedules rendering.
- **Callers/callees:** callees 7D00, 7D1D, A590, 017E:129B. Caller: 7B9E.
- **Untested paths:** none recorded here.
- **Confidence:** medium.

  *unknown_017E_7CB9_09499_Asm — boilerplate adapter, no logic.*

### unknown_017E_7D00_094E0 — candidate name: `GetRowOffset`
- **Address:** 017E:7D00 (linear 0x094E0).
- **What it is:** Returns BP = the byte offset of the current text row: if `Byte540F != 0`
  (cursor frame active) BP = (frame−1)*2, else call `AFDD` (part 2 file tail region) provides it;
  then BP += `Word53E4`.
- **Purpose:** Single source of truth for "where does the current row live in the string data".
- **Callers/callees:** called from 7CB9. Callee: AFDD.
- **Confidence:** medium.

  *unknown_017E_7D00_094E0_Asm — boilerplate adapter, no logic.*

### unknown_017E_7D1D_094FD — candidate name: `SkipStrings`
- **Address:** 017E:7D1D (linear 0x094FD).
- **What it is:** Advances SI past CX (=0x20) NUL-terminated strings in DS.
- **Purpose:** String-chain cursor advance used when consuming row text.
- **Callers/callees:** called from 7CB9.
- **Confidence:** high (simple scan loop).

  *unknown_017E_7D1D_094FD_Asm — boilerplate adapter, no logic.*

### unknown_017E_7D37_09517 — candidate name: `SceneRenderRoutine`
- **Address:** 017E:7D37 (linear 0x09517).
- **What it is:** The big scene render routine registered in the `A53F` callback scheduler dispatch
  (case offset 0x7D37). Calls `76F8` (loads scene id), scans ES:SI for the 0xFF sentinel, loops
  `7D00`/`7D1D` to walk rows/strings, and finishes via `A6E2`/`9849`/`A738`.
- **Purpose:** Draws one full scene frame (all its text rows) when the scheduler fires it.
- **Callers/callees:** dispatched indirectly through `A53F` (callback table entry {…, 7D37}); callees
  76F8, 7D00, 7D1D, A6E2, 9849, A738. Also targeted directly via `SI=0x7D37` in 7C9B/8D11.
- **Untested paths:** `FailAsUntested` return at 017E:7DCF.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_7E0B_095EB — candidate name: `GuardedSceneLoadAndBoxInit`
- **Address:** 017E:7E0B (linear 0x095EB).
- **What it is:** `push SI; call 76F8; pop SI;` then tail-jumps into 7E10 — preserves SI across the
  scene-id load.
- **Purpose:** Entry adapter so the scene-id load doesn't clobber the caller's SI.
- **Callers/callees:** called from 7B9E. Tail-calls 7E10.
- **Confidence:** high.
- **Note:** no `_Asm` wrapper.

### unknown_017E_7E10_095F0 — candidate name: `ComputeBboxFromRowHeights`
- **Address:** 017E:7E10 (linear 0x095F0).
- **What it is:** Builds the scene bounding box: calls `7E4E` (run decoder), optionally `7E91`
  (extreme finder), copies the row-height words `Word33E9..` into the box at `Word5E53+2`, clamps
  `Word5E59 <= 0x98`, then calls `97AA` (box test) and `7F32` (row render).
- **Purpose:** Computes min/max extents of the scene's text rows and drives the box-dependent render.
- **Callers/callees:** callees 7E4E, 7E91, 97AA, 7F32. Caller: 7E0B.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_7E4E_0962E — candidate name: `DecodeRunListToWindow`
- **Address:** 017E:7E4E (linear 0x0962E).
- **What it is:** RLE/run decoder: decodes NUL-terminated run descriptions from DS into the window
  buffer at ES:DI = 0x5114, using the pointer table `SsUInt16[0x540B]`; writes the decoded count to
  `SsUInt16[0x5112]` (= `Word5112`).
- **Purpose:** Turns the compressed row/string run list into contiguous word data for display.
- **Callers/callees:** called from 7E10. Writes `Word5112` (consumed by 7F32).
- **Confidence:** medium.

  *unknown_017E_7E4E_0962E_Asm — boilerplate adapter, no logic.*

### unknown_017E_7E91_09671 — candidate name: `FindExtremeRowExtent`
- **Address:** 017E:7E91 (linear 0x09671).
- **What it is:** Sets `Word5E53=0x13F`, `Word5E55=0xC7`, `Word5E57=Word5E59=0`, then calls `7EBC`
  twice (SI=0x504A/DI=0x5112 and swapped).
- **Purpose:** Finds the max row extents by comparing the two buffers in both orientations.
- **Callers/callees:** callee 7EBC; called from 7E10.
- **Confidence:** medium.

  *unknown_017E_7E91_09671_Asm — boilerplate adapter, no logic.*

### unknown_017E_7EBC_0969C — candidate name: `CompareWordArrays`
- **Address:** 017E:7EBC (linear 0x0969C).
- **What it is:** Nested CX loops comparing `UInt16[DS:SI]` against `UInt16[ES:DI]` with a flag
  trick ((AL&0x40) early-out); calls `7EE2` per comparison.
- **Purpose:** Element-wise compare that feeds the bounding-box max tracker.
- **Callers/callees:** callee 7EE2; called from 7E91.
- **Confidence:** medium.

  *unknown_017E_7EBC_0969C_Asm — boilerplate adapter, no logic.*

### unknown_017E_7EE2_096C2 — candidate name: `TrackMaxExtent`
- **Address:** 017E:7EE2 (linear 0x096C2).
- **What it is:** Bounding-box max tracker: reads a run length at SI, computes
  word1 = AX+`Word33E9`, word2 = AX+`Word33EB`, and maxes `SsUInt16[0x5E57]/[0x5E59]` (max x / max y).
- **Purpose:** Keeps the box's max corner up to date during the compare loops.
- **Callers/callees:** called from 7EBC.
- **Confidence:** high.

  *unknown_017E_7EE2_096C2_Asm — boilerplate adapter, no logic.*

### unknown_017E_7F32_09712 — candidate name: `RenderSetRowsViaDriver`
- **Address:** 017E:7F32 (linear 0x09712).
- **What it is:** Copies `3*Word5112+2` bytes from 0x504A to 0x5112 (DS=ES), then for each of the
  `Word5112` row records: reads 3 bytes {row, col, ?}, builds the parameter block
  (BP=(row-1)*2, DX=col+`Word33E9`, BX=?+`Word33EB`), resolves the set pointer through the
  pointer table at `Word5FD7/5FD9`, and far-calls the driver at `SS:[0x441C] = 1CFC:0112`.
- **Purpose:** Hands each decoded row to the graphics driver (segment 1CFC, function 0112) for
  drawing.
- **How it works:** the driver call returns SS = result segment which becomes the new DS; loop over
  all rows.
- **Callers/callees:** called from 7E10. Callee: far 1CFC:0112 (`unknown_1CFC_0112_1D0D2`).
- **Untested paths:** `FailAsUntested` if the far-call target table `[441E:441C]` is not 1CFC:0112
  (generator check, line ~0x7F7C).
- **Confidence:** medium.

  *unknown_017E_7F32_09712_Asm — boilerplate adapter, no logic.*

### unknown_017E_805A_0983A — candidate name: `ExecuteSceneScript`
- **Address:** 017E:805A (linear 0x0983A).
- **What it is:** The main script interpreter: calls `79B9`, sets `Word53FE=0xC056`, then loops over
  a word list at SI until the 0xFFFF sentinel; per word it tests the high bits of the low byte and
  dispatches: opcode bytes feed `82B6` (`DecodeWordTableToStack`), high-bit-set words trigger
  side-quests (`2CFB`, `7B9E`, indirect call through the `0x8197` jump table), and terminator words
  exit with CF set.
- **Purpose:** Executes the demo's per-scene command script (the word tables embedded in the data
  segment).
- **How it works:** word walk with `AL&0x80` / `AL&0x40` flag tests; `AH << 1 | AH >> 7` twice then
  `&3` builds a sub-opcode passed to 82B6; multiple `FailAsUntested` exits.
- **Callers/callees:** called from 7AD2, and via `SI=0x7D37`-style entries elsewhere. Callees: 79B9,
  82B6, 2CFB, 7B9E, 9C16, 6FC7, indirect table at 0x8197.
- **Untested paths:** 017E:80A1 (2CFB), 017E:80E0/80E3 (9C16), 017E:80BD (9C16), 017E:810E (6FC7),
  017E:8185 (7B9E), indirect call at 017E:812D (jump table 0x8197+2·AX).
- **Confidence:** medium.

  *unknown_017E_805A_0983A_Asm — boilerplate adapter, no logic.*

### unknown_017E_823B_09A1B — candidate name: `FetchVariableWidthWord`
- **Address:** 017E:823B (linear 0x09A1B).
- **What it is:** Reads a variable-length encoded word from DS:SI: a byte ≥ 0x80 encodes a 16-bit
  value across 2–3 bytes; small bytes are single-byte values.
- **Purpose:** The script bytecode's immediate-operand fetcher used by `805A`/`82B6`.
- **Callers/callees:** called from 82B6 (and the 805A family).
- **Confidence:** high.

  *unknown_017E_823B_09A1B_Asm — boilerplate adapter, no logic.*

### unknown_017E_8260_09A40 — candidate name: `DispatchModulo32`
- **Address:** 017E:8260 (linear 0x09A40).
- **What it is:** `BX &= 0x1F` then an unmodelled indirect jump (jump table).
- **Purpose:** 32-way opcode dispatch inside the script interpreter.
- **Untested paths:** the whole function is the `FailAsUntested` indirect jump.
- **Confidence:** low (target table unknown).
- **Note:** no `_Asm` wrapper.

### unknown_017E_82B6_09A96 — candidate name: `DecodeWordTableToStack`
- **Address:** 017E:82B6 (linear 0x09A96).
- **What it is:** `SP -= 0x32`; decodes a record of words via `823B` from the table pointed to by
  `[DS:AX-0x3BEA]` (index AX<<1), collects the words with bit 0x80 set, stops at the 0xFF sentinel.
- **Purpose:** Builds a parameter block on the stack for a script command.
- **Callers/callees:** called from 805A. Callee: 823B.
- **Untested paths:** `FailAsUntested` returns at 017E:82D3 and 017E:82F6.
- **Confidence:** medium.

  *unknown_017E_82B6_09A96_Asm — boilerplate adapter, no logic.*

### unknown_017E_835B_09B3B — candidate name: `InitModeTableB005`
- **Address:** 017E:835B (linear 0x09B3B).
- **What it is:** Sets up registers (BP=0x43DC, CX=0x12, BX=8) and calls `B005` (another file),
  then falls into the 8382 region.
- **Purpose:** Re-initialises the 0x43DC table (18 entries, stride 8) used by the timer gate.
- **Callers/callees:** called from 8382. Callee: 017E:B005.
- **Untested paths:** untested tail into 8382's flow.
- **Confidence:** low.
- **Note:** no `_Asm` wrapper.

### unknown_017E_8382_09B62 — candidate name: `TimerGateTick`
- **Address:** 017E:8382 (linear 0x09B62).
- **What it is:** Gate logic on `Byte5FE2/5FE3`, `Word5FE8`, `Word54BF`: compares a delta against
  0xC8 (200 ticks), may call `835B` to re-init the table, updates `Word43F0`, and tail-jumps to
  `842D` (another file).
- **Purpose:** Frame-rate/timing gate that decides when the demo advances.
- **Callers/callees:** called from `A53F` (scheduler). Callees: 835B, 017E:842D.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_83C7_09BA7 — candidate name: `RaiseDriverEvent4`
- **Address:** 017E:83C7 (linear 0x09BA7).
- **What it is:** `call 8499` (`QueryDriverState`); AL=4; tail-jumps to `842D`.
- **Purpose:** Notifies the graphics driver of event 4 after refreshing driver state.
- **Callers/callees:** called from 017E.1.cs:278. Callees: 8499, 017E:842D.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_845D_09C3D — candidate name: `WaitDriverIdleOrSleep`
- **Address:** 017E:845D (linear 0x09C3D).
- **What it is:** Calls `84A8` (mode validator): if CF is set or `Word5FDC|Word5FDE != 0`, jump to
  `845C` (another file); otherwise sleep CX=0x9C50 (40000) via `BA52` (another file).
- **Purpose:** Waits for the graphics driver to finish before touching it, with a fallback delay.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_8472_09C52 — candidate name: `RaiseDriverEventWithOffset`
- **Address:** 017E:8472 (linear 0x09C52).
- **What it is:** `call 8499`; AX += 0x44; calls `BA15` (another file); `Byte5FE0 = AL`.
- **Purpose:** Driver-event helper that passes a 0x44-based offset to the driver and records the
  result byte.
- **Callers/callees:** called from 017E.3.cs:1900. Callees: 8499, 017E:BA15.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_8499_09C79 — candidate name: `QueryDriverState`
- **Address:** 017E:8499 (linear 0x09C79).
- **What it is:** `Byte5FE1 = 0`; far-call through the table `SS:[0x44BC] = 209E:0109`;
  `Byte5FE3 = AL`.
- **Purpose:** Asks the graphics driver (segment 209E/1CFC family, function 0109) for its current
  state byte.
- **Callers/callees:** called from 83C7, 8472, and 017E.1.cs:83. Callee: 209E:0109
  (`unknown_209E_0109`).
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_84A8_09C88 — candidate name: `ValidateGraphicsMode`
- **Address:** 017E:84A8 (linear 0x09C88).
- **What it is:** Validates `Byte3EC0` (requires bit 0x10 and the low 2 bits pattern) and sets CF
  accordingly.
- **Purpose:** "Is the graphics mode in a state where action X is allowed?" predicate.
- **Callers/callees:** called from 845D, 017E.3.cs:1052 and 017E.3.cs:1888.
- **Confidence:** medium.

  *unknown_017E_84A8_09C88_Asm — boilerplate adapter, no logic.*

### unknown_017E_86BB_09E9B — candidate name: `SetFlag00B3ScopedScript`
- **Address:** 017E:86BB (linear 0x09E9B).
- **What it is:** `Byte00B3 |= 0x80`, calls `7AD2` (`ScopedSceneModeGuard`), restores the byte.
- **Purpose:** Runs the scene-0x10 script with a sticky high-bit flag set only for its duration.
- **Callers/callees:** callee 7AD2.
- **Confidence:** medium.

  *unknown_017E_86BB_09E9B_Asm — boilerplate adapter, no logic.*

### unknown_017E_8904_0A0E4 — candidate name: `ReadWordFromEsDi`
- **Address:** 017E:8904 (linear 0x0A0E4).
- **What it is:** Saves DX, calls `895D` (`ProjectPointOffset`), returns the byte at `ES:[DI]`.
- **Purpose:** Small accessor pairing projection math with a buffer read.
- **Callers/callees:** callee 895D.
- **Confidence:** medium.

  *unknown_017E_8904_0A0E4_Asm — boilerplate adapter, no logic.*

### unknown_017E_890D_0A0ED — candidate name: `CopyRecordEntries`
- **Address:** 017E:890D (linear 0x0A0ED).
- **What it is:** Copies CX three-byte entries {byte, word} from ES:DI to DS:SI, wrapping around at
  BP (a ring buffer).
- **Purpose:** Bulk copy of small variable records between the two buffers with wraparound.
- **Callers/callees:** called from 893E.
- **Confidence:** medium.

  *unknown_017E_890D_0A0ED_Asm — boilerplate adapter, no logic.*

### unknown_017E_893E_0A11E — candidate name: `ClampAndFillRecords`
- **Address:** 017E:893E (linear 0x0A11E).
- **What it is:** Clamps BX to >= −0x62, sets SI=0x66F6 (scratch decoder buffer), and loops calling
  `890D`.
- **Purpose:** Normalises a count then fills the scratch record area.
- **Callers/callees:** callee 890D.
- **Confidence:** medium.

  *unknown_017E_893E_0A11E_Asm — boilerplate adapter, no logic.*

### unknown_017E_895D_0A13D — candidate name: `ProjectPointOffset`
- **Address:** 017E:895D (linear 0x0A13D).
- **What it is:** Calls `8972` (signed table lookup), forms DI = `Word60C7` + result, multiplies
  (Mul16 BP × result), doubles AX with a flag fixup.
- **Purpose:** Isometric/perspective projection of a point: the core math of the demo's coordinate
  transform (matches the `projectionMath` note in `funcs.h`).
- **Callers/callees:** callees 8972, Mul16; called from 8904, 8997.
- **Confidence:** medium.

  *unknown_017E_895D_0A13D_Asm — boilerplate adapter, no logic.*

### unknown_017E_8972_0A152 — candidate name: `SignedTableLookup`
- **Address:** 017E:8972 (linear 0x0A152).
- **What it is:** Indexes the 8-byte records at 0x63DE/0x63E0 by BX (index = BX*8), with a negate
  path for negative BX.
- **Purpose:** Perpendicular-offset table for the projection math.
- **Callers/callees:** called from 895D.
- **Confidence:** medium.

  *unknown_017E_8972_0A152_Asm — boilerplate adapter, no logic.*

### unknown_017E_8997_0A177 — candidate name: `DivideProjectedOffset`
- **Address:** 017E:8997 (linear 0x0A177).
- **What it is:** Calls `895D`, then divides: Div16(BP, DX<<16).
- **Purpose:** The divide half of the projection (screen-space scaling).
- **Callers/callees:** callees 895D, Div16.
- **Confidence:** medium.

  *unknown_017E_8997_0A177_Asm — boilerplate adapter, no logic.*

### unknown_017E_8D11_0A4F1 — candidate name: `RemoveTwoSentinelEntries`
- **Address:** 017E:8D11 (linear 0x0A4F1).
- **What it is:** Removes the first entry matching SI=0x8D8A from the callback table (`A5CA`), then
  again for SI=0x91EE.
- **Purpose:** Detaches two known scene callbacks (0x8D8A and 0x91EE are themselves script entry
  points that get scheduled).
- **Callers/callees:** called from 017E.1.cs:192. Callee: A5CA.
- **Confidence:** medium.

  *unknown_017E_8D11_0A4F1_Asm — boilerplate adapter, no logic.*

### unknown_017E_93E7_0ABC7 — candidate name: `StageSegment5FEC`
- **Address:** 017E:93E7 (linear 0x0ABC7).
- **What it is:** `push Word5FEC; pop Word5FF0` — publishes the staged DS segment (Word5FEC) into
  the "current" segment slot.
- **Purpose:** One half of the DS/ES staging pair used around scene-script far calls.
- **Callers/callees:** called from 017E.1.cs:124, 017E.3.cs:419.
- **Confidence:** medium.

  *unknown_017E_93E7_0ABC7_Asm — boilerplate adapter, no logic.*

### unknown_017E_93F0_0ABD0 — candidate name: `StageSegment5FEE`
- **Address:** 017E:93F0 (linear 0x0ABD0).
- **What it is:** `push Word5FEE; pop Word5FF0` — the ES-side counterpart of 93E7.
- **Callers/callees:** called from 017E.3.cs:369, 017E.3.cs:2074.
- **Confidence:** medium.

  *unknown_017E_93F0_0ABD0_Asm — boilerplate adapter, no logic.*

### unknown_017E_93F9_0ABD9 — candidate name: `ExecuteSceneCommands`
- **Address:** 017E:93F9 (linear 0x0ABD9).
- **What it is:** The scene-script dispatcher: swaps `Word5FEE`, then a large computed switch on BP
  (~33 targets: 0x081B, 0x09F1, 0x0C4F, 0x0D5A … 0x13C4, plus 0x940F, 0x97A2) selects which
  driver/scene operation runs.
- **Purpose:** Central "command opcode" switch for the scene command stream; every command in the
  script language funnels through here.
- **Callers/callees:** called from 944D and 017E.1.cs:107. Callee targets are mostly other functions
  in the 017E.1 region and far calls into 1CFC.
- **Untested paths:** unmodelled switch arms surface as FailAsUntested inside the targeted functions.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper; entry via `unknown_017E_93F9_0ABD9Entry`.

### unknown_017E_940F_0ABEF — candidate name: `NotifyDriverFlush0118`
- **Address:** 017E:940F (linear 0x0ABEF).
- **What it is:** ES=Word5FF0; far-call through `SS:[0x4424] = 1CFC:0118`.
- **Purpose:** Thin stub for driver function 0118 (flush/commit of the staged segment).
- **Callers/callees:** called from 017E.1.cs (many: 081E, 082D, 084A, 0855…), 017E.3.cs:420;
  also a dispatch target of 93F9. Callee: 1CFC:0118.
- **Confidence:** medium.

  *unknown_017E_940F_0ABEF_Asm — boilerplate adapter, no logic.*

### unknown_017E_9418_0ABF8 — candidate name: `DriverCall015A`
- **Address:** 017E:9418 (linear 0x0ABF8).
- **What it is:** AL=0x0C; ES=Word5FEE, DS=Word5FEC; BP=0x54BF; far-call `SS:[0x447C] = 1CFC:015A`.
- **Purpose:** Stub for driver function 015A with a 0x54BF-parameter block. Also a dispatch target
  of the A53F scheduler (callback record {…, 0x0C?} → here).
- **Callers/callees:** 93F9 switch target. Callee: 1CFC:015A.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_9439_0AC19 — candidate name: `DriverCall0160`
- **Address:** 017E:9439 (linear 0x0AC19).
- **What it is:** `if (Word5FEC != Word5FEE) far-call SS:[0x4484] = 1CFC:0160`.
- **Purpose:** Conditionally runs driver function 0160 only when the two staged segments differ
  (i.e. a real segment switch happened).
- **Callers/callees:** called from 7B9E, 017E.1.cs:121. Callee: 1CFC:0160.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_944D_0AC2D — candidate name: `DriverSequence0151_0160`
- **Address:** 017E:944D (linear 0x0AC2D).
- **What it is:** `Byte60AF = 0x80`; calls `93F9` (command dispatch); far `SS:[0x4470] = 1CFC:0151`;
  calls `9826` (driver 012D); far 1CFC:0160; `Byte60AF = 0`.
- **Purpose:** A fixed driver command sequence (begin-flagged): runs one scene command then the
  0151/012D/0160 trio.
- **Callers/callees:** called from 017E.1.cs:120. Callees: 93F9, 9826, far 1CFC:0151/0160.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_94A0_0AC80 — candidate name: `LoadZeroElementIndex`
- **Address:** 017E:94A0 (linear 0x0AC80).
- **What it is:** `AX = 0;` falls through into `94A4`/`94A7`.
- **Purpose:** Fetch set element #0.
- **Confidence:** high.
- **Note:** no `_Asm` wrapper.

### unknown_017E_94A4_0AC84 — candidate name: `LoadConstWordElementIndex`
- **Address:** 017E:94A4 (linear 0x0AC84).
- **What it is:** `AX = word at CS:0xAC85` (an inline word literal immediately after the jump);
  falls through into `94A7`.
- **Purpose:** Fetch a set element by a compile-time-constant index baked in next door.
- **Callers/callees:** called from 98D8, 99AF, 017E.3.cs.
- **Confidence:** high.
- **Note:** no `_Asm` wrapper.

### unknown_017E_94A7_0AC87 — candidate name: `FetchSetElement`
- **Address:** 017E:94A7 (linear 0x0AC87).
- **What it is:** THE set-element engine: swaps `Word3E0C`; if the requested element differs from the
  current one, indexes the table `[DS:AX*4 + 0x5E63]` to get (offset, segment); segment==0 means
  "not loaded" → allocate via `BA15` (through `94E5`, or `950F` when >2, or far
  `SS:[0x4454] = 1CFC:013C`); otherwise free/merge with `950F`; sets `Word5FD7/5FD9` to the current
  set; tail-jumps to `950E` (another file).
- **Purpose:** Loads/allocates the data block ("set") for element index AX and makes it the current
  one (DS=Word5FD9 data segment, offset in Word5FD7).
- **Callers/callees:** one of the most-called functions in the demo — called from 7760, 805A, 98D8,
  99AF, 017E.1.cs (0x0824, 0x0833, 0x0867, 0x0873, 0x091B, 0x09AD, 0x09C0, 0x09E5, 0x401C…),
  017E.3.cs (0x085E, 0x09CC, 0x2B9D, 0x2C59). Callees: 94E5, 950F, BA15, far 1CFC:013C, 950E.
- **Untested paths:** none inside itself; failures propagate from callees.
- **Confidence:** medium-high.
- **Note:** no `_Asm` wrapper; entry via `unknown_017E_94A7_0AC87Entry`.

### unknown_017E_950F_0ACEF — candidate name: `ExpandSetEntries`
- **Address:** 017E:950F (linear 0x0ACEF).
- **What it is:** Scans the words at `[ES:SI]`; per entry far-calls `SS:[0x440C] = 1CFC:0106` to
  expand RLE entries; on the equal case tail-jumps to `950E`.
- **Purpose:** Materialises a compressed set block by letting the driver expand each entry.
- **Callers/callees:** called from 94A7. Callee: 1CFC:0106 (`unknown_1CFC_0106`).
- **Confidence:** medium.

  *unknown_017E_950F_0ACEF_Asm — boilerplate adapter, no logic.*

### unknown_017E_9559_0AD39 — candidate name: `ResolveElementPointer`
- **Address:** 017E:9559 (linear 0x0AD39).
- **What it is:** SI = `Word5FD7` + `UInt16[DS: index + SI]` where index = AX<<1 — walks the current
  set's pointer table to find element AX's data pointer.
- **Purpose:** Low-level "give me the address of element AX in the current set".
- **Callers/callees:** called from 9567, 9959, 017E.1.cs:367, 017E.3.cs:1822.
- **Confidence:** medium.

  *unknown_017E_9559_0AD39_Asm — boilerplate adapter, no logic.*

### unknown_017E_9567_0AD47 — candidate name: `AdjustElementPosition`
- **Address:** 017E:9567 (linear 0x0AD47).
- **What it is:** Calls `9559`, then adjusts: AX >>= 1 with fixups; BX -= sign-extended byte from the
  element header.
- **Purpose:** Position adjustment (halving + origin offset) applied to element coordinates.
- **Callers/callees:** callee 9559.
- **Confidence:** medium.

  *unknown_017E_9567_0AD47_Asm — boilerplate adapter, no logic.*

### unknown_017E_9580_0AD60 — candidate name: `WalkWordListToDriver`
- **Address:** 017E:9580 (linear 0x0AD60).
- **What it is:** Loops over a word list at DS:SI; the 0xFFFF sentinel diverts to `95D1`; element
  pairs are handled by `9594`.
- **Purpose:** Driver-side walk of an element list (e.g. draw each of N elements).
- **Callers/callees:** called from 017E.1.cs (0x0855-region tails, 0x09C6, 0x09E5) and 017E.3.cs.
  Callees: 9594.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_9594_0AD74 — candidate name: `DispatchWordListPair`
- **Address:** 017E:9594 (linear 0x0AD74).
- **What it is:** BP = (AX & 0x1FF) << 1 table walk; then either far-call `SS:[0x4418] = 1CFC:010F`
  or the local `L_95D2` path (Div16 twice, `960A`, far `SS:[0x4490] = 1CFC:0169`).
- **Purpose:** Per-pair dispatch inside a word list: either let the driver transform it (010F) or do
  the local divide+RLE-decode path.
- **Callers/callees:** called from 9580, 965D, 017E.1.cs (0x083F, 0x08B2-region, 0x09B7, 0x4057).
  Callees: 960A, far 1CFC:010F/0169.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_960A_0ADEA — candidate name: `DecodeRleToScratch`
- **Address:** 017E:960A (linear 0x0ADEA).
- **What it is:** RLE decoder into the scratch buffer at 0x66F6: literal vs repeat runs decided by a
  high-bit escape byte.
- **Purpose:** Decompresses an element's pixel/word data on demand.
- **Callers/callees:** called from 9594 (L_95D2 path). Writes 0x66F6 (consumed by 893E's fill).
- **Confidence:** medium.

  *unknown_017E_960A_0ADEA_Asm — boilerplate adapter, no logic.*

### unknown_017E_965D_0AE3D — candidate name: `CallDispatchPreserveBxDx`
- **Address:** 017E:965D (linear 0x0AE3D).
- **What it is:** Saves BX/DX, calls `9594`, restores, returns.
- **Purpose:** Calling-convention shim: `9594` clobbers BX/DX.
- **Callers/callees:** callee 9594.
- **Confidence:** high.

### unknown_017E_9665_0AE45 — candidate name: `CallDriver0112PreserveBxDx`
- **Address:** 017E:9665 (linear 0x0AE45).
- **What it is:** Saves BX/DX, calls `966D`, restores, returns.
- **Purpose:** Same shim around the driver-0112 path.
- **Callers/callees:** called from 017E.1.cs:472, 017E.1.cs:475. Callee: 966D.
- **Confidence:** high.

### unknown_017E_966D_0AE4D — candidate name: `CallDriver0112ViaPointerTable`
- **Address:** 017E:966D (linear 0x0AE4D).
- **What it is:** ES=Word5FF0, SI=Word5FD7, DS=Word5FD9; SI += pointer table entry (AX<<1); reads
  the element header {pointer, length}; BP=0x5E53; far-call `SS:[0x441C] = 1CFC:0112`; result SS
  becomes DS; tail-jumps `9690`.
- **Purpose:** The canonical "draw element AX from the current set" driver call.
- **Callers/callees:** called from 9665, 9691, 99FB (loop). Callee: 1CFC:0112.
- **Untested paths:** FailAsUntested if `[441E:441C] != 1CFC:0112`.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_9691_0AE71 — candidate name: `CallDriver0112UntilSentinel`
- **Address:** 017E:9691 (linear 0x0AE71).
- **What it is:** Loop: read word at DS:SI; if it equals 0xFFFF return (via 9690); else push SI,
  swap into {BX,AX} order, call `966D` (driver 0112), pop SI, advance and repeat.
- **Purpose:** Draws a whole 0xFFFF-terminated list of elements by repeatedly calling the driver.
- **Callers/callees:** callee 966D.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_96A5_0AE85 — candidate name: `CallDriver0112HalvedOffset`
- **Address:** 017E:96A5 (linear 0x0AE85).
- **What it is:** Like `966D` but the element's length is halved before the call: `AH &= 0x0F;
  AX >>= 1; DX -= AX;` and `BX -= AX>>1` — a "draw half" variant.
- **Purpose:** Draws element AX with reduced extent (e.g. animation frames or shadow copies).
- **Callers/callees:** called from 017E.1.cs:487, 017E.1.cs:500, 017E.1.cs:507. Callee: 1CFC:0112.
- **Untested paths:** FailAsUntested if `[441E:441C] != 1CFC:0112`.
- **Confidence:** medium.

  *unknown_017E_96A5_0AE85_Asm — boilerplate adapter, no logic.*

### unknown_017E_96D4_0AEB4 — candidate name: `CompositeTransformSequence`
- **Address:** 017E:96D4 (linear 0x0AEB4).
- **What it is:** An elaborate stack-frame-math routine: far-call `SS:[0x4428] = 1CFC:011B`, computes
  offsets through SS frame pointers, far-call `SS:[0x4418] = 1CFC:010F`, then loops far-calling
  `SS:[0x4480] = 1CFC:015D`, ending in an unmodelled indirect far call.
- **Purpose:** Multi-stage transform of the current scene's element list (rotate/flip/scale family).
- **Callers/callees:** callees: 1CFC:011B, 010F, 015D.
- **Untested paths:** `FailAsUntested` indirect far call at 017E:9766.
- **Confidence:** low (deep stack-frame arithmetic only partially decoded).
- **Note:** no `_Asm` wrapper.

### unknown_017E_9776_0AF56 — candidate name: `DriverCall0121`
- **Address:** 017E:9776 (linear 0x0AF56).
- **What it is:** ES=Word5FF0, DS=Word5FF0… (sets ES=Word5FF4, DS=Word5FF0); far-call
  `SS:[0x4430] = 1CFC:0121`.
- **Purpose:** Thin stub for driver function 0121.
- **Callers/callees:** called from 017E.1.cs:393 and 017E.3.cs:421 (tail). Callee: 1CFC:0121.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_9796_0AF76 — candidate name: `DriverCall011BFromBuffer1440`
- **Address:** 017E:9796 (linear 0x0AF76).
- **What it is:** SI=0x1440; ES=Word5FF0; far-call `SS:[0x4428] = 1CFC:011B`.
- **Purpose:** Runs driver function 011B over the fixed buffer at 0x1440.
- **Callers/callees:** called from 017E.1.cs:464. Callee: 1CFC:011B.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_97A2_0AF82 — candidate name: `BoxTestWithBuffer1440`
- **Address:** 017E:97A2 (linear 0x0AF82).
- **What it is:** SI=0x1440; tail-jumps into `97AA` (`BoxTestAndDispatch012A`).
- **Purpose:** Runs the box-contains test with the 0x1440 buffer as the box source.
- **Confidence:** high.
- **Note:** no `_Asm` wrapper.

### unknown_017E_97A7_0AF87 — candidate name: `BoxTestWithBbox`
- **Address:** 017E:97A7 (linear 0x0AF87).
- **What it is:** SI=0x5E53 (the scene bounding box); tail-jumps into `97AA`.
- **Purpose:** Same box test with the live bounding box.
- **Callers/callees:** called from 99FB. Tail-calls 97AA.
- **Confidence:** high.
- **Note:** no `_Asm` wrapper.

### unknown_017E_97AA_0AF8A — candidate name: `BoxTestAndDispatch012A`
- **Address:** 017E:97AA (linear 0x0AF8A).
- **What it is:** Reads 4 words at DS:SI into {DX, BX, BP, AX}; BP = BP−DX; if that succeeds,
  AX = AX−BX; if that succeeds: ES=Word5FEC, DS=Word5FF4; far-call `SS:[0x443C] = 1CFC:012A`.
- **Purpose:** Signed box containment/intersection test; on success hands control to driver 012A.
- **Callers/callees:** called from 7C6E, 7E10, 97A2, 97A7. Callee: 1CFC:012A.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_97D0_0AFB0 — candidate name: `BoxTestAndDispatch0124`
- **Address:** 017E:97D0 (linear 0x0AFB0).
- **What it is:** Same shape as `97AA` but ES=Word5FF4, DS=Word5FEC and the far call is
  `SS:[0x4434] = 1CFC:0124`.
- **Purpose:** The sibling box test dispatching to driver 0124.
- **Callers/callees:** called from 7B9E, 017E.1.cs:523 (tail). Callee: 1CFC:0124.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_9826_0B006 — candidate name: `DriverCall012D`
- **Address:** 017E:9826 (linear 0x0B006).
- **What it is:** ES=Word5FEE, DS=Word5FEC; far-call `SS:[0x4440] = 1CFC:012D`.
- **Purpose:** Thin stub for driver 012D.
- **Callers/callees:** called from 944D. Callee: 1CFC:012D.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_9836_0B016 — candidate name: `AdvanceSceneWindow`
- **Address:** 017E:9836 (linear 0x0B016).
- **What it is:** If `(Word6001 - 0x98) >= 0x98`: SI=0x1440 → `9849`; else call `A720`
  (`DecrementCounterOrFatal`); then falls through.
- **Purpose:** Scrolls the scene window when the cursor passes the 0x98 boundary.
- **Callers/callees:** called from 7B9E (tail), 9B88, 017E.1.cs:508 (tail). Callees: 9849, A720.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_9846_0B026 — candidate name: `BoxTestEntryBbox`
- **Address:** 017E:9846 (linear 0x0B026).
- **What it is:** SI=0x5E53; falls through into `9849`.
- **Purpose:** Adapter that runs the 0x9849 box test on the live bounding box.
- **Callers/callees:** called from 99FB (0x9AED). Tail: 9849.
- **Confidence:** high.
- **Note:** no `_Asm` wrapper.

### unknown_017E_9849_0B029 — candidate name: `BoxTestDispatch0130`
- **Address:** 017E:9849 (linear 0x0B029).
- **What it is:** Reads 4 words at DS:SI; when `Byte3977 == 0` it takes a gate path that pushes 5
  words and calls `146D` (other file, untested); otherwise BP = BP−DX, AX = AX−BX; on success
  ES=Word5FEE, DS=Word5FEC, far-call `SS:[0x4444] = 1CFC:0130`.
- **Purpose:** Box test dispatching to driver 0130, with a mode gate for "no 3977" configurations.
- **Callers/callees:** called from 7D37, 9836, 9846. Callee: 1CFC:0130, 017E:146D.
- **Untested paths:** the `146D` call path when `Byte3977 == 0`.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_98D8_0B0B8 — candidate name: `QueuePopOldest`
- **Address:** 017E:98D8 (linear 0x0B0B8).
- **What it is:** Calls `94A4` (const-index element fetch); reads the queue count `Word47C8`; removes
  the oldest 0x11-byte entry at 0x47CA (memmove down, `|= 0x80` marks it); adjusts the 4 pointers at
  0x5395.
- **Purpose:** Pops the oldest pending render request off the 0x47CA FIFO.
- **Callers/callees:** callee 94A4. Push counterpart: 9959.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_9959_0B139 — candidate name: `QueuePushNewest`
- **Address:** 017E:9959 (linear 0x0B139).
- **What it is:** `Word47C8++`; fills the new 0x11-byte queue slot at 0x47CA with {DX, BX, AX, SI,
  +0C = 0}; calls `9559` to resolve/adjust an element pointer.
- **Purpose:** Enqueues a render request onto the FIFO.
- **Callers/callees:** callee 9559. Pop counterpart: 98D8.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_99AF_0B18F — candidate name: `QueueEntryTransform`
- **Address:** 017E:99AF (linear 0x0B18F).
- **What it is:** Calls `94A4`; copies 4 words DS→stack, adds DX/BX with sign selection; calls
  `99FB` (`QueueFlushBatch`); tail-jumps `99FA` (other file).
- **Purpose:** Applies a signed delta to a queue entry then flushes the batch.
- **Callers/callees:** callees 94A4, 99FB, 017E:99FA.
- **Confidence:** medium.

  *unknown_017E_99AF_0B18F_Asm — boilerplate adapter, no logic.*

### unknown_017E_99FB_0B1DB — candidate name: `QueueFlushBatch`
- **Address:** 017E:99FB (linear 0x0B1DB).
- **What it is:** The big queue-processing routine: calls `94A4`; if `Byte600F >= 0`, clamps the
  candidate against record bounds (`UInt16[DS:SI+6]`, `+2`, `+4`) and bails to `A720` when the box is
  invalid; then clamps the 0x5E53 window words against their bounds; calls `97A7` (`BoxTestWithBbox`);
  reserves 0x200 stack bytes; for each of the `Word47C8` queue entries tests overlap against the
  record table (`[SI], [SI+2], [SI+4], [SI+6], flag byte [SI+0x0C]`), collecting overlapping entry
  addresses; if any overlap, calls `9B47` (`FindFirstQueuedOverlap`) and for each hit clears
  `[BX-2]=0` and calls `966D` (driver 0112); finally, if `Word5FF6 == 0` calls `9846`, else calls
  `9AF2` (`ClipBoxAgainstRecord`).
- **Purpose:** Coalesces pending render requests: dedupes against the record table and draws each
  overlapping entry once through the driver.
- **Callers/callees:** called from 99AF. Callees: 94A4, 97A7, 9B47, 966D, 9846, 9AF2, A720.
- **Untested paths:** `FailAsUntested` untested near-call target via `Word3E0E` at 017E:9AB4 (must be
  0x9B47); `FailAsUntested` return from the 9AF2 call at 017E:9AD9; A720 push-path at 0x9A2D.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper (dispatched via `unknown_017E_99FB_0B1DBEntry`).

### unknown_017E_9AF2_0B2D2 — candidate name: `ClipBoxAgainstRecord`
- **Address:** 017E:9AF2 (linear 0x0B2D2).
- **What it is:** Inline cascade comparing the 4 words at DS:SI against the 4-word record at DS:DI
  (offsets +0, +2, +4, +6), clamping DX/BX/BP/word1 into the record's range, then `BP -= DX`; if the
  result is valid it does ES=Word5FEC, DS=Word5FEE and an unmodelled indirect far call at 0x9B3D;
  otherwise returns with AX = remaining height, SI advanced.
- **Purpose:** Clips a box to a record's extents (the per-item clip test used when flushing).
- **Callers/callees:** called from 99FB (0x9ADC). Callee: unmodelled far call at 017E:9B3D.
- **Untested paths:** `FailAsUntested` indirect far call at 017E:9B3D.
- **Confidence:** medium.

  *unknown_017E_9AF2_0B2D2_Asm — boilerplate adapter, no logic.*

### unknown_017E_9B47_0B327 — candidate name: `FindFirstQueuedOverlap`
- **Address:** 017E:9B47 (linear 0x0B327).
- **What it is:** Linear scan loop: reads the word at DS:SI, advances SI (DF-aware), ORs it with
  itself (zero test), decrements CX; returns when the sentinel/zero word is found or CX runs out
  (result flag pattern in AX).
- **Purpose:** Finds the first queued entry satisfying the caller's condition (used by `QueueFlushBatch`).
- **Callers/callees:** called from 99FB via the `Word3E0E` guard (must equal 0x9B47).
- **Confidence:** medium.

  *unknown_017E_9B47_0B327_Asm — boilerplate adapter, no logic.*

### unknown_017E_9B7B_0B35B — candidate name: `InitRowWindowState`
- **Address:** 017E:9B7B (linear 0x0B35B).
- **What it is:** Sets `Word53B4 = Word54BF` and `Word53B8 = 0x1770`.
- **Purpose:** Initialises row-window state before a text render pass.
- **Callers/callees:** called from 805A (0x8115 path).
- **Confidence:** medium.

  *unknown_017E_9B7B_0B35B_Asm — boilerplate adapter, no logic.*

### unknown_017E_9B88_0B368 — candidate name: `RenderTextRows`
- **Address:** 017E:9B88 (linear 0x0B368).
- **What it is:** Gates on `Word3A98-0x11`; uses tables at 0x3E3D/0x3E3F; when `Byte3977 == 0`
  calls `AFDD`, else parses the byte-string at 0x3E19 and per row calls `9BDC`
  (`ClampAndDrawRow`), finishing with `9836` (`AdvanceSceneWindow`).
- **Purpose:** Renders a block of text rows described by the 0x3E19 string table.
- **Callers/callees:** callees AFDD, 9BDC, 9836.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_9BDC_0B3BC — candidate name: `ClampAndDrawRow`
- **Address:** 017E:9BDC (linear 0x0B3BC).
- **What it is:** Clamps DX/BX against the bounds table 0x3E1D/0x3E1F, far-calls
  `SS:[0x4498] = 1CFC:016F`, and adjusts `Byte5FFC`.
- **Purpose:** Draws one clamped row through driver 016F.
- **Callers/callees:** called from 9B88, 017E.1.cs (0x0902, 0x0911). Callee: 1CFC:016F.
- **Confidence:** medium.

  *unknown_017E_9BDC_0B3BC_Asm — boilerplate adapter, no logic.*

### unknown_017E_9C16_0B3F6 — candidate name: `ResolveFramePointer`
- **Address:** 017E:9C16 (linear 0x0B3F6).
- **What it is:** Resolves SI against the stack-frame pointers `SsUInt16[0x53EE]`/`[0x53F0]` and
  stores the result in `SsUInt16[0x53F6]`.
- **Purpose:** The "which data frame does SI belong to" resolver used by the script interpreter.
- **Callers/callees:** called from 6FC7, 805A (two paths).
- **Confidence:** medium.

  *unknown_017E_9C16_0B3F6_Asm — boilerplate adapter, no logic.*

### unknown_017E_9C83_0B463 — candidate name: `InitConstants`
- **Address:** 017E:9C83 (linear 0x0B463).
- **What it is:** Writes the constants `Word3BF0 = 0x9D39` and `Word53DE = 0x55AD`.
- **Purpose:** One-shot initialisation of two magic constants (likely seed/keys).
- **Callers/callees:** called from 017E.1.cs:399.
- **Confidence:** medium.

  *unknown_017E_9C83_0B463_Asm — boilerplate adapter, no logic.*

### unknown_017E_A023_0B803 — candidate name: `LoadFramePointerFrom38E5`
- **Address:** 017E:A023 (linear 0x0B803).
- **What it is:** BP = `SsUInt16[Word38E5]` — loads a frame pointer indexed by the global at 0x38E5.
- **Purpose:** Entry point for frame-pointer resolution when the current frame byte `Byte53BA == 0`.
- **Callers/callees:** called from A117 (untested path).
- **Confidence:** medium.

  *unknown_017E_A023_0B803_Asm — boilerplate adapter, no logic.*

### unknown_017E_A117_0B8F7 — candidate name: `SwapCompare53BB`
- **Address:** 017E:A117 (linear 0x0B8F7).
- **What it is:** Saves 7 registers; if `Byte53BA == 0` calls `A023`; else compares
  `Byte53BB`/`Byte60B0` (swap-compare); equal → restore + return; else calls `A720`
  (`DecrementCounterOrFatal`).
- **Purpose:** Consistency check between two "current item" bytes; degrades gracefully via A720.
- **Callers/callees:** callees A023, A720. Called from A214.
- **Untested paths:** the A023 path (Byte53BA==0) and the A720 path are marked untested by the
  generator.
- **Confidence:** medium.

  *unknown_017E_A117_0B8F7_Asm — boilerplate adapter, no logic.*

### unknown_017E_A214_0B9F4 — candidate name: `ClearAndRecompare`
- **Address:** 017E:A214 (linear 0x0B9F4).
- **What it is:** BX=0, DX=0; calls `A117`.
- **Purpose:** Reset wrapper: zeroes the compare registers then runs the swap-compare.
- **Callers/callees:** called from A8D6 (the `Byte3977 == 0` path).
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_A53F_0BD1F — candidate name: `CallbackScheduler`
- **Address:** 017E:A53F (linear 0x0BD1F).
- **What it is:** The frame scheduler: calls `8382` (`TimerGateTick`); swaps `Word6031`; loops over
  the `Word6033`-counted records at 0x6039 (6-byte stride), computes a divide/remainder phase, and
  dispatches on the record's offset field: {0x0896, 0x09F1, 0x0C4F, 0x0D5A, 0x7D37, 0x9418},
  anything else → FailAsUntested.
- **Purpose:** Fires scheduled per-frame callbacks (animation ticks, scene renders) at their assigned
  phases.
- **How it works:** each 6-byte record is {param?, offset-lo/hi, phase?}; the handler table is the
  switch in this function; 0x7D37 is `SceneRenderRoutine`, 0x9418 is `DriverCall015A`.
- **Callers/callees:** called from A88D (input pump) and elsewhere; callees: 8382, dispatch targets.
- **Untested paths:** unmodelled dispatch targets outside the six known cases.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_A590_0BD70 — candidate name: `ScheduleCallback`
- **Address:** 017E:A590 (linear 0x0BD70).
- **What it is:** Appends a {BP, 0, SI} record to the `Word6033` table at 0x6039 (max 0x14 records);
  increments the frame counter word at `SsUInt16[Word602F+2]`.
- **Purpose:** Registers a new scheduled callback (e.g. "render scene SI at phase BP").
- **Callers/callees:** called from 7CB9, 017E.1.cs (0x0886, 0x0A2B).
- **Confidence:** medium.

  *unknown_017E_A590_0BD70_Asm — boilerplate adapter, no logic.*

### unknown_017E_A5BE_0BD9E — candidate name: `ClearCallbackTable`
- **Address:** 017E:A5BE (linear 0x0BD9E).
- **What it is:** `Word6033 = 0; Byte51E1 = 0`.
- **Purpose:** Empties the callback scheduler table.
- **Confidence:** high.

  *unknown_017E_A5BE_0BD9E_Asm — boilerplate adapter, no logic.*

### unknown_017E_A5CA_0BDAA — candidate name: `RemoveCallbackByPointer`
- **Address:** 017E:A5CA (linear 0x0BDAA).
- **What it is:** Searches the 0x6039 record array for the entry whose pointer field equals SI,
  removes it with a compaction memmove, fixes up frame pointers (`SsUInt16[BP] -= 6` path), and
  returns the new count in CX.
- **Purpose:** Detaches a scheduled callback by its code pointer (used by 7C9B, 8D11, 017E.3).
- **Callers/callees:** called from 7C9B, 8D11, 017E.1.cs (0x07FE, 0x0804, 0x0804), 017E.3.cs:1811.
- **Confidence:** medium.

  *unknown_017E_A5CA_0BDAA_Asm — boilerplate adapter, no logic.*

### unknown_017E_A64E_0BE2E — candidate name: `MouseCursorShiftedCall`
- **Address:** 017E:A64E (linear 0x0BE2E).
- **What it is:** If `(Byte3EBF & 0x10) == 0` (mouse not driven): AX = `Word5FFF` shifted left by
  `Byte3C10` (CL), DX = `Word6001` shifted by CH, AX=4, `int 0x33`.
- **Purpose:** Mouse multiplex call (function 4 with shifted coordinates) — likely cursor-region
  setup; the shift counts act as a coordinate scale.
- **Callers/callees:** called from A66E. Interrupt: `int 33h` (unmodelled by Spice86 → the InterruptCall).
- **Untested paths:** the interrupt call itself (interrupts are stubbed in the generator).
- **Confidence:** low (semantics of multiplex function 4 guessed).

  *unknown_017E_A64E_0BE2E_Asm — boilerplate adapter, no logic.*

### unknown_017E_A66E_0BE4E — candidate name: `SyncMouseThenHide`
- **Address:** 017E:A66E (linear 0x0BE4E).
- **What it is:** Calls `A720`, stores DX→`Word5FFF`, BX→`Word6001`, calls `A64E`, then tail-jumps
  `A738` (`unknown_017E_A738_0BF18`, part-3 file).
- **Purpose:** Updates the cached mouse coordinates and re-issues the mouse call.
- **Callers/callees:** called from 017E.3.cs:418. Callees: A720, A64E, A738.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_A67F_0BE5F — candidate name: `MouseWindowAndInterruptCall`
- **Address:** 017E:A67F (linear 0x0BE5F).
- **What it is:** Stores CX/DX/AX/BX into `Word6003/6005/6007/6009`; if `(Byte3EBF & 0x10) == 0`:
  pushes params, AL=`Byte3C10`, calls `A6AF` (shift helper), AX=7, `int 0x33`; then AL=`Byte3C11`,
  calls `A6AF`, AX=8, `int 0x33`.
- **Purpose:** Sets the mouse-driven video window/region (multiplex functions 7 and 8 are the
  "set user multiplex / video page" family) using two shifted scale parameters.
- **Callers/callees:** called from 017E.3.cs:415. Callees: A6AF, int 33h.
- **Confidence:** low (multiplex function numbers 7/8 semantics guessed).
- **Note:** has one `_Asm` wrapper (`unknown_017E_A67F_0BE5F_Asm`), boilerplate adapter, no logic.

### unknown_017E_A6AF_0BE8F — candidate name: `ShiftPairByCl`
- **Address:** 017E:A6AF (linear 0x0BE8F).
- **What it is:** `AX <<= CL; DX <<= CL;` — the tiny shift helper used by A64E/A67F to scale the
  mouse coordinate parameters.
- **Confidence:** high.

  *unknown_017E_A6AF_0BE8F_Asm — boilerplate adapter, no logic.*

### unknown_017E_A6E2_0BEC2 — candidate name: `BoundsCheckRecordWindow`
- **Address:** 017E:A6E2 (linear 0x0BEC2).
- **What it is:** Coordinate bounds check: compares `Word3C12`, `Word600B`, `Word600D` against the
  record's fields; decrements `Byte6010` and calls `A720` on breach.
- **Purpose:** Validates that the current scene window stayed inside the record's box; degrades via
  A720's counter.
- **Callers/callees:** called from 7D37. Callee: A720.
- **Confidence:** medium.

  *unknown_017E_A6E2_0BEC2_Asm — boilerplate adapter, no logic.*

### unknown_017E_A720_0BF00 — candidate name: `DecrementCounterOrFatal`
- **Address:** 017E:A720 (linear 0x0BF00).
- **What it is:** Decrements `Byte600F` (clamped at 0); if it goes below 0, returns; otherwise
  FailAsUntested indirect far call at 017E:A732.
- **Purpose:** A limited-fault counter: allows N tolerated errors, then transfers control (the
  unmodelled far call is likely the demo's crash/reset handler).
- **Callers/callees:** called from many places (A117, A6E2, 99FB, 9836…). The far target at
  017E:A732 is unmodelled.
- **Untested paths:** the indirect far call at 017E:A732 is the whole tail of this function.
- **Confidence:** medium.

  *unknown_017E_A720_0BF00_Asm — boilerplate adapter, no logic.*

### unknown_017E_A806_0BFE6 — candidate name: `ReadJoystick`
- **Address:** 017E:A806 (linear 0x0BFE6).
- **What it is:** Joystick read: DX=0x201, disables interrupts, writes position+status through the
  `JoystickPorts` helper, reads `0x800` In8 repeatedly accumulating into CL/BL, then `Byte3EBF &= 0xF7`.
- **Purpose:** Samples the game port joystick (adapter at 0x201) and updates the input flags.
- **Callers/callees:** called from A88D, 017E.3.cs:645.
- **Confidence:** high.

  *unknown_017E_A806_0BFE6_Asm — boilerplate adapter, no logic.*

### unknown_017E_A88D_0C06D — candidate name: `PollInputDevices`
- **Address:** 017E:A88D (linear 0x0C06D).
- **What it is:** Input poll: calls `A989` (mouse flag sync); checks `Byte552B`/`Byte3EBF&0x10`;
  mouse status via `int 0x33`; calls `AFF2`, `A53F` (`CallbackScheduler`), `A806`
  (`ReadJoystick`); sets CF to the "input seen" result.
- **Purpose:** One full input pump cycle for keyboard+mouse+joystick; CF tells the caller whether
  anything happened.
- **Callers/callees:** called from A8D6, A92D, 017E.1.cs region. Callees: A989, A53F, A806, AFF2.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_A8D6_0C0B6 — candidate name: `WaitForInputActivity`
- **Address:** 017E:A8D6 (linear 0x0C0B6).
- **What it is:** Calls `AE77` (trampoline); `Byte552B = 0`; if `Byte3977 == 0` → `A214`
  (`ClearAndRecompare`, untested path); loops `A88D` (`PollInputDevices`) until CF is set.
- **Purpose:** Blocks until the user does something (the demo's idle wait).
- **Callers/callees:** called from 017E.1.cs (0x08B2, 0x08EE). Callees: AE77, A214, A88D.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_A924_0C104 — candidate name: `PumpInputGate`
- **Address:** 017E:A924 (linear 0x0C104).
- **What it is:** `if (Byte5FE3 >= 0) A8D6 (WaitForInputActivity) else A92B` (other file).
- **Purpose:** Chooses between the blocking wait and the timed pump based on the driver state byte.
- **Callers/callees:** called from 017E.1.cs:171. Callees: A8D6, 017E:A92B.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_A92D_0C10D — candidate name: `PumpInputTimed`
- **Address:** 017E:A92D (linear 0x0C10D).
- **What it is:** Mirror of A924: `if (Byte5FE3 >= 0) → A92B; else` timed pump loop using
  Div8(6) with `Word5FE6/5FE4` counters; polls `A88D` until activity; untested tail.
- **Purpose:** The alternate (timed) input pump used when the driver state demands it.
- **Callers/callees:** called from 017E.1.cs (0x0776, 0x0797). Callees: A88D, 017E:A92B.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_A983_0C163 — candidate name: `ResetMouseFlag552B`
- **Address:** 017E:A983 (linear 0x0C163).
- **What it is:** `Byte552B = 0`.
- **Purpose:** Clears the "mouse moved" latch.
- **Callers/callees:** called from A989, 017E.3.cs (2031, line 63).
- **Confidence:** high.

  *unknown_017E_A983_0C163_Asm — boilerplate adapter, no logic.*

### unknown_017E_A989_0C169 — candidate name: `SyncMouseStatusFlags`
- **Address:** 017E:A989 (linear 0x0C169).
- **What it is:** `Byte552C = 0; if (Byte552B == 1) { Byte552C = 1; A983; }`.
- **Purpose:** Propagates the mouse latch state between the two status bytes.
- **Callers/callees:** called from A88D, 017E.1.cs:73, 017E.3.cs:55.
- **Confidence:** high.
- **Note:** no `_Asm` wrapper.

### unknown_017E_ACFD_0C4DD — candidate name: `DosOpenOrCreateFile`
- **Address:** 017E:ACFD (linear 0x0C4DD).
- **What it is:** Tests `Byte3EBF << 2`; chooses DOS AH=0x3D (open) vs AH=0x3C (create) and invokes
  `int 0x21`.
- **Purpose:** Opens or creates the demo's save/log file through DOS.
- **Callers/callees:** called from 017E.1.cs:36. Interrupt: `int 21h` (stubbed).
- **Untested paths:** the interrupt call.
- **Confidence:** medium.

  *unknown_017E_ACFD_0C4DD_Asm — boilerplate adapter, no logic.*

### unknown_017E_AD4D_0C52D — candidate name: `DosWriteFile`
- **Address:** 017E:AD4D (linear 0x0C52D).
- **What it is:** CX = `Word54BF`; CS/DS swap; clamps to 0x7E00; stores
  `WordACF5/ByteACF7/WordACF8/WordACFA`; performs the DOS AH=0x40 write via `int 0x21`.
- **Purpose:** Writes the file buffer to the open handle.
- **Callers/callees:** called from ADDC. Interrupt: `int 21h`.
- **Untested paths:** the interrupt call.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

### unknown_017E_ADDC_0C5BC — candidate name: `ConditionalDosWrite`
- **Address:** 017E:ADDC (linear 0x0C5BC).
- **What it is:** `if (Byte3EBF & 0x20) { AX = DX = BX = 0xFFFF; AD4D; }` then an untested tail.
- **Purpose:** Only performs the DOS write when file mode bit 5 is set.
- **Callers/callees:** called from 017E.3.cs:2041. Callee: AD4D.
- **Confidence:** medium.

  *unknown_017E_ADDC_0C5BC_Asm — boilerplate adapter, no logic.*

### unknown_017E_AE77_0C657 — candidate name: `TrampolineReturn`
- **Address:** 017E:AE77 (linear 0x0C657).
- **What it is:** Longjmp-style trampoline: rewrites the stack frame's return IP with AX, sets
  BP=Local12, `near ret`.
- **Purpose:** Lets a low-level routine "return" to an address carried in AX — used to escape the
  input wait loop (A8D6) back into the caller's frame.
- **Callers/callees:** called from A8D6, 017E.3.cs:707.
- **Confidence:** medium.
- **Note:** no `_Asm` wrapper.

---

## Coverage

Declarations in `CfgGeneratedOverrides.017E.2.cs`: **169** `public virtual` methods
(111 real functions + 58 `_Asm` boilerplate adapters).
Documented above: **169 / 169** (every `_Asm` adapter is covered by a one-line note either inline
under its function or as its own CSV row).
