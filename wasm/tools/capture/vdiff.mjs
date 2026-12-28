// vdiff.mjs — time-aligned pixel diff between the DOS (Spice86/MCP) capture
// timeline and the WASM (headless Chrome/CDP) capture timeline.
//
// Both timelines are sampled at the same nominal cadence by dossnap.mjs /
// wasmsnap.mjs. Frames are paired by elapsed second; the harness slides the
// WASM timeline against the DOS timeline to find the best global offset (the
// two demos start at different wall-clock moments), then reports a per-second
// difference score, the best offset, and the worst-matching frames.
//
// Usage: node vdiff.mjs [dosDir] [wasmDir] [reportPath]
//   dosDir    default logs/captures/dos
//   wasmDir   default logs/captures/wasm
//   report    default logs/captures/vdiff-report.csv

import { readFileSync, writeFileSync, readdirSync, existsSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { PNG } from 'pngjs';

const dosDir = resolve(process.argv[2] ?? 'logs/captures/dos');
const wasmDir = resolve(process.argv[3] ?? 'logs/captures/wasm');
const reportPath = resolve(process.argv[4] ?? 'logs/captures/vdiff-report.csv');

function loadTimeline(dir) {
  if (!existsSync(dir)) { console.error('missing ' + dir); process.exit(2); }
  const idx = readFileSync(join(dir, 'index.jsonl'), 'utf8').split('\n').filter(Boolean);
  return idx.map(line => {
    const { t, file } = JSON.parse(line);
    const png = PNG.sync.read(readFileSync(join(dir, file)));
    return { t, file, png };
  });
}

// Nearest-neighbor resize to a common working size so DOS (Spice86 window) and
// WASM (browser viewport) frames of different sizes are comparable.
const W = 320, H = 200;
function gray(png) {
  const out = new Float32Array(W * H);
  const { width, height, data } = png;
  for (let y = 0; y < H; y++) {
    const sy = Math.min(height - 1, Math.floor(y * height / H));
    for (let x = 0; x < W; x++) {
      const sx = Math.min(width - 1, Math.floor(x * width / W));
      const i = (sy * width + sx) * 4;
      out[y * W + x] = 0.299 * data[i] + 0.587 * data[i + 1] + 0.114 * data[i + 2];
    }
  }
  return out;
}

function diffScore(a, b) {
  let sum = 0, over16 = 0;
  for (let i = 0; i < a.length; i++) {
    const d = Math.abs(a[i] - b[i]);
    sum += d;
    if (d > 16) over16++;
  }
  return { mad: sum / a.length, pct: (100 * over16) / a.length };
}

const dos = loadTimeline(dosDir);
const wasm = loadTimeline(wasmDir);
if (!dos.length || !wasm.length) { console.error('empty timeline'); process.exit(2); }

const dosG = dos.map(f => gray(f.png));
const wasmG = wasm.map(f => gray(f.png));
const tW = wasm.map(f => f.t);

// Score every DOS frame against WASM frames within ±120 s, keep the best WASM
// match per DOS frame; then report the median offset (the global phase shift).
const rows = [];
const offsets = [];
for (const d of dos) {
  let best = null;
  for (let j = 0; j < wasm.length; j++) {
    if (Math.abs(tW[j] - d.t) > 120) continue;
    const s = diffScore(dosG[dos.indexOf(d)], wasmG[j]);
    if (!best || s.mad < best.s.mad) best = { j, s, off: tW[j] - d.t };
  }
  if (best) {
    rows.push({ t: d.t, file: d.file, match: wasm[best.j].file, off: best.off, mad: best.s.mad.toFixed(2), pct: best.s.pct.toFixed(2) });
    offsets.push(best.off);
  }
}
offsets.sort((a, b) => a - b);
const medOff = offsets.length ? offsets[Math.floor(offsets.length / 2)] : null;
const matched = rows.filter(r => Number(r.pct) < 1).length;

writeFileSync(reportPath,
  'dos_t,dos_file,wasm_file,offset_s,mad,pct_diff\n' +
  rows.map(r => `${r.t},${r.file},${r.match},${r.off},${r.mad},${r.pct}`).join('\n') + '\n');

console.log(`frames: dos=${dos.length} wasm=${wasm.length}`);
console.log(`best-offset median: ${medOff}s   near-identical(<1% px): ${matched}/${rows.length}`);
const worst = [...rows].sort((a, b) => Number(b.pct) - Number(a.pct)).slice(0, 10);
console.log('worst frames:');
for (const r of worst) console.log(`  dos t=${r.t}s (${r.file}) vs ${r.wasm_file}: ${r.pct}% px differ (mad ${r.mad}, off ${r.off}s)`);
console.log('report: ' + reportPath);
process.exit(0);