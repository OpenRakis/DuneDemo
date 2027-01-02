---
name: dunededemo-visual-parity
description: "Paired oracle-vs-WASM capture and verification workflow for the DuneDemo repro: oracle lifecycle (no-EMS, --Cycles 3000), IP/nz sampling, framebuffer comparison, space-scene window timings, and MCP port hygiene. Use when: comparing WASM output against the live oracle, capturing frames, measuring framebuffer nz profiles, mapping demo phases over full loops, or diagnosing black/missing scenes."
---

# DuneDemo Visual Parity Workflow

Compare the WASM repro (`wasm\DuneRepro`, served from `bldout\browserpub`)
against the live Spice86 oracle running the original `dunedemo\DUNEDEM.EXE`,
at matching scene/frame checkpoints. A successful build alone is NOT evidence
of visual parity — always produce paired pixel/nz evidence.

## Oracle lifecycle

- My oracle: no-EMS, launched as
  `dotnet Spice86\Spice86.dll -e dunedemo\DUNEDEM.EXE -a "FRA VGA ADL" -c dunedemo --Cycles 3000 --Debug --McpHttpPort <port> --HttpApiPort 0 --GdbPort 0 --ReloadCfgGraph false`
  (`--Debug` starts paused; **always `resume_emulator` and verify IP moves** —
  a paused oracle produces garbage "never executes" conclusions).
- `wasm\tools\capture\restart_oracle_py.py` manages lifecycle on port 3782
  (kills old oracle/Chrome first). Older clients hardcode 3777 — **read the
  launcher, don't hardcode ports.**
- A pre-existing 8081-port oracle WITH `EMS 386` may be running from earlier
  work: DO NOT TOUCH it, and never use it as evidence (EMS directive).
- MCP protocol quirks (full detail in skill `spice86-mcp-debug`): handshake
  (`initialize` + `notifications/initialized`) per connection; payload under
  `result.structuredContent`; `read_cpu_state` CS/IP are decimal; `read_memory`
  caps 4096 bytes/call; `add_breakpoint` takes linear address (segment*16+offset);
  wait for BP hits by polling `pause_emulator` ("Already paused" = hit).

## Phase mapping over full loops

One demo loop ≈ 300 s (owner figure); observed clear-to-clear periods ≈154 s,
space-to-space ≈178 s. Sample the whole loop **including startup**:

```
python -X utf8 wasm\tools\capture\sample_ip_poll.py 3782 750 logs\captures\ip_poll_startup.jsonl 10 2
```

10 Hz IP samples + 2 s framebuffer-nz samples. Analyze with python, not
PowerShell. Known oracle nz bands (2027-01-01 capture):
- **CLEAR** nz=0 windows at t≈129.3, 283.2, 462.7, 642.1
- **SPACE/starfield** nz≈2906 windows at t≈131.3–139.5, 309.7–319.8, 489.1–497.2
- **TEXT/desert** nz=48640; also seen 936, 2240, 13543, 13853 (transitions)

## WASM capture

```
node wasm\tools\capture\framegrab.mjs <url> <durationSec> [outDir] [--single]
```

The second arg is **SECONDS** (not ms — a stale `<waitMs>` doc once caused a 16.7-hour
capture window). fb_*/pal_* files are written only AFTER the window elapses.

All capture `.mjs` probes are patched `headless:false` — Chrome must stay
visible (owner directive). Serve `bldout\browserpub` (e.g.
`http://127.0.0.1:5235`) and restart Chrome fresh after every WASM rebuild.

## Comparison method

1. Grab both sides over the same wall-clock window; align by loop phase
   (startup→logo→credits scroll→desert→space→…) not absolute time.
