# Segment 017E, part 3 — CfgGeneratedOverrides.017E.3.cs

Source: `A43A6F7F...\spice86dumpCfgGeneratedOverrides\CfgGeneratedOverrides.017E.3.cs`
(2,106 lines; Spice86 CFG-generated pseudocode for code segment 017E of DUNEDEM.EXE).

## Segment role

Segment 017E is Westwood's **engine code segment** for the Dune II demo: game
initialization, the timer/interrupt plumbing, the EMS memory manager, the RLE
resource loader, and the scene/script dispatch helpers. This particular file
(part 3) contains **92 `public virtual` declarations**: **63 real functions**,
**28 `_Asm` boilerplate wrappers** (one per some functions; each wrapper is a
plain adapter that calls the real body and returns `Returned`), and one
`interrupt_handler_0x1C_017E_B300_0CAE0` declaration (trivial IRQ 1Ch stub).

The code splits into two clusters:

1. **Main contiguous block 017E:AFA0–BBB9** (file offsets 0xB1A0–0xBE5C). This
   is the demo's "system services" cluster, further groupable as:
   - **Random numbers** (AFC4–B005): three linear-congruential RNG streams.
   - **Script/text parsing** (B0A5, B136): case-insensitive keyword matcher.
   - **Main init** (B146, B15F): the demo startup routine.
   - **Timer / PIT / IRQ** (B229, B285, B2CE, B300): 8253 PIT programming at
     ~18.2 Hz base, IRQ 0 hook, tick dispatcher.
   - **Mouse driver init** (B337).
   - **EMS block manager** (B43D–B814): page setup, block table, EMS copy
     dispatch via late-bound function pointers (WordB439/WordB43B).
   - **Tick dispatcher** (B8DF, B92C).
   - **RLE resource loader + heap manager** (BA15–BB32): packed .SQZ-style
     data decode and a paragraph heap with compaction.
   - **File loader** (BB58–BBB9): DOS open/read/close with drive retry.
2. **Scattered low-address stubs/helpers** (0858–0B16, 2AA2–2C7D, 508B,
   842D–845C, 950E–99FA, A719–A92B): tiny scene-registration thunks
   (register code 0x2D/0x2F/0x33 with the 017E.2 "scene registrar" 94A7),
   empty stubs, a 3-word copy helper, and a handful of guarded dispatch stubs.

Conventions: register names (AX, BX, CX, DX, SI, DI, BP, DS, ES) are the real
8086 registers; `DsGlobals.WordXXXX` / `CsGlobals.WordXXXX` are memory-mapped
globals; `NearCall`/`FarCall` are real calls; `FailAsUntested` marks paths the
CFG generator could not model. Names in funcs.h by prior workers (f_017E_xxxx)
were generic; the proposed names below are new and marked with confidence.

## Function entries — main block (017E:AFA0–BBB9)

### unknown_017E_AE8A_0C66A — candidate name: `StackPopEpilogueTrampoline`
- Address: 017E:AE8A (linear 0x0C66A).
- What it is: A stack-surgery trampoline. It pops the top word off the 8086 stack into AX, writes that value into the emulated stack frame slot at SS:[entrySP+0x0E] (the frame's "Arg12" word), restores BP/DI/SI/DX/CX/BX from the machine stack, and returns.
- Purpose / why it exists: Pairs with the late-binding trampoline at 017E:AE77 (file 017E.2), whose body is `push bx..push bp; AX = ReturnIp` — i.e. it rewrites the *top of the real stack* so the CPU pops back to a chosen address. AE8A is the mirror-image helper that parks the popped value into the frame's argument word. Westwood used these as hand-rolled "computed call / caller-IP retrieval" idioms; the CFG generator models them as distinct virtual functions.
- How it works: 1) `AX = Stack.Pop16()` (consumes the entry point AE77 or a caller pushed). 2) `Memory.Write16(SS, entrySP+0x0E, AX)` (the frame's 12th word). 3) `Restore6()` reloads BP,DI,SI,DX,CX,BX from the emulator's shadow stack. 4) `NearReturn()`.
- Inputs/outputs: consumes one stack word; clobbers AX..BX/flags per x86 call convention.
- Callers/callees: called from 017E:A90D (this file) and 017E:B47A (this file). Callees: Restore6/Stack.Pop16 (Support primitives).
- Untested paths: none.
- Confidence: low — the semantic role (why a game would shuttle a value through the stack) is not provable from static code; name reflects the mechanism.

### unknown_017E_AFA0_0C780 — candidate name: `HandlerPumpLoop`
- Address: 017E:AFA0 (linear 0x0C780). Prior note: funcs.h `f_017E_AFA0`.
- What it is: The demo's outer "keep calling the current game-logic handler until time advances" loop. It pushes the timer tick counter, dispatches to a handler selected via BP, then pumps keyboard/timing until the tick counter moves.
- Purpose / why it exists: This is how the DOS demo drives game logic: it repeatedly runs the current scene handler (e.g. the isometric projection/animation routine at 0x0915) while polling for the Esc key and waiting on the timer so the demo plays at a fixed rate.
- How it works: 1) Push AX and `DsGlobals.Word54BF` (the timer tick counter, Segment0D48Globals alias). 2) `NearCall`/dispatch through BP to the handler — observed targets: 017E:0915 (projection math body per funcs.h) and 017E:4075; any other BP target is `FailAsUntested("Untested near call target 0x{BP} at 017E:AFA5")`. 3) Call `unknown_017E_A989_0C169` (017E.2), which clears `Byte552C` and inspects the quit flag `Byte552B`. 4) Loop condition: if ZeroFlag (quit requested) exit; if `Byte552B != 0` tail-jmp `unknown_017E_A983_0C163` (simply stores Byte552B=0 and returns). 5) `AX = Word54BF(new) - BX(old)`; do/while AX < BP — i.e. keep looping until the tick counter has advanced by at least the handler's time budget. 6) Pop and return.
- Inputs/outputs: BP selects the handler; returns when quit flag set or tick budget consumed. Clobbers registers per call convention.
- Callers/callees: caller 017E:08DF (017E.1, 1 reference). Callees: A989_0C169 (017E.2), A983_0C163 (017E.2), handler at BP (0915/4075).
- Untested paths: default BP dispatch target at 017E:AFA5; speculative path at 017E:AFB7.
- Confidence: medium — the loop structure and tick gating are clear; the exact handler table is only partially observed.

### unknown_017E_AFC4_0C7A4 — candidate name: `SpinWaitTickCounter`
- Address: 017E:AFC4 (linear 0x0C7A4). Boilerplate wrapper: `unknown_017E_AFC4_0C7A4_Asm` — boilerplate adapter, no logic.
- What it is: A busy-wait ("spin") helper that stalls the CPU CX times while watching the timer tick counter `DsGlobals.Word54BF` for a change.
- Purpose / why it exists: Smooths demo pacing: the game waits until the hardware timer actually ticks over, instead of trusting computed delays.
- How it works: The generator emits `while (AX == DsGlobals.Word54BF)` style code that *re-reads* the global every iteration — a volatile-compare spin loop. Externally: given AX = spin budget, it loops until `Word54BF` differs (timer ISR B285 increments it) or the budget exhausts.
- Inputs/outputs: AX (spin count) in/out. No memory writes.
- Callers/callees: called from 017E.2 (see cross-reference count). Callee: none (reads DsGlobals only).
- Untested paths: none.
- Confidence: medium — mechanism (spin on Word54BF) is certain; exact exit condition (count vs change) inferred from generator shape.

