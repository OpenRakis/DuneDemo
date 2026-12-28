// wasmsnap.mjs — periodic CDP screenshots of the deployed WASM demo.
//
// Mirrors dossnap.mjs's cadence so vdiff.mjs can align the two timelines by
// elapsed seconds. Launches headless Chrome itself (no playwright dependency;
// raw CDP over Node's built-in WebSocket, same technique as cdpcheck.mjs),
// navigates to the served site, then captures Page.captureScreenshot on a
// fixed interval into an output directory with an index.
//
// Usage: node wasmsnap.mjs [url] [intervalSec] [durationSec] [outDir] [cdpPort]
//   url          default http://127.0.0.1:56967/
//   intervalSec  default 3
//   durationSec  default 400
//   outDir       default logs/captures/wasm
//   cdpPort      default 9334

import { spawn } from 'node:child_process';
import { writeFileSync, mkdirSync, appendFileSync, existsSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';

const url = process.argv[2] ?? 'http://127.0.0.1:56967/';
const intervalSec = Number(process.argv[3] ?? 3);
const durationSec = Number(process.argv[4] ?? 400);
const outDir = resolve(process.argv[5] ?? 'logs/captures/wasm');
const port = process.argv[6] ?? '9334';
mkdirSync(outDir, { recursive: true });

const candidates = [
  process.env.CHROME_PATH,
  'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium_headless_shell-1223\\chrome-headless-shell-win64\\chrome-headless-shell.exe',
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium-1223\\chrome-win64\\chrome.exe',
].filter(Boolean);
const chromePath = candidates.find(p => existsSync(p));
if (!chromePath) { console.error('No chrome found. Set CHROME_PATH.'); process.exit(2); }

const userData = join(tmpdir(), 'wasmsnap-' + process.pid);
const chrome = spawn(chromePath, [
  '--remote-debugging-port=' + port,
  '--no-sandbox',
  '--autoplay-policy=no-user-gesture-required',
  '--user-data-dir=' + userData,
  '--window-size=640,400',
  // Keep host timers at full rate: hidden/occluded-page throttling pins
  // setTimeout/DispatcherTimer to 1 Hz, which would run the demo at ~1/30
  // tempo (burst-capped DemoClock) and stall every pacing gate.
  '--disable-background-timer-throttling',
  '--disable-backgrounding-occluded-windows',
  '--disable-renderer-backgrounding',
  '--disable-features=CalculateNativeWinOcclusion',
  'about:blank',
], { stdio: ['ignore', 'ignore', 'ignore'] });

const sleep = ms => new Promise(r => setTimeout(r, ms));
let target = null;
for (let i = 0; i < 60 && !target; i++) {
  await sleep(500);
  try {
    const list = await (await fetch(`http://127.0.0.1:${port}/json/list`)).json();
    target = list.find(t => t.type === 'page');
  } catch { /* not up yet */ }
}
if (!target) { console.error('DevTools endpoint never came up.'); chrome.kill(); process.exit(2); }

const ws = new WebSocket(target.webSocketDebuggerUrl);
await new Promise((res, rej) => { ws.onopen = res; ws.onerror = () => rej(new Error('ws error')); });
let nextId = 1;
const pending = new Map();
ws.onmessage = ev => {
  const msg = JSON.parse(ev.data);
  if (msg.id !== undefined) {
    const p = pending.get(msg.id);
    if (p) { pending.delete(msg.id); msg.error ? p.rej(new Error(JSON.stringify(msg.error))) : p.res(msg.result); }
  } else if (msg.method === 'Runtime.consoleAPICalled') {
    const text = (msg.params.args ?? []).map(a => a.value ?? a.description ?? a.type).join(' ');
    console.log(`[console:${msg.params.type}] ${String(text).slice(0, 1000)}`);
  } else if (msg.method === 'Runtime.exceptionThrown') {
    console.log(`[pageerror] ${String(msg.params.exceptionDetails?.exception?.description ?? msg.params.exceptionDetails?.text).slice(0, 200)}`);
  }
};
const send = (method, params = {}, timeoutMs = 20000) => new Promise((res, rej) => {
  const id = nextId++;
  pending.set(id, { res, rej });
  ws.send(JSON.stringify({ id, method, params }));
  setTimeout(() => { if (pending.delete(id)) rej(new Error('CDP timeout: ' + method)); }, timeoutMs);
});

await send('Page.enable');
await send('Runtime.enable');
await send('Page.navigate', { url });

const indexPath = join(outDir, 'index.jsonl');
writeFileSync(indexPath, '');
const t0 = Date.now();
const deadline = t0 + durationSec * 1000;
let n = 0;
let fails = 0;
while (Date.now() < deadline) {
  const t = Math.round((Date.now() - t0) / 1000);
  try {
    const shot = await send('Page.captureScreenshot', { format: 'png' });
    const file = `t${String(t).padStart(4, '0')}.png`;
    writeFileSync(join(outDir, file), Buffer.from(shot.data, 'base64'));
    appendFileSync(indexPath, JSON.stringify({ t, file }) + '\n');
    console.log(`[wasm t=${t}s] ${file}`);
    fails = 0;
  } catch (e) {
    fails++;
    console.log(`[wasm t=${t}s] FAIL (${fails}): ${e.message}`);
    if (fails > 10) break;
  }
  n++;
  const wait = t0 + n * intervalSec * 1000 - Date.now();
  if (wait > 0) await sleep(wait);
}
ws.close();
chrome.kill();
try { rmSync(userData, { recursive: true, force: true, maxRetries: 3, retryDelay: 500 }); } catch { /* leave temp dir */ }
console.log(`done: ${n} attempts -> ${outDir}`);
process.exit(0);