// domcheck.mjs — DOM-level diagnosis of the served WASM demo page.
// Usage: node domcheck.mjs [url] [waitMs]
import { chromium } from 'playwright-core';
import { existsSync } from 'node:fs';

const url = process.argv[2] ?? 'http://127.0.0.1:56967/';
const waitMs = Number(process.argv[3] ?? 20000);
const candidates = [
  process.env.CHROME_PATH,
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium-1223\\chrome-win64\\chrome.exe',
  'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
].filter(Boolean);
const executablePath = candidates.find(p => existsSync(p));
console.log('chrome:', executablePath);
const browser = await chromium.launch({ executablePath, args: ['--no-sandbox', '--disable-background-timer-throttling', '--disable-renderer-backgrounding', '--disable-backgrounding-occluded-windows', '--disable-features=IntensiveWakeUpThrottling,CalculateNativeWinOcclusion', '--headless=new'] });
const page = await browser.newPage();
page.on('console', m => { const t = m.text(); if (!t.includes('telem') && !t.includes('tick=')) console.log('[console]', m.type(), t.slice(0, 200)); });
page.on('pageerror', e => console.log('[pageerror]', String(e).slice(0, 300)));
await page.goto(url, { waitUntil: 'load', timeout: 60000 });
await page.waitForTimeout(waitMs);
const info = await page.evaluate(() => {
  const cs = Array.from(document.querySelectorAll('canvas'));
  const out = { canvases: cs.length, bodyChildren: document.body.innerHTML.length, detail: [] };
  for (const c of cs) {
    const rec = { w: c.width, h: c.height, cw: c.clientWidth, ch: c.clientHeight, ctx: null, sample: null };
    try {
      const ctx = c.getContext('2d');
      rec.ctx = ctx ? '2d' : (c.getContext('webgl') ? 'webgl?' : 'none');
      if (ctx) {
        const d = ctx.getImageData(0, 0, Math.min(c.width, 64), Math.min(c.height, 64)).data;
        let nz = 0; for (let i = 0; i < d.length; i += 4) if (d[i] || d[i + 1] || d[i + 2]) nz++;
        rec.sample = `nonzero=${nz}/${d.length / 4}`;
      }
    } catch (e) { rec.sample = 'ERR ' + e; }
    out.detail.push(rec);
  }
  return out;
});
console.log(JSON.stringify(info, null, 1));
await page.screenshot({ path: process.env.DOMCHECK_SHOT ?? 'C:\\Users\\noalm\\source\\repos\\DuneDemo\\bldout\\domcheck.png' });
await browser.close();