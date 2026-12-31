// visprobe.mjs — VISIBLE Chrome console probe for the served WASM repro.
// Usage: node visprobe.mjs [url] [waitMs]
// Keeps the 'telem'/'tick=' console lines (they are the scene-system telemetry)
// and drops everything else except errors/pageerrors.
import { chromium } from 'playwright-core';
import { existsSync, writeFileSync } from 'node:fs';

const url = process.argv[2] ?? 'http://127.0.0.1:5235/';
const waitMs = Number(process.argv[3] ?? 60000);
const candidates = [
  process.env.CHROME_PATH,
  'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium-1223\\chrome-win64\\chrome.exe',
].filter(Boolean);
const executablePath = candidates.find(p => existsSync(p));
console.log('chrome:', executablePath);
const browser = await chromium.launchPersistentContext('', { executablePath, headless: false, args: ['--no-sandbox'] });
const page = browser.pages()[0] ?? await browser.newPage();
const lines = [];
page.on('console', m => {
  const t = m.text();
  if (t.includes('telem') || t.includes('tick=') || m.type() === 'error') { lines.push(t.slice(0, 1600)); console.log(t.slice(0, 1600)); }
});
page.on('pageerror', e => { console.log('[pageerror]', String(e).slice(0, 400)); lines.push('PAGEERROR ' + String(e).slice(0, 400)); });
await page.goto(url, { waitUntil: 'load', timeout: 60000 });
await page.waitForTimeout(waitMs);
writeFileSync('C:\\Users\\noalm\\source\\repos\\DuneDemo\\bldout\\visprobe_console.txt', lines.join('\n'), 'utf8');
try {
  await page.screenshot({ path: 'C:\\Users\\noalm\\source\\repos\\DuneDemo\\bldout\\visprobe.png', timeout: 180000 });
} catch (e) {
  console.log('[screenshot failed]', String(e).slice(0, 200));
  try {
    const dataUrl = await page.evaluate(() => {
      const c = document.querySelector('canvas');
      return c && c.toDataURL ? c.toDataURL('image/png') : null;
    });
    if (dataUrl && dataUrl.startsWith('data:image/png')) {
      writeFileSync('C:\\Users\\noalm\\source\\repos\\DuneDemo\\bldout\\visprobe.png', Buffer.from(dataUrl.split(',')[1], 'base64'));
      console.log('[canvas fallback screenshot saved]');
    } else {
      console.log('[canvas fallback: no canvas/dataURL]');
    }
  } catch (e2) { console.log('[canvas fallback failed]', String(e2).slice(0, 200)); }
}
await browser.close();
console.log('done; console lines:', lines.length);