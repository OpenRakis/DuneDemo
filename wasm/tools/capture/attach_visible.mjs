// attach_visible.mjs — attach to visible Chrome, collect [frame] exports, write PNG timeline.
// Usage: node attach_visible.mjs <debugPort> <durationSec> [outDir]
import { chromium } from 'playwright-core';
import { existsSync, mkdirSync, writeFileSync, rmSync } from 'node:fs';
import { join } from 'node:path';
import { PNG } from 'pngjs';

const debugPort = process.argv[2] ?? '9334';
const durationSec = Number(process.argv[3] ?? 120);
const outDir = process.argv[4] ?? 'C:\\Users\\noalm\\source\\repos\\DuneDemo\\logs\\captures\\wasm-visible';
if (existsSync(outDir)) rmSync(outDir, { recursive: true, force: true });
mkdirSync(outDir, { recursive: true });

const browser = await chromium.connectOverCDP(`http://127.0.0.1:${debugPort}`);
const contexts = browser.contexts();
const page = contexts[0]?.pages()[0] || await browser.newPage();
const seen = new Map();
page.on('console', m => {
  const mt = /^\[frame\] t=(\d+) ([A-Za-z0-9+/=]*)$/.exec(m.text());
  if (!mt) return;
  const sec = Number(mt[1]);
  const b64 = mt[2];
  if (!b64 || seen.has(sec)) return;
  seen.set(sec, b64);
});

await new Promise(r => setTimeout(r, durationSec * 1000));
await browser.close();

const idx = [];
for (const sec of [...seen.keys()].sort((a, b) => a - b)) {
  const raw = Buffer.from(seen.get(sec), 'base64');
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