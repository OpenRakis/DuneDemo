# Session journal — 2027-01-01, session d8187a73

Handoff for the next session. Read `.github/copilot-instructions.md` first (updated this
session); this journal records what was proven, what is dead, and the exact next move.

## What was completed
- All 7 capture/probe `.mjs` scripts in `wasm\tools\capture\` patched to `headless:false`
  (owner directive: Chrome must always be visible).
- Fresh no-EMS oracle on port 3782, launched with `--Cycles 3000 --ReloadCfgGraph false`;
  resumed and run for 2+ full demo loops.
- 7380 IP-poll samples collected (`logs\captures\ip_poll_startup.jsonl`): first ~114 s is
  garbage (paused oracle); real data from t≈114.9. CLEAR (nz=0) windows at t=129.3, 283.2,
  462.7, 642.1; SPACE (nz≈2906) windows at t=131.3–139.5, 309.7–319.8, 489.1–497.2.
- Fresh populated CFG dumped: `logs\captures\cfg_full_3782.json` (2650 blocks),
  `logs\captures\functions_3782.json` (356 functions).
- Framegrab: 2000 WASM frames, 56 fb samples, 56 palette samples
  (`logs\captures\visual_compare_20270101_full`). nz distribution {0:13, 936:2, 2240:6,
  13543:1, 13853:1, 48640:33} — ZERO space-range frames. Logo/text/desk scenes match the
  oracle at nz level.

## Proven findings (do not re-derive)
1. **The WASM space scene is black because the draw path was misidentified, not missing.**
   The far-table slots 0x4410 (→1CFC:156F scroll clamp) and 0x4414 (→1CFC:1627 strided
   FB blit) are NEVER called by the original during the space window: 150 s of BP probing
   at 6 sites (156F, 1627, veneer 0109/010C, call sites 017E:A732/A740) produced zero
   hits, and the CFG shows those veneer stubs with zero CalledCount across 2 full loops.
2. **The oracle's stars go through the DAC path.** During the space window, IP sampling is
   dominated by 1CFC:0B12 (WriteDacPixels hot loop, 53/83 samples) and 017E:A97A (busy
   wait, 20/83). Stars are DAC palette writes with vsync gating — palette-index pixels are
   fed to the DAC, not blitted to A000 rows.
3. WASM `LfsrFill.cs` (faithful 1CFC:39AE port) writes stars into the ES=0x30D4 heap
   window; nothing in the WASM engine copies that window to the display for this scene.
4. Oracle ES during the space window reads as 1CFC (segment of the blitter lib), NOT
   0x30D4 — the demo re-stages ES dynamically between heap fills and DAC writes. Verify
   live before assuming either staging.
5. `ScrollWindow.cs` (ports of 156F/1627) + the 0x4410/0x4414 far registrations in
   `VideoFarBridge.cs` are uncommitted and are dead weight for the space scene. Keep or
   remove per what the CFG says about when those veneer stubs ARE called (possibly other
   scenes; check CalledCount in `functions_3782.json` before deleting).

## The next move (space scene)
1. Disasm/read 1CFC:0AE8–0B39 from the live oracle (WriteDacPixels + vsync gate + pacing).
2. BP-trace the data flow into 0B12 during a space window: who sets up the DAC write
   count/source, and where the star pixels come from (heap window? LFSR directly?).
3. Port faithfully into the WASM engine under `Engine\Video\` with target-address comments.
4. Paired capture: WASM must show nz≈2906 frames in the equivalent space window; report
   the exact t-windows compared.

## Environment state at handoff
- HEAD = 48bf22a (main == origin/main). Uncommitted: `ScrollWindow.cs`, `VideoFarBridge.cs`,
  `ScrollFamily.cs`, `domcheck.mjs` (headed patch), plus regenerated Spice86 dump files
  under `51B8854C…\` (gitignored churn — do not commit).
- My oracle: port 3782, no EMS, `--Cycles 3000`. Pre-existing 8081 oracle (has EMS):
  DO NOT TOUCH.
- `servepub` serves `bldout\browserpub` at 127.0.0.1:5235 (may be dead after reboot).
- Standing owner directives: `--Cycles 3000` on every Spice86 launch; no EMS/XMS ever;
  visible Chrome always; python-first analysis; verify against CFG CPU MCP first; sample
  the full loop including startup; one loop ≈ 300 s.