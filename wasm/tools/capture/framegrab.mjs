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
const browser = await chromium.launch({ executablePath: exe, args: ['--no-sandbox', '--disable-background-timer-throttling', '--disable-renderer-backgrounding', '--disable-backgrounding-occluded-windows', '--disable-features=IntensiveWakeUpThrottling,CalculateNativeWinOcclusion', '--headless=new'] });
const page = await browser.newPage();
page.on('pageerror', e => console.log('[pageerror]', String(e).slice(0, 200)));
const seen = new Map();
let latest = null;
page.on('console', m => {
  const mt = /^\[frame\] t=(\d+) ([A-Za-z0-9+/=]*)$/.exec(m.text());
  if (!mt) return;
  const sec = Number(mt[1]);
  const b64 = mt[2];
  if (single) { latest = { sec, b64 }; return; }
  if (!b64 || seen.has(sec)) return;
  seen.set(sec, b64);
});
await page.goto(url, { waitUntil: 'load', timeout: 60000 });
await page.waitForTimeout(durationSec * 1000);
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