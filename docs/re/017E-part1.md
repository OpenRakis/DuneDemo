# 017E Part 1 — per-function documentation

Source: `A43A6F7F...\spice86dumpCfgGeneratedOverrides\CfgGeneratedOverrides.017E.1.cs` (Spice86 CFG-generated pseudocode for real-mode segment **017E** of DUNEDEM.EXE).

## Segment role

Segment 017E spans offsets **0x0000–0x5092** and holds the demo's "brain": the real-mode entry point and startup init, the **main event loop** (0749), scene-change/countdown state machines (29F9 family), the cursor/view rendering callbacks, the fixed-point **procedural animation engine** (LCG noise at Word1FB9, reciprocal table at 0x1F65, ring buffer at 0x185B), the script interpreter (2D51), and table/string builders. Linear address = 0x17E0 + offset. The file contains **162 `public virtual` declarations: 124 real functions + 38 `_Asm` boilerplate wrappers** (every wrapper has a matching real function; no duplicates). Far calls into segment 1CFC (offsets 0106/011E/0133/0136/0139/0169/016C/016F/0172/0175/0178/017B) are driver thunks documented in the 1CFC part; callees like 94A7, 9580, 9594, 9776, A590, A5CA, AFA0, BA15, 7B9E live in other 017E.x files and are noted as cross-file calls only.

Address convention: 017E:XXXX, linear 0x17E0+XXXX.

## Functions

### entry_017E_0000_017E0 — candidate name: `StartupInit`
- Address: 017E:0000 (linear 0x17E0).
- What it is: The segment's real-mode entry function. Sets up segments, stack, and calls the boot sequence.
- Purpose / why it exists: Brings the demo up: installs the stack segment, initializes memory globals, and hands off to the main event loop.
- How it works: Loads AX=0xFC3C and calls 0B0A5 (external), stores it in `CsGlobals.Word0079`, sets DS=SS=0x0D48 (a scratch data segment), sets SP=0x47C4, then calls 0B15F, 0ACFD, 0F51 (`BootInit`) and finally 0749 (`MainEventLoop`).
- Inputs/outputs: none (entry). Changes all registers.
- Callers/callees: called from the real-mode loader; calls 0B0A5, 0B15F, 0ACFD, 0F51, 0749.
- Untested paths: "Untested return from call at 017E:0031".
- Confidence: high on role (it is the entry); medium on the meaning of the constants. Open question: why SS=0x0D48 with SP=0x47C4 (top-down stack in a 4K+ segment).

### unknown_017E_04E3_01CC3 — candidate name: `SetFocusRecordCoords`
- Address: 017E:04E3 (linear 0x1CC3).
- What it is: A small state setter that records a focus position and derives a 0x1D-byte "record slot index" from BX.
- Purpose: Points the demo at a specific entity/record (used before scene changes).
- How it works: `DsGlobals.Byte53E6=0`, `Byte11D7=0`, `Word0002=DX` (X focus), `Word0004=BX` (Y focus), `Byte0006=DH` (a mode/page byte), `Word10BE = 0x1D*BH + 0xB8` — i.e. record slot BH of a 0x1D-byte table based at 0xB8 (the same table 323A scans). Then calls 20D3 (`LoadScriptBlock`) which reads the record at Word10BE.
- Inputs/outputs: DX, BX, DH in; globals Word0002/Word0004/Byte0006/Word10BE/Byte53E6/Byte11D7 out.
- Callers/callees: called from 0AA5, 0ABF, 0AB6 region (camera thunks); calls 20D3.
- Untested paths: none.
- Confidence: medium. Open question: whether Word0002/Word0004 are pixel coords or tile coords.

### unknown_017E_0749_01F29 — candidate name: `MainEventLoop`
- Address: 017E:0749 (linear 0x1F29).
- What it is: The demo's central event loop. This is the function the whole demo hangs off.
- Purpose: Polls input, advances timers, fetches events from a table, and dispatches "actions" (view draws, scene changes, score popups) forever until Esc/Ctrl-C.
- How it works: Outer loop: farcall 1CFC:0163 (pointer pair `SsUInt16[0x4488/0x448A]`) — a driver hook; calls A989 (exits the demo when the ZF result says so); farcall 1CFC:017B (pair 0x44A8/0x44AA); calls 8499; sets mouse cursor via SI=0x567 (tail of 0810). Inner loop walks the event table at Word547D via 080A (fetch) — fetches until A92D reports CF (end); calls 07E7 (`UpdateGameSystems`); 1CFC:017B; 93F9; clears a flag bit `Byte5410 &= 0x7F`; 2BEB (`Arm9418Timer`); A92D; if the fetched word is >= 0 it uses BP=0x121C (empty stub) as a "no-op view" and calls 944D, 9439, 2C7E; then 93E7; sets `Byte5410 |= 0x80`; A989; then a switch on AX jumps to one of: 08AC, 08D3, 0A22, 0A59, 0B37, 0B8C, 0C21, 121C, 405A (the "actions"). Default case is untested. Exits via `Byte3EBF &= 0x40` mask; label L_07CD sets ES=Word5FEE and performs an indirect far call.
- Inputs/outputs: none; loops forever; exits the process on Quit.
- Callers/callees: called from 0000 (and internally). Calls 07E7, 080A, 0810, 08AC, 08D3, 0A22, 0A59, 0B37, 0B8C, 0C21, 121C, 2BEB, 2C7E, 405A plus external 93F9/93E7/9439/944D/A92D/A989 and far 1CFC:0163/017B.
- Untested paths: "Untested near call target 0x{AX} at 017E:07BD"; "Untested indirect far call at 017E:07D1"; dynamic "Untested far call target {seg}:{off} at 017E:074C, 0755, 077B" (indirect far call through a runtime-computed pointer; the generator could not model any target)
- Confidence: high. Open question: the two 1CFC farcalls (0163 = poll, 017B = beep/tick?) need the 1CFC part to confirm.

### unknown_017E_07E7_01FC7 — candidate name: `UpdateGameSystems`
- Address: 017E:07E7 (linear 0x1FC7).
- What it is: Once-per-outer-loop system update: timers, animation queues, cursor state.
- Purpose: Keeps countdowns, animations and cursor state advancing between events.
- How it works: Calls 2BEB (`Arm9418Timer`), 8D11 (external), 0D47 (`ArmTickTimer`), 7C9B (external); clears `Byte51E1=0`; then installs three timer handlers via A5CA(SI=handler): 0896 (`CountdownTick`), 0C4F (`RunPhysicsStep`), 09F1 (`CountdownRefresh`).
- Inputs/outputs: none.
- Callers/callees: called from 0749; calls 2BEB, 0D47, A5CA.
- Untested paths: none.
- Confidence: medium. Open question: what A5CA's SI/BP convention is (handler address + interval?), needed to confirm 0C4F is really a timer here.

### unknown_017E_07E7_01FC7_Asm — boilerplate adapter, no logic.

### unknown_017E_080A_01FEA — candidate name: `FetchEventWord`
- Address: 017E:080A (linear 0x1FEA).
- What it is: Reads one word from the event table at CS:Word547D and advances the cursor.
- Purpose: Sequential reader over the demo's event/script word table.
- How it works: Loads the word at CS:Word547D (cursor stored in Word547D), moves SI by ±2 (DirectionFlag) to `0x547D`-based index, tails into 0810 which stores SI back into Word547D.
- Inputs/outputs: returns AX=table word; moves the Word547D cursor.
- Callers/callees: called from 0749 and elsewhere in-segment; tails into 0810.
- Untested paths: none.
- Confidence: high.

### unknown_017E_080A_01FEA_Asm — boilerplate adapter, no logic.

### unknown_017E_0810_01FF0 — candidate name: `StoreEventCursor`
- Address: 017E:0810 (linear 0x1FF0).
- What it is: Stores SI into `DsGlobals.Word547D` (the event-table cursor).
- Purpose: Shared tail for table cursor moves (080A); also used directly (e.g. SI=0x567 mouse-cursor value in 0749).
- How it works: `Word547D = SI`.
- Inputs/outputs: SI in; Word547D out.
- Callers/callees: tail of 080A; called from 0749.
- Untested paths: none.
- Confidence: high.

### unknown_017E_0810_01FF0_Asm — boilerplate adapter, no logic.

### unknown_017E_081B_01FFB — candidate name: `SetupCursor36`
- Address: 017E:081B (linear 0x1FFB).
- What it is: One of a family of small "select table entry 0x36 / point at a table offset / notify" helpers.
- Purpose: Sets up cursor/graphic state keyed by a code byte passed to 94A7.
- How it works: Calls 940F (external, likely "sync palette/screen"), 94A7(0x36) (external selector), sets SI=0x1572 (table offset), calls 9580 (external — registers the table at SI as the active cursor/graphic set).
- Inputs/outputs: none persistent beyond 94A7/9580 state.
- Callers/callees: called from 0749 dispatch region; calls 940F, 94A7, 9580.
- Untested paths: none.
- Confidence: low-medium on intent (family pattern; see 082A, 0861, 09BA, 09DF, 0A49, 0A66, 0B42, 0B5C).

### unknown_017E_082A_0200A — candidate name: `FlashAnim0x6C`
- Address: 017E:082A (linear 0x200A).
- What it is: Selector helper + animation kick: calls 94A7(0x36) then queues animation 0x6C via 9594.
- Purpose: Shows a short animation (id 0x6C) tied to selector 0x36.
- How it works: 940F; 94A7(0x36); then a short loop issuing 9594 with BX=2, DX=0x6C (animation request: play anim 0x6C at slot 2).
- Inputs/outputs: none.
- Callers/callees: called from the 0749 dispatch family; calls 940F, 94A7, 9594.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_0847_02027 — candidate name: `SetupTable14B4`
- Address: 017E:0847 (linear 0x2027).
- What it is: Sets SI=0x14B4 then tail-calls 0858 (in 017E.2).
- Purpose: Installs the table/record set at offset 0x14B4.
- How it works: 940F; SI=0x14B4; tail 0858.
- Inputs/outputs: none.
- Callers/callees: tail-calls 0858 (017E.2).
- Untested paths: none.
- Confidence: low-medium (depends on 0858 semantics).