2. Compare nz profiles first (cheap), then palette/DAC, then raw fb bytes.
   Existing tools in `wasm\tools\capture\`: `render_oracle_fb.py`,
   `render_repro_secs.py`, `render_frames.py`, `render_pairs.py`,
   `scene_diff.py`, `align_live.py`; MCP clients in `wasm\tools\mcpcompare\`.
3. When a scene is black/missing in WASM, BP-probe the ORACLE first to find
   which code actually renders it (see `probe_starfield_bp.py`). Do not assume
   the WASM's registered far slots match what the original calls — CFG
   CalledCount in `logs\captures\functions_*.json` is the arbiter.
4. Report exactly which scenes/frames/t-windows were compared.

## Known open mismatch (CORRECTED 2027-01-01 via paired correlation — definitive)

Space-scene starfield renders BLACK in WASM (nz=0) vs oracle nz≈2906.

**Ground truth (memory-write watchpoints + nz sampling on the SAME oracle run;
tools: `wasm\tools\capture\analyze_corr.py`, `analyze_space_window.py`,
`analyze_space_ips.py`, `probe_space_dump.py`, `analyze_spacedump.py`):**
- The oracle's space-window stars are a **sparse STATIC starfield** (FB nz=2906,
  rows 24–175, 1–20 px/row, static ≥6 s; second FB dump identical). They are the
  **`dunedemo\STARS.SQZ` resource** (41,100 B), loaded as a set element, staged
  into heap window 30D4 (nz=4408, same per-row profile as FB), then copied to the
  FB by the `rep movsw` row-copy family at **1CFC:1822** (ES=A000, ×76 in-window).
- **The old custom-instruction theory is DISPROVEN:** (a) LFSR 1CFC:39B6 is the
  DESERT dither generator (fires t≈63 during the desert phase; WASM LfsrFill is
  faithful), NOT the stars; (b) WriteDacPixels 1CFC:0B12 writes DAC ports only
  (hottest IP ×75 in-window but never appears in FB write watchpoints) — it is the
  DAC/palette animation, invisible to FB probes; (c) far slots 0x4410/0x4414 are
  never called (confirmed). Pattern-expansion 39EA–3B3E / 2EA1–2EFE fire during the
  DESERT phase (t≈1.5–5.7), not space.
- **WASM gap:** the WASM loads/decodes STARS.SQZ (AssetStore) and has the full
  set-element machinery (FetchSetElement 017E:94A7 → HeapAllocate/BA15 →
  HeapManager), but its post-desert scene cascade diverges (WASM-only over-full
  frames nz 49138/49860/50184 + letterbox spill rows 18–23/176–192) and never
  stages the star element during a space scene — the heap source range is all-zero.
  **The fix is part of the approved 39-triplet porting plan** (session plan.md):
  port the post-desert scene cascade so the space scene requests+stages STARS and
  copies it out via the 1822-equivalent row copy; verify nz=2906 at the matched
  loop checkpoint.

**Post-desert divergence (paired 200 s capture, logs\captures\oracle-paired.jsonl
vs wasm-paired):** the WASM's sequence after the desert scene diverges fundamentally
from the oracle. WASM emits over-full frames (nz 49138/49860/50184) the oracle never
produces — each is a fully-filled playfield (rows 24-175) that differs from the desert
(41639/48640 px) PLUS WASM-only letterbox spill (rows 18-23 top; 176-192 bottom-left).
WASM never reaches the oracle's purple (48723, ~24 s sustained), space (2906, ~9 s),
48440, or 38586 states. Desert palette is correct (84/84); green/purple scene DAC values
genuinely differ (WASM green maxG=243 vs oracle cap2 maxG=186). Root cause: the WASM is
an incomplete port — ~23 distinct unported callee functions remain as `Seam()` reporting
stubs across SceneCascadeSeams/SceneSystem/SceneTicks/SetManagerTails/InitTables/
DriverSeams (98AE, 22DE, 7C9B, 9F40, 21BC, 2218, 2354, 22CD, A30F, 44D4, 16F8, 893E,
567E, BA15, 83C7, 99FB, 9439, 2C7E, 805A, 51F4, 202E, W1, far). Byte-exact reproduction
= porting every one of these from the live oracle disasm (the seam-porting loop), a
multi-session effort. Tooling: framegrab.mjs now persists per-second fb_*.bin (DAC-index
framebuffer) + pal_*.bin (768 B DAC) for offline palette comparison — commit 62c3a14.