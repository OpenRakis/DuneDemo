// dossnap.mjs — ground-truth timeline capture from the Spice86 MCP oracle.
//
// Connects to the Spice86 MCP server (spice86-mcp-debug skill protocol),
// handshakes on ONE keep-alive connection (node:http Agent with maxSockets=1
// guarantees every POST reuses the same socket), then calls the `screenshot`
// tool on a fixed cadence and saves timestamped PNGs plus an index.
//
// Usage: node dossnap.mjs [mcpBase] [intervalSec] [durationSec] [outDir]
//   mcpBase      default http://localhost:3777
//   intervalSec  default 3
//   durationSec  default 400
//   outDir       default logs/captures/dos

import { request } from 'node:http';
import { writeFileSync, mkdirSync, appendFileSync } from 'node:fs';
import { join, resolve } from 'node:path';

const mcpBase = process.argv[2] ?? 'http://localhost:3777';
const intervalSec = Number(process.argv[3] ?? 3);
const durationSec = Number(process.argv[4] ?? 400);
const outDir = resolve(process.argv[5] ?? 'logs/captures/dos');
mkdirSync(outDir, { recursive: true });

const agent = new (await import('node:http')).Agent({ keepAlive: true, maxSockets: 1, keepAliveMsecs: 60000 });

function post(body) {
  return new Promise((res, rej) => {
    const payload = typeof body === 'string' ? body : JSON.stringify(body);
    const req = request(mcpBase + '/mcp', {
      method: 'POST',
      agent,
      headers: {
        'Content-Type': 'application/json',
        Accept: 'application/json, text/event-stream',
        'Content-Length': Buffer.byteLength(payload),
      },
    }, resp => {
      let text = '';
      resp.setEncoding('utf8');
      resp.on('data', c => (text += c));
      resp.on('end', () => {
        // Strip SSE framing: keep only `data:` lines, parse first JSON object.
        const lines = text.split(/\r?\n/).filter(l => l.startsWith('data:'));
        const json = lines.length ? lines.map(l => l.replace(/^data:\s*/, '')).join('') : text;
        try { res(JSON.parse(json)); } catch (e) { rej(new Error(`bad response (${resp.statusCode}): ${text.slice(0, 300)}`)); }
      });
    });
    req.on('error', rej);
    req.end(payload);
  });
}

let nextId = 1;
async function call(name, args = {}) {
  const r = await post({ jsonrpc: '2.0', id: nextId++, method: 'tools/call', params: { name, arguments: args } });
  if (r.error) throw new Error(`MCP ${name}: ${JSON.stringify(r.error)}`);
  return r.result;
}

// Handshake on this single keep-alive connection. Some Spice86 MCP builds
// 500 on `initialize` yet serve tools/call fine on the same connection;
// tolerate that (the skill's handshake requirement applies to builds that
// enforce it).
try {
  await post({ jsonrpc: '2.0', id: 0, method: 'initialize', params: { protocolVersion: '2025-03-26', clientInfo: { name: 'dossnap', version: '1.0' } } });
  await post({ jsonrpc: '2.0', method: 'notifications/initialized' });
} catch { /* initialize rejected — proceed straight to tools/call */ }

const indexPath = join(outDir, 'index.jsonl');
writeFileSync(indexPath, '');
const t0 = Date.now();
const deadline = t0 + durationSec * 1000;
let n = 0;
let fails = 0;
while (Date.now() < deadline) {
  const t = Math.round((Date.now() - t0) / 1000);
  try {
    const r = await call('screenshot');
    const b64 = r.content?.find(c => c.type === 'image' || c.mimeType === 'image/png')?.data
      ?? r.structuredContent?.data ?? r.structuredContent?.imageBase64;
    if (!b64) throw new Error('no image in response: ' + JSON.stringify(r).slice(0, 200));
    const file = `t${String(t).padStart(4, '0')}.png`;
    writeFileSync(join(outDir, file), Buffer.from(b64, 'base64'));
    appendFileSync(indexPath, JSON.stringify({ t, file }) + '\n');
    console.log(`[dos t=${t}s] ${file}`);
    fails = 0;
  } catch (e) {
    fails++;
    console.log(`[dos t=${t}s] FAIL (${fails}): ${e.message}`);
    if (fails > 10) { console.log('too many failures, aborting'); break; }
  }
  const next = t0 + (n + 1) * intervalSec * 1000;
  n++;
  const wait = next - Date.now();
  if (wait > 0) await new Promise(r => setTimeout(r, wait));
}
console.log(`done: ${n} attempts -> ${outDir}`);
agent.destroy();
process.exit(0);