### unknown_017E_084F_0202F — candidate name: `SetupTable14C2`
- Address: 017E:084F (linear 0x202F).
- What it is: Like 0847 but for table offset 0x14C2; also does BX+=7 (83C7) first.
- How it works: BX += 7; 940F; SI=0x14C2; tail 0858.
- Inputs/outputs: BX adjusted by caller.
- Callers/callees: tail-calls 0858.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_0861_02041 — candidate name: `SetupCursor2D`
- Address: 017E:0861 (linear 0x2041).
- What it is: Selector helper: 94A7(0x2D); SI=0x14A0; 9580.
- How it works: Same three-step pattern as the cursor-family helpers.
- Callers/callees: calls 94A7, 9580.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_086D_0204D — candidate name: `SceneSetup`
- Address: 017E:086D (linear 0x204D).
- What it is: Sets up a scene: configures a far-call thunk (1CFC:0178), installs the 09F1 timer, arms countdown and plays animation 0x32.
- Purpose: Called when entering a scene/countdown context.
- How it works: 94A7(0x2D); farcall 1CFC:0178 (pointer pair Word44A4/44A6) with BX=0x2A6, CX=0xC; A590(SI=0x0896, BP=0xC) — register 0896 (`CountdownTick`) as a timed callback; `Byte51E1=0x1E` (30 — countdown value); 9594(AX=5, DX=0, BX=0x32) (play anim 0x32).
- Inputs/outputs: sets Byte51E1=0x1E; installs timer.
- Callers/callees: called from 0749 dispatch family; calls A590, 94A7, 9594, far 1CFC:0178.
- Untested paths: dynamic "Untested far call target {seg}:{off} at 017E:0879" (indirect far call through a runtime-computed pointer; the generator could not model any target).
- Confidence: medium.

### unknown_017E_0896_02076 — candidate name: `CountdownTick`
- Address: 017E:0896 (linear 0x2076).
- What it is: The per-tick countdown decrement (name from funcs.h).
- Purpose: Counts down `Byte51E1`; when it reaches 0 triggers the "countdown finished" behavior.
- How it works: If `Byte51E1 > 0`, farcall 1CFC:0175 (pair Word44A0/44A2 — likely a timed callback driver); then `Byte51E1--`; tail 08AB (external, 017E.2) which presumably checks for zero and fires the expiry action.
- Inputs/outputs: Byte51E1 decremented.
- Callers/callees: installed via A590 from 086D, 0A22, 0B37; tail-calls 08AB.
- Untested paths: dynamic "Untested far call target {seg}:{off} at 017E:08A3" (indirect far call through a runtime-computed pointer; the generator could not model any target).
- Confidence: medium-high (funcs.h concurs).

### unknown_017E_08AC_0208C — candidate name: `WaitForKeypress`
- Address: 017E:08AC (linear 0x208C).
- What it is: Blocks until a key is pressed, then updates the key-state cursor and plays animation 0x2C.
- Purpose: The demo's "press any key" pacing beat.
- How it works: Calls A8D6(CX=0xC) in a loop until CF (key available); `Byte54A7=0`; 2AA3 (`RebuildCursorMap`); 94A7(0x37); `Byte54A8=1`; if the old value was 0: copies 0x40 bytes (from Word53EE area to the 0x66F6 buffer via BA15); copies word-by-word descending from ES:0x66F6; sets `Word54A9=0x66F6` (a "stream cursor"); 9594(AX=0x2C, DX=0, BX=0x4A) (play anim 0x2C); tail 9776.
- Inputs/outputs: Byte54A7/A8 reset; Word54A9 set.
- Callers/callees: called from 0749 dispatch; calls A8D6, 2AA3, 94A7, 9594, BA15.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_08BE_0209E — candidate name: `SetupViewParams`
- Address: 017E:08BE (linear 0x209E).
- What it is: Loads fixed parameters (AX=0x112, BX=0xAA, DX=0xDC, CX=8) then calls 099E and tail-calls 0913.
- Purpose: Parameterizes the projection/view math (0915) path.
- How it works: Sets the four parameter registers, calls 099E (`SetViewMode2`), then falls into 0913 which zeroes CX and tails into 0915 (`ProjectionMath`).
- Inputs/outputs: preset constants to the projection path.
- Callers/callees: calls 099E, 0913.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_08D3_020B3 — candidate name: `DrawViewAndAwaitKey`
- Address: 017E:08D3 (linear 0x20B3).
- What it is: Draws one projected view frame then optionally waits for a key.
- How it works: Loops ~33 times calling AFA0(BP=0x0915, AX=0x10) — i.e. invokes the 0915 `ProjectionMath` view-drawing routine repeatedly; then A8D6(AX=0x10) key poll; if no key pressed: `Byte5FFC=0x10`, calls 9BDC (external), `Byte5FFC=1`, 9BDC again.
- Inputs/outputs: screen; Byte5FFC (a mode/flag byte).
- Callers/callees: called from 0749 dispatch; calls AFA0, A8D6, 9BDC.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_0913_020F3 — candidate name: `BeginProjection`
- Address: 017E:0913 (linear 0x20F3).
- What it is: Two-instruction shim: CX=0 then tail 0915.
- How it works: `CX=0`; fall into 0915.
- Callers/callees: tails into 0915.
- Untested paths: none.
- Confidence: high (trivial).

### unknown_017E_0915_020F5 — candidate name: `ProjectionMath`
- Address: 017E:0915 (linear 0x20F5).
- What it is: The pseudo-3D projection/scaling math for the demo's title animation (name from funcs.h).
- Purpose: Computes the perspective parameters used when drawing the Dune logo/scene elements.
- How it works: 94A7(0x2C); 509A (external); 93E7 (external); 9796 (external); AX = (AL²)>>1; DX = -AX; sets up via 9665/966D; DX<<1 twice then += 0x45; 96A5(AX=0x24, BX=0x4E); DX += 0x3E2 or `word1*4 + 0xF2` variant; 96A5(AX=word1>>2+0x25, BX=0x67); 96A5(DX=(-word2>>4)+0x80); tail 9836 (external — presumably the actual draw/blit).
- Inputs/outputs: parameter registers set; draws via 9836.
- Callers/callees: reached via 0913 and AFA0(BP=0915) from 08D3; calls 94A7, 509A, 93E7, 9796, 9665, 966D, 96A5, 9836.
- Untested paths: none.
- Confidence: medium (funcs.h agrees on the name).

### unknown_017E_099E_0217E — candidate name: `SetViewMode2`
- Address: 017E:099E (linear 0x217E).
- What it is: Sets `Word00CF=2`, refreshes cursor map, plays anim 0x38, points at table 0x1440.
- How it works: `Word00CF=2`; 2AA3; 94A7(0x2D); 9594(AX=0, DX=0, BX=0x38); SI=0x1440; tail 97D0 (external).
- Callers/callees: called from 08BE; tail-calls 97D0.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_09BA_0219A — candidate name: `SetupTable1516`
- Address: 017E:09BA (linear 0x219A).
- What it is: Selector helper: 94A7(0x30); SI=0x1516; 9580; tail 09C6 (external).
- Callers/callees: calls 94A7, 9580; tail 09C6.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_09D2_021B2 — candidate name: `StartCountdown8`
- Address: 017E:09D2 (linear 0x21B2).
- What it is: Shim: BL=8 then tail 09D4 (`RestartCountdown`).
- Callers/callees: tails into 09D4.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_09D4_021B4 — candidate name: `RestartCountdown`
- Address: 017E:09D4 (linear 0x21B4).
- What it is: Restarts the countdown state machine.
- How it works: 09EB (selector 0x2E); 2BAB (`ResetCountdownFar`, farcall 1CFC:0106 with CX=0xF0, BX=0x180); `Byte51E1=0`; tail 09DF (`SetupCursor2E`).
- Callers/callees: entered from 09D2; calls 09EB, 2BAB.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_09DF_021BF — candidate name: `SetupCursor2E`
- Address: 017E:09DF (linear 0x21BF).
- What it is: Selector helper: 94A7(0x2E); SI=0x14F0; 9580.
- Callers/callees: calls 94A7, 9580; tail of 09D4.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_09EB_021CB — candidate name: `SelectCode2E`
- Address: 017E:09EB (linear 0x21CB).
- What it is: Shim: AX=0x2E then tail 2B97 (external function in 017E.2 — 2B94 falls through into it).
- Callers/callees: tails into 2B97 (external).
- Untested paths: none.
- Confidence: medium.

### unknown_017E_09F1_021D1 — candidate name: `CountdownRefresh`
- Address: 017E:09F1 (linear 0x21D1).
- What it is: Timer callback (installed via A5CA from 07E7) that re-arms or refreshes the countdown depending on `Byte51E0`/`Byte51E1`.
- How it works: If `Byte51E1 == 0`: dispatch on `Byte51E0` — 0x0B → 94A7(9); 0x0E → return; else AH=0x0A or 0x1E → set `Byte51E1`; BL=AL; 09EB (selector 0x2E); 2BCB (`ResetCountdownFar` variant, farcall 1CFC:0172). Then calls 2B48 (`AdvanceOrRefreshCountdown`).
- Callers/callees: installed as timer; calls 09EB, 2BCB, 2B48, 94A7.
- Untested paths: none.
- Confidence: medium (funcs.h calls it countdown refresh — agrees).

### unknown_017E_0A22_02202 — candidate name: `RegisterCountdown0x0D`
- Address: 017E:0A22 (linear 0x2202).
- What it is: Callback registration shim: A590(SI=0x09F1, BP=0x000D).
- Purpose: Registers the 09F1 `CountdownRefresh` callback with period/ID 0x0D (funcs.h: callback registration).
- Callers/callees: called from 0749 dispatch; calls A590.
- Untested paths: none.
- Confidence: medium-high.

### unknown_017E_0A22_02202_Asm — boilerplate adapter, no logic.

### unknown_017E_0A2D_0220D — candidate name: `AddScoreAndScroll`
- Address: 017E:0A2D (linear 0x220D).
- What it is: Accumulates a score/message id and updates two 16-bit accumulators.
- How it works: `Word53E2 = AL` (message/id byte); 76FB (external); `Byte53CA=0x1E`; then `Word33E9 += word1` and `Word33ED += word1` (with a carry guard `if Word33E9 < word1`); at callers the tail is 7B9E (external).
- Inputs/outputs: Word33E9/Word33ED accumulators, Word53E2, Byte53CA.
- Callers/callees: called from 0A4C, 0A66, 0AC7, 0B42, 0B5C; calls 76FB.
- Untested paths: none.
- Confidence: medium (name guessed: "score accumulator" reading).

### unknown_017E_0A49_02229 — candidate name: `SetupCursor2EThunk`
- Address: 017E:0A49 (linear 0x2229).
- What it is: Shim: 09DF (`SetupCursor2E`) then tail 0A4C.
- Callers/callees: calls 09DF; tail 0A4C.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_0A4C_0222C — candidate name: `ShowMessage7`
- Address: 017E:0A4C (linear 0x222C).
- What it is: 9776; 0A2D(AL=7, DX=0); tail 7B9E.
- Purpose: One of the "show message/score popup id N" shims (ids 5,6,7,9,0xA seen in the family).
- Callers/callees: calls 0A2D; tail 7B9E (external).
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_0A59_02239 — candidate name: `SetCursorMode6`
- Address: 017E:0A59 (linear 0x2239).
- What it is: 9439; `Byte5FFC=6`; 9B88 (external).
- How it works: Sets the mode byte 5FFC to 6 and calls the external 9B88 (a mode handler; cf. 9BDC used with values 0x10/1 in 08D3).
- Callers/callees: called from 0749 dispatch; calls 9439, 9B88.
- Untested paths: none.
- Confidence: low.

