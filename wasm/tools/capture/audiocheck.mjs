// Audio+video verification probe for the Dune demo WASM build.
// Launches headless chromium, instruments WebAudio (buffer creation counter)
// before page scripts run, waits, then reports audio buffer activity, AudioContext
// state, canvas pixel statistics and any page errors.
// Usage: node audiocheck.mjs <url> [waitMs] [outPng]
import { chromium } from 'playwright-core';
import { existsSync } from 'node:fs';

const url = process.argv[2] ?? 'http://127.0.0.1:56967/';
const waitMs = Number(process.argv[3] ?? 20000);
const out = process.argv[4] ?? null;

const candidates = [
  process.env.CHROME_PATH,
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium-1223\\chrome-win64\\chrome.exe',
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium_headless_shell-1223\\chrome-headless-shell-win64\\chrome-headless-shell.exe',
].filter(Boolean);
const executablePath = candidates.find(p => existsSync(p));
if (!executablePath) { console.error('No chromium found. Set CHROME_PATH.'); process.exit(2); }

const browser = await // User directive: Chrome is ALWAYS visible (headed).
chromium.launch({
  executablePath,
  headless: false,
  args: ['--no-sandbox', '--autoplay-policy=no-user-gesture-required'],
});
const page = await browser.newPage({ viewport: { width: 640, height: 400 } });

// Instrument WebAudio before any page script runs.
await page.addInitScript(() => {
  window.__probe = { contexts: [], buffers: 0, frames: 0, portMessages: 0 };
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
  // Tap anything connecting to the destination with an AnalyserNode to measure real output.
  window.__probe.analysers = [];
  const origConnect = AudioNode.prototype.connect;
  AudioNode.prototype.connect = function (target, ...rest) {
    if (target instanceof AudioDestinationNode) {
      try {
        const ctx = this.context;
        const analyser = ctx.createAnalyser();
        analyser.fftSize = 2048;
        origConnect.call(this, analyser);
        window.__probe.analysers.push({ analyser, node: this.constructor.name });
      } catch (e) { /* fall through to untapped connect */ }
    }
    return origConnect.call(this, target, ...rest);
  };
});

const errors = [];
page.on('console', m => {
  const line = `[console:${m.type()}] ${m.text().slice(0, 300)}`;
  errors.push(line);
  // Live breadcrumb: emit immediately so a later main-thread hang still shows progress.
  process.stdout.write(line + '\n');
});
page.on('pageerror', e => { const l = '[pageerror] ' + String(e).slice(0, 300); errors.push(l); process.stdout.write(l + '\n'); });

await page.goto(url, { waitUntil: 'load', timeout: 60000 });
await page.waitForTimeout(waitMs);

// Watchdog: if the page main thread is wedged, evaluate() never returns — race it.
const watchdog = new Promise((_, reject) => setTimeout(() => reject(new Error('EVAL_WATCHDOG: page main thread appears wedged')), waitMs + 20000));
let report;
try {
  report = await Promise.race([page.evaluate(() => {
  const p = window.__probe ?? {};
  const ctxInfo = (p.contexts ?? []).map(c => ({ state: c.state, t: c.currentTime, sr: c.sampleRate }));
  // Canvas pixel statistics: draw the app canvas into an offscreen 2d canvas.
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
      for (let i = 0; i < d.length; i += 4) if (d[i] !== 0 || d[i + 1] !== 0 || d[i + 2] !== 0) nonzero++;
      pixels = { w: appCanvas.width, h: appCanvas.height, nonzero };
    } catch (e) { pixels = { error: String(e) }; }
  }
  // Measure actual audio output through the tapped analysers.
  const taps = [];
  for (const t of (p.analysers ?? [])) {
    const buf = new Float32Array(t.analyser.fftSize);
    t.analyser.getFloatTimeDomainData(buf);
    let sum = 0, peak = 0, nonzero = 0;
    for (const v of buf) { sum += v * v; if (Math.abs(v) > peak) peak = Math.abs(v); if (v !== 0) nonzero++; }
    taps.push({ node: t.node, rms: Math.sqrt(sum / buf.length), peak, nonzeroSamples: nonzero });
  }
  return {
    buffers: p.buffers ?? 0, frames: p.frames ?? 0,
    ctx: ctxInfo, pixels, taps, bodyText: document.body.innerText.slice(0, 500),
  };
}, null)]);
} catch (e) {
  console.log('WATCHDOG/FATAL: ' + e.message);
  await browser.close();
  process.exit(3);
}

console.log(JSON.stringify({ ...report, pageErrors: errors.slice(0, 10), errorCount: errors.length }, null, 2));
if (out) { await page.screenshot({ path: out }); console.log(`saved ${out}`); }
await browser.close();