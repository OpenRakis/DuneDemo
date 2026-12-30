// fullframe.mjs — capture FULL (untruncated) [frame] RGB24 base64 lines from visible Chrome.
// Usage: node fullframe.mjs <debugPort> <durationSec> <outFile>
import { chromium } from 'playwright-core';
import { writeFileSync } from 'node:fs';

const debugPort = process.argv[2] ?? '9334';
const durationSec = Number(process.argv[3] ?? 20);
const outFile = process.argv[4] ?? 'fullframes.txt';

const browser = await chromium.connectOverCDP(`http://127.0.0.1:${debugPort}`);
const contexts = browser.contexts();
const page = contexts[0]?.pages()[0];
if (!page) { console.log('no page'); process.exit(1); }

const frames = [];
let lastB64 = null;
page.on('console', m => {
  const t = m.text();
  if (t.startsWith('[frame] ')) {
    if (t === lastB64) return; // dedupe consecutive identical frames
    lastB64 = t;
    const sp = t.indexOf(' ');
    const sp2 = t.indexOf(' ', sp + 1);
    frames.push({ t: t.slice(sp + 1, sp2), b64: t.slice(sp2 + 1) });
  }
});
page.on('pageerror', e => console.log('[pageerror]', String(e).slice(0, 300)));

await new Promise(r => setTimeout(r, durationSec * 1000));
await browser.close();

writeFileSync(outFile, frames.map(f => `${f.t}\t${f.b64}`).join('\n') + '\n');
console.log('full frames:', frames.length, '->', outFile);
if (frames.length) {
  const lens = new Set(frames.map(f => f.b64.length));
  console.log('b64 lengths:', [...lens].join(','));
}