### unknown_017E_0A66_02246 — candidate name: `ShowMessage6`
- Address: 017E:0A66 (linear 0x2246).
- What it is: Selector 0x2E helper + anim 0x0B at 0x54 + 9776 + 0A2D(AL=6); tail 7B9E.
- How it works: 94A7(0x2E); SI=0x14F0; 9580; 9594(AX=1, DX=0x54, BX=0xB); 9776; 0A2D(AL=6); tail 7B9E.
- Callers/callees: calls 94A7, 9580, 9594, 0A2D.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_0A8B_0226B — candidate name: `ResetViewFlag`
- Address: 017E:0A8B (linear 0x226B).
- What it is: 2AA3; 94A7(0x2D); 9594(AX=1, DX=0, BX=0x2B).
- How it works: Rebuilds the cursor map, selects code 0x2D, plays anim 0x2B.
- Callers/callees: called from 0A9F; calls 2AA3, 94A7, 9594.
- Untested paths: none.
- Confidence: low.

### unknown_017E_0A9F_0227F — candidate name: `ResetViewFlagThunk`
- Address: 017E:0A9F (linear 0x227F).
- What it is: 0A8B then tail 09C6 (external).
- Callers/callees: calls 0A8B; tail 09C6.
- Untested paths: none.
- Confidence: low.

