// console_all.mjs — launch a VISIBLE Chrome, open the served WASM repro, and record
// EVERY console line (all channels) with wall-clock timestamps. Used to locate
// deterministic engine hangs (e.g. the t≈101 s freeze) by inspecting the last
// probe emitted before the pump thread stalls.
// Usage: node console_all.mjs [url] [durationSec] [outFile]
import { chromium } from 'playwright-core';
import { writeFileSync } from 'node:fs';

const args = process.argv.slice(2);
const url = args[0] ?? 'http://localhost:5235/';
const durationSec = Number(args[1] ?? 120);
const outFile = args[2] ?? 'C:\\Users\\noalm\\source\\repos\\DuneDemo\\logs\\captures\\console_all.jsonl';

const exe = 'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe';
const browser = await chromium.launch({ executablePath: exe, headless: false, args: ['--no-sandbox', '--disable-background-timer-throttling', '--disable-renderer-backgrounding', '--disable-backgrounding-occluded-windows', '--disable-features=IntensiveWakeUpThrottling,CalculateNativeWinOcclusion'] });
const page = await browser.newPage();
const t0 = Date.now();
const lines = [];
const record = (type, text) => { lines.push(JSON.stringify({ wall: Date.now() - t0, type, text: String(text).slice(0, 4000) })); };
page.on('console', m => record(m.type(), m.text()));
page.on('pageerror', e => record('pageerror', e));
await page.goto(url, { waitUntil: 'load', timeout: 60000 });
await page.waitForTimeout(durationSec * 1000);
writeFileSync(outFile, lines.join('\n') + '\n', 'utf8');
console.log('captured', lines.length, 'console lines ->', outFile);
await browser.close();