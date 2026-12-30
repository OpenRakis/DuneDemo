// console_capture.mjs — attach to visible Chrome via CDP, record console lines
// matching a pattern to a file with wall-clock timestamps.
// Usage: node console_capture.mjs <debugPort> <durationSec> <outFile> [pattern]
import { chromium } from 'playwright-core';
import { writeFileSync, appendFileSync } from 'node:fs';

const debugPort = process.argv[2] ?? '9334';
const durationSec = Number(process.argv[3] ?? 900);
const outFile = process.argv[4] ?? 'logs\\captures\\repro_hi_console.txt';
const pattern = process.argv[5] ?? '\\[hi\\]';

const t0 = Date.now();
const browser = await chromium.connectOverCDP(`http://127.0.0.1:${debugPort}`);
const contexts = browser.contexts();
const page = contexts[0]?.pages()[0] ?? (await browser.newPage());
const re = new RegExp(pattern);
writeFileSync(outFile, '');
let n = 0;
page.on('console', m => {
  const t = m.text();
  if (!re.test(t)) return;
  n++;
  appendFileSync(outFile, `[+${((Date.now() - t0) / 1000).toFixed(1)}s] ${t}\n`);
});
page.on('pageerror', e => {
  appendFileSync(outFile, `[+${((Date.now() - t0) / 1000).toFixed(1)}s] [pageerror] ${e}\n`);
});
console.log('attached; capturing', durationSec, 's ->', outFile);
await new Promise(r => setTimeout(r, durationSec * 1000));
await browser.close();
console.log('captured', n, 'lines ->', outFile);