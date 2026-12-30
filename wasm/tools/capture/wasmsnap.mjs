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
// ESC_ON_BOOT=1: send an Escape key event as soon as the first [fbdump] line
// with sec<=1 is pulled — resets the demo loop to its start, synchronizing the
// repro timeline with an oracle that is Esc-reset at (near) the same wall time.
const escOnBoot = process.env.ESC_ON_BOOT === '1';
let escSent = false;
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

// Console-frame backpressure buffer: sync appendFileSync per CDP message stalls
// the WebSocket reader and Chrome starts dropping console events. Queue and
// flush asynchronously on a timer instead.
const frameQ = [];
let frames = 0;
const framesPath = join(outDir, 'frames.jsonl');
writeFileSync(framesPath, '');
const fbdumpPath = join(outDir, 'fbdump.jsonl');
writeFileSync(fbdumpPath, '');
writeFileSync(join(outDir, 'telemetry.log'), '');
setInterval(async () => {
  if (!frameQ.length) return;
  const batch = frameQ.splice(0, frameQ.length);
  try { await appendFileSync(framesPath, batch.join('\n') + '\n'); } catch { /* ignore */ }
}, 1000);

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
    const line = String(text);
    if (line.startsWith('[frame] ')) {
      frameQ.push(line);
      frames++;
    } else {
      console.log(`[console:${msg.params.type}] ${line.slice(0, 8192)}`);
    }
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
// Pull-based frame export: Chrome drops pushed Runtime.consoleAPICalled events
// under load (obs7/obs8: ~10 of ~300 [frame] lines survived). Instead, patch
// console.error BEFORE the .NET runtime binds it: [frame] lines go into a JS
// ring buffer window.__fl, and the capture loop splices them out over CDP once
// per second. Non-frame lines still pass through to the real console.error.
await send('Page.addScriptToEvaluateOnNewDocument', { source: `
  window.__fl = [];
  window.__fd = [];
  window.__tl = [];
  const _ce = console.error.bind(console);
  console.error = function (...a) {
    try {
      const s = a.map(x => (typeof x === 'string' ? x : String(x))).join(' ');
      if (s.startsWith('[frame] ')) { window.__fl.push(s); if (window.__fl.length > 400) window.__fl.splice(0, window.__fl.length - 400); return; }
      if (s.startsWith('[fbdump] ') || s.startsWith('[fbpal] ')) { window.__fd.push(s); if (window.__fd.length > 2000) window.__fd.splice(0, window.__fd.length - 2000); return; }
      window.__tl.push(s); if (window.__tl.length > 100000) window.__tl.splice(0, window.__tl.length - 80000);
    } catch {}
    return _ce.apply(console, a);
  };
` });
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
  // Pull engine-FB frames out of the JS ring buffer (pushed console events get
  // dropped by Chrome; splicing over CDP does not).
  try {
    const r = await send('Runtime.evaluate', {
      expression: 'window.__fl ? window.__fl.splice(0).join("\\n") : ""',
      returnByValue: true,
    });
    const val = r?.result?.value;
    if (typeof val === 'string' && val.length > 0) appendFileSync(framesPath, val + '\n');
  } catch (e) {
    console.log(`[pull FAIL t=${t}s] ${e.message}`);
  }
  // Pull engine telemetry (everything else the page logs) to telemetry.log.
  try {
    const r = await send('Runtime.evaluate', {
      expression: 'window.__tl ? window.__tl.splice(0).join("\\n") : ""',
      returnByValue: true,
    });
    const val = r?.result?.value;
    if (typeof val === 'string' && val.length > 0) appendFileSync(join(outDir, 'telemetry.log'), val + '\n');
  } catch { /* ignore */ }
  // Pull engine raw-FB dumps out of their own ring buffer (reliable channel).
  try {
    const r = await send('Runtime.evaluate', {
      expression: 'window.__fd ? window.__fd.splice(0).join("\\n") : ""',
      returnByValue: true,
    });
    const val = r?.result?.value;
    if (typeof val === 'string' && val.length > 0) appendFileSync(fbdumpPath, val + '\n');
    if (escOnBoot && !escSent && typeof val === 'string' && /sec=([01])\b/.test(val)) {
      escSent = true;
      const wall = ((Date.now() - t0) / 1000).toFixed(2);
      console.log(`[esc-on-boot] sending Escape at wall t=${wall}s`);
      try {
        await send('Input.dispatchKeyEvent', { type: 'rawKeyDown', windowsVirtualKeyCode: 27, nativeVirtualKeyCode: 27, key: 'Escape', code: 'Escape' });
        await send('Input.dispatchKeyEvent', { type: 'keyUp', windowsVirtualKeyCode: 27, nativeVirtualKeyCode: 27, key: 'Escape', code: 'Escape' });
      } catch (e) { console.log('[esc-on-boot] dispatch FAIL: ' + e.message); }
    }
  } catch (e) {
    console.log(`[pull fd FAIL t=${t}s] ${e.message}`);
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