// _tmp_cdp_stack.mjs — attach CDP to the hung WASM page and grab the JS stack.
// Usage: node _tmp_cdp_stack.mjs [url] [warmMs] [samples]
import { chromium } from 'playwright-core';
import { existsSync, writeFileSync } from 'node:fs';

const url = process.argv[2] ?? 'http://127.0.0.1:5235/';
const warmMs = Number(process.argv[3] ?? 95000);
const candidates = [
  process.env.CHROME_PATH,
  'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
  'C:\\Users\\noalm\\AppData\\Local\\ms-playwright\\chromium-1223\\chrome-win64\\chrome.exe',
].filter(Boolean);
const executablePath = candidates.find(p => existsSync(p));
const ctx = await chromium.launchPersistentContext('', { executablePath, headless: false, args: ['--no-sandbox'] });
const page = ctx.pages()[0] ?? await ctx.newPage();
page.on('console', m => { const t = m.text(); if (t.includes('bread') || t.includes('tick=')) console.log(t.slice(0, 300)); });
await page.goto(url, { waitUntil: 'load', timeout: 60000 });
await page.waitForTimeout(warmMs);

const cdp = await ctx.newCDPSession(page);
await cdp.send('Debugger.enable');
await cdp.send('Profiler.enable');
await cdp.send('Profiler.start');

// Try Debugger.pause first: gives an exact stack of the hung thread.
try {
  await cdp.send('Debugger.pause');
  await new Promise(r => setTimeout(r, 3000));
  const paused = await new Promise(resolve => {
    cdp.once('Debugger.paused', async (e) => {
      const frames = e.callFrames.slice(0, 25).map(f => `${f.functionName || '(anon)'} @${f.url.split('/').pop()}:${f.location.lineNumber}:${f.location.columnNumber}`);
      resolve(frames.join('\n'));
    });
    setTimeout(() => resolve('(no paused event)'), 8000);
  });
  writeFileSync('C:\\Users\\noalm\\source\\repos\\DuneDemo\\bldout\\cdp_stack.txt', String(paused), 'utf8');
  console.log('=== Debugger.paused stack ===');
  console.log(paused);
  await cdp.send('Debugger.resume');
} catch (e) { console.log('pause failed:', String(e).slice(0, 200)); }

await new Promise(r => setTimeout(r, 15000));
const { profile } = await cdp.send('Profiler.stop');
// Aggregate self time per node
const byId = new Map(profile.nodes.map(n => [n.id, n]));
const self = new Map();
const total = profile.timeDeltas.length;
for (let i = 0; i < profile.samples.length; i++) {
  const n = byId.get(profile.samples[i]);
  if (!n) continue;
  const cf = n.callFrame;
  const name = `${cf.functionName || '(anon)'} ${cf.url.split('/').pop() || ''}:${cf.lineNumber}`;
  self.set(name, (self.get(name) || 0) + 1);
}
const top = [...self.entries()].sort((a, b) => b[1] - a[1]).slice(0, 20);
console.log(`=== Profiler samples: ${profile.samples.length} ===`);
for (const [name, n] of top) console.log(`${n}\t${name}`);
writeFileSync('C:\\Users\\noalm\\source\\repos\\DuneDemo\\bldout\\cdp_profile.txt', top.map(([k, v]) => `${v}\t${k}`).join('\n'), 'utf8');
await ctx.close();