### unknown_017E_AFDD_0C7BD — candidate name: `Random5E43Masked`
- Address: 017E:AFDD (linear 0x0C7BD). Boilerplate wrapper: `unknown_017E_AFDD_0C7BD_Asm` — boilerplate adapter, no logic.
- What it is: Random-number generator #1: a 16-bit linear congruential generator (LCG) seeded at `DsGlobals.Word5E43`, advanced as `seed = seed * 0xE56D + 1`, with the result byte-swapped (high byte ↔ low byte) and masked by BX.
- Purpose / why it exists: Provides randomized values (dither/spawn jitter) where callers need an arbitrary bit-mask width.
- How it works: 1) `AX = DsGlobals.Word5E43`. 2) `AX *= 0xE56D` (32-bit product kept mod 2^16). 3) `AX += 1`; store back to `Word5E43`. 4) Swap bytes of AX. 5) `AX &= BX` (caller-supplied mask). Return AX.
- Inputs/outputs: BX = mask in; AX = masked random out.
- Callers/callees: called from 017E.1 and 017E.2.
- Untested paths: none.
- Confidence: high (for the RNG mechanics); the multiplier/mask semantics are directly observable.

### unknown_017E_AFF2_0C7D2 — candidate name: `Random5E45`
- Address: 017E:AFF2 (linear 0x0C7D2). Boilerplate wrapper: `unknown_017E_AFF2_0C7D2_Asm` — boilerplate adapter, no logic.
- What it is: Random-number generator #2: LCG on seed `DsGlobals.Word5E45`, `seed = seed * 0xCBD1 + 1`, returns the raw word (no mask, no byte swap).
- Purpose / why it exists: A second independent random stream — Westwood kept several seeds so unrelated subsystems wouldn't visibly correlate.
- How it works: Load `Word5E45`, multiply by 0xCBD1, add 1, store back, return AX.
- Inputs/outputs: no register inputs required; AX = random out.
- Callers/callees: 017E.1 @0x0E67, 017E.2 @0xA8CA.
- Untested paths: none.
- Confidence: high.

### unknown_017E_B005_0C7E5 — candidate name: `RandomUpToBX`
- Address: 017E:B005 (linear 0x0C7E5). Boilerplate wrapper: `unknown_017E_B005_0C7E5_Asm` — boilerplate adapter, no logic.
- What it is: "Random integer in [0, BX]" using RNG stream #3 (seed `DsGlobals.Word5E47`, multiplier 0xCBD1, +1), with rejection sampling so the value is never above BX.
- Purpose / why it exists: Uniform bounded random choice (e.g. pick a random unit/tile) without modulo bias.
- How it works: 1) Build a bit mask from BX: `CX = 0xFFFF`; loop `CX <<= 1; AX >>= 1` until AX becomes 0; mask = ~CX (highest set bit position of BX). 2) Draw the LCG from `Word5E47`. 3) `AX &= mask`. 4) Reject and redraw while AX > BX. Return AX ≤ BX.
- Inputs/outputs: BX = upper bound in; AX = random value out.
- Callers/callees: called from 017E.2.
- Untested paths: none.
- Confidence: medium-high — the mask+rejection structure is clear; exact bound semantics (inclusive vs shift) could differ by one.

### unknown_017E_B0A5_0C885 — candidate name: `MatchKeywordTable`
- Address: 017E:B0A5 (linear 0x0C885). Boilerplate wrapper: `unknown_017E_B0A5_0C885_Asm` — boilerplate adapter, no logic.
- What it is: A case-insensitive keyword scanner: walks a DS-string at SI up to end pointer BP, feeding characters through the reader at 017E:B136, and matches word/byte pairs against a 15-entry table pointed to by ES:DI.
- Purpose / why it exists: The demo parses command-line-ish/script keyword strings; this routine decides which keyword matched (returns a bitflag/OR of matched table entries) or fails with CF set.
- How it works: 1) `ES = CS`. 2) Loop reading characters via `unknown_017E_B136_0C916` (uppercases and biases by −0x20). 3) For each of CX=0xF table entries (stride ~6–8 bytes at ES:[DI], DI+=6), compare the accumulated word and byte against the input token. 4) OR matched table words into BX. 5) On CF, return (no match). Accumulates into BX as a match bitmask.
- Inputs/outputs: DS:SI = keyword string, BP = end pointer, ES:DI = table; BX = match bitmask out, CF = no-match.
- Callers/callees: called from 017E.1 @0x0006 (the demo's first executed code — consistent with command-line parsing at startup). Callees: B136_0C916.
- Untested paths: "Untested return from call at 017E:B0ED".
- Confidence: low-medium — the table layout and accumulate-into-BX behavior are observed, but the exact comparison scheme (word vs byte, stride) is fuzzy in the generated code.

### unknown_017E_B136_0C916 — candidate name: `NextUpperCharMinus20`
- Address: 017E:B136 (linear 0x0C916). Boilerplate wrapper: `unknown_017E_B136_0C916_Asm` — boilerplate adapter, no logic.
- What it is: The lexer character reader used by MatchKeywordTable: fetches the byte at DS:SI, increments SI, uppercases ASCII letters, and biases the result by −0x20.
- Purpose / why it exists: Makes keyword comparison case-insensitive and folds characters into a compact 0-based alphabet index (a−0x20 maps A–Z to 1–26 after the &=0xDF pass).
- How it works: 1) If SI < BP: `AL = Memory[DS:SI]`, `SI++`. 2) If AL ≥ 0x61 (lowercase) then `AL &= 0xDF` (uppercase). 3) `AL -= 0x20`. 4) At end of string returns 0x0D − 0x20 and sets flags (so the caller's loop terminates on zero/EOF state).
- Inputs/outputs: DS:SI walks the string forward; AL = biased character out.
- Callers/callees: only caller is B0A5_0C885.
- Untested paths: none.
- Confidence: high.

### unknown_017E_B146_0C926 — candidate name: `FillFarTableSegments`
- Address: 017E:B146 (linear 0x0C926). No _Asm wrapper in this file.
- What it is: Fills the segment halves of a table of DS far pointers: it computes an allocation via BA15, then writes segment value `ES−0x10` into CX consecutive word slots at DS:SI, stride 4.
- Purpose / why it exists: The demo keeps dispatch tables whose entries are offset:segment pairs (offsets already in the .EXE image); the segment values must be computed at run time (EXE header relocation). Called twice during DemoMainInit (SI=0x4406/CX=0x2B and SI=0x44B2/CX=5 in B15F).
- How it works: 1) `AX += 0x54` (caller passes something; becomes a byte count/size). 2) `SI = AX`... then `NearCall BA15_0D1F5` (resource loader — see below). 3) `AX = ES − 0x10` (segment base minus 10h = the code segment). 4) Loop CX times writing AX into DS:[SI + 4*i] (stride 4).
- Inputs/outputs: SI = first slot, CX = entry count; table at DS gets segment values.
- Callers/callees: called from B15F_0C93F (twice). Callee: BA15_0D1F5.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_B15F_0C93F — candidate name: `DemoMainInit`
- Address: 017E:B15F (linear 0x0C93F). No _Asm wrapper in this file.
- What it is: The demo's main initialization routine — the single most important function in this file. It clears the game's global state, reads the boot drive, fills dispatch tables, sets up the timer, EMS, mouse, loads resources, and finally tail-jumps into the first scene.
- Purpose / why it exists: Everything the DUNEDEM.EXE startup does between the DOS loader handing over control and the first animation frame.
- How it works (abridged sequence): 1) Zero 0x0E08 words at DS:[0x47C6] (clears the big globals arena). 2) `Word54B0 = BP`, `Word54AE = DS` (establishes the paragraph-heap bounds used by BA5B). 3) Call BA5B_0D23B (grow allocation area). 4) DOS int 21h AH=0x19 (GetDefaultDrive) → store into `Byte54BB`/`Byte54BC`. 5) Two B146_0C926 table fills. 6) Far call into cs3:0100 (segment 209E thunk — guarded, untested) and cs2:0103 (segment 1CFC), then `near-call 93F0` storing the result into `Word5FEE`/`Word54B8` (heap size query — see BB32). 7) BA52 calls; another far call cs2:0100. 8) Flag checks on `Byte3EBF`: bit 3 (&8) → path through B3EF_0CBCF; bit 4 (&0x10) → B337_0CB17 (mouse init). 9) Call B229_0CA09 (timer/PIT init), B43D_0CC1D (memory-mode flags), far call cs2:0154 via the 4474/4476 table. 10) `Word6011 = 0x3DAC`, `Byte600F = 0xFF`. 11) Calls A67F_0BE5F, A66E_0BE4E (017E.2), 93E7/940F, and finally tail-jumps `9776_0AF56` (017E.2 — the first scene/run loop).
- Inputs/outputs: reads command-line tail/environment globals; establishes all engine globals; never returns (tail call).
- Callers/callees: called from 017E.1 (1 reference — the startup path). Callees: BA5B, BA52, B146, B229, B43D, B3EF, B337, A67F, A66E, 93E7, 940F, 9776, plus far calls into segments 1CFC/209E.
- Untested paths: numerous — far-call targets into cs2/cs3 guarded with segment:offset checks, plus "Untested return from call at 017E:B1E2".
- Confidence: medium — structure is clear and matches the documented DUNE.BAT startup; individual far-call targets are untested.

