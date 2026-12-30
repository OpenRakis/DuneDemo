// probe_dom.mjs — open the demo in a VISIBLE Chrome and report what DOM the
// page actually builds (canvas? iframes? what draws the pixels?).
import { spawn } from 'node:child_process';
import { existsSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const url = process.argv[2] ?? 'http://127.0.0.1:5235/';
const port = process.argv[3] ?? '9335';
const waitSec = Number(process.argv[4] ?? 20);
const candidates = [
  process.env.CHROME_PATH,
  'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
].filter(Boolean);
const chromePath = candidates.find(p => existsSync(p));
const userData = join(tmpdir(), 'probedom-' + process.pid);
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
if (!target) { console.error('no page target'); chrome.kill(); process.exit(2); }

const ws = new WebSocket(target.webSocketDebuggerUrl);
await new Promise((res, rej) => { ws.onopen = res; ws.onerror = () => rej(new Error('ws')); });
let nextId = 1;
const pending = new Map();
ws.onmessage = ev => {
  const msg = JSON.parse(ev.data);
  if (msg.id !== undefined) {
    const p = pending.get(msg.id);
    if (p) { pending.delete(msg.id); msg.error ? p.rej(new Error(JSON.stringify(msg.error))) : p.res(msg.result); }
  }
};
const send = (method, params = {}) => new Promise((res, rej) => {
  const id = nextId++;
  pending.set(id, { res, rej });
  ws.send(JSON.stringify({ id, method, params }));
  setTimeout(() => { if (pending.delete(id)) rej(new Error('timeout ' + method)); }, 20000);
});
await send('Page.enable');
await send('Runtime.enable');
await send('Page.navigate', { url });
await sleep(waitSec * 1000);

const expr = `(() => {
  const r = { canvases: [], iframes: document.querySelectorAll('iframe').length,
    bodyChildren: [...document.body.children].map(e => e.tagName + (e.id ? '#' + e.id : '') + (e.className && typeof e.className === 'string' ? '.' + e.className.split(' ')[0] : '')),
    globals: Object.keys(window).filter(k => /dune|frame|__fl|vga|video/i.test(k)),
    dotnet: typeof window.dotnet,
  };
  for (const c of document.querySelectorAll('canvas')) {
    r.canvases.push({ w: c.width, h: c.height, cw: c.clientWidth, ch: c.clientHeight, parent: c.parentElement?.tagName, id: c.id, cls: String(c.className) });
  }
  return JSON.stringify(r);
})()`;
const res = await send('Runtime.evaluate', { expression: expr, returnByValue: true });
console.log(res?.result?.value ?? JSON.stringify(res));
ws.close();
chrome.kill();
try { rmSync(userData, { recursive: true, force: true, maxRetries: 3, retryDelay: 500 }); } catch {}
process.exit(0);