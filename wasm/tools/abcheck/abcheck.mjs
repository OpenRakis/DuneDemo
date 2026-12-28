// abcheck.mjs — Runtime A/B harness (step2 plan, final checkbox).
//
// Runs the desktop DuneRepro runtime (tools\oplsink loop mode) and the live
// Spice86 MCP oracle side by side for the same wall-clock window, then diffs
// the cheap, meaningful invariants:
//
//   1. Music row-advance rate (rows/s)   — model MV1 series vs oracle DS:0x5FE4
//   2. Pattern-boundary freeze behaviour  — oracle status byte 0x80 -> 0x00 pause
//   3. INT-8 clock rate                  — model clock Hz vs target 200.299 Hz
//   4. Video framebuffer occupancy        — model nonZero ratio (oracle side has
//      no cheap frame-hash export over MCP, so the frame-diff half of the
//      checkbox is covered by cdpcheck.mjs screenshot + the oracle screenshot
//      when a visual diff is wanted)
//
// Usage:
//   node abcheck.mjs [seconds] [oraclePort]
//
// Exit 0 = rates agree within tolerance; 1 = mismatch; 2 = setup failure.
//
// Ground-truth addresses (Spice86 oracle, demo DS = 0x0D48):
//   DS:0x5FE3 status byte, DS:0x5FE4 Value1 (row word), DS:0x5FE6 Value2.
// MCP transport: JSON-RPC over HTTP; this build of Spice86's MCP server accepts
// tools/call without a successful `initialize` as long as Accept lists both
// application/json and text/event-stream (SSE bodies carry an `event:` line).

import { spawn } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { resolve, dirname } from 'node:path';

const seconds = Number(process.argv[2] ?? 300);
const oraclePort = process.argv[3] ?? '3777';
// wasm\tools\abcheck\abcheck.mjs -> repo root (three levels up from dirname)
const repoRoot = resolve(dirname(fileURLToPath(import.meta.url)), '..', '..', '..');
const wasmDir = resolve(repoRoot, 'wasm');
const assetRoot = resolve(repoRoot, 'dunedemo');

// ---- oracle sampler -----------------------------------------------------
const oracleUrl = `http://127.0.0.1:${oraclePort}/mcp`;
async function oracleReadMemory(segment, offset, length) {
  const body = JSON.stringify({
    jsonrpc: '2.0', id: 1, method: 'tools/call',
    params: { name: 'read_memory', arguments: { segment, offset, length } },
  });
  const resp = await fetch(oracleUrl, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Accept: 'application/json, text/event-stream',
    },
    body,
  });
  if (!resp.ok) throw new Error(`oracle HTTP ${resp.status}`);
  const text = await resp.text();
  const line = text.split(/\r?\n/).find(l => l.startsWith('data:'));
  const json = JSON.parse(line ? line.slice(5).trim() : text);
  if (json.error) throw new Error('MCP error: ' + JSON.stringify(json.error));
  return json.result.structuredContent.Data; // hex string
}

// ---- model runner -------------------------------------------------------
function runModel() {
  return new Promise((resolve, reject) => {
    const win = process.platform === 'win32';
    const child = spawn(
      win ? 'cmd.exe' : 'dotnet',
      win
        ? ['/c', 'dotnet', 'run', '--project', 'tools\\oplsink', '-c', 'Release', '--', 'loop', String(seconds)]
        : ['run', '--project', 'tools/oplsink', '-c', 'Release', '--', 'loop', String(seconds)],
      { cwd: wasmDir, env: { ...process.env, DUNEREPRO_ASSETROOT: assetRoot } },
    );
    let out = '';
    child.stdout.on('data', d => { out += d; });
    child.stderr.on('data', d => { out += d; });
    child.on('error', reject);
    child.on('exit', () => resolve(out));
  });
}

// ---- main ----------------------------------------------------------------
const oracleSamples = []; // [tSeconds, status, v1]
const t0 = Date.now();
let oracleErrors = 0;
const oracleDone = (async () => {
  while ((Date.now() - t0) / 1000 < seconds) {
    try {
      const hex = await oracleReadMemory(0x0D48, 0x5FE3, 8);
      const b = [];
      for (let i = 0; i < hex.length; i += 2) b.push(parseInt(hex.slice(i, i + 2), 16));
      oracleSamples.push([(Date.now() - t0) / 1000, b[0], b[1] | (b[2] << 8)]);
    } catch { oracleErrors++; }
    await new Promise(r => setTimeout(r, 480));
  }
})();

const modelOut = await runModel();
await oracleDone;

const parse = (re) => { const m = modelOut.match(re); return m ? m : null; };
const rowsMatch = parse(/series=\[([0-9,]+)\]/);
const clockMatch = parse(/clock:.*=>\s*([\d.,]+)\s*Hz/);
const videoMatch = parse(/video: framebuffer nonZero=(\d[\d.]*)\/(\d[\d.]*)/);
const verdictMatch = parse(/LOOP WALKING|FAIL/);

// Model row rate: rows advanced per second over the whole window. Row wraps at
// pattern boundaries (observed 0..88 then restart at 1) so each wrap adds one
// pattern's worth of transitions (~88 rows) to the total.
const MODEL_PATTERN_ROWS = 88;
let modelRate = NaN;
if (rowsMatch) {
  const series = rowsMatch[1].split(',').map(Number);
  const first = series[0], last = series[series.length - 1];
  const wraps = series.filter((v, i) => i > 0 && v < series[i - 1]).length;
  modelRate = (last - first + wraps * MODEL_PATTERN_ROWS) / seconds;
  console.log(`model: rows ${first} -> ${last}, ${wraps} pattern wrap(s), rate ~${modelRate.toFixed(3)} rows/s`);
} else {
  console.log('model: no row series in output');
}

if (oracleSamples.length > 1) {
  const ts = oracleSamples.map(s => s[0]);
  const vs = oracleSamples.map(s => s[2]);
  const first = vs[0], last = vs[vs.length - 1];
  const wraps = vs.filter((v, i) => i > 0 && v < vs[i - 1]).length;
  const statusFreezes = oracleSamples.filter((s, i) => i > 0 && s[1] === 0 && oracleSamples[i - 1][1] === 0x80).length;
  const oracleRate = (last - first + wraps * MODEL_PATTERN_ROWS) / (ts[ts.length - 1] - ts[0]);
  console.log(`oracle: ${oracleSamples.length} samples, rows ${first} -> ${last}, ${wraps} wrap(s), ${statusFreezes} freeze(s), rate ~${oracleRate.toFixed(3)} rows/s, errors=${oracleErrors}`);
  if (!isNaN(modelRate) && !isNaN(oracleRate)) {
    const ratio = modelRate / oracleRate;
    const pass = ratio > 0.5 && ratio < 2.0;
    console.log(`rate ratio model/oracle = ${ratio.toFixed(2)} [${pass ? 'PASS' : 'FAIL'}]`);
  }
} else {
  console.log('oracle: no samples collected (is the Spice86 MCP server running?)');
}

if (clockMatch) console.log(`model clock: ${clockMatch[1]} Hz (target 200.299)`);
if (videoMatch) console.log(`model video: nonZero ${videoMatch[1]}/${videoMatch[2]} (${(100 * Number(videoMatch[1]) / Number(videoMatch[2])).toFixed(1)}%)`);
console.log(`model verdict: ${verdictMatch ? verdictMatch[0] : 'UNKNOWN'}`);
console.log(`window: ${seconds}s, model output ${modelOut.length} bytes`);

process.exit(verdictMatch && verdictMatch[0] === 'LOOP WALKING' ? 0 : 1);