### unknown_017E_B229_0CA09 — candidate name: `InitTimerPit`
- Address: 017E:B229 (linear 0x0CA09). Boilerplate wrapper: `unknown_017E_B229_0CA09_Asm` — boilerplate adapter, no logic.
- What it is: Programs the 8253 PIT channel 0 to fire at a fixed demo rate and installs the IRQ 0 (timer) service routine.
- Purpose / why it exists: Sets the demo's master clock; every tick drives Word54BF (see HandlerPumpLoop / TimerTickDispatch).
- How it works: 1) `cli` (disable interrupts). 2) Call B2CE_0CAAE (install interrupt vectors from the Word3E81 table). 3) Write `Segment0000Globals.Word0020 = 0xB285` — installs `TimerIrqHandler` (B285) as the timer-B callback (IVT 0x1C lives at 0000:0070; Word0020 at 0000:0040 is the BIOS timer tick — the generator models the hook chain here). 4) An odd do/while loop on `CsGlobals.ByteB2A1` — a generator merge artifact (almost certainly the ISR's loop back-edge folded in). 5) Compute the delay constant: `Div16(AX, 0x1745=5957)` with rounding, clamp to ≤ 0x0A → `ByteB94B`. 6) PIT programming: `PitPorts.WriteControlWord(0x36)` (channel 0, lobyth/hiby, mode 3 square wave), `WriteChannel0Data(low)`, `WriteChannel0Data(high)` with divisor 0x1745 — wait, 0x1745 here is the raw divisor written? No: divisor 1193 → the constant 0x1745 (5957) appears as the divisor in one path and as the rounding base in another; the emitted code writes the 16-bit divisor 0x1745? Reconcile: PIT at 1.193182 MHz with divisor 0x0451 gives 18.2 Hz; 5957 is ~1/4 of the channel clock. The generated code divides by 5957 to *derive* a count and separately writes the PIT divisor — the exact pairing (5957 vs 0x0451) is one open question.
- Inputs/outputs: hardware side effects only (ports 0x40/0x43, IVT).
- Callers/callees: called from B15F_0C93F. Callees: B2CE_0CAAE; PitPorts (emulator I/O).
- Untested paths: none recorded in this function.
- Confidence: low-medium — the PIT programming calls are certain; the 5957 clamp logic is a generator artifact of unclear intent.

### unknown_017E_B285_0CA65 — candidate name: `TimerIrqHandler`
- Address: 017E:B285 (linear 0x0CA65). No _Asm wrapper in this file.
- What it is: The IRQ 0 (timer tick) interrupt service routine installed by InitTimerPit.
- Purpose / why it exists: Every hardware timer tick increments the demo's master tick counter and dispatches per-tick game logic; this is the top of that chain.
- How it works: 1) `push AX`. 2) `PitPorts.WriteControlWord(0x36)` — re-assert the PIT mode word (cheap way to keep channel 0 in mode 3 / re-latch). 3) Read channel 0 counter twice via the latch command to get a stable 16-bit value → `WordB29F`. 4) `ByteB2A1++`. 5) `pop AX`. 6) Tail-jmp `unknown_017E_B8DF_0D0BF` (TimerTickDispatch), which does the countdown/EOI work and chains to the ROM handler.
- Inputs/outputs: hardware reads (port 0x61 latch pattern), global updates.
- Callers/callees: wired via Support.Wiring (5 references — installed through the IVT hook chain). Callees: B8DF_0D0BF.
- Untested paths: none.
- Confidence: medium.

### unknown_017E_B2CE_0CAAE — candidate name: `HookInterruptsFromTable`
- Address: 017E:B2CE (linear 0x0CAAE). Boilerplate wrapper: `unknown_017E_B2CE_0CAAE_Asm` — boilerplate adapter, no logic.
- What it is: Walks a signed linked list of hook descriptors starting at `DsGlobals.Word3E81` and installs each one into the interrupt vector table.
- Purpose / why it exists: Lets the engine redirect DOS/BIOS interrupts (timer, serial break, etc.) to its own handlers at startup; the Word3E81 chain is the hook manifest.
- How it works: 1) `SI = 0x3E81 + 2`... the list is walked via signed offsets: each node contains a next-pointer and an interrupt number + handler segment:offset. 2) For each node: the routine swaps two words between `CS:[DI]` (the descriptor holding handler offset+segment) and the null-segment IVT at `AX*4` — i.e. writes the handler address into vector AX, saving the old one. Net effect: IVT[AX] = our handler. 3) Advance to the next node.
- Inputs/outputs: writes the real-mode IVT at 0000:0000.
- Callers/callees: called from B229_0CA09.
- Untested paths: none recorded.
- Confidence: medium-low — the linked-list mechanics are inferred from the pointer-swapping loop; node layout (offset first vs segment first) is an open question.

### interrupt_handler_0x1C_017E_B300_0CAE0 — candidate name: `TrivialIrq1ChHandler`
- Address: 017E:B300 (linear 0x0CAE0). Boilerplate wrapper: none.
- What it is: An interrupt handler that does nothing but `AX = 0; InterruptRet`. Declared with the generator's `interrupt_handler_0x...` naming because it is reached as an IVT vector (IRQ 1Ch, the timer-break tick chained off IRQ 0/8).
- Purpose / why it exists: Placeholder/tick-accumulator vector; the real work happens in the chained ROM handler reached from B8DF.
- How it works: sets AX=0 and executes IRET.
- Inputs/outputs: none (flag clear in AX).
- Callers/callees: called only via the IVT.
- Untested paths: none.
- Confidence: high (it is 4 bytes of nothing).

### unknown_017E_B337_0CB17 — candidate name: `InitMouseDriver`
- Address: 017E:B337 (linear 0x0CB17). Boilerplate wrapper: `unknown_017E_B337_0CB17_Asm` — boilerplate adapter, no logic.
- What it is: Initializes the mouse driver (INT 33h) if one is present, and waits for the user to release the buttons.
- Purpose / why it exists: The demo can use mouse input; it queries driver presence via the IVT, resets the driver (AX=0), polls button state (AX=4) until buttons are up, masks the button state word, and installs the driver's event handler (AX=0x000F) with a pushed callback segment.
- How it works: 1) Read IVT 0x33; if null → return (no mouse). 2) `int 33h AX=0` (reset/show). 3) Loop: `AX=4` (button state) — poll `Byte3C10`/`Byte3C11` counters while buttons are held. 4) `Word3C10 &= 0x7F7F` (clear bits 7/15). 5) Compute a shift; `int33 AX=0x000F` (set event handler) with the callback address pushed. 6) `AX = 0x13` (final state/query).
- Inputs/outputs: hardware/soft-interrupt effects; globals Byte3C10/3C11.
- Callers/callees: called from B15F_0C93F when `Byte3EBF & 0x10`.
- Untested paths: none recorded.
- Confidence: medium.

