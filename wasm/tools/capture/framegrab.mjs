// framegrab.mjs — build a vdiff-compatible PNG timeline from the engine's
// [frame] console export (BrowserPump emits base64 RGB24 320x200 every ~3 s).
// This is the capture path that works headless: headless Chrome never
// composites the Avalonia canvas, so screenshots are blank; the console
// channel is reliable.
// Usage: node framegrab.mjs <url> [durationSec] [outDir] [--single]
//   --single writes only the latest engine frame observed during the window.
import { chromium } from 'playwright-core';
import { existsSync, mkdirSync, writeFileSync, rmSync } from 'node:fs';
import { join } from 'node:path';
import { PNG } from 'pngjs';

const args = process.argv.slice(2).filter(arg => arg !== '--single');
const single = process.argv.includes('--single');
const url = args[0] ?? 'http://127.0.0.1:56967/';
const durationSec = Number(args[1] ?? 120);
const outDir = args[2] ?? 'C:\\Users\\noalm\\source\\repos\\DuneDemo\\logs\\captures\\wasm-frame';
if (existsSync(outDir)) rmSync(outDir, { recursive: true, force: true });
mkdirSync(outDir, { recursive: true });

const exe = 'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe';
// User directive: Chrome is ALWAYS visible (headed) so progress can be watched.
// Console channel ([frame]/[fbdump]/[fbpal]) is the capture source either way.
const browser = await chromium.launch({ executablePath: exe, headless: false, args: ['--no-sandbox', '--disable-background-timer-throttling', '--disable-renderer-backgrounding', '--disable-backgrounding-occluded-windows', '--disable-features=IntensiveWakeUpThrottling,CalculateNativeWinOcclusion'] });
const page = await browser.newPage();
page.on('pageerror', e => console.log('[pageerror]', String(e).slice(0, 200)));
const seen = new Map();
const framebufferSamples = new Map();
const paletteSamples = new Map();
const diagLines = [];
let latest = null;
let captureStarted = false;
page.on('console', m => {
  const text = m.text();
  if (text.startsWith('[BrowserPump]') || text.startsWith('[fbprof]') || text.startsWith('[DIAG]') || text.startsWith('[spacediag]')) { diagLines.push(text); return; }
  const mt = /^\[frame\] t=(\d+) ([A-Za-z0-9+/=]*)$/.exec(text);
  if (mt) {
    const sec = Number(mt[1]);
    const b64 = mt[2];
    if (!captureStarted) {
      captureStarted = true;
      writeFileSync(join(outDir, 'capture_started.json'), JSON.stringify({ t: sec, observedAt: Date.now() }));
    }
    if (single) latest = { sec, b64 };
    else if (b64 && !seen.has(sec)) seen.set(sec, b64);
    return;
  }

  const fb = /^\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)\/16 ([0-9a-fA-F]+)$/.exec(text);
  if (fb) {
    const sec = Number(fb[2]);
    const sample = framebufferSamples.get(sec) ?? { clock: Number(fb[1]), parts: new Map() };
    sample.parts.set(Number(fb[3]), fb[4]);
    framebufferSamples.set(sec, sample);
    return;
  }

  const pal = /^\[fbpal\] clock=(\d+) sec=(\d+) len=(\d+) ([0-9a-fA-F]+)$/.exec(text);
  if (pal && Number(pal[3]) === 768 && pal[4].length === 1536) {
    paletteSamples.set(Number(pal[2]), { clock: Number(pal[1]), data: Buffer.from(pal[4], 'hex') });
  }
});
await page.goto(url, { waitUntil: 'load', timeout: 60000 });
await page.waitForTimeout(durationSec * 1000);
writeFileSync(join(outDir, 'diag.log'), diagLines.join('\n') + '\n');
await browser.close();

const idx = [];
const frames = single ? (latest ? [latest] : []) :
  [...seen].map(([sec, b64]) => ({ sec, b64 })).sort((a, b) => a.sec - b.sec);
for (const { sec, b64 } of frames) {
  const raw = Buffer.from(b64, 'base64');
  if (raw.length !== 320 * 200 * 3) { console.log('skip t=' + sec + ' len=' + raw.length); continue; }
  const png = new PNG({ width: 320, height: 200 });
  for (let i = 0, o = 0; i < raw.length; i += 3, o += 4) {
    png.data[o] = raw[i]; png.data[o + 1] = raw[i + 1]; png.data[o + 2] = raw[i + 2]; png.data[o + 3] = 255;
  }
  const file = 't' + String(sec).padStart(4, '0') + '.png';
  writeFileSync(join(outDir, file), PNG.sync.write(png));
  idx.push(JSON.stringify({ t: sec, file }));
}
writeFileSync(join(outDir, 'index.jsonl'), idx.join('\n') + '\n');
console.log('frames written:', idx.length, '->', outDir);

const stateIndex = [];
for (const [sec, sample] of [...framebufferSamples].sort((a, b) => a[0] - b[0])) {
  const parts = [...sample.parts].sort((a, b) => a[0] - b[0]);
  if (parts.length !== 16 || parts.some(([part], i) => part !== i)) {
    console.log(`incomplete framebuffer at sec=${sec}: ${parts.length}/16 parts`);
    continue;
  }
  const framebuffer = Buffer.from(parts.map(([, hex]) => hex).join(''), 'hex');
  if (framebuffer.length !== 64000) {
    console.log(`invalid framebuffer at sec=${sec}: ${framebuffer.length} bytes`);
    continue;
  }
  const palette = paletteSamples.get(sec);
  const fbFile = `fb_${String(sec).padStart(4, '0')}.bin`;
  writeFileSync(join(outDir, fbFile), framebuffer);
  let paletteFile = null;
  if (palette) {
    paletteFile = `pal_${String(sec).padStart(4, '0')}.bin`;
    writeFileSync(join(outDir, paletteFile), palette.data);
  }
  stateIndex.push(JSON.stringify({
    sec,
    clock: sample.clock,
    framebuffer: fbFile,
    palette: paletteFile,
    paletteClock: palette?.clock ?? null,
  }));
}
writeFileSync(join(outDir, 'state_index.jsonl'), stateIndex.join('\n') + '\n');
console.log('complete framebuffer samples:', stateIndex.length);
console.log('palette samples captured:', paletteSamples.size);