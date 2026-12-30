# Tranche plan — T2 item 1: `2D51` family closure (scene cascade)

Written 2026-12-30 at HEAD `a148255` (pushed to `origin/main`).
Master plan: `WASM-100-FAITHFUL-PLAN.md` §3 T2. This file plans the **next**
tranche only, with the how-tos to execute and validate it. Items 2/3 and
T3/T4/T5 get their own plan files when they come up (§8 pointers).

**Success condition (all must hold):**

1. The twelve live seams `2C7E, 2CFB, 3F8B, 400E, 411E, 41E5, 4232, 4465,
   446B, 4563, 4706, 4733` are gone from `wasm\DuneRepro\DuneRepro\Engine`
   (`git grep -c 'Seam("2C7E\|Seam("2CFB\|…' ` → no hits) and replaced by real
   ports in a new `Engine\Runtime\SceneCascade.cs` (partial `SceneSystem`).
2. The three inline models `2B97/2BAB/9559` (already in `DriverSeams.cs`) are
   oracle-verified against a fresh boot trace (no code change expected unless
   the trace disagrees — the live emulator wins).
3. Runtime evidence: fresh visible-Chrome probe shows the demo progressing
   through the scripted scenes with the seam counters for this family at 0 and
   no new pageerrors; telemetry `t1=`/`t2=` slots still match the oracle
   (60DA=0x2038, 60C7=0x62FC, 60C9=0x4A39 at boot).
4. Static gates green: `build.bat` prints `BYTE-EXACT MATCH`;
   `python tools\verify_re_docs.py` exit 0; `dotnet build
   wasm\DuneRepro\DuneRepro.Browser -c Release` 0 errors.
5. One or more `RE:` commits (with the Copilot trailer) pushed to `origin/main`.

---

## 1. Scope — the function roster