### unknown_017E_B3EF_0CBCF — candidate name: `InitIfZeroBlock`
- Address: 017E:B3EF (linear 0x0CBCF). Boilerplate wrapper: `unknown_017E_B3EF_0CBCF_Asm` — boilerplate adapter, no logic.
- What it is: A guard: ORs four words at CS:[0xA7FE..0xA804]; if every one is zero it calls `unknown_017E_A806_0BFE6` (017E.2), otherwise returns immediately.
- Purpose / why it exists: Runs a one-time mode-switch/init block exactly when a 8-byte state area is still untouched (idempotent init guard — the callee presumably sets one of those words nonzero).
- How it works: see above; A806 clears/sets flags (`InterruptFlag=false` etc. per 017E.2) and performs the mode switch.
- Inputs/outputs: none beyond the callee's effects.
- Callers/callees: called from B15F_0C93F when `Byte3EBF & 8`. Callees: A806_0BFE6 (017E.2).
- Untested paths: "Untested return from call at 017E:B401".
- Confidence: low.

### unknown_017E_B43D_0CC1D — candidate name: `ApplyMemoryModeFlags`
- Address: 017E:B43D (linear 0x0CC1D). No _Asm wrapper in this file.
- What it is: Chooses the memory mode at startup based on `DsGlobals.Byte3EC0` (the machine-capability byte) and sizes/zeroes the DMA/EMS buffer pair `Word54B4:Word54B2`.
- Purpose / why it exists: Dune II demo supported EMS-equipped and plain-VGA machines; this reads the capability flags and either sets up EMS pages (B6C7), recomputes the conventional-memory buffer size (via BA52), or takes an untested path (B814).
- How it works: 1) Read `Byte3EC0`. 2) If bit 7 clear: if `(flags & 0x48)` → call `unknown_017E_B6C7_0CEA7` (EMS page setup). If `(flags & 0xE8)` → recompute `Word54B6` size from `WordB435*2 + 0x4E` etc. via BA52 and zero-fill the buffer at Word54B4:Word54B2. 3) If bit 7 set → call B814_0CFF4, but the generator only recorded `FailAsUntested("Untested return from call at 017E:B444")` — the entire bit-7-set branch beyond the call is untested.
- Inputs/outputs: reads/writes Byte3EC0, WordB435/B436, heap globals.
- Callers/callees: called from B15F_0C93F. Callees: B6C7_0CEA7, BA52, B814_0CFF4.
- Untested paths: "Untested return from call at 017E:B444" (whole bit-7-set branch).
- Confidence: medium.

### unknown_017E_B47A_0CC5A — candidate name: `HeapInsertBlock`
- Address: 017E:B47A (linear 0x0CC5A). No _Asm wrapper in this file.
- What it is: The core of the demo's memory-block manager: registers a new allocation block in a table, evicting/clearing older marked blocks when the table is full, then copying block contents to EMS.
- Purpose / why it exists: The demo keeps N resource blocks (scenes, palettes, etc.) resident; this inserts one, using the WordB437 insertion counter as an LRU-ish age stamp and the 0x8000-marked chain for linked blocks.
- How it works: 1) Call `unknown_017E_AE77_0C657` (the push-all/ReturnIp trampoline — see StackPopEpilogueTrampoline; AE77 lives in 017E.2). 2) `BP = SP` establishes a frame; buffer referenced via `Word54B2` (offset) / `Word54B4` (segment). 3) `WordB437++` (global insertion counter/age). 4) Scan the block table for a zero (free) slot; if a nonzero slot must be reused → `unknown_017E_B51F_0CCFF` (clear marked chain). 5) Insert BX (block id) with `|= 0x8000` marking; call `unknown_017E_B5D4_0CDB4` which late-binds through `CsGlobals.WordB439` to `CopyBlocksToEms` (B776). 6) Tail-call AE8A_0C66A (stack epilogue).
- Inputs/outputs: BX = block id; updates the block table at the Word54B2 buffer.
- Callers/callees: internal callers within this file; callees: AE77_0C657 (017E.2), B51F_0CCFF, B5D4_0CDB4, AE8A_0C66A.
- Untested paths: "Untested return from call at 017E:B4C2".
- Confidence: low-medium.

### unknown_017E_B51F_0CCFF — candidate name: `ClearMarkedBlockChain`
- Address: 017E:B51F (linear 0x0CCFF). Boilerplate wrapper: `unknown_017E_B51F_0CCFF_Asm` — boilerplate adapter, no logic.
- What it is: Scans 0x4E words at ES:[SsUInt16[BP]] for the entry with the smallest age (max of `WordB437 − buf[i+0x9C]`... the code tracks the entry where the age difference is maximal), then walks the 0x8000-marked linked chain from there, zeroing entries.
- Purpose / why it exists: LRU-style eviction: frees the oldest block chain when inserting into a full block table (called from HeapInsertBlock).
- How it works: 1) ES = table segment via `SsUInt16[BP]`; scan 0x4E words computing `WordB437 − buf[i+0x9C]` per entry; keep the maximum (oldest) in DX/BX. 2) Follow the marked chain: `BX = buf[DI]`; `buf[DI] = 0`; next via BX<<1 offsets while the 0x8000 bit is set.
- Inputs/outputs: zeroes table slots (frees blocks).
- Callers/callees: called from B47A_0CC5A.
- Untested paths: none recorded.
- Confidence: low.

### unknown_017E_B55D_0CD3D — candidate name: `InsertBlockEntry`
- Address: 017E:B55D (linear 0x0CD3D). No _Asm wrapper in this file.
- What it is: Slot-level insert for the block table: computes `SI = (WordB435 + AX) << 1`, reads the existing word at DS:SI; if occupied, stamps `WordB437 + 1` at SI+0x9C, walks the 0x8000-marked chain accumulating a count in CX, calls B5C1, then inverts CarryFlag on the way out.
- Purpose / why it exists: Shared linked-chain bookkeeping used when block entries collide/chain (the 0x8000 bit is the "chained" marker).
- How it works: see summary; the CarryFlag inversion at the end suggests it returns "chained?" as a condition code.
- Inputs/outputs: AX = index; CX = chain length out.
- Callers/callees: internal to the memory-manager cluster; callee B5C1_0CDA1.
- Untested paths: none recorded.
- Confidence: low.

### unknown_017E_B5C1_0CDA1 — candidate name: `InvokeCopyDispatchB43B`
- Address: 017E:B5C1 (linear 0x0CDA1). No _Asm wrapper in this file.
- What it is: A late-bound function-pointer dispatch: requires `CsGlobals.WordB43B == 0xB7BA` (otherwise FailAsUntested), then performs `NearCall` to `unknown_017E_B7BA_0CF9A` (CopyBlocksFromEms), and `DI += CX` preserving flags.
- Purpose / why it exists: Westwood stored the EMS copy function addresses in WordB439/WordB43B (bound during SetupEmsPages) and called through them as data; the generator only knows the one target value seen, hence the guard.
- How it works: BX--; verify WordB43B==0xB7BA; NearCall B7BA; DI+=CX.
- Inputs/outputs: DI/CX adjusted by callee.
- Callers/callees: called from B55D_0CD3D. Callee: B7BA_0CF9A.
- Untested paths: "Untested near call target" guard when WordB43B != 0xB7BA.
- Confidence: high on the mechanism (single known target), low on the general contract.

