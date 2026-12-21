// Probe: open the app, log all console messages + final body text.
// Usage: node probe.mjs <url> [waitMs]
import { chromium } from 'playwright-core';
import { existsSync } from 'node:fs';

const url = process.argv[2] ?? 'http://127.0.0.1:5235/';
const waitMs = Number(process.argv[3] ?? 15000);
const candidates = [
  process.env.CHROME_PATH,
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium_headless_shell-1223\\chrome-headless-shell-win64\\chrome-headless-shell.exe',
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium-1223\\chrome-win64\\chrome.exe',
].filter(Boolean);
const executablePath = candidates.find(p => existsSync(p));
const browser = await chromium.launch({ executablePath, args: ['--no-sandbox'] });
const page = await browser.newPage();
page.on('console', m => console.log('[console]', m.type(), m.text().slice(0, 300)));
page.on('pageerror', e => console.log('[pageerror]', String(e).slice(0, 300)));
page.on('requestfailed', r => console.log('[reqfail]', r.url(), r.failure()?.errorText));
page.on('response', r => { if (!r.url().includes('_framework') && !r.url().endsWith('.js') && !r.url().endsWith('.css')) console.log('[resp]', r.status(), r.url()); });
await page.goto(url, { waitUntil: 'load', timeout: 60000 });
await page.waitForTimeout(waitMs);
const text = await page.evaluate(() => document.body.innerText.slice(0, 2000));
console.log('--- BODY TEXT ---\n' + text);
await browser.close();