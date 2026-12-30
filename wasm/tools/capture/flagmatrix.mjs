// flagmatrix.mjs — try Chrome flag sets against the served page, report canvas pixel content.
// Usage: node flagmatrix.mjs <url> [waitMs]
import { chromium } from 'playwright-core';
import { existsSync, writeFileSync } from 'node:fs';

const url = process.argv[2] ?? 'http://127.0.0.1:56967/';
const waitMs = Number(process.argv[3] ?? 15000);
const fullChrome = 'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe';
const pwChrome = 'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium-1223\\chrome-win64\\chrome.exe';
const hshell = 'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium_headless_shell-1223\\chrome-headless-shell-win64\\chrome-headless-shell.exe';

const base = ['--no-sandbox', '--disable-background-timer-throttling', '--disable-renderer-backgrounding', '--disable-backgrounding-occluded-windows', '--disable-features=IntensiveWakeUpThrottling,CalculateNativeWinOcclusion'];
const sets = [
  ['headless=new', [fullChrome, ...base, '--headless=new']],
  ['headless=new+swiftshader', [fullChrome, ...base, '--headless=new', '--enable-unsafe-swiftshader']],
  ['headless=new+gl-swiftshader', [fullChrome, ...base, '--headless=new', '--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader']],
  ['headless=new+disable-gpu', [fullChrome, ...base, '--headless=new', '--disable-gpu']],
  ['old-headless(shell)', [hshell, ...base]],
  ['headed', [fullChrome, ...base]],
];

for (const [name, args] of sets) {
  const exe = args[0];
  if (!existsSync(exe)) { console.log(name, 'MISSING', exe); continue; }
  let browser;
  try {
    browser = await chromium.launch({ executablePath: exe, args: args.slice(1) });
    const page = await browser.newPage();
    page.on('pageerror', e => console.log(name, '[pageerror]', String(e).slice(0, 120)));
    await page.goto(url, { waitUntil: 'load', timeout: 60000 });
    await page.waitForTimeout(waitMs);
    const res = await page.evaluate(() => {
      const cs = Array.from(document.querySelectorAll('canvas'));
      const out = [];
      for (const c of cs) {
        let nz = -1;
        try {
          const url2 = c.toDataURL ? c.toDataURL('image/png') : null;
          // read pixels via a 2d probe canvas draw
          const p = document.createElement('canvas'); p.width = c.width; p.height = c.height;
          const ctx = p.getContext('2d');
          ctx.drawImage(c, 0, 0);
          const d = ctx.getImageData(0, 0, c.width, c.height).data;
          nz = 0; for (let i = 0; i < d.length; i += 4) if (d[i] | d[i + 1] | d[i + 2]) nz++;
        } catch (e) { nz = -2; }
        out.push({ w: c.width, h: c.height, nz });
      }
      return out;
    });
    const shot = 'C:\\Users\\noalm\\source\\repos\\DuneDemo\\bldout\\flag_' + name.replace(/[^a-z0-9]+/gi, '_') + '.png';
    await page.screenshot({ path: shot });
    console.log(name, JSON.stringify(res), shot);
  } catch (e) {
    console.log(name, 'LAUNCH FAIL', String(e).slice(0, 160));
  } finally {
    if (browser) await browser.close().catch(() => {});
  }
}