### unknown_017E_B5D4_0CDB4 — candidate name: `InvokeCopyDispatchB439`
- Address: 017E:B5D4 (linear 0x0CDB4). No _Asm wrapper in this file.
- What it is: Mirror of B5C1 for the other bound pointer: requires `CsGlobals.WordB439 == 0xB776`, then `NearCall` to `unknown_017E_B776_0CF56` (CopyBlocksToEms), `SI += AX`.
- Purpose / why it exists: same late-bound dispatch trick, other direction (DOS buffer → EMS).
- How it works: verify WordB439==0xB776; call B776; SI += AX.
- Inputs/outputs: SI/AX adjusted by callee.
- Callers/callees: called from B47A_0CC5A. Callee: B776_0CF56.
- Untested paths: the WordB439 != 0xB776 guard (FailAsUntested).
- Confidence: high on mechanism, low on general contract.

### unknown_017E_B6BB_0CE9B — candidate name: `EmsCallWithSavedPage`
- Address: 017E:B6BB (linear 0x0CE9B). No _Asm wrapper in this file.
- What it is: One-liner: `DX = DsGlobals.WordB6B5; tail-jmp unknown_017E_B6C0_0CEA0`.
- Purpose / why it exists: Supplies the "saved logical page number" register (DX) required by EMS functions 0x44 (save/restore pages) before entering the EMS soft-interrupt wrapper.
- Inputs/outputs: AH carries the EMS function; B6C0 performs INT 67h.
- Callers/callees: called from B776_0CF56 (int 2F AX=0x4400 path). Callee: B6C0_0CEA0.
- Untested paths: none.
- Confidence: high.

### unknown_017E_B6C0_0CEA0 — candidate name: `EmsInt67Call`
- Address: 017E:B6C0 (linear 0x0CEA0). No _Asm wrapper in this file.
- What it is: Thin wrapper that executes the EMS manager soft interrupt: `InterruptCall(0x67)` and returns CF = !(error status).
- Purpose / why it exists: Central point where all EMS calls funnel through, so error handling (CF) is uniform. AH = EMS function (0x41 get pages, 0x43 save/restore page, 0x44 redirect, 0x45 allocate — as used by callers), other EMS registers set by the caller.
- Inputs/outputs: standard EMS register contract (AX/BX/DX/ES:DI etc.).
- Callers/callees: B6BB_0CE9B, B6C7_0CEA7, B72F_0CF0F.
- Untested paths: none.
- Confidence: high.

### unknown_017E_B6C7_0CEA7 — candidate name: `SetupEmsPages`
- Address: 017E:B6C7 (linear 0x0CEA7). No _Asm wrapper in this file.
- What it is: Probes and configures the EMS board: asks how many pages exist (EMS fn 0x41), optionally queries capabilities (B72F), clamps the usable page count, saves/restores a logical page (fn 0x43), and binds the two copy-dispatch pointers.
- Purpose / why it exists: Establishes `WordB435` (pages × 16 KB, in the unit used by the block manager) and installs the late-bound copy functions WordB439=0xB776 / WordB43B=0xB7BA.
- How it works: 1) AX fn 0x41 via B6C0 → page count; if pages ≥ 3 call B72F_0CF0F. 2) Clamp pages ≤ 0x50. 3) `WordB435 = pages*16` (BX<<1<<2<<1 chain). 4) EMS fn 0x43 saves a page → `WordB6B5` (used by EmsCallWithSavedPage). 5) `SI=0xB7BA`, `DI=0xB776` → `WordB439 = 0xB776`, `WordB43B = 0xB7BA`. 6) On failure: `Byte3EC0 &= 0xB7` (clear capability bits 3 and 6).
- Inputs/outputs: EMS hardware effects; globals WordB435/B6B5/B439/B43B, Byte3EC0.
- Callers/callees: called from B43D_0CC1D. Callees: B6C0, B72F.
- Untested paths: none recorded.
- Confidence: medium.

### unknown_017E_B72F_0CF0F — candidate name: `QueryEmsCapabilities`
- Address: 017E:B72F (linear 0x0CF0F). No _Asm wrapper in this file.
- What it is: Queries EMS extended capability functions (0x43/0x4401/0x4402/0x4403 via B6C0), stores results, and sets up the "direct access window" `Word5FDE`/`Word5FDC` = a DS:offset pair based at 0x4000 paragraphs.
- Purpose / why it exists: Uses EMS function 0x44 (page map/redirect) to expose EMS pages as conventional memory (the classic EMS "direct access" trick the rest of the code exploits with plain moves).
- How it works: calls 84A8_09C88 (017E.2 — checks Byte3EC0 mode bits) first; then EMS queries; fallback probes fn 0x45 (allocate) if needed.
- Inputs/outputs: globals WordB6B9, Word5FDE/Word5FDC.
- Callers/callees: called from B6C7_0CEA7. Callees: B6C0, 84A8 (017E.2).
- Untested paths: none recorded.
- Confidence: low-medium.

### unknown_017E_B776_0CF56 — candidate name: `CopyBlocksToEms`
- Address: 017E:B776 (linear 0x0CF56). Boilerplate wrapper: `unknown_017E_B776_0CF56_Asm` — boilerplate adapter, no logic.
- What it is: Copies one or more resource blocks from the DOS conventional buffer (DS:SI) into EMS pages (ES:DI), using BX as a block/page selector.
- Purpose / why it exists: Moves demo assets (`.SQZ`-decoded data) out of conventional memory into EMS to free RAM — the write direction of the EMS copy pair.
- How it works: 1) `DI = (BX << 2) & 0x3C00` (page-select offset); `BX >>= 3 >> 1` (÷16). 2) Loop: `int 2Fh AX=0x4400` via B6BB_0CE9B (EMS save/restore); `ES = DsGlobals.WordB6B7` (EMS frame segment). 3) Copy CX bytes with a word-at-a-time loop plus an odd-byte tail. 4) Advance BX; return via B7B9_0CF99 (RetStub).
- Inputs/outputs: DS:SI source (CX bytes per block); EMS destination.
- Callers/callees: late-bound via B5D4 (WordB439). Callee: B6BB → B6C0.
- Untested paths: none recorded.
- Confidence: medium.

### unknown_017E_B7BA_0CF9A — candidate name: `CopyBlocksFromEms`
- Address: 017E:B7BA (linear 0x0CF9A). No _Asm wrapper in this file.
- What it is: Mirror of CopyBlocksToEms: copies from EMS pages back into the DOS buffer (ES:DI destination, DS=WordB6B7 source side roles swapped).
- Purpose / why it exists: The read direction of the EMS copy pair (bring a block back from EMS when needed).
- How it works: same structure as B776 with source/destination roles exchanged; page mapping via B6BB.
- Inputs/outputs: EMS source; DS:SI-side destination.
- Callers/callees: late-bound via B5C1 (WordB43B). Callee: B6BB.
- Untested paths: none recorded.
- Confidence: medium.

### unknown_017E_B7B9_0CF99 — candidate name: `RetStub`
- Address: 017E:B7B9 (linear 0x0CF99). Boilerplate wrapper: `unknown_017E_B7B9_0CF99_Asm` — boilerplate adapter, no logic.
- What it is: An immediate `ret` trampoline (one byte 0xC3).
- Purpose / why it exists: Serves as the "return" target for the tail-call chains (B776 returns via it); also functions as a no-op entry in dispatch tables.
- Confidence: high.

### unknown_017E_B814_0CFF4 — candidate name: `UnhandledTrap4310`
- Address: 017E:B814 (linear 0x0CFF4). No _Asm wrapper in this file.
- What it is: `AX = 0x4310; FailAsUntested("Untested interrupt at 017E:B817")` — the generator hit an interrupt (soft-int call with AX=0x4310) and could not continue.
- Purpose / why it exists: Likely a DOS/multiplex or critical-error path (AX=0x4310 resembles a DOS multiplex/fn number) reached only in the untested bit-7-set branch of ApplyMemoryModeFlags.
- Confidence: low.

