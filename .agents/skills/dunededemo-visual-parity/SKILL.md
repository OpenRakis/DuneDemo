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
node wasm\tools\capture\framegrab.mjs <url> <waitMs>
```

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

## Known open mismatch (as of 2027-01-01)

Space-scene starfield renders BLACK in WASM (nz=0) vs oracle nz≈2906.
Proven: far slots 0x4410/0x4414 (→1CFC:156F/1627) are never called by the
original during the space window; stars reach the display via WriteDacPixels
(1CFC:0B12, DAC palette writes with vsync gating), and the oracle's ES reads
1CFC there (dynamically re-staged). Next: trace 1CFC:0AE8–0B39, find the
DAC-write setup path, port it, re-run paired capture. See
`docs\plans\journal-2027-01-01-session-d8187a73.md`.