// timerprobe.mjs — sanity-check timer throttling in a Chrome launched with
// the exact wasmsnap flags. Loads a data: page whose script counts setTimeout
// firings per second and logs every 5 s.
//
// Usage: node timerprobe.mjs [url] [durationSec]
import { spawn } from 'node:child_process';
import { existsSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const url = process.argv[2] ?? 'http://127.0.0.1:5235/';
const durationSec = Number(process.argv[3] ?? 60);
const port = '9399';

const chromePath = 'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe';
if (!existsSync(chromePath)) { console.error('no chrome'); process.exit(2); }
const userData = join(tmpdir(), 'timerprobe-' + process.pid);
const chrome = spawn(chromePath, [
  '--remote-debugging-port=' + port,
  '--no-sandbox',
  '--autoplay-policy=no-user-gesture-required',
  '--user-data-dir=' + userData,
  '--window-size=640,400',
  '--disable-background-timer-throttling',
  '--disable-backgrounding-occluded-windows',
  '--disable-renderer-backgrounding',
  '--disable-features=CalculateNativeWinOcclusion',
  'about:blank',
], { stdio: ['ignore', 'ignore', 'ignore'] });

const sleep = ms => new Promise(r => setTimeout(r, ms));
let target = null;
for (let i = 0; i < 60 && !target; i++) {
  await sleep(500);
  try {
    const list = await (await fetch(`http://127.0.0.1:${port}/json/list`)).json();
    target = list.find(t => t.type === 'page');
  } catch { /* not up yet */ }
}
if (!target) { console.error('no devtools'); chrome.kill(); process.exit(2); }

const ws = new WebSocket(target.webSocketDebuggerUrl);
await new Promise((res, rej) => { ws.onopen = res; ws.onerror = () => rej(new Error('ws')); });
let nextId = 1;
const pending = new Map();
ws.onmessage = ev => {
  const msg = JSON.parse(ev.data);
  if (msg.id !== undefined) {
    const p = pending.get(msg.id);
    if (p) { pending.delete(msg.id); msg.error ? p.rej(new Error(JSON.stringify(msg.error))) : p.res(msg.result); }
  } else if (msg.method === 'Runtime.consoleAPICalled') {
    console.log('[page]', (msg.params.args ?? []).map(a => a.value ?? a.description ?? '').join(' ').slice(0, 300));
  }
};
const send = (method, params = {}, timeoutMs = 20000) => new Promise((res, rej) => {
  const id = nextId++;
  pending.set(id, { res, rej });
  ws.send(JSON.stringify({ id, method, params }));
  setTimeout(() => { if (pending.delete(id)) rej(new Error('CDP timeout: ' + method)); }, timeoutMs);
});
await send('Runtime.enable');
await send('Page.enable');
await send('Page.navigate', { url });
await sleep(3000);
// Install the probe inside the page.
await send('Runtime.evaluate', { expression: `
  window.__probeCount = 0;
  window.__mcCount = 0;
  setInterval(() => { window.__probeCount++; }, 8);
  // MessageChannel postMessage loop: NOT subject to Chrome timer throttling.
  // If mc/sec stays high while setTimeout/sec collapses, Chrome is throttling;
  // if both collapse, the main thread is genuinely saturated by page work.
  const mc = new MessageChannel();
  mc.port1.onmessage = () => { window.__mcCount++; };
  const pump = () => mc.port2.postMessage(0);
  pump();
  setInterval(() => {
    console.log('probe: setTimeout/sec=' + (window.__probeCount/5).toFixed(1) + ' mc/sec=' + (window.__mcCount/5).toFixed(0) + ' vis=' + document.visibilityState + ' hasFocus=' + document.hasFocus());
    window.__probeCount = 0; window.__mcCount = 0;
  }, 5000);
` });
const t0 = Date.now();
while (Date.now() - t0 < durationSec * 1000) {
  await sleep(5000);
}
ws.close();
chrome.kill();
process.exit(0);