Dump files live in the session folder
`C:\Users\noalm\.copilot\session-state\8b88c94e-5d02-4bf0-96d9-903bb094a69f\files\t2_disasm\`
(each `NNNN.txt` starts at the named function and runs ~100 lines forward, so
files **overlap** and each contains several functions; `seg17E_full.bin` has
file offset == segment offset for the 017E segment). Re-dump if the session
folder is ever cleaned: see §3 how-to A.

| # | Addr | Role (recon status) | Dump | Notes |
|---|------|---------------------|------|-------|
| 1 | `2C7E` | reschedule/scheduler poke — **not yet recon'd** | `2C7E.txt` | plan lists it first in the family |
| 2 | `2CFB` | script-command dispatcher front-end — **recon'd** | `2CFB.txt` | reads B[53E6]; W[53E2]; table at 5421+DI; OR 0x80 flag; call 29F9; clamp DX≤0xF0/BX≤0x71; DS swap → `call far [SS:4498]`; jmp 97A2 |
| 3 | `2B97` | tail-jmp alias (`mov [5FDB],AL; jmp …`) — **modelled inline** | (in `2C7E.txt`/`2BAB.txt`) | `DriverSeams.TailJump2B97` |
| 4 | `2BAB` | 0x440C blit pair front — **modelled inline** | `2BAB.txt` | `DriverSeams.Block2BAB` |
| 5 | `4B66` | divide-chain helper — **PORTED** @ `83e243d` | `4B66.txt` | done; verify seam removal |
| 6 | `3F8B` | frame/animation driver loop — **recon'd** | `3F8B.txt` | pushes W[54BF]/CX; calls 5092, 97A2, 94A7, 93E7, 2C97, 2CAB, 2C75, 9836, 2B41; spin `while W[54BF]-BX < 0x14` |
| 7 | `400E` | scene-table load + histogram copy — **recon'd** | `400E.txt` (+`3F8B.txt`) | B[54A7]=0; xchg toggle B[54A8]; `les DI,[53EE]`→BA15; rep movsb ES:[SI]→ES:[66F6]; tail `jmp 9776`; follower at 405A loops 0x2C× AFA0 |
| 8 | `411E` | scene init + self-referential state vector — **recon'd** | `411E.txt` | W[51F4]=0x4136 self-reference; `jmp [51F4]` dispatch at 4183 |
| 9 | `41E5` | ring-buffer scan (0x5313..0x5377, cursor W[1472]) — **recon'd** | `41E5.txt` (+`411E.txt` covers 4187/419A/41B4) | push/pop W[5FF0] save-restore |
| 10 | `4232` | one-liner `B[11D3]=1; ret` — **recon'd** | `4232.txt` | neighbours 4220/4226/422C/4238/423F/4244/4253/4290/42A8/42CC all in same dump — port the whole contiguous run while it's open |
| 11 | `4465` | **not yet recon'd** | `4465.txt` | |
| 12 | `446B` | **not yet recon'd** | `446B.txt` | |
| 13 | `4563` | **not yet recon'd** | `4563.txt` | Region A neighbour (4530/4553/461E/463D are Region A) |
| 14 | `4706` | **not yet recon'd** | `4706.txt` | |
| 15 | `4733` | **not yet recon'd** | `4733.txt` | called by 4253 scene setup |

Adjacent helpers discovered inside the dumps that must be ported together
(they are the callee closures of the above; leave nothing seam-shaped behind):
`2D51` script-stream HEAD loop, `2D50` ret stub, `4168/416D/4177` state
switchers, `4187/419A/41B4` ring ops, `4220/4226/422C/4238/423F/4244/4253/
4290/42A8/42CC` contiguous run, `405A` follower.

Still-seam callees these functions call (they stay seams until their own
tranches — do **not** port them here, just call `Seam(...)` faithfully):
`29F9, 2C97, 2CAB, 2C75, 2B41, 503F, 505B, 5085, 508B, 5247, 5625, 5632,
8AA6, 93E7, 93F0, 94A0, 94A7, 9559, 9594, 97A2, 9836, 9849, A6E2, 46DB,
46B0, 4A79, 463D, 4530, 4733→(this tranche), 449E, 4540, 1254, 3263,
97AA, A023, BA15, 4498(far), 5092, 509A`. Where a callee is itself on a
later tranche list (5092/509A item 2; 463D/4530/4733-adjacent Region A),
keep the seam call and comment the future tranche next to it.

## 2. Current live-seam inventory (static grep, this HEAD)

`04E3, 2C7E, 2CFB, 3F8B, 400E, 411E, 41E5, 4232, 4465, 446B, 4553, 4563,
463D, 4706, 4733, 5092, 509A, 76FB, 7C9B, 7CB9, 7E0B, 805A, 83C7, 9439,
9691, 96D4, 99FB, 9B88, 9BDC, 9C83, AAD6, AFA0, BA15` + named `W1, far,
projection-tail, WalkCallback`. This tranche removes the twelve item-1 address
seams; `805A` (called from ported `ScannerSetup7AD2`) and `BA15`/`9439`/
`99FB` belong to item 2 / Region A / qsort cascades.

## 3. How-tos

### A. Recon (per un-recon'd function)

1. Disassemble from the dumped segment image (python, capstone — never
   PowerShell for analysis):
   ```python
   from capstone import Cs, CS_ARCH_X86, CS_MODE_16
   data = open(r'C:\Users\noalm\.copilot\session-state\8b88c94e-5d02-4bf0-96d9-903bb094a69f\files\t2_disasm\seg17E_full.bin','rb').read()
   md = Cs(CS_ARCH_X86, CS_MODE_16); md.detail = False
   for i in md.disasm(data[ADDR:ADDR+0x120], ADDR): print(f'{i.address:04X}: {i.mnemonic} {i.op_str}')
   ```
   (Existing `NNNN.txt` dumps were produced this way; re-dump the same way if
   the session folder is cleaned. For 017E, file offset == segment offset in
   `seg17E_full.bin`; in the EXE file it is +0x200.)
2. Cross-check control flow against the live oracle when a branch condition is
   unclear (BP at entry, `read_cpu_state`, step) — the LIVE emulator wins over
   comments/docs on any disagreement.
3. Record findings in this file's roster table (strike through as ported).

### B. Oracle (fresh boot per empirical session)

```powershell
# launch (from repo root; --Debug starts paused)
dotnet Spice86\Spice86.dll -e dunedemo\DUNEDEM.EXE -a "FRA VGA ADL" -c dunedemo --Debug --McpHttpPort 3779 --HttpApiPort 0 --GdbPort 0
# kill when done
Get-NetTCPConnection -LocalPort 3779 -State Listen | % { Stop-Process -Id $_.OwningProcess -Force }
```
```python
import sys; sys.path.insert(0, r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools')
from mcp_oracle import Oracle
o = Oracle(url='http://localhost:3779/mcp')
o.call('resume_emulator', {}); ...; o.call('pause_emulator', {})
o.call('read_memory', {'segment': 0x0D48, 'offset': 0x54AE, 'length': 2})  # run-time DS is 0x0D48, NOT 0x017E!
```
Gotcha: `read_cpu_state`/`read_memory` AUTO-RESUME — only the first inspection
after a BP hit sees frozen state. MCP protocol details: skill
`spice86-mcp-debug`.

### C. Port (the only loop that works — master plan §1)

1. New file `wasm\DuneRepro\DuneRepro\Engine\Runtime\SceneCascade.cs`,
   `public partial class SceneSystem` (mirror `InitTables.cs` header:
   `using SInt16 = System.Int16;`, register file Ax/Bx/… on SceneSystem,
   `Ds`/`EsPage` pages, ES==DS regions route through `Ds`, ES-window reads
   through `EsPage`).
2. Transcribe literally: same 16-bit wrap, same flag quirks, dead writes/reads
   kept **with a comment**, `; OOOO:` per-instruction comments citing
   `017E:OOOO`, 8086 `LOOP` → `do { body; c--; } while (c != 0);`,
   `SceneSystem.HotSpot = "Name";` at entry, `Seam("NNNN", 0xNNNN)` for
   unported callees (counts, never throws). No stopgap fakes, no
   "in range" hand-waving.
3. Wire the call sites: replace each `Seam("NNNN", …)` with the real call;
   delete the seam line.
4. Update `docs\re\` entries for functions that gain semantic names; keep
   `verify_re_docs.py` at exit 0 (generated tables `_namemap-*.csv` /
   `GLOSSARY.md` are rebuilt via `tools\build_re_inventory.py` /
   `tools\build_glossary.py` — never edit generated files).

### D. Validate (every commit candidate)

```powershell
cmd /c ".\build.bat"                                   # must print BYTE-EXACT MATCH
python tools\verify_re_docs.py                           # exit 0 (1 known pre-existing EXTRA is tolerated)
dotnet build wasm\DuneRepro\DuneRepro.Browser -c Release --nologo -v q   # 0 errors
dotnet publish wasm\DuneRepro\DuneRepro.Browser -c Release -o bldout\browserpub --nologo -v q
# serve + probe (NEVER headless; fresh visible Chrome every rebuild):
#   start wasm\tools\capture\servepub.py (port 5235), then:
cd wasm\tools\capture; node visprobe.mjs http://127.0.0.1:5235/ 45000
python ..\kill_chrome.py    # between probes
```
Empirical compare: telemetry line now carries `t1=[…]`, `t2=[…]` blocks
(BrowserPump.cs); visprobe keeps 1600 chars/line. Compare boot-stable slots
against a fresh oracle (§B): 54AC=0x0000, 60DA=0x2038, 60C7=0x62FC,
60C9=0x4A39. Rate-dependent slots (54AE heap top, 5E4x BDA-tick entropy)
are snapshots — compare evolution, not absolute values.

### E. Commit

`RE:` prefix, body listing addresses ported, trailer
`Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>`,
then `git push origin main`. Keep >100MB artifacts out (they are in
`.git/info/exclude`: `logs_ff_sync.txt`, `logs_fullframes4.txt`).

## 4. Suggested port order (dependency-driven)

1. `4220/4226/422C/4232/4238/423F/4244` one-liners + `4253/4290` dispatch
   (smallest, proves the SceneCascade.cs file skeleton and conventions).
2. Ring family `4187/419A/41B4/41E5` + `411E/4168/416D/4177` state switchers
   (411E's self-referential W[51F4]=0x4136 must be faithful — it is a
   jump-table patch, not a bug).
3. `2CFB` dispatcher + `2C7E` (needs the 29F9 seam contract nailed first).
4. `3F8B` driver loop (largest control flow; needs 5092/509A seam shapes
   from item 2 recon — recon those dumps in the same sitting).
5. `400E` (+`405A` follower) and `4465/446B/4563/4706/4733`.
6. Verify `2B97/2BAB/9559` inline models against a fresh-boot oracle trace;
   fix only on disagreement.

## 5. Tranche completion checklist

- [ ] Roster table §1 fully struck through; every listed seam removed.
- [ ] `git grep 'Seam("2C7E\|Seam("2CFB\|Seam("3F8B\|Seam("400E\|Seam("411E\|Seam("41E5\|Seam("4232\|Seam("4465\|Seam("446B\|Seam("4563\|Seam("4706\|Seam("4733'` → empty.
- [ ] Fresh visible-Chrome probe: family seams at 0, demo advances past the
      scripted scenes, no pageerrors, ≥2 demo loops watched.
- [ ] Boot-stable slots match oracle (§D list).
- [ ] Three static gates green (§D).
- [ ] `docs\re\` entries updated for renamed functions; coverage gate exit 0.
- [ ] Committed with `RE:` + trailer; pushed; this file's roster updated.

## 6. Pitfalls (learned the hard way)

- `rtk` mangles/truncates PowerShell tool output — use the `powershell` tool
  plainly or python for analysis; re-read after every `edit` (it sometimes
  reports a false mismatch but applies correctly).
- `dotnet build` does NOT refresh `bldout\browserpub` — publish before probing.
- Run-time DS is `0x0D48`; reading segment `0x017E` in the oracle returns
  pristine code-segment bytes, not the demo's data words.
- ES==DS regions route through `Ds`; ES-window reads go through `EsPage`
  (divergence comments live in `InitTables.cs` — copy the pattern).
- The A43A6F7F… GeneratedProject csproj failing against NuGet Spice86 16.1.0
  is expected — ignore; only the three gates in §D matter.
- Pre-existing quirks are NOT this tranche's bugs: `[rle] ! throw` lines
  (HeapManager BbceOk/BbceErr instrumentation), PublishHeapTop ES:DI, 10D2
  EsPage-vs-Ds convention. Leave them; note, don't fix.
- The demo is non-interactive: Esc resets the loop, Ctrl-C exits.

## 7. Open empirical questions carried into this tranche

1. Repro Ds 0x63E0-region zero at boot → reciprocal loop lenient div path
   (Ax=0,Dx=1 → cmp 0<1 → Carry → stores 1). Confirm against oracle when the
   video tranche aligns 6316/63E0/66F6.
2. `3F8B` spin loop `while W[54BF]-BX < 0x14` — which producer advances
   W[54BF] (expect the tick family, ported @ `83e243d`)? Verify no livelock
   under the repro's pacing.
3. `400E`'s `rep movsb` copies CX words from the ES window to 0x66F6 —
   confirm the source ES base equals the oracle's staged ES (0x4A39 contract)
   at the moment of the copy.

## 8. What follows (do not start before this tranche lands)

- **T2 item 2:** `76FB` (+76AC cursor/score), `5092/509A` projection,
  `7C9B/7CB9/7E0B`, `83C7`, `9B88/9BDC/9C83`, `AAD6` key probe, `AFA0`,
  `BA15` heap-alloc seam, `94A4/9559/9691/96D4` set-manager tails, `805A`
  family, `9439`.
- **T2 item 3 / Region A:** element-refresh cascade + B55D block manager
  (`4530, 4553, 461E, 463D, 46B0/46DB, 479D, 48AB/48BA/48CD/48E2`,
  `8904`-family) — replaces stopgap-empty scene pages, kills the RLE CX=0
  guard swallows for real.
- **Plus:** `99FB` qsort cascade, `115E` parser, `5911/592D/593A/594C`
  walker family, `0x0Bxx/0xB1xx` region.
- **T3** resource-loading fidelity, **T4** 209E music player, **T5** full
  fidelity sweep — see master plan §3 for gates.