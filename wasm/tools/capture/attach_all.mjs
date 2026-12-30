// attach_all.mjs — attach to visible Chrome via CDP, log ALL console/pageerror messages for N seconds.
// Usage: node attach_all.mjs <debugPort> <durationSec> [outFile]
import { chromium } from 'playwright-core';
import { writeFileSync } from 'node:fs';

const debugPort = process.argv[2] ?? '9334';
const durationSec = Number(process.argv[3] ?? 30);
const outFile = process.argv[4] ?? 'C:\\Users\\noalm\\source\\repos\\DuneDemo\\logs\\captures\\console_all.txt';

const browser = await chromium.connectOverCDP(`http://127.0.0.1:${debugPort}`);
const contexts = browser.contexts();
const page = contexts[0]?.pages()[0];
if (!page) { console.log('no page'); process.exit(1); }

const lines = [];
page.on('console', m => lines.push(`[console.${m.type()}] ${m.text().slice(0, 4000)}`));
page.on('pageerror', e => lines.push(`[pageerror] ${String(e).slice(0, 4000)}`));
page.on('crash', () => lines.push('[crash] page crashed'));

await new Promise(r => setTimeout(r, durationSec * 1000));
await browser.close();

writeFileSync(outFile, lines.join('\n') + '\n');
console.log('messages:', lines.length, '->', outFile);