### unknown_017E_B8DF_0D0BF — candidate name: `TimerTickDispatch`
- Address: 017E:B8DF (linear 0x0D0BF). No _Asm wrapper in this file.
- What it is: The per-tick dispatcher tail-chained from the timer ISR. Runs countdown-driven game logic once per hardware tick, then signals EOI to the PIC and chains to the ROM timer handler.
- Purpose / why it exists: Drives everything time-based in the demo: animation countdowns, the global tick counter, driver queries.
- How it works: 1) (DS is set to 0x0D48 for the duration — Segment0D48Globals aliases DS here.) Decrement `Byte54BA` countdown; when ≤ 0: increment `Word54BF` (master tick), maybe `Word54C1`; if `Byte00D3 ≥ 0` and `Byte53BA == 0`: decrement `Word51E4`, on sign reload from `Word143E`, increment `Word00CF` and `Byte51E6`. 2) Call `unknown_017E_B92C_0D10C` (QueryDriverThunk44C0). 3) `DsGlobals.Byte54B7--`; if SignFlag: `Byte54B7 = UInt8[0x0000D12B]`, restore DS/AX, set CS = biosSegment, tail-call `provided_interrupt_handler_8_F000_0006_F0006` (chain to the ROM 08h handler). 4) Otherwise PIC EOI (port 0x20, 0x20) + IRET.
- Inputs/outputs: timer globals; hardware EOI.
- Callers/callees: called from B285_0CA65 (tail). Callees: B92C_0D10C; ROM handler chain.
- Untested paths: none recorded (chained ROM handler is modeled by Spice86's provided handler).
- Confidence: medium.

### unknown_017E_B92C_0D10C — candidate name: `QueryDriverThunk44C0`
- Address: 017E:B92C (linear 0x0D10C). No _Asm wrapper in this file.
- What it is: Per-tick, when `Byte3EC0 & 0x10 == 0`, far-calls a driver thunk through the DS table pair `Word44C0/44C2` (expected cs3=209E:010C — guarded, untested) and stores the results: AL→`Byte5FE3`, BX→`Word5FE4`, CX→`Word5FE6`.
- Purpose / why it exists: Samples something from a resident driver each tick (mouse/JSR-style state), feeding the event dedup logic at 842D.
- Inputs/outputs: globals Byte5FE3, Word5FE4, Word5FE6.
- Callers/callees: called from B8DF_0D0BF. Far callee: cs3:010C (209E segment).
- Untested paths: far-call target guard at 017E:B935.
- Confidence: low-medium.

### unknown_017E_BA15_0D1F5 — candidate name: `LoadResourceEntry`
- Address: 017E:BA15 (linear 0x0D1F5). No _Asm wrapper in this file.
- What it is: Loads resource entry index SI: looks up its offset in the table at DS:[0x42A7 + SI*2], reads the packed size word, ensures heap space (BA7B), RLE-decodes into the heap (BA32), and publishes/grows the heap (BA5B).
- Purpose / why it exists: The on-demand loader for the demo's packed (.SQZ-style) resources — used by the scene helpers and by B146 during init.
- How it works: 1) `Word54BD = SI` (current index). 2) `index = [DS:SI*2 + 0x42A7]` (offset table). 3) `AX = [DS:index]` (packed size); if AX==0 → BA32 with empty input. 4) `CX = AX`; call BA7B_0D25B (EnsureHeapSpace). 5) BA32_0D212 (RleDecodeResource) decodes DS source → ES:DI heap. 6) Tail-call BA5B_0D23B (GrowAllocationArea).
- Inputs/outputs: SI = resource index; heap grows.
- Callers/callees: called from 017E.1 @0x0FE8 and @0x101D, and 017E.2 @0x94E5. Callees: BA7B, BA32, BA5B.
- Untested paths: none recorded.
- Confidence: medium.

### unknown_017E_BA32_0D212 — candidate name: `RleDecodeResource`
- Address: 017E:BA32 (linear 0x0D212). No _Asm wrapper in this file.
- What it is: The bit-granular RLE (run-length) unpacker for the demo's packed resources: reads packed words from DS, rotates bits out one at a time, and emits either literal bytes or run-length copies to ES:DI.
- Purpose / why it exists: Decodes the .SQZ-style compressed asset data (this is how the demo's images/scenes shrink from 66 KB EXE + archives).
- How it works: 1) Validate the 6-byte header: checksum of the header must equal 0xAB. 2) Unpack loop: fetch a word, `RCR` bits out one at a time; per control bit, copy a literal byte or emit a run; heavy DirectionFlag manipulation (DF set/cleared to steer the string ops) makes the generator's output hard to read linearly.
- Inputs/outputs: DS:SI packed source; ES:DI unpacked destination (heap).
- Callers/callees: called from BA15_0D1F5.
- Untested paths: none recorded (the body is fully generated but convoluted).
- Confidence: medium-low (mechanism certain; exact bit layout not fully verified).

### unknown_017E_BA52_0D232 — candidate name: `PublishHeapTop`
- Address: 017E:BA52 (linear 0x0D232). No _Asm wrapper in this file.
- What it is: Stores the heap-top far pointer into a table slot: `DS:[DI] = SI`, `DS:[DI+2] = ES` where SI=Word54AC (heap start) / ES=Word54AE (heap end), then tail-calls BA5B.
- Purpose / why it exists: Keeps the resource-directory table's per-entry pointer pair pointing at the current allocation window.
- Inputs/outputs: DI selects the table slot.
- Callers/callees: called from B15F, B43D. Callee: BA5B_0D23B.
- Untested paths: none recorded.
- Confidence: medium.

### unknown_017E_BA5B_0D23B — candidate name: `GrowAllocationArea`
- Address: 017E:BA5B (linear 0x0D23B). No _Asm wrapper in this file.
- What it is: Grows the demo's paragraph heap: converts a byte count CX into paragraphs (`(CX+0xF)` rounded up, >>4 via shift chain), adds it to `Word54AE` (heap allocation end), and if the new end exceeds the limit `Word54B0`, escalates to BB32_0D312.
- Purpose / why it exists: All heap allocations in the demo funnel through here; it's the bump-allocation policy point.
- How it works: `AX = CX + 0xF`; `word1 = (AX>>1 | guard)>>3` (paragraph count); `Word54AE += word1`; `AX = Word54AE − Word54B0`; if CF||ZF (fits) return; else tail-call BB32.
- Inputs/outputs: CX = size; Word54AE updated.
- Callers/callees: called from BA15, BA52, B15F, B146-path. Callee: BB32_0D312.
- Untested paths: none recorded here.
- Confidence: medium.

### unknown_017E_BA7B_0D25B — candidate name: `EnsureHeapSpace`
- Address: 017E:BA7B (linear 0x0D25B). Boilerplate wrapper: `unknown_017E_BA7B_0D25B_Asm` — boilerplate adapter, no logic.
- What it is: Loop: while the requested size CX doesn't fit below the heap end (`ES + CX` wrap check), call BA8F (CompactHeap) to reclaim memory.
- Purpose / why it exists: The "make room" wrapper in front of the compactor.
- Inputs/outputs: CX = bytes needed.
- Callers/callees: called from BA15_0D1F5. Callee: BA8F_0D26F.
- Untested paths: none recorded.
- Confidence: medium.

### unknown_017E_BA8F_0D26F — candidate name: `CompactHeap`
- Address: 017E:BA8F (linear 0x0D26F). No _Asm wrapper in this file.
- What it is: Finds the largest free block among 0x3D entries at DS:0x5E63 (stride 4), zeroes it, decrements neighbor sizes in the 0x5E65 table, and physically moves memory down (ES/DS swap-trick loops) to close the hole; decrements `Word54AE` by BX.
- Purpose / why it exists: The demo's ad-hoc heap compaction when the bump allocator runs out.
- Inputs/outputs: frees/relocates heap blocks.
- Callers/callees: called from BA7B_0D25B. Escalation: BB32 if no free block.
- Untested paths: none recorded.
- Confidence: low-medium.

