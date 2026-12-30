// canvasgrab.mjs — pull the Avalonia canvas pixels out of the page directly
// (compositor-independent). Usage: node canvasgrab.mjs <url> [waitMs] [outPng]
import { chromium } from 'playwright-core';
import { writeFileSync } from 'node:fs';

const url = process.argv[2] ?? 'http://127.0.0.1:56967/';
const waitMs = Number(process.argv[3] ?? 15000);
const out = process.argv[4] ?? 'C:\\Users\\noalm\\source\\repos\\DuneDemo\\bldout\\canvasgrab.png';
const exe = 'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe';
const browser = await chromium.launch({ executablePath: exe, args: ['--no-sandbox', '--disable-background-timer-throttling', '--disable-renderer-backgrounding', '--disable-backgrounding-occluded-windows', '--disable-features=IntensiveWakeUpThrottling,CalculateNativeWinOcclusion', '--headless=new', '--disable-gpu'] });
const page = await browser.newPage();
page.on('pageerror', e => console.log('[pageerror]', String(e).slice(0, 200)));
await page.goto(url, { waitUntil: 'load', timeout: 60000 });
await page.waitForTimeout(waitMs);
const dataUrl = await page.evaluate(() => {
  const c = document.querySelector('canvas');
  if (!c) return null;
  return c.toDataURL('image/png');
});
if (!dataUrl) { console.log('NO CANVAS'); await browser.close(); process.exit(1); }
const b64 = dataUrl.split(',')[1];
writeFileSync(out, Buffer.from(b64, 'base64'));
console.log('saved', out, Buffer.from(b64, 'base64').length, 'bytes');
await browser.close();