### unknown_017E_0AA5_02285 — candidate name: `SetCameraParams5`
- Address: 017E:0AA5 (linear 0x2285).
- What it is: Camera parameter setter: `Byte0094=5`, `Word0010=0x120`, DX=0x802, BX=0xF80 → 0AB6 (`RefreshSceneAfterCamera`).
- Purpose: Presets a named camera/scene configuration (#5) and refreshes.
- Callers/callees: calls 0AB6.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_0AB6_02296 — candidate name: `RefreshSceneAfterCamera`
- Address: 017E:0AB6 (linear 0x2296).
- What it is: Applies current camera globals: 04E3 (`SetFocusRecordCoords`) → 29F9 (`ProcessSceneChange`) → tail 9776.
- How it works: Calls 04E3 with DX/BX (focus coords), then 29F9 which does the actual scene rebuild, then tail-calls 9776 (external refresh).
- Callers/callees: called from 0AA5, 0ABF, 0BE4; calls 04E3, 29F9.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_0ABF_0229F — candidate name: `SetCameraParams4`
- Address: 017E:0ABF (linear 0x229F).
- What it is: Camera setter variant: DX=0x804, BX=0xF80 → 0AB6.
- Callers/callees: calls 0AB6.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_0AC7_022A7 — candidate name: `SetCameraParams4AndMessage5`
- Address: 017E:0AC7 (linear 0x22A7).
- What it is: 0ABF then 0A2D(AL=5); tail 7B9E.
- Callers/callees: calls 0ABF, 0A2D.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_0AD4_022B4 — candidate name: `CenterCameraFixed`
- Address: 017E:0AD4 (linear 0x22B4).
- What it is: Presets `Word0002=0x1915`, `Word0004=0x1FC`, `Byte0006=0xFF` then falls into 29F9 (`ProcessSceneChange`).
- Purpose: Jumps the camera to a fixed "center" position.
- Callers/callees: calls 29F9.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_0AE8_022C8 — candidate name: `SelectMapPage0`
- Address: 017E:0AE8 (linear 0x22C8).
- What it is: `Word0010=0`; DX=0x2001; BX=0x180; `jmp short 0AB6` (camera-refresh tail: call 04E3; call 29F9; jmp 9776).
- How it works: The tail at 0AF1 (`mov BX,0x180; jmp short 0AB6`) is a mid-instruction entry into THIS thunk's own bytes — 0AEF's `mov DX,0x2001` decodes as two instructions when entered at 0AF1. It is not an external tail; 0AF6 shares the same entry.
- Callers/callees: 0AB6 (camera refresh), which calls 04E3 and 29F9.
- Untested paths: none.
- Confidence: medium (byte-verified via MCP oracle; ported as SceneSystem case 0x0AE8).

### unknown_017E_0AF6_022D6 — candidate name: `SelectMapPage1F`
- Address: 017E:0AF6 (linear 0x22D6).
- What it is: `Word0010=0x1F`, `Byte0094=0`, DX=0x2005 → `jmp short 0AF1` (mid-instruction entry into 0AE8's own bytes: `mov BX,0x180; jmp short 0AB6`).
- How it works: Same 0AF1 tail as the 0AE8 entry above — a mid-instruction entry, not an external routine. The camera refresh (04E3, 29F9, 9776) runs, then control returns to the caller of 0AF6 (e.g. 0B07 continues at 0B0A).
- Callers/callees: 0AB6 (camera refresh), which calls 04E3 and 29F9.
- Untested paths: none.
- Confidence: medium (byte-verified via MCP oracle; ported as SceneSystem case 0x0AF6).

### unknown_017E_0B07_022E7 — candidate name: `SelectMapPage1FAndPick1`
- Address: 017E:0B07 (linear 0x22E7).
- What it is: `call 0AF6`; then 0B0A: `mov AX,1` (LIVE); 0B0D: `jmp short 0B16` (skips 0B0F's decrement); 0B16: `xor DX,DX; call 0A2D; call 2CFB; jmp 7B9E`.
- How it works: 0AF6's tail chain (jmp 0AF1 → mov BX,0x180 → jmp 0AB6 → call 04E3; call 29F9; jmp 9776) returns here at 0B0A, so the 0B0A/0B16 bytes are live code, not dead and not an external tail. The sibling 0B0F falls through into 0B16 with AX=0 instead.
- Callers/callees: calls 0AF6, 0A2D, 2CFB; jmp 7B9E.
- Untested paths: none.
- Confidence: medium (byte-verified via MCP oracle; ported as SceneSystem case 0x0B07).

### unknown_017E_0B0F_022EF — candidate name: `DecrementWord5423`
- Address: 017E:0B0F (linear 0x22EF).
- What it is: `Word5423 -= 0x26`; `xor AX,AX`; falls through to 0B16: `xor DX,DX; call 0A2D; call 2CFB; jmp 7B9E`.
- How it works: Decrements the Word5423 counter (0x26 = 38; possibly a scroll/timer amount) with AX=0, then the shared tail at 0B16 — immediately after this body, NOT external — runs the score-add helper 0A2D, calls 2CFB, and jmp 7B9E. The sibling 0B07 jumps over this decrement (0B0D: `jmp short 0B16`) and passes AX=1 instead.
- Callers/callees: calls 0A2D, 2CFB; jmp 7B9E.
- Untested paths: none.
- Confidence: medium (byte-verified via MCP oracle; ported as SceneSystem case 0x0B0F).

### unknown_017E_0B24_02304 — candidate name: `MoveCursor8`
- Address: 017E:0B24 (linear 0x2304).
- What it is: BL=0x0B (partial write; earlier docs said 8 — wrong) → `call 09D4` (`RestartCountdown`); then 9594(AX=7, DX=0x13, BX=0x4A); clc; ret.
- How it works: Presets BL=0x0B and calls 09D4; the 9594 call plays animation 0x13 at slot 0x4A.
- Callers/callees: calls 09D4, 9594.
- Untested paths: none.
- Confidence: medium (byte-verified via MCP oracle; ported as SceneSystem case 0x0B24).

### unknown_017E_0B37_02317 — candidate name: `RegisterCountdown0x10`
- Address: 017E:0B37 (linear 0x2317).
- What it is: A tiny shim that registers a countdown callback: it sets SI to the value 0x09F1 (a pointer/table value, like the sibling shim at 0A22) and BP to 0x0010, then transfers into the shared registration routine at segment A590.
- Purpose / why it exists: The demo registers several countdown timers with different arguments; each has its own tiny shim. This one registers the variant with BP = 0x10.
- How it works: SI := 0x09F1, BP := 0x0010, then FarCall into A590:0000 (the shared callback-registration routine also used by 0A22 ``RegisterCountdown0x0D``). Carry flag cleared on the way out.
- Inputs/outputs: No meaningful parameters (constants hard-coded); returns the register state produced by the far call.
- Callers/callees: Caller not visible in the generated overrides (reached via pointer). Callee: A590:0000 (shared registrar).
- Untested paths: None.
- Confidence: Medium - name inferred from structural identity with the 0A22/0A49 shims; the meaning of BP=0x10 (period vs index) is a guess.

### unknown_017E_0B37_02317_Asm
- Boilerplate adapter, no logic (forwards to the real function above and returns).

### unknown_017E_0B42_02322 — candidate name: `ShowMessage9`
- Address: 017E:0B42 (linear 0x2322).
- What it is: Selector 0x30 helper + anim + score popup id 9.
- How it works: 94A7(0x30); SI=0x152A; 9580; 9776; 0A2D(AL=9, DX=0x52); tail 7B9E.
- Callers/callees: calls 94A7, 9580, 0A2D; tail 7B9E (external).
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_0B5C_0233C — candidate name: `ShowMessageA`
- Address: 017E:0B5C (linear 0x233C).
- What it is: Richest "message" shim: two table installs, a farcall, an anim, and score popup id 0xA.
- How it works: 94A7(0x30); SI=0x1440; ES=Word5FF0; farcall 1CFC:011E (pair Word442C/442E); SI=0x153E; 9580; 509A (external); SI=0x154C; 9691 (external); 9776; 0A2D(AL=0xA, DX=0x3A); tail 7B9E.
- Callers/callees: calls 94A7, 9580, 0A2D, 509A, 9691; far 1CFC:011E.
- Untested paths: dynamic "Untested far call target {seg}:{off} at 017E:0B6B" (indirect far call through a runtime-computed pointer; the generator could not model any target).
- Confidence: low-medium.

### unknown_017E_0B8C_0236C — candidate name: `DrawSteppedBands`
- Address: 017E:0B8C (linear 0x236C).
- What it is: Draws a series of stepped horizontal bands (dune-crest effect) via a loop.
- How it works: 94A7(0x30); 9776; 509A; loop with DX starting at -0x60 stepping +0x20 (3 iterations implied): 97A2(DX) (external — draw row at offset DX), 9665(AX=5, BX=0xD), 9665(AX=6), 9836(DX) (external — emit band).
- Callers/callees: called from 0749 dispatch; calls 94A7, 509A, 97A2, 9665, 9836.
- Untested paths: none.
- Confidence: low-medium (loop shape from pseudocode).

### unknown_017E_0BBB_0239B — candidate name: `CenterCameraVariantD`
- Address: 017E:0BBB (linear 0x239B).
- What it is: Presets `Word0002=0x1914`, `Word0004=0x3FC`, `Byte0006=0xFF`, `Word00CF=0xD` then runs the scene pipeline: 29F9; 9776; 94A7(0x27); tail 9580.
- How it works: Same shape as 0AD4 with different constants (camera moved by one pixel row, extra view-mode word), then rebuilds scene and registers selector 0x27 table.
- Callers/callees: calls 29F9, 94A7; tail 9580.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_0BE4_023C4 — candidate name: `ResetWobbleAndScroll`
- Address: 017E:0BE4 (linear 0x23C4).
- What it is: `Word0010=0`; 0AB6(DX=1, BX=0xD80); `Byte537B=0`; tail 2C53 (external, in 017E.2).
- Purpose: Resets the animation "wobble" state byte (537B) and scrolls/resumes the demo (2C53 is the loop-advance dispatcher reached from 3F8B's tail).
- Callers/callees: calls 0AB6; tail 2C53 (external).
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_0BFE_023DE — candidate name: `SceneChangeState3`
- Address: 017E:0BFE (linear 0x23FE).
- What it is: Enters a sub-scene state: `Byte11D2=3`, `Byte0006=0xFF`, `Byte1FC1=0x48`, `Word10BE=0`, `Byte5310=0`; runs 29F9; then `Byte11D2=0`.
- Purpose: 29F9 with a specific state triple, then clears 11D2 (a "pending state" flag).
- Callers/callees: calls 29F9; called from 0C21.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_0C21_02401 — candidate name: `MoveToSelectedEntity`
- Address: 017E:0C21 (linear 0x2421).
- What it is: The "go to the selected record" action: runs the unit-move loop, then loads the record at Word10BE, centers the camera on it, and arms the physics timer.
- How it works: 3F8B (`RunUnitMovementLoop`); `Byte11D0=0xE2`; loads record at Word10BE (+2/+4 fields) via 4B66 (`ScaleCursorDelta`) into Word0002/Word0004; 0BFE (`SceneChangeState3`); 9836; A590(SI=0x0C4F, BP=0x10) — registers 0C4F (`RunPhysicsStep`) as timer id 0x10.
- Callers/callees: called from 0749 dispatch; calls 3F8B, 4B66, 0BFE, 9836, A590.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_0C4F_0242F — candidate name: `RunPhysicsStep`
- Address: 017E:0C4F (linear 0x242F).
- What it is: One step of the entity physics/wobble engine; also installed as a timer callback.
- How it works: `WordC416=1`; 94A7(0x24); 463D(AX=Word1FB7) (append wobble sample); 4530 (`Call133WithSwap`); 4733 (`ConvolveRecords`); 4553 (`Call136WithSwap`); then `Byte5310--` — when it wraps 7→ (i.e. every 8 ticks) runs 321E (`ReadCursorCoords`) → 4B66 to refresh Word0002/Word0004.
- Callers/callees: called from 07E7 (timer), 0C21 registration; calls 463D, 4530, 4733, 4553, 321E, 4B66.
- Untested paths: none.
- Confidence: medium.
- Repro status: dormant in DuneRepro — the 0C21 registration reaches A590 only as a counting seam, and MainLoop.RunTeardown (07FE) removes the 0x0C4F wheel record each pass, so the repro never executes this routine.

### unknown_017E_0CF2_024D2 — candidate name: `InitSimulation`
- Address: 017E:0CF2 (linear 0x24D2).
- What it is: Initializes the procedural animation ("wobble") simulation: seeds constants, builds sub-tables, clears the entity buffer at 0x547F, arms the 0D5A timer.
- How it works: `Word3E0E=0x9B47`; `CsGlobals.Byte94A5=0x2B`; 94A4 (external); 93E7; 96D4(AX=2, SI=0x1580); 96D4(AX=3, SI=0x1588); 9580(SI=0x1590); 5092 (`LoadCursorTable1440`); clears 8 bytes at 0x547F descending; A590(SI=0x0D5A, BP=3) — installs `EntitySimulationTick` as timer 3; tail 9776.
- Callers/callees: calls 96D4, 9580, 5092, A590.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_0D47_02527 — candidate name: `ArmTickTimer`
- Address: 017E:0D47 (linear 0x2527).
- What it is: Sets `CsGlobals.Byte94A5=0x25`, `Word47C8=0`, then A5CA(SI=0x0D5A) — installs `EntitySimulationTick` as the timer handler.
- Callers/callees: called from 07E7; calls A5CA.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_0D47_02527_Asm — boilerplate adapter, no logic.

### unknown_017E_0D5A_0253A — candidate name: `EntitySimulationTick`
- Address: 017E:0D5A (linear 0x253A).
- What it is: The heart of the procedural entity animation: a per-tick loop that decays timers, rotates RNG values, and spawns/updates entities stored as 0x11-byte records at 0x47CA (count in `Word47C8`).
- How it works: `Byte5486--`; conditionally calls 0F27 (`SwitchMode`); decrements the [SI+4] and [SI+6] fields of the 0x11-byte record whose cursor is SI=0x547F; uses AFF2 RNG (external) to rotate `Word0000` (the RNG word); 0E47 (`RespawnEntity`) when [SI]<0; then loops CX=`Word47C8` records at 0x47CA step 0x11: reads word [DI+8] (type) and dispatches — types 0x14..0x1B get an RNG shift, 0x1C..0x28 get 0EED (`SignedFilterAverage`) x2 on [DI+0xD] plus `Word0000` rol x3 and AL+=0x14, else AL+=1; then 99AF and 98D8 (external) when [DI]>=0x140.
- Inputs/outputs: entity table at 0x47CA, RNG Word0000.
- Callers/callees: installed via A5CA (0D47, 0CF2); calls 0F27, 0E47, 0EED, AFF2, 99AF, 98D8.
- Untested paths: none.
- Confidence: medium-high.

### unknown_017E_0E47_02627 — candidate name: `RespawnEntity`
- Address: 017E:0E47 (linear 0x2627).
- What it is: Respawns a dead entity record using the RNG.
- How it works: `[SI+1]--`; when it goes negative: use Word0000 RNG (& 3 and & 0xC) to set [SI+7]=0xB or 0x11; AFF2+AFDD (external RNG helpers); `[SI]=8`; bit-manipulation mixing Word0000 rol and 4AF8 (`DecodeMotionByte`); 9959 (external); `[DI+0xD]=0`.
- Callers/callees: called from 0D5A; calls 4AF8, AFF2, AFDD, 9959.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_0EED_026CD — candidate name: `SignedFilterAverage`
- Address: 017E:0EED (linear 0x26CD).
- What it is: A 16-bit signed smoothing filter step: (DL+BL) then divide by 32 with sign handling (5-step rotate-right chain).
- Purpose: Exponential moving average used by the entity animation to smooth jitter.
- How it works: Adds DL to BL, then performs 5 rotate-right passes with sign correction (each rotate ≈ /2, total ÷32), returning BL/DL.
- Callers/callees: called from 0D5A.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_0EED_026CD_Asm — boilerplate adapter, no logic.

### unknown_017E_0F27_02707 — candidate name: `SwitchMode`
- Address: 017E:0F27 (linear 0x2D07).
- What it is: A mode loader that chooses between two far-call thunk slots depending on BL/AL.
- How it works: Depending on BL/AL: farcall 1CFC:0175 (pair Word44A0/44A2), or { farcall 1CFC:0106 (pair Word440C/0E); 9439; farcall 1CFC:0172 (pair Word449C/9E) }.
- Callers/callees: called from 0D5A.
- Untested paths: dynamic "Untested far call target {seg}:{off} at 017E:0F3B, 0F42, 0F4C" (indirect far call through a runtime-computed pointer; the generator could not model any target).
- Confidence: low-medium.

### unknown_017E_0F51_02731 — candidate name: `BootInit`
- Address: 017E:0F51 (linear 0x2D31).
- What it is: Boot-time initialization chain called from the entry (0000).
- How it works: Calls 0F8E (`InitStringAndReciprocalTables`), 10E2 (`StoreSegmentPointers`), 102B (`InitCursorPalette`), A5BE (external), 86BB twice (external); if `(Byte3EBF & 0x60) == 0`: copies `Segment0000Globals.Word046C` into Word5E43/45/47.
- Callers/callees: called from 0000.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_0F8E_0276E — candidate name: `InitStringAndReciprocalTables`
- Address: 017E:0F8E (linear 0x2D6E).
- What it is: Builds several in-memory tables at boot: copies CS strings into a data area, byte-swaps a 0x18C-byte word block, and builds a 0x63-entry reciprocal lookup table.
- How it works: Calls 845D (external); ES=CS; BA15 copies of CS strings (e.g. 0x3418→0xC40C); copies 0x18C bytes with word order swapped; reciprocal table: for each of 0x63 entries, AX = 0x10000/(2*srcword) computed from the table at 0x63E0 step 8 into 0x6316; sets Word60C7/Word60C9; more BA15 copies plus 10D2 (`SumPairsInPlace`) calls; Word53EE/Word53F0 = ES:DI (a data buffer pointer pair); tail 94A0 (external).
- Callers/callees: called from 0F51; calls 845D, BA15, 10D2, 94A0.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_102B_0280B — candidate name: `InitCursorPalette`
- Address: 017E:102B (linear 0x2E0B).
- What it is: Initializes a histogram/palette buffer at 0x66F6 and walks entity records.
- How it works: 94A7(0x3A); fills 0x100 words at ES:0x66F6 with 7; builds a histogram over 0xC5F9 bytes (range given by Word5FD7/Word5FD9) into the 0x66F6 area; record loop over 0x1D-byte records from offset 0xD5: 8997 (external), sets a 0x40 bit, touches [SI+0x11]/[SI+0x12]; second loop calls 58F7 per record with BP=0x10A6 (callback → `SetEntityRecordFields`).
- Callers/callees: called from 0F51; calls 94A7, 8997, 58F7 (with callback 10A6).
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_10A6_02886 — candidate name: `SetEntityRecordFields`
- Address: 017E:10A6 (linear 0x2E86... linear 0x2E86? offset 0x10A6 → linear 0x2E86).
- What it is: Writes the three coordinate-ish fields of an entity record and packs sign bits into [SI+0x13].
- How it works: `[SI+4]=DI`, `[SI+6]=DX`, `[SI+8]=BX`; then packs sign bits: nested xor-0x80 selection by AL>3/>5/>9 into `[SI+0x13]`.
- Callers/callees: called as a callback (BP=0x10A6) from 102B via 58F7.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_10A6_02886_Asm — boilerplate adapter, no logic.

### unknown_017E_10D2_028B2 — candidate name: `SumPairsInPlace`
- Address: 017E:10D2 (linear 0x2EB2).
- What it is: In-place pairwise summation over a word table: CX words count; each word += running accumulator; walks DI ±2 with CX halving per pair — a log-depth pairwise sum (butterfly/reduction).
- How it works: For CX iterations: AX = [ES:DI] + BX, store back; DI advances ±2; BX accumulates; CX halves each round — sums the table down to a scalar (the 10F/sum used elsewhere).
- Callers/callees: called from 0F8E, 20D3.
- Untested paths: none.
- Confidence: medium (shape certain; exact accumulation semantics worth re-checking).

### unknown_017E_10D2_028B2_Asm — boilerplate adapter, no logic.

### unknown_017E_10E2_028C2 — candidate name: `StoreSegmentPointers`
- Address: 017E:10E2 (linear 0x2EC2).
- What it is: Builds a pointer table in the data segment: stores SI words descending at ES:0x60DA from SI=0x2038, 0x11E entries; skips 0xFF-terminated strings via a strlen-like scan.
- How it works: ES=DS; loop 0x11E times storing SI (decreasing); string pointers scanned byte-by-byte until a 0xFF terminator.
- Callers/callees: called from 0F51.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_10E2_028C2_Asm — boilerplate adapter, no logic.

### unknown_017E_121C_029FC — candidate name: `EmptyStub`
- Address: 017E:121C (linear 0x2FFC).
- What it is: A near-return stub — the entire body is `NearReturn()`.
- Purpose: Used as a placeholder "view" callback in 0749 (BP=0x121C) when the fetched event word is negative; also a dispatch target (case 121C).
- Callers/callees: referenced from 0749.
- Untested paths: none.
- Confidence: high (trivial).

### unknown_017E_121C_029FC_Asm — boilerplate adapter, no logic.

### unknown_017E_129B_02A7B — candidate name: `ClampByte0026`
- Address: 017E:129B (linear 0x307B).
- What it is: Tiny conditional: if AL==8 and `Byte0026 >= 0x2A`, then `Byte0026 -= 0x20`.
- Purpose: Keeps the 0x26-range byte within one 0x20 band when the selection code is 8 (probably wraps a category counter).
- Callers/callees: called from 2F26 (`InsertSortedEntity`).
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_129B_02A7B_Asm — boilerplate adapter, no logic.

### unknown_017E_13C4_02BA4 — candidate name: `DrawSceneFrame`
- Address: 017E:13C4 (linear 0x31A4).
- What it is: Draws one frame of the scene using swapped data segments and a far-call render thunk.
- How it works: 7C9B (external); 29F9 (`ProcessSceneChange`); ES=Word5FF4, DS=Word5FF0; farcall 1CFC:016F via `SsUInt16[0x4498/0x449A]`; 97A2; 94A7(0x27); 9580; 9439; tail 9836.
- Callers/callees: calls 29F9 and the 1CFC:0169-0172 family indirectly.
- Untested paths: dynamic "Untested far call target {seg}:{off} at 017E:13DB" (indirect far call through a runtime-computed pointer; the generator could not model any target).
- Confidence: low-medium.

### unknown_017E_146D_02C4D — candidate name: `Call94A0WithParam`
- Address: 017E:146D (linear 0x324D).
- What it is: Pushes `Word3E0C` as an argument then calls 94A0 (external); the return path is untested.
- Callers/callees: calls 94A0 (external).
- Untested paths: "Untested return from call at 017E:1471".
- Confidence: low.

### unknown_017E_20D3_038B3 — candidate name: `LoadScriptBlock`
- Address: 017E:20D3 (linear 0x38B3).
- What it is: Loads the script block for the currently focused record into the 0xE97C staging area and sums it.
- Purpose: The 2D51 script interpreter reads commands via `[0xE97C + (index<<1)]`; this fills that staging table.
- How it works: SI = Word10BE - 0xD5 (record slot → byte offset); if SI >= 0xD5: calls 52AF (external) and checks AX-4 <= 4 → updates `Byte141C`; copies the record bytes via BA15 with DI=0xE97C; then 10D2 (`SumPairsInPlace`).
- Callers/callees: called from 04E3; calls 52AF, BA15, 10D2.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_29F9_041D9 — candidate name: `ProcessSceneChange`
- Address: 017E:29F9 (linear 0x41D9).
- What it is: The central scene-change dispatcher: rebuilds the whole scene state depending on `Byte0006`, the focus record and countdown flags.
- How it works: Sets `Word5377=0`; 509A; 9796; checks `Byte0006 == 0xFF` → 30E8 (`LookupRecordAt1396`) path; negative path label L_2A20: `Byte53E6 |= 1`, masks `Byte11D2 & 3`, then chains 2A2C (`ResetFilterState`) / 2A74 (`InitWobbleState`) / 9776 / 2A48 / 2AA2 (external) / 411E (`ResetAndTail` → untested return at 2A6E); positive path: 2CEB (`ClearEntitySlotTable`); `Byte0006` in {0x20,0x21,0x30} → 2A2C/2AA3; sets `Byte[Word10BE] |= 0x80` when 0x81; 2D51 (`RunScript`); checks `Byte11D7` → 2C7E (`ArmTimerIfType8`); 2C7D_Asm exits (external); `Byte537B`/`Byte52F4` checks → 2C53 (external) or 2C7D.
- Callers/callees: called from 04E3 chain, 0AD4, 0BBB, 0BFE, 13C4; calls 2A2C, 2A48, 2A74, 2AA3, 2C7E, 2CEB, 2D51, 30E8, 411E and external 2AA2, 2C53, 2C7D.
- Untested paths: "Untested return from call at 017E:2A6E".
- Confidence: medium.

### unknown_017E_2A2C_0420C — candidate name: `ResetFilterState`
- Address: 017E:2A2C (linear 0x420C).
- What it is: Clears the 0x384-word filter buffer at ES:0x185B and resets related state.
- How it works: Fills 0x384 words at ES:0x185B with 0; `Byte1FC1=0x14`; `Byte11D0=0`; 2A74; 446B (`EmptyStub2`); 2A48 (`InitCursorOverlay`).
- Callers/callees: called from 29F9; calls 2A74, 446B, 2A48.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_2A48_04228 — candidate name: `InitCursorOverlay`
- Address: 017E:2A48 (linear 0x4228).
- What it is: 4563 (`InitWobbleEngine`); 94A7(0x24); `WordC416=0`; ES=Word5FEC; tail 4733 (`ConvolveRecords`).
- Callers/callees: called from 2A2C; tail-calls 4733.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_2A74_04254 — candidate name: `InitWobbleState`
- Address: 017E:2A74 (linear 0x4254).
- What it is: Initializes the wobble/sound-ish channel state: builds the scale table, resets the 0x66F6 quad, and resets the ring-buffer cursor.
- How it works: 4706 (`BuildScaleTable`); 2AA3 (`RebuildCursorMap`); ES=Word5FEC; sets the quad at 0x66F6: Word66F6=0, Word66F8=Word1FBD, Word66FA=0x140, Word66FC=0x98 (pointer + value + two clamp constants 0x140/0x98); farcall 1CFC:011E; `Word1FC2=0x185B` (ring-buffer write cursor); tail 2AA2 (external).
- Callers/callees: called from 2A2C; tail 2AA2 (external).
- Untested paths: dynamic "Untested far call target {seg}:{off} at 017E:2A97" (indirect far call through a runtime-computed pointer; the generator could not model any target).
- Confidence: low-medium.

### unknown_017E_2AA3_04283 — candidate name: `RebuildCursorMap`
- Address: 017E:2AA3 (linear 0x4283).
- What it is: Refreshes the cursor/entity map: sets `Byte11D7=1`, handles countdown, selects code 0x28, then runs a 4x4 grid of 965D calls.
- How it works: `Byte11D7=1`; 2B7F (`MapCursorStyle`); if `Byte51E1==0`: 2B94 + 2BAB; else if `Byte51E0 != BL`: `Byte51E1=0x30`, 2B94; then 94A7(0x28); a 4x4 grid of 965D calls with word1=0x1E if `Word0002` in {0x2001,0x3001} else 0x14.
- Callers/callees: called from 08AC, 2A74, 3F8B region; calls 2B7F, 2B94, 2BAB, 94A7, 965D.
- Untested paths: "Untested return from call at 017E:2ABD".
- Confidence: medium.

### unknown_017E_2B41_04321 — candidate name: `AdvanceOrRefreshCountdown`
- Address: 017E:2B41 (linear 0x4321).
- What it is: Dispatch: if `Byte11D7 == 0` → 2B73 (external) else 2B48 (`DecrementCountdown`).
- Callers/callees: called from 3F8B, 09F1.
- Untested paths: none (directly).
- Confidence: medium.

### unknown_017E_2B48_04328 — candidate name: `DecrementCountdown`
- Address: 017E:2B48 (linear 0x4328).
- What it is: Far-calls the countdown driver, then decrements `Byte51E1` and tails to 2B73 when it hits 0.
- How it works: farcall 1CFC:0175; if `Byte3977` (external flag) → untested indirect far call "at 017E:2B69"; else `Byte51E1--`, and when zero → 2B73 (external, 017E.2).
- Callers/callees: called from 09F1, 2B41.
- Untested paths: "Untested indirect far call at 017E:2B69"; dynamic "Untested far call target {seg}:{off} at 017E:2B51" (indirect far call through a runtime-computed pointer; the generator could not model any target)
- Confidence: medium.

### unknown_017E_2B7F_0435F — candidate name: `MapCursorStyle`
- Address: 017E:2B7F (linear 0x435F).
- What it is: Computes a cursor/style index: AX=`Word00CF`; AH=AL>>2; AX &= 0x1C0F; AL = [0x3978 + AL] + AH — a table lookup through the byte table at 0x3978.
- Callers/callees: called from 2AA3.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_2B7F_0435F_Asm — boilerplate adapter, no logic.

### unknown_017E_2B94_04374 — candidate name: `SelectCode28`
- Address: 017E:2B94 (linear 0x4374).
- What it is: AX=0x28 then tail 2B97 (external, 017E.2).
- Callers/callees: called from 2AA3; tail 2B97.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_2BAB_0438B — candidate name: `ResetCountdown0106`
- Address: 017E:2BAB (linear 0x438B).
- What it is: Presets CX=0xF0, BX=0x180; farcall 1CFC:0106 (pair Word440C/0E); if `Byte3977` return, else an indirect far call (untested).
- Callers/callees: called from 09D4, 2AA3.
- Untested paths: "Untested indirect far call at 017E:2BC6"; dynamic "Untested far call target {seg}:{off} at 017E:2BB1" (indirect far call through a runtime-computed pointer; the generator could not model any target)
- Confidence: low-medium.

### unknown_017E_2BAB_0438B_Asm — boilerplate adapter, no logic.

### unknown_017E_2BCB_043AB — candidate name: `ResetCountdown0172`
- Address: 017E:2BCB (linear 0x43AB).
- What it is: Presets CX=0xF0, BX=0x180; farcall 1CFC:0172 (pair Word449C/9E); if `Byte3977` return, else an indirect far call (untested).
- Callers/callees: called from 09F1.
- Untested paths: "Untested indirect far call at 017E:2BE6"; dynamic "Untested far call target {seg}:{off} at 017E:2BD1" (indirect far call through a runtime-computed pointer; the generator could not model any target)
- Confidence: low-medium.

### unknown_017E_2BCB_043AB_Asm — boilerplate adapter, no logic.

### unknown_017E_2BEB_043CB — candidate name: `Arm9418Timer`
- Address: 017E:2BEB (linear 0x43CB).
- What it is: SI=0x9418 then tail A5CA (timer installer) — arms the handler table at 0x9418.
- Callers/callees: called from 0749, 07E7, 2C7E; tail A5CA.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_2BEB_043CB_Asm — boilerplate adapter, no logic.

### unknown_017E_2C75_04455 — candidate name: `AdvanceLoopState`
- Address: 017E:2C75 (linear 0x4455).
- What it is: Loop-state advance for the demo's cycling intro: DX += 0x46; BX += 0xA; CX--; then jumps into 2C7D_Asm (external, 017E.2).
- Callers/callees: called from 3F8B; tail 2C7D (external).
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_2C7E_0445E — candidate name: `ArmTimerIfType8`
- Address: 017E:2C7E (linear 0x445E).
- What it is: 2BEB (`Arm9418Timer`); then if the low byte of `Word0002` == 8 and the high byte < 0x40: A590(SI=0x9418, BP=0xC) — installs the 0x9418 handler as timer 0xC.
- Callers/callees: called from 0749, 29F9; calls 2BEB, A590.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_2C97_04477 — candidate name: `PickWobbleAmount`
- Address: 017E:2C97 (linear 0x4477).
- What it is: Presets wobble amounts: DX=0x95, BX=0x39; if `Byte0003 >= 0x40`: DX=0xB5, BX=0x49.
- Purpose: Chooses larger animation amplitude when a threshold byte (53?? no — Byte0003) is high; consumed by 2CAB and 3F8B.
- Callers/callees: called from 3F8B (twice).
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_2C97_04477_Asm — boilerplate adapter, no logic.

### unknown_017E_2CAB_0448B — candidate name: `SetupAnimParams`
- Address: 017E:2CAB (linear 0x448B).
- What it is: Configures four animation parameters via 9665, with clamps derived from `Byte537B`.
- How it works: Four 9665(AX, BX) calls building amplitude/frequency parameters; clamps read `Byte537B` (the wobble step counter) so amplitudes shrink/grow with progress.
- Callers/callees: called from 3F8B; calls 9665.
- Untested paths: none.
- Confidence: low.

### unknown_017E_2CEB_044CB — candidate name: `ClearEntitySlotTable`
- Address: 017E:2CEB (linear 0x44CB).
- What it is: Fills 0x2E words at ES:0x5421 with 0xFFFF (invalidates the entity slot table).
- Callers/callees: called from 29F9.
- Untested paths: none.
- Confidence: medium (trivial fill).

### unknown_017E_2CEB_044CB_Asm — boilerplate adapter, no logic.

### unknown_017E_2CFB_044DB — candidate name: `ActivateEntityIndex`
- Address: 017E:2CFB (linear 0x44DB).
- What it is: Cursor dispatch: looks up the entity slot selected by the mouse cursor and activates it.
- How it works: Uses `Word53E2` as the index (special case: +`Byte53B2` when index 0x0F); DX = `[DI + 0x5421]` (slot value); if < 0 → return; `Byte53E6 |= 0x80`; 29F9 (`ProcessSceneChange`); clamps against 0xF0/0x71; farcall 1CFC:016F (pair `SsUInt16[0x4498/9A]`, BP=6); 97A2.
- Callers/callees: called from cursor/event handlers; calls 29F9, 97A2.
- Untested paths: dynamic "Untested far call target {seg}:{off} at 017E:2D47" (indirect far call through a runtime-computed pointer; the generator could not model any target).
- Confidence: low-medium.

### unknown_017E_2D51_04531 — candidate name: `RunScript`
- Address: 017E:2D51 (linear 0x4531).
- What it is: The demo's tiny script interpreter — executes word/byte command streams staged at 0xE97C (filled by 20D3).
- How it works: SP -= 0x18; `Word541F=SP` (script stack pointer); 94A7((SP>>4)+0x13); SI = `[0xE97C + ((word & 0xF) << 1)]` (command-stream pointer); 2F6D (`ResetScriptStack`); loop: read word — 0xFFFF ends; >= 0: bytes are copied into `CsGlobals.Byte957F`, opcode DI==1 has a special path → 2F26 (`InsertSortedEntity`) when `Byte53E6 & 0x81 == 0`, else 9594; word < 0: if AH==0xC0 reads 4 words and far-calls 1CFC:0139 (pair Word4450/52, BP=0xFFFF), else 2DE0 (`FixedPointScriptStep`).
- Callers/callees: called from 29F9; calls 2F6D, 2F26, 2DE0, 94A7, 9594.
- Untested paths: none (per generator; downstream stubs raise their own); dynamic "Untested far call target {seg}:{off} at 017E:2DD9" (indirect far call through a runtime-computed pointer; the generator could not model any target)
- Confidence: medium-high.

### unknown_017E_2DE0_045C0 — candidate name: `FixedPointScriptStep`
- Address: 017E:2DE0 (linear 0x45C0).
- What it is: Executes a fixed-point "script block" command: two symmetric loops (ascending/descending) that call the 1CFC:016C thunk (pair Word4494/96) while accumulating fixed-point values.
- How it works: Stores `Byte5416/5415`; `Word3ACD = (sbyte)<<4`; `Word3ACF`; `Word5417/5419`; 2FFD (`AddFixedPointSample`) loops until the 0x4000/0x8000 bit appears; sets `Word541B/541D`; 2FFD again; `Word3AD1`; two symmetric loops calling farcall 1CFC:016C; accumulates results.
- Callers/callees: called from 2D51; calls 2FFD.
- Untested paths: dynamic "Untested far call target {seg}:{off} at 017E:2EC7, 2EF8" (indirect far call through a runtime-computed pointer; the generator could not model any target).
- Confidence: low-medium.

### unknown_017E_2DE0_045C0_Asm — boilerplate adapter, no logic.

### unknown_017E_2F26_04706 — candidate name: `InsertSortedEntity`
- Address: 017E:2F26 (linear 0x4706).
- What it is: Inserts an entity into the sorted slot table at 0x5421 and updates related state.
- How it works: `[DI + 0x5421] = DX`, `[DI + 0x5423] = BX` (DI = (AX<<1)<<1); 94A7(0x26); clamps `Byte53B2`/AL to 0x0F; 76AC (external); 129B (`ClampByte0026`) — on CF: AL=0x11, BX += 0x35; 965D; 9594; tail 94A7.
- Callers/callees: called from 2D51; calls 94A7, 76AC, 129B, 965D, 9594.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_2F6D_0474D — candidate name: `ResetScriptStack`
- Address: 017E:2F6D (linear 0x474D).
- What it is: Resets the script stack area: fills 0x17 bytes with 0xFF at `Word541F`; if `Byte53BA` is set, copies `Byte53B1` bytes from CS:Word53BE, else runs a PRNG-driven bit-selection loop.
- How it works: Fills the stack template with 0xFF; branch on `Byte53BA`; PRNG path: DX = `Word0010 ^ Word0000`... shift-right loop calling 2FDE (`FindSentinelAndStore`) on carry; then if `Byte53B1` nonzero: AX=0x10, 2FDE.
- Callers/callees: called from 2D51; calls 2FDE.
- Untested paths: "Untested return from call at 017E:2FC9".
- Confidence: low-medium.

### unknown_017E_2F6D_0474D_Asm — boilerplate adapter, no logic.

### unknown_017E_2FDE_047BE — candidate name: `FindSentinelAndStore`
- Address: 017E:2FDE (linear 0x47BE).
- What it is: Scans a byte table (based at DI) for the sentinel 0xFF; computes an index via the BL/CL wrap loops and stores AL at the found position.
- How it works: BX=AX; BL += CH; loop BL -= CL while (BL+CL) >= CL (a modular decrement — "find index whose running count hits CL"); BL += CL; checks `[BX+DI] == 0xFF`; if not the terminator, advances BX while bytes != 0xFF and BL keeps wrapping; finally stores AL at `[BX+DI]`.
- Purpose: Used by 2F6D to select/set script-stack bytes in a PRNG-driven way.
- Callers/callees: called from 2F6D.
- Untested paths: none.
- Confidence: low (mechanics traced exactly, intent guessed).

### unknown_017E_2FDE_047BE_Asm — boilerplate adapter, no logic.

### unknown_017E_2FFD_047DD — candidate name: `AddFixedPointSample`
- Address: 017E:2FFD (linear 0x47DD).
- What it is: Prepares fixed-point accumulators and appends a sample into the ES buffer via 306A.
- How it works: Saves BX/CX/DX/DI; `Word5411 = DX`, `Word5413 = BX` (accumulator pair); DX -= DI; BX = -(BX - CX); DX = -DX (carry set); calls 306A (`AppendToBuffer`); restores registers.
- Callers/callees: called from 2DE0; calls 306A.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_2FFD_047DD_Asm — boilerplate adapter, no logic.

### unknown_017E_306A_0484A — candidate name: `AppendToBuffer`
- Address: 017E:306A (linear 0x484A).
- What it is: Appends one or more fixed-point values to the word buffer at `Word3ACB` (ES segment), with optional normalization.
- How it works: Three main paths: (1) BX==0: accumulate DX into `Word5411`, append the sum once, advance `Word3ACB`; (2) DX==0: fill CX+1 copies of BX (sign-corrected via `Word5413`); (3) general: pushes the operand pair, walks CX iterations selecting between two stacked operands, accumulating `Word5411` per element and appending each result to the buffer. All paths advance `Word3ACB` by ±2 per element.
- Callers/callees: called from 2FFD.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_306A_0484A_Asm — boilerplate adapter, no logic.

### unknown_017E_30E8_048C8 — candidate name: `LookupRecordAt1396`
- Address: 017E:30E8 (linear 0x48C8).
- What it is: Pointer-table lookup: SI = `[DS + ((DX>>8)<<1) + 0x1396] + (DL-1)*5`.
- Purpose: Fetches one of 5-byte records from the table based at 0x1396, indexed by the high byte of DX, offset by DL.
- Callers/callees: called from 29F9 (the `Byte0006==0xFF` path).
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_30E8_048C8_Asm — boilerplate adapter, no logic.

### unknown_017E_321E_049FE — candidate name: `ReadCursorCoords`
- Address: 017E:321E (linear 0x49FE).
- What it is: Returns the current focus coordinates: if BL == 0x80 returns the live `Word0002/Word0004`; otherwise sign-extends AL and returns the 0x1D-byte record at `Word10BE`'s +2/+4 fields.
- How it works: DX = Word0002, BX = Word0004; if BL != 0x80: sign-extend AL (sbyte) and return; else index = Word10BE; DX = `[index+2]`, BX = `[index+4]`.
- Callers/callees: called from 4563, 461E, 4A84, 503F.
- Untested paths: none.
- Confidence: medium-high.

### unknown_017E_321E_049FE_Asm — boilerplate adapter, no logic.

### unknown_017E_323A_04A1A — candidate name: `FindRecordByField`
- Address: 017E:323A (linear 0x4A1A).
- What it is: Searches the 0x1D-byte record table based at 0xB8 (the 0xFF-word-terminated table 3369 walks) for a record whose +6 field equals DI; sets ZF when found, SI|=0 (zero) when the 0xFFFF terminator is hit.
- How it works: SI = 0xB8; loop: SI += 0x1D; if `[SI] == 0xFFFF` → SI=0, return (ZF from the compare); else compare DI against `[SI+6]`; loop while not equal.
- Callers/callees: called from 3369, 4563.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_323A_04A1A_Asm — boilerplate adapter, no logic.

### unknown_017E_3369_04B49 — candidate name: `FindNextFlaggedRecord`
- Address: 017E:3369 (linear 0x4B49).
- What it is: Finds the next record with the 0x40 flag bit among 8 records, with a cooldown byte (`Byte1FC8`).
- How it works: If `Byte1FC8 != 0`: decrement it and return (cooldown). Otherwise compute the start index from `Byte11D0` (the `+0x20 & 0x40` test swaps CX/AX to pick forward/backward scan); call 893E (external — returns SI start); scan 8 records byte-wise for the 0x40 bit; when found: push CX, push SI, call 323A (`FindRecordByField`) — return path untested.
- Callers/callees: called from 461E; calls 893E, 323A.
- Untested paths: "Untested return from call at 017E:3396".
- Confidence: low-medium.

### unknown_017E_3369_04B49_Asm — boilerplate adapter, no logic.
### unknown_017E_3F8B_0576B — candidate name: `RunUnitMovementLoop`
- Address: 017E:3F8B (linear 0x576B).
- What it is: The outer unit/entity movement loop of the demo: iterates over records moving them, re-projecting the view each pass, and advancing the demo state machine.
- Purpose: Drives the "marching" animation sequence — the repeated DX/BX advances and the 2C75 loop dispatcher.
- How it works: 5092 (`LoadCursorTable1440`); `Byte537B=0`; loop: pushes Word54BF and CX; 97A2 (external draw); 94A7(0x2A); 93E7; 2C97 (`PickWobbleAmount`); reads `Byte537B`, subtracts 0x0E — when in range, clamps a repeat count (neg-aware loop subtracting CX) and computes AX=(AL²)>>1, BX -= AX (perspective scaling); 2CAB (`SetupAnimParams`); 2C97 again; if `Byte52F4` nonzero → break out to the untested tail; 9836; if `Byte51E1 != 0` → 2B41 (`AdvanceOrRefreshCountdown`, untested return); else pops, `Byte537B += CL`, and when `Byte537B >= 0x20` returns; inner do-loop waits while `Word54BF - BX - 0x14 < 0x14`. Break path: pushes Byte537B, zeroes it, 2C75 (`AdvanceLoopState`, untested return).
- Callers/callees: called from 0C21; calls 5092, 97A2, 94A7, 93E7, 2C97, 2CAB, 9836, 2B41, 2C75.
- Untested paths: "Untested return from call at 017E:3FF1"; "Untested return from call at 017E:3FE0".
- Confidence: medium.

### unknown_017E_405A_0583A — candidate name: `RenderAllViews2C`
- Address: 017E:405A (linear 0x583A).
- What it is: Draws 0x2C view frames in a loop: each iteration selects code 0x37 and calls the view callback AFA0 with BP=0x4075.
- How it works: 94A7(0x37); loop while `Byte54A7 < 0x2C`: BP=0x4075, AX=0x21, AFA0 (external view-runner); `Byte54A7 += 1`.
- Callers/callees: called from 0749 dispatch; calls 94A7, AFA0 (callback 4075).
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_4075_05855 — candidate name: `AdvanceCursorRenderCallback`
- Address: 017E:4075 (linear 0x5855).
- What it is: The AFA0 view callback used by 405A: advances the cursor render stream and steps it.
- How it works: SI = `Word54A9` (stream cursor); `Word54A9 += 8`; 97AA (external); 409E (`StreamCursorStep`); then based on `Byte54A7` compared against 0x16/0x18/0x25 calls 409E zero, one, or twice; returns via 9849 (external).
- Callers/callees: invoked as a callback via AFA0(BP=0x4075) from 405A; calls 97AA, 409E, 9849.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_409E_0587E — candidate name: `StreamCursorStep`
- Address: 017E:409E (linear 0x587E).
- What it is: Reads consecutive words from the stream at `Word54A9`, wraps into the Word53EE buffer when it runs past the 0x2C sentinel, and feeds each pair to 9594.
- How it works: Saves Word5FD7/5FD9; index=`Word54A9`; AX=[index]; if `AX-0x2C >= 0x2C` (past sentinel) resets the scan pair (Word5FD7/5FD9 = Word53EE+2 / Word53F0); reads the next word; updates Word54A9; 9594(AX, BX=AX, DX=word, ...); restores the saved pair.
- Callers/callees: called from 4075; calls 9594.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_411E_058FE — candidate name: `ResetAndTail`
- Address: 017E:411E (linear 0x58FE).
- What it is: Sets `Word52F1=0` then calls 503F (`StubReadCursorCoords`) — whose return is untested.
- Callers/callees: called from 29F9 (negative path); calls 503F.
- Untested paths: "Untested return from call at 017E:4124".
- Confidence: low.

### unknown_017E_4232_05A12 — candidate name: `SetFlag11D3`
- Address: 017E:4232 (linear 0x5A12).
- What it is: Sets `Byte11D3 = 1` and returns. A one-liner flag setter used by the scene state machine.
- Callers/callees: dispatch target from the event loop family.
- Untested paths: none.
- Confidence: medium (trivial).

### unknown_017E_4232_05A12_Asm — boilerplate adapter, no logic.

### unknown_017E_4465_05C45 — candidate name: `Arm4326Timer`
- Address: 017E:4465 (linear 0x5C45).
- What it is: SI=0x4326 then tail A5CA — installs the timer handler table at 0x4326.
- Callers/callees: called from the scene-change family; tail A5CA.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_446B_05C4B — candidate name: `EmptyStub2`
- Address: 017E:446B (linear 0x5C4B).
- What it is: A near-return stub (body is just `NearReturn()`); called from 2A2C as a no-op placeholder.
- Callers/callees: called from 2A2C.
- Untested paths: none.
- Confidence: high (trivial).

### unknown_017E_446B_05C4B_Asm — boilerplate adapter, no logic.

### unknown_017E_4530_05D10 — candidate name: `Call133WithSwap`
- Address: 017E:4530 (linear 0x5D10).
- What it is: DS-swap far-call wrapper: pushes DS, sets ES=Word5FEC / DS=Word5FF4, far-calls the 1CFC:0133 driver thunk, restores DS.
- Purpose: The driver segment expects a particular DS; this shim sets it up per call.
- Callers/callees: called from 0C4F; far-calls 1CFC:0133 (validated target, throws if it differs).
- Untested paths: "Untested far call target ... at 017E:4539" if the SS-resident pointer differs from 1CFC:0133.
- Confidence: high on mechanics.

### unknown_017E_4553_05D33 — candidate name: `Call136WithSwap`
- Address: 017E:4553 (linear 0x5D33).
- What it is: DS-swap far-call wrapper: ES=Word5FEE, DS=Word5FEC, far-call 1CFC:0136, restore DS.
- Callers/callees: called from 0C4F; far-calls 1CFC:0136.
- Untested paths: "Untested far call target ... at 017E:455C" if pointer differs.
- Confidence: high on mechanics.

### unknown_017E_4563_05D43 — candidate name: `InitWobbleEngine`
- Address: 017E:4563 (linear 0x5D43).
- What it is: Initializes/resets the procedural wobble engine: zeroes the 0x384-word buffer at 0x185B, resets noise state, and (when `Byte1FC1 == 0x14`) seeds the LCG and generates the first sample burst; otherwise runs a 5-iteration record loop.
- How it works: Clears buffer (Word1FC2=0x185B); `Byte1FC8=0`, Word1FC6=0, Word1FC4=0; 321E (`ReadCursorCoords`) via a seed probe; if `Byte1FC1 == 0x14`: `Word1FB9 = Word0004 ^ DX` (LCG seed); 8904 (external); 48AB (`SelectGeneratorByNibble`); conditionally 323A (`FindRecordByField`) → sets Word1FC6 via 52AF (external) and Word202E=0x48BA (generator selector); then a 0x1E-iteration loop: each pass mixes Word0002 into the LCG state (`BX ^= Word0002; BX += 0x301; Word1FB9 = BX`) and calls 463D (`AppendWobbleSample`); last pass stores Word1FC4. The alternate path (Byte1FC1 != 0x14) loops 5 times: 461E (`WobbleRecordUpdate`) + 4B66 (`ScaleCursorDelta`), restoring Word11D5.
- Callers/callees: called from 2A48; calls 321E, 8904, 48AB, 323A, 52AF, 463D, 461E, 4B66.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_461E_05DFE — candidate name: `WobbleRecordUpdate`
- Address: 017E:461E (linear 0x5DFE).
- What it is: Updates one wobble record: reseeds the LCG from (BX^DX), runs 8904/48AB/3369, then appends 8 wobble samples via 463D.
- Callers/callees: called from 4563; calls 8904, 48AB, 3369, 463D.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_461E_05DFE_Asm — boilerplate adapter, no logic.

### unknown_017E_463D_05E1D — candidate name: `AppendWobbleSample`
- Address: 017E:463D (linear 0x5E1D).
- What it is: Appends one wobble sample into the ring buffer at 0x185B (cursor Word1FC2), pulling per-sample values from the LCG or the alternate generator selected by `Word202E`.
- How it works: DI=Word1FC2; 48BA (`LcgStep`) primes; AL of Word1FB9 selects a sub-table at 0x1FC9 (+ (word&0x38)); loop of 4 (CX=4): stores AX at [ES:DI], copies `[DS:SI]` next to it, advances DI; on the 3rd word, splices in Word1FC4/Word1FC6 if nonzero; per-word generator dispatch via `Word202E`: 0x48BA (`LcgStep`) or 0x48E2 (`LcgStepRejection`), else untested; wraps DI to 0x185B when passing 0x1F63; stores Word1FC2=DI.
- Callers/callees: called from 0C4F, 4563, 461E; dispatches to 48BA/48E2.
- Untested paths: "Untested near call target 0x{Word202E} at 017E:4678" (only 48BA/48E2 modeled).
- Confidence: medium.

### unknown_017E_463D_05E1D_Asm — boilerplate adapter, no logic.

### unknown_017E_4706_05EE6 — candidate name: `BuildScaleTable`
- Address: 017E:4706 (linear 0x5EE6).
- What it is: Builds a 0x28-entry scaling table at 0x1F65 from the fixed-point scale pair Word1FBB/Word1FBF.
- How it works: For CX=1..0x28: AX = (CX * Word1FBB) low word (Mul16); then a two-step Div16 by that product against Word1FBF<<16 and DX<<16 — producing a reciprocal-style scale per index; stores the resulting word at [ES:DI] stepping ±2.
- Purpose: Per-entry reciprocal/scale factors used by 4733's convolution and the 479D integration.
- Callers/callees: called from 2A74.
- Untested paths: none.
- Confidence: medium (mechanics traced; the exact rational intent of the double division is inferred).

### unknown_017E_4706_05EE6_Asm — boilerplate adapter, no logic.

### unknown_017E_4733_05F13 — candidate name: `ConvolveRecords`
- Address: 017E:4733 (linear 0x5F13).
- What it is: Convolves the wobble ring buffer: for each of 0x12C 6-byte records starting at the write cursor (wrapping to 0x1F5D), scales and integrates it via 479D.
- How it works: SI = Word1FC2 - 6 (wraps below 0x185B to 0x1F5D); loop 0x12C times: if `[SI] != 0`: AX <<= 1 → index 0x1F63+2*AX → weight word1; AH=Byte1FC1; Mul16(AX, word1) + Word1FBD; IMul16/IDiv16 chain (([SI+2]*word1)/0x100) + 0xA0; Div16(0x10000, word1) → scale; calls 479D (`IntegrateEntityMotion`) with (AX=record field, DX, BX, BP=scale...); afterwards `[SI] -= SsUInt16[0xC416]`; SI -= 6 with wrap.
- Callers/callees: called from 2A48 (tail), 0C4F; calls 479D.
- Untested paths: none.
- Confidence: low-medium (structure certain, semantics inferred).

### unknown_017E_479D_05F7D — candidate name: `IntegrateEntityMotion`
- Address: 017E:479D (linear 0x5F7D).
- What it is: The fixed-point integrator behind the wobble: clamps position words 0x1857/0x1859 to bands (0x140 / 0x96), converts a record field into a scaled delta via the 0x1857 scale, and hands off to the 1CFC:0169 driver thunk.
- How it works: Clamps BP against 0x100 when Byte1FC1==0x14; switches DS to Word5FD9; reads the record at Word5FD7-relative index; Div16 by the scale word1; clamps `SsUInt16[0x1857]` into [0,0x140) and `0x1859` into [0,0x96); computes signed corrections (Mul16/IDiv16 chains, negate paths); if the 0x1859 clamp stays in range and is nonzero: far-calls 1CFC:0169 (pair Word4490/92) with BP=scale, DI=offset, AX=value; returns via L_487A (CF set) or L_479A.
- Callers/callees: called from 4733.
- Untested paths: "Untested far call target ... at 017E:4872" if the pointer differs from 1CFC:0169.
- Confidence: low-medium.

### unknown_017E_48AB_0608B — candidate name: `SelectGeneratorByNibble`
- Address: 017E:48AB (linear 0x608B).
- What it is: AX &= 0x0F; AX <<= 1; `Word202E = [DS + AX + 0x200E]` — picks a generator function address from a pointer table at 0x200E using the low nibble.
- Purpose: Chooses which noise generator (48BA LCG vs 48E2 rejection LCG) drives 463D.
- Callers/callees: called from 4563, 461E.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_48AB_0608B_Asm — boilerplate adapter, no logic.

### unknown_017E_48BA_0609A — candidate name: `LcgStep`
- Address: 017E:48BA (linear 0x609A).
- What it is: The demo's pseudo-random number generator step: `Word1FB9 = 0xE56D * Word1FB9 + 1` (a classic LCG); returns the high byte & 7.
- How it works: Mul16(0xE56D, Word1FB9); AX++; store Word1FB9=AX; AL=AH; AX &= 7; returns.
- Callers/callees: called from 463D (direct + via Word202E dispatch).
- Untested paths: none.
- Confidence: high (it is textbook LCG).

### unknown_017E_48BA_0609A_Asm — boilerplate adapter, no logic.

### unknown_017E_48E2_060C2 — candidate name: `LcgStepRejection`
- Address: 017E:48E2 (linear 0x60C2).
- What it is: Same LCG as 48BA but with rejection sampling: loops until the high byte's low nibble is <= 0x0B.
- Purpose: Produces a uniform value in 0..0x0B (12 outcomes) instead of the raw 0..7.
- Callers/callees: dispatched from 463D via Word202E.
- Untested paths: none.
- Confidence: medium-high.

### unknown_017E_48E2_060C2_Asm — boilerplate adapter, no logic.

### unknown_017E_4A84_06264 — candidate name: `AngleBetweenWrapper`
- Address: 017E:4A84 (linear 0x6264).
- What it is: Thin wrapper: 321E (`ReadCursorCoords`) then tail-calls 4A93 (`FixedVectorScale`) with CX=[DI+4], DI=[DI+2].
- Callers/callees: called from 4B2B; calls 321E, 4A93.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_4A84_06264_Asm — boilerplate adapter, no logic.

### unknown_017E_4A93_06273 — candidate name: `FixedVectorScale`
- Address: 017E:4A93 (linear 0x6273).
- What it is: Computes a fixed-point ratio between two signed deltas (BX and DX-DI) at 0x20 (32x) scale, with a halving pre-step when the delta is large (|BX| >= 0x80).
- How it works: BX = -(BX - CX)... wait: `BX -= CX; BX = -BX; word1 = -(DX - DI)`; if BX out of [-0x80, 0x80): halve both; AX=|BL<<8|; compares |word1| against AX; depending on which is larger computes IMul16(0x20, other)/this via IDiv16, adjusts the quotient byte sign (xor/negate paths) and returns AL (scaled result) plus the components in BX/CX/DX.
- Purpose: Converts pixel deltas into a screen-space scale used by the cursor movement math (4B2B/4B66).
- Callers/callees: called from 4A84.
- Untested paths: none.
- Confidence: low-medium (arithmetic traced exactly; the semantic label is inferred).

### unknown_017E_4A93_06273_Asm — boilerplate adapter, no logic.

### unknown_017E_4AF8_062D8 — candidate name: `DecodeMotionByte`
- Address: 017E:4AF8 (linear 0x62D8).
- What it is: Converts a signed motion code byte into sign-magnitude 16-bit pieces: sign-extends, splits into magnitude (AL) and direction (BX = ±0x20).
- How it works: BX=AX; BL += 0x20; BH = BL & 0x7F; if BH < 0x40: negative-range path (negate, BX=0xFFE0 or 0x0020 based on sign); else positive-range path (AL -= 0x40; DX=0x20 or 0xFFE0, negate when needed); returns AX=sign-extended byte, BX=magnitude selector.
- Purpose: Decodes the entity motion bytes stored in records (used by 0E47 respawn and 4B66).
- Callers/callees: called from 0E47, 4B66.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_4AF8_062D8_Asm — boilerplate adapter, no logic.

### unknown_017E_4B2B_0630B — candidate name: `MoveCursorState`
- Address: 017E:4B2B (linear 0x630B).
- What it is: Advances the cursor state byte `Byte11D0`: either via the 4A84/4A93 screen-space ratio or by direct clamping of BX against ±0x4D, setting the 0x80/0x40 flag bits.
- How it works: If `Byte11D4 == 0` and `Byte11D1 == 0`: DI=Word11CE, 4A84 (`AngleBetweenWrapper`); on CF return early; else clamp: if BX in [-0x4D, 0x4D] return; AH = Byte11D0 - 0x40 xor BH; if that's >= 0: AL = (Byte11D0 & 0x80) | 0x40; store `Byte11D0 = AL`.
- Callers/callees: called from 4B66 (head); calls 4A84.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_4B66_06346 — candidate name: `ScaleCursorDelta`
- Address: 017E:4B66 (linear 0x6346).
- What it is: The heavy cursor-movement scaler: runs 4B2B, then converts the cursor code into a scaled pixel delta using the reciprocal table at 0x6316 and the 4AF8 decoder, updating `Byte11D5` and possibly `Byte11D0`/DX wrap.
- How it works: 4B2B (`MoveCursorState`); AL=Byte11D0; BX <<= 1 (abs); BP = `[0x6316 + BX]` (reciprocal table built at 0F8E); 4AF8 (`DecodeMotionByte`) on DX; IMul16/IDiv16 chains scale BP by the decoded magnitude (÷0x20 twice); |quotient| added to `Word11D5` with a further division when AH>1; stores `Byte11D5 = AL`; BX += |sbyte AH|; DX += word2; if BX+0x60 >= 0xC0: `Byte11D0 += 0x80`, DX += 0x8000 (a wrap flag).
- Callers/callees: called from 0C21, 4563; calls 4B2B, 4AF8.
- Untested paths: none.
- Confidence: low-medium.

### unknown_017E_503F_0681F — candidate name: `StubReadCursorCoords`
- Address: 017E:503F (linear 0x681F).
- What it is: A stub whose entire modeled body is a call to 321E (`ReadCursorCoords`) followed by FailAsUntested on the return.
- Callers/callees: called from 411E.
- Untested paths: "Untested return from call at 017E:503F".
- Confidence: low.

### unknown_017E_5092_06872 — candidate name: `LoadCursorTable1440`
- Address: 017E:5092 (linear 0x6872).
- What it is: SI=0x1440, DI=0x5E5B then tail-calls 508B (external, 017E.2) — installs the cursor/table set at 0x1440 against destination 0x5E5B.
- Callers/callees: called from 0CF2, 3F8B; tail 508B.
- Untested paths: none.
- Confidence: low-medium.

Coverage: 162 declarations in CfgGeneratedOverrides.017E.1.cs (124 real functions including entry_017E_0000_017E0, plus 38 _Asm wrapper adapters); 162 documented above - 162/162.