### unknown_017E_BB32_0D312 — candidate name: `HeapLimitEscalation`
- Address: 017E:BB32 (linear 0x0D312). No _Asm wrapper in this file.
- What it is: Tail-calls `unknown_017E_93F0_0ABD0` (017E.2), then throws FailAsUntested on the return path. 93F0 is a stack-shuffling helper: `push Word5FEE; ... pop; Word5FF0 = popped` — it rotates the memory-pointer chain globals (Word5FEE/5FF0/5FF2...).
- Purpose / why it exists: Reached when GrowAllocationArea exceeds the heap limit; 93F0's pointer rotation suggests Westwood's stack/heap frame relocation idiom (moving the "current block" pointer chain). Exact semantics unknown.
- Confidence: low.

### unknown_017E_BB58_0D338 — candidate name: `ReadFileRetry`
- Address: 017E:BB58 (linear 0x0D338). Boilerplate wrapper: `unknown_017E_BB58_0D338_Asm` — boilerplate adapter, no logic.
- What it is: Opens the NUL-terminated path at DS:DX via DOS (AH=3Dh), reads into ES:DI, closes the file; retries through BBAE_0D38E on failure (e.g. wrong drive), and on success sets the default drive via BBB9 and clears CF.
- Purpose / why it exists: Robust asset loading from possibly write-protected/wrong floppy drives during demo playback.
- Inputs/outputs: DS:DX = filename; ES:DI = buffer.
- Callers/callees: internal/cross-segment callers in 017E.1/017E.2 loaders. Callees: BBAE, BBB9.
- Untested paths: none recorded.
- Confidence: medium.

### unknown_017E_BBAE_0D38E — candidate name: `PickRetryDrive`
- Address: 017E:BBAE (linear 0x0D38E). No _Asm wrapper in this file.
- What it is: Tiny retry policy: `AL = Byte54BC` (boot drive); subtract 2 thrice... effectively test whether `(AL − 2)` signed ≥ 0 → keep AL = Byte54BB else AL = Byte54BC, then tail-call SetDefaultDrive (BBB9).
- Purpose / why it exists: Chooses which drive letter to retry after a read failure (A: vs B:-era floppy logic).
- Confidence: low.

### unknown_017E_BBB9_0D399 — candidate name: `SetDefaultDrive`
- Address: 017E:BBB9 (linear 0x0D399). Boilerplate wrapper: `unknown_017E_BBB9_0D399_Asm` — boilerplate adapter, no logic.
- What it is: `Byte54BC = AL; AH = 0x0E; DOS SetDefaultDrive(AL)` (int 21h function 0x0E selects the default drive).
- Confidence: high.

## Function entries — scattered low-address helpers

### unknown_017E_0858_02038 — candidate name: `RegisterSceneCode2D`
- Address: 017E:0858 (linear 0x02038). No _Asm wrapper in this file.
- What it is: Tiny thunk: `AX = 0x2D; call unknown_017E_94A7_0AC87` (017E.2 — the scene/callback registrar, per funcs.h `f_017E_094A7`); tail-call `unknown_017E_9580_0AD60` (017E.2 — the run/execute tail, per funcs.h `f_017E_9580`).
- Purpose / why it exists: Registers scene handler code #0x2D and immediately runs it. One of a family of such thunks (0858/09C6/2C53 use codes 0x2D/0x2F/0x33).
- Callers/callees: called from 017E.1. Callees: 94A7 (017E.2), 9580 (017E.2).
- Confidence: medium.

### unknown_017E_08AB_0208B — candidate name: `EmptyStub`
- Address: 017E:08AB (linear 0x0208B). Boilerplate wrapper: `unknown_017E_08AB_0208B_Asm` — boilerplate adapter, no logic.
- What it is: Immediate return (no logic). Note: funcs.h `f_017E_08AC` describes an adjacent "wait-for-key outer loop" — that is a *different* function at 08AC (017E.1); this exact entry is a bare ret.
- Confidence: high.

### unknown_017E_09C6_021A6 — candidate name: `RegisterSceneCode2F`
- Address: 017E:09C6 (linear 0x021A6). No _Asm wrapper in this file.
- What it is: Same pattern as 0858: `AX = 0x2F; call 94A7` (registrar); `SI = 0x14D6`; tail-call 9580.
- Callers/callees: called from 017E.1; callees 94A7, 9580 (017E.2).
- Confidence: medium.

### unknown_017E_0AF1_022D1 — candidate name: `SceneHelper180`
- Address: 017E:0AF1 (linear 0x022D1). No _Asm wrapper in this file.
- What it is: `BX = 0x180; tail-jmp unknown_017E_0AB6_02296` (017E.1).
- Purpose / why it exists: Enters a 017E.1 helper with a fixed BX parameter (0x180 = 384 decimal — likely a scene/viewport constant).
- Confidence: medium.

### unknown_017E_0B16_022F6 — candidate name: `SceneHelperB16`
- Address: 017E:0B16 (linear 0x022F6). No _Asm wrapper in this file.
- What it is: `DX = 0; call unknown_017E_0A2D_0220D` (017E.1); call `unknown_017E_2CFB_044DB` (017E.1); tail-call `unknown_017E_7B9E_0937E` (017E.1).
- Confidence: low-medium.

### unknown_017E_2AA2_04282 — candidate name: `EmptyStub`
- Address: 017E:2AA2 (linear 0x04282). Boilerplate wrapper: `unknown_017E_2AA2_04282_Asm` — boilerplate adapter, no logic.
- What it is: Immediate return.
- Confidence: high.

### unknown_017E_2B73_04353 — candidate name: `ClearCounter51E1AndScene`
- Address: 017E:2B73 (linear 0x04353). No _Asm wrapper in this file.
- What it is: `DsGlobals.Byte51E1 = 0; SI = 0x2B41; tail-call unknown_017E_A5CA_0BDAA` (017E.2).
- Purpose / why it exists: Resets a counter byte then registers/runs the scene handler whose code lives at 017E:2B41 (the SI is a code pointer passed to the registrar-style tail).
- Confidence: medium.

### unknown_017E_2B97_04377 — candidate name: `SetByte5FDBAndScene`
- Address: 017E:2B97 (linear 0x04377). No _Asm wrapper in this file.
- What it is: `Byte5FDB = AL; ... 94A7 (via Entry); AL = BL → Byte51E0; call unknown_017E_9559_0AD39` (017E.2); `DX = SI + 6; ret`.
- Purpose / why it exists: Parameterized scene entry: takes two values (AL, BL), stashes them into globals Byte5FDB/Byte51E0, registers the scene and returns a pointer past a 6-byte header.
- Callers/callees: called from 017E.1. Callees: 94A7, 9559 (017E.2).
- Confidence: medium.

### unknown_017E_2C53_04433 — candidate name: `RegisterSceneCode33`
- Address: 017E:2C53 (linear 0x04433). No _Asm wrapper in this file.
- What it is: `AX = 0x33; call 94A7` (registrar); call `unknown_017E_2C97_04477` (017E.1); `Word5377 = DX + 0xC; Word5379 = BX + 8; tail-call unknown_017E_2C6C_0444C` (dispatcher loop, below).
- Confidence: medium.

### unknown_017E_2C6C_0444C — candidate name: `JumpDispatcherLoop`
- Address: 017E:2C6C (linear 0x0444C). No _Asm wrapper in this file.
- What it is: Saves CX/BX/DX; calls `unknown_017E_2CAB_0448B` (017E.1); pops; then the generator's `JumpDispatcher.Jump` loop (an "entrydispatcher" label — a computed multi-way jump table the CFG generator could only represent as its dispatcher loop). Wiring shows 11 references.
- Purpose / why it exists: Central trampoline for the demo's hand-optimized dispatch (likely the string-event/command jump table).
- Confidence: medium (mechanism), low (which table).

