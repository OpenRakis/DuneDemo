// Capture harness for the Dune demo WASM repro.
// Usage: node capture.mjs <url> <outPng> [waitMs] [width] [height]
// Uses the locally cached Playwright chromium (no download).
import { chromium } from 'playwright-core';
import { existsSync } from 'node:fs';

const url = process.argv[2] ?? 'http://127.0.0.1:56967/';
const out = process.argv[3] ?? 'capture.png';
const waitMs = Number(process.argv[4] ?? 8000);
const width = Number(process.argv[5] ?? 1024);
const height = Number(process.argv[6] ?? 768);

const candidates = [
  process.env.CHROME_PATH,
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium_headless_shell-1223\\chrome-headless-shell-win64\\chrome-headless-shell.exe',
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium-1223\\chrome-win64\\chrome.exe',
].filter(Boolean);
const executablePath = candidates.find(p => existsSync(p));
if (!executablePath) {
  console.error('No chromium found. Set CHROME_PATH.');
  process.exit(2);
}

// User directive: Chrome is ALWAYS visible (headed).
const browser = await chromium.launch({ executablePath, headless: false, args: ['--no-sandbox'] });
const page = await browser.newPage({ viewport: { width, height } });
const errors = [];
page.on('console', m => { if (m.type() === 'error') errors.push(m.text()); });
page.on('pageerror', e => errors.push(String(e)));
try {
  await page.goto(url, { waitUntil: 'load', timeout: 60000 });
  await page.waitForTimeout(waitMs);
  await page.screenshot({ path: out });
  console.log(`saved ${out}`);
  if (errors.length) console.log('PAGE ERRORS:\n' + errors.slice(0, 10).join('\n'));
  else console.log('no page errors');
} finally {
  await browser.close();
}