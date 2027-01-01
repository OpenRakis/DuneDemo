// Probe: open the app, log all console messages + final body text.
// Usage: node probe.mjs <url> [waitMs]
import { chromium } from 'playwright-core';
import { existsSync } from 'node:fs';

const url = process.argv[2] ?? 'http://127.0.0.1:5235/';
const waitMs = Number(process.argv[3] ?? 15000);
const candidates = [
  process.env.CHROME_PATH,
  // Full Chrome first: chrome-headless-shell treats the page as hidden/occluded
  // and stops rAF entirely (DispatcherTimer dead -> engine "frozen" at tick=1).
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium-1223\\chrome-win64\\chrome.exe',
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium_headless_shell-1223\\chrome-headless-shell-win64\\chrome-headless-shell.exe',
].filter(Boolean);
const executablePath = candidates.find(p => existsSync(p));
// User directive: Chrome is ALWAYS visible (headed).
const browser = await chromium.launch({ executablePath, headless: false, args: ['--no-sandbox', '--disable-background-timer-throttling', '--disable-renderer-backgrounding', '--disable-backgrounding-occluded-windows', '--disable-features=IntensiveWakeUpThrottling,CalculateNativeWinOcclusion'] });
const page = await browser.newPage();
page.on('crash', () => console.log('[pagecrash] renderer crashed'));
const cap = t => (t.length > 400 && t.includes('telem')) ? t : t.slice(0, 300);
page.on('console', m => console.log('[console]', m.type(), cap(m.text())));
page.on('pageerror', e => console.log('[pageerror]', String(e).slice(0, 300)));
page.on('requestfailed', r => console.log('[reqfail]', r.url(), r.failure()?.errorText));
page.on('response', r => { if (!r.url().includes('_framework') && !r.url().endsWith('.js') && !r.url().endsWith('.css')) console.log('[resp]', r.status(), r.url()); });
await page.goto(url, { waitUntil: 'load', timeout: 60000 });
await page.waitForTimeout(waitMs);
// Quantify page timer health: count setInterval(8ms) fires over 3 s.
const timerRate = await page.evaluate(() => new Promise(res => {
  let n = 0; const t0 = performance.now();
  const id = setInterval(() => { n++; }, 8);
  setTimeout(() => { clearInterval(id); res({ fires: n, ms: Math.round(performance.now() - t0), visibility: document.visibilityState }); }, 3000);
}));
console.log('--- TIMER RATE ---', JSON.stringify(timerRate));
const text = await page.evaluate(() => document.body.innerText.slice(0, 2000));
console.log('--- BODY TEXT ---\n' + text);
await browser.close();