### unknown_017E_2C7D_0445D — candidate name: `EmptyStub`
- Address: 017E:2C7D (linear 0x0445D). Boilerplate wrapper: `unknown_017E_2C7D_0445D_Asm` — boilerplate adapter, no logic.
- What it is: Immediate return.
- Confidence: high.

### unknown_017E_508B_0686B — candidate name: `Copy3Words`
- Address: 017E:508B (linear 0x0686B). Boilerplate wrapper: `unknown_017E_508B_0686B_Asm` — boilerplate adapter, no logic.
- What it is: Copies 3 words from DS:SI to ES:DI (uses the ES←DS aliasing trick where segments coincide).
- Callers/callees: called from 017E.1 and 017E.2.
- Confidence: high.

### unknown_017E_842D_09C0D — candidate name: `HandleEventByte`
- Address: 017E:842D (linear 0x09C0D). No _Asm wrapper in this file.
- What it is: Event de-duplicator: if the incoming event code differs from `Byte5FE1`/`Byte5FE0`, process it via `unknown_017E_8472_09C52` (017E.2); store `Byte5FE1 = AL`; set `SI = Word5FDC, ES = Word5FDE` (the direct-access window) and far-call through the `Word44B8/44BA` table pair (expected cs3:0106 — guarded); store result `Byte5FE3 = AL`; `Word5FE8 = 0`.
- Purpose / why it exists: Filters repeated timer-sampled event bytes (from QueryDriverThunk44C0 / the driver) so each distinct event triggers exactly one handler invocation.
- Callers/callees: called from 017E.2. Callees: 8472 (017E.2); far callee cs3:0106.
- Untested paths: far-call target guard (expected 209E:0106).
- Confidence: medium.

### unknown_017E_845C_09C3C — candidate name: `RetStub`
- Address: 017E:845C (linear 0x09C3C). Boilerplate wrapper: `unknown_017E_845C_09C3C_Asm` — boilerplate adapter, no logic.
- What it is: Immediate return (no logic).
- Confidence: high.

### unknown_017E_950E_0ACEE — candidate name: `EmptyStub`
- Address: 017E:950E (linear 0x0ACEE). Boilerplate wrapper: `unknown_017E_950E_0ACEE_Asm` — boilerplate adapter, no logic.
- What it is: Immediate NearReturn (no logic).
- Confidence: high.

### unknown_017E_95D1_0ADB1 — candidate name: `EmptyStub`
- Address: 017E:95D1 (linear 0x0ADB1). Boilerplate wrapper: `unknown_017E_95D1_0ADB1_Asm` — boilerplate adapter, no logic.
- What it is: Immediate NearReturn (no logic).
- Confidence: high.

### unknown_017E_9690_0AE70 — candidate name: `EmptyStub`
- Address: 017E:9690 (linear 0x0AE70). Boilerplate wrapper: `unknown_017E_9690_0AE70_Asm` — boilerplate adapter, no logic.
- What it is: Immediate NearReturn (no logic).
- Confidence: high.

### unknown_017E_99FA_0B1DA — candidate name: `EmptyStub`
- Address: 017E:99FA (linear 0x0B1DA). Boilerplate wrapper: `unknown_017E_99FA_0B1DA_Asm` — boilerplate adapter, no logic.
- What it is: Immediate NearReturn (no logic).
- Confidence: high.

### unknown_017E_A719_0BEF9 — candidate name: `EmptyStub`
- Address: 017E:A719 (linear 0x0BEF9). Boilerplate wrapper: `unknown_017E_A719_0BEF9_Asm` — boilerplate adapter, no logic.
- What it is: Immediate NearReturn (no logic).
- Confidence: high.

### unknown_017E_A738_0BF18 — candidate name: `GuardedDispatch`
- Address: 017E:A738 (linear 0x0BF18). Boilerplate wrapper: `unknown_017E_A738_0BF18_Asm` — boilerplate adapter, no logic.
- What it is: A reentrancy-guarded dispatch stub: increments `Byte600F` (the guard byte DemoMainInit sets to 0xFF); if the increment makes it negative (SignFlag) it returns immediately (re-entrant call suppressed); otherwise there's an early-exit path that decrements the guard back and returns, then the modeled path pushes AX..BP, saves `Word5FFF/6001` into `Word600B/600D`, sets `SI = Word3C12`, and hits `FailAsUntested("Untested indirect far call at 017E:A75B")`.
- Purpose / why it exists: Guards against re-entering a long dispatch (likely the scene-change/quit handler) while one is already running.
- Untested paths: "Untested indirect far call at 017E:A75B" — the generator could not model the indirect call through the table.
- Confidence: low-medium.

### unknown_017E_A90D_0C0ED — candidate name: `Dispatch3977Check`
- Address: 017E:A90D (linear 0x0C0ED). No _Asm wrapper in this file.
- What it is: Small state-check stub: calls `unknown_017E_A983_0C163` (017E.2 — clears the quit flag `Byte552B`); if `DsGlobals.Byte3977 != 0`: call `unknown_017E_AE8A_0C66A` (stack epilogue), `Byte552C--`, invert CF, return; else call `unknown_017E_ADDC_0C5BC` (017E.2) — that call's return is untested ("Untested return from call at 017E:A917").
- Purpose / why it exists: Part of the quit/reset protocol: Byte3977 gates whether a pending action (Byte552C countdown) completes or resets.
- Confidence: low.

### unknown_017E_A92B_0C10B — candidate name: `ClearCarryRet`
- Address: 017E:A92B (linear 0x0C10B). Boilerplate wrapper: `unknown_017E_A92B_0C10B_Asm` — boilerplate adapter, no logic.
- What it is: `CF = false; ret`. A canned "success/no-error" return used by the tail-call chains (e.g. as the CF=false sibling of the FailAsUntested traps).
- Confidence: high.

## _Asm boilerplate wrappers (28)

Each `unknown_017E_XXXX_YYYYY_Asm` declaration is a boilerplate adapter, no logic: it invokes the corresponding real function body and returns the `Returned` tuple. Wrappers present for: AFC4_0C7A4, AFDD_0C7BD, AFF2_0C7D2, B005_0C7E5, B0A5_0C885, B136_0C916, B229_0CA09, B2CE_0CAAE, B337_0CB17, B3EF_0CBCF, B51F_0CCFF, B776_0CF56, BA7B_0D25B, BB58_0D338, BBB9_0D399, 08AB_0208B, 2AA2_04282, 2C7D_0445D, 508B_0686B, 845C_09C3C, 950E_0ACEE, 95D1_0ADB1, 9690_0AE70, 99FA_0B1DA, A719_0BEF9, A738_0BF18, A92B_0C10B, B7B9_0CF99.

## Cross-segment notes

Far calls out of this file target segment 1CFC (cs2) and 209E (cs3) thunk segments (DemoMainInit, QueryDriverThunk44C0, HandleEventByte); those are documented in the 1CFC/209E override files. Cross-segment near calls stay inside 017E (files 017E.1/017E.2 hold 94A7, 9580, 9559, A5CA, 9776, A806, A983, A989, ADDC, AE77, 8472, 84A8, 93F0, 7B9E, 2C97, 2CAB, 0A2D, 0AB6, 08DF...).

## Coverage

Declared `public virtual` members in CfgGeneratedOverrides.017E.3.cs: **92** (91 `unknown_017E_*` + 1 `interrupt_handler_0x1C_017E_B300_0CAE0`) = 63 real functions + 28 `_Asm` wrappers. Documented: 63 real function entries (each wrapper noted inline with its function), 28 wrappers covered by the wrapper list section plus the inline mentions, and the interrupt_handler entry — **92/92 declared, 92/92 documented**.