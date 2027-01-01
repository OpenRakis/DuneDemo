// cdpcheck.mjs — dependency-free browser probe for the Dune demo WASM build.
//
// Zero npm dependencies: launches chrome-headless-shell with
// --remote-debugging-port and drives it over raw CDP using Node's built-in
// fetch + WebSocket. Instruments WebAudio before page scripts run
// (Page.addScriptToEvaluateOnNewDocument), waits, then evaluates the page's
// __probe state; live console breadcrumbs are streamed as they arrive so a
// wedged main thread still shows where it stopped. A node-side watchdog
// aborts if Runtime.evaluate never returns.
//
// Usage: node cdpcheck.mjs [url] [waitMs] [outPng] [cdpPort] [profile]
// With "profile" as argv[6], a V8 CPU profile is captured during the wait
// window and the top self-time functions are printed — this works even while
// the page main thread is wedged, because sampling runs on a profiler thread.
import { spawn } from 'node:child_process';
import { writeFileSync, existsSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const url = process.argv[2] ?? 'http://127.0.0.1:56967/';
const waitMs = Number(process.argv[3] ?? 25000);
// PowerShell passes $null as an empty-string argv slot; tolerate blank/dropped
// slots by scanning argv[4..] for the first pure-integer argument as the port.
const outPngRaw = process.argv[4] ?? '';
const outPng = outPngRaw && !/^\d+$/.test(outPngRaw) ? outPngRaw : null;
const port = process.argv.slice(4).find(a => /^\d+$/.test(a)) ?? '9333';

const candidates = [
  process.env.CHROME_PATH,
  'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium-1223\\chrome-win64\\chrome.exe',
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium_headless_shell-1223\\chrome-headless-shell-win64\\chrome-headless-shell.exe',
].filter(Boolean);
const chromePath = candidates.find(p => existsSync(p));
if (!chromePath) { console.error('No chrome/chromium found. Set CHROME_PATH.'); process.exit(2); }

const userData = join(tmpdir(), 'cdpcheck-' + process.pid);
const chrome = spawn(chromePath, [
  '--remote-debugging-port=' + port,
  '--no-sandbox',
  '--autoplay-policy=no-user-gesture-required',
  '--user-data-dir=' + userData,
  '--window-size=640,400',
  'about:blank',
], { stdio: ['ignore', 'ignore', 'ignore'] });

const sleep = ms => new Promise(r => setTimeout(r, ms));

// Wait for the DevTools endpoint, then find the about:blank page target.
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
await new Promise((res, rej) => { ws.onopen = res; ws.onerror = e => rej(new Error('ws error')); });

let nextId = 1;
const pending = new Map();
const consoleLines = [];
ws.onmessage = ev => {
  const msg = JSON.parse(ev.data);
  if (msg.id !== undefined) {
    const p = pending.get(msg.id);
    if (p) { pending.delete(msg.id); msg.error ? p.rej(new Error(JSON.stringify(msg.error))) : p.res(msg.result); }
    return;
  }
  if (msg.method === 'Runtime.consoleAPICalled') {
    const text = (msg.params.args ?? []).map(a => a.value ?? a.description ?? a.type).join(' ');
    const line = `[console:${msg.params.type}] ${String(text).slice(0, 300)}`;
    consoleLines.push(line);
    process.stdout.write(line + '\n'); // live breadcrumb
  } else if (msg.method === 'Runtime.exceptionThrown') {
    const d = msg.params.exceptionDetails;
    const line = `[pageerror] ${String(d.exception?.description ?? d.text).slice(0, 300)}`;
    consoleLines.push(line);
    process.stdout.write(line + '\n');
  }
};
const send = (method, params = {}, timeoutMs = 15000) => new Promise((res, rej) => {
  const id = nextId++;
  pending.set(id, { res, rej });
  ws.send(JSON.stringify({ id, method, params }));
  setTimeout(() => { if (pending.delete(id)) rej(new Error('CDP timeout: ' + method)); }, timeoutMs);
});

await send('Runtime.enable');
await send('Page.enable');
await send('Log.enable');

// Instrument WebAudio before any page script runs.
const initSource = `
window.__probe = { contexts: [], buffers: 0, frames: 0, analysers: [], workletMessages: 0, workletSamples: 0 };
(function () {
  const OrigCtx = window.AudioContext || window.webkitAudioContext;
  if (!OrigCtx) return;
  const origCreateBuffer = OrigCtx.prototype.createBuffer;
  OrigCtx.prototype.createBuffer = function (...args) {
    window.__probe.buffers++;
    window.__probe.frames += args[1] ?? 0;
    return origCreateBuffer.apply(this, args);
  };
  window.AudioContext = function (...args) {
    const ctx = new OrigCtx(...args);
    window.__probe.contexts.push(ctx);
    return ctx;
  };
  window.AudioContext.prototype = OrigCtx.prototype;
  const origConnect = AudioNode.prototype.connect;
  AudioNode.prototype.connect = function (target, ...rest) {
    if (target instanceof AudioDestinationNode) {
      try {
        const ctx = this.context;
        const analyser = ctx.createAnalyser();
        analyser.fftSize = 2048;
        origConnect.call(this, analyser);
        window.__probe.analysers.push({ analyser, node: this.constructor.name });
      } catch (e) { /* fall through */ }
    }
    return origConnect.call(this, target, ...rest);
  };
  // Count samples pushed into the AudioWorklet port (C# -> audio thread).
  if (window.AudioWorkletNode) {
    const OrigWorklet = window.AudioWorkletNode;
    window.AudioWorkletNode = function (...args) {
      const node = new OrigWorklet(...args);
      try {
        const port = node.port;
        const origPost = port.postMessage.bind(port);
        port.postMessage = function (msg, ...rest) {
          window.__probe.workletMessages++;
          if (msg && msg.byteLength !== undefined) window.__probe.workletSamples += msg.byteLength / 4;
          return origPost(msg, ...rest);
        };
      } catch (e) { /* fall through */ }
      return node;
    };
    window.AudioWorkletNode.prototype = OrigWorklet.prototype;
  }
})();
`;
await send('Page.addScriptToEvaluateOnNewDocument', { source: initSource });

const doProfile = process.argv.includes('profile');
if (doProfile) { await send('Profiler.enable'); await send('Profiler.start'); }

await send('Page.navigate', { url });

// Poll the probe periodically during the wait window so a long run shows WHEN
// audio/video first appear (the walk is pacing-bound; early samples may all be
// silence while the music timeline is still ramping).
const pollExpr = `(() => {
  const p = window.__probe ?? {};
  const taps = (p.analysers ?? []).map(t => {
    const buf = new Float32Array(t.analyser.fftSize);
    t.analyser.getFloatTimeDomainData(buf);
    let sum = 0, nonzero = 0;
    for (const v of buf) { sum += v * v; if (v !== 0) nonzero++; }
    return { node: t.node, rms: Math.sqrt(sum / buf.length), nonzero };
  });
  return JSON.stringify({ wm: p.workletMessages ?? 0, ws: p.workletSamples ?? 0, taps });
})()`;
const pollDeadline = Date.now() + waitMs;
while (Date.now() < pollDeadline) {
  await sleep(30000);
  try {
    const r = await send('Runtime.evaluate', { expression: pollExpr, returnByValue: true }, 8000);
    console.log(`[poll @${Math.round((Date.now() - pollDeadline + waitMs) / 1000)}s] ${r.result.value}`);
  } catch (e) {
    console.log(`[poll] evaluate failed: ${e.message}`);
  }
}

if (doProfile) {
  try {
    const { profile } = await send('Profiler.stop', {}, 60000);
    const byName = new Map();
    for (const node of profile.nodes ?? []) {
      const cf = node.callFrame ?? {};
      const key = `${cf.functionName || '(anonymous)'} @ ${cf.url ? cf.url.split('/').pop() : '?'}:${cf.lineNumber ?? '?'}`;
      byName.set(node.id, { key, hit: node.hitCount ?? 0 });
    }
    const totals = new Map();
    for (const n of byName.values()) totals.set(n.key, (totals.get(n.key) ?? 0) + n.hit);
    const top = [...totals.entries()].sort((a, b) => b[1] - a[1]).slice(0, 30);
    console.log('--- CPU PROFILE (self-time top 30) ---');
    for (const [name, hits] of top) console.log(`${String(hits).padStart(8)}  ${name}`);
  } catch (e) {
    console.log('profile capture failed: ' + e.message);
  }
}

// Evaluate the probe state; watchdog races a wedged main thread.
const evalExpr = `(() => {
  const p = window.__probe ?? {};
  const ctxInfo = (p.contexts ?? []).map(c => ({ state: c.state, t: c.currentTime, sr: c.sampleRate }));
  let pixels = null;
  const appCanvas = document.querySelector('canvas');
  if (appCanvas) {
    try {
      const off = document.createElement('canvas');
      off.width = appCanvas.width; off.height = appCanvas.height;
      const g = off.getContext('2d');
      g.drawImage(appCanvas, 0, 0);
      const d = g.getImageData(0, 0, off.width, off.height).data;
      let nonzero = 0;
      for (let i = 0; i < d.length; i += 4) if (d[i] !== 0 || d[i+1] !== 0 || d[i+2] !== 0) nonzero++;
      pixels = { w: appCanvas.width, h: appCanvas.height, nonzero };
    } catch (e) { pixels = { error: String(e) }; }
  }
  const taps = [];
  for (const t of (p.analysers ?? [])) {
    const buf = new Float32Array(t.analyser.fftSize);
    t.analyser.getFloatTimeDomainData(buf);
    let sum = 0, peak = 0, nonzero = 0;
    for (const v of buf) { sum += v * v; if (Math.abs(v) > peak) peak = Math.abs(v); if (v !== 0) nonzero++; }
    taps.push({ node: t.node, rms: Math.sqrt(sum / buf.length), peak, nonzeroSamples: nonzero });
  }
  return JSON.stringify({
    buffers: p.buffers ?? 0, frames: p.frames ?? 0,
    workletMessages: p.workletMessages ?? 0, workletSamples: p.workletSamples ?? 0,
    ctx: ctxInfo, pixels, taps,
    bodyText: document.body ? document.body.innerText.slice(0, 500) : '',
  });
})()`;

// The browser main thread starves while the music-paced walk loop owns it
// (pumpLoop multi-second blocks), so a single evaluate can hit the CDP
// timeout even though the page is healthy. Retry a few times, and let a
// successful retry past the watchdog still count.
let report = null;
let evalErrors = 0;
const evalDeadline = Date.now() + Math.max(waitMs + 60000, 60000);
while (!report && Date.now() < evalDeadline) {
  try {
    const r = await send('Runtime.evaluate', { expression: evalExpr, returnByValue: true }, 12000);
    report = JSON.parse(r.result.value);
  } catch (e) {
    evalErrors++;
    await sleep(3000);
  }
}
if (!report) console.log(`WATCHDOG/FATAL: evaluate never returned (${evalErrors} attempts)`);

if (report) console.log(JSON.stringify({ ...report, consoleLineCount: consoleLines.length }, null, 2));
if (outPng) {
  try {
    const shot = await send('Page.captureScreenshot', { format: 'png' });
    writeFileSync(outPng, Buffer.from(shot.data, 'base64'));
    console.log('saved ' + outPng);
  } catch (e) { console.log('screenshot failed: ' + e.message); }
}
ws.close();
chrome.kill();
try { rmSync(userData, { recursive: true, force: true, maxRetries: 3, retryDelay: 500 }); } catch { /* leave temp dir */ }
process.exit(report ? 0 : 3);