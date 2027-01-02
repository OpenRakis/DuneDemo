#!/usr/bin/env node
// wasm-mcp-server: minimal, dependency-free MCP stdio server for the DuneDemo
// WASM repro capture workflow. Wraps the repo's existing visible-Chrome probes
// (owner directive: NEVER headless) and the bldout\browserpub static server.
//
// Registered permanently at user scope via:
//   copilot mcp add wasm -- node <repo>\wasm\tools\mcp\wasm-mcp-server.mjs
//
// Protocol: MCP over stdio (newline-delimited JSON-RPC 2.0), protocolVersion 2025-03-26.
import { spawn } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const HERE = path.dirname(fileURLToPath(import.meta.url));
const REPO = path.resolve(HERE, '..', '..', '..');
const CAPTURE = path.join(REPO, 'wasm', 'tools', 'capture');
const DEFAULT_URL = 'http://127.0.0.1:5235';

const TOOL_DEFS = [
  {
    name: 'wasm_page_probe',
    description:
      'Run the WASM page telemetry/screenshot probe (visprobe.mjs, visible Chrome) against the served repro.',
    inputSchema: {
      type: 'object',
      properties: {
        url: { type: 'string', description: `Repro URL (default ${DEFAULT_URL})` },
        waitMs: { type: 'number', description: 'Settle time in ms before probing (default 30000)' },
      },
    },
  },
  {
    name: 'wasm_capture_frames',
    description:
      'Run framegrab.mjs against the served repro: launches visible Chrome, captures per-second fb_*.bin (DAC-index framebuffer) + pal_*.bin (768 B DAC) plus telemetry for offline comparison.',
    inputSchema: {
      type: 'object',
      properties: {
        url: { type: 'string', description: `Repro URL (default ${DEFAULT_URL})` },
        waitMs: { type: 'number', description: 'Total capture window in ms (default 60000)' },
      },
    },
  },
  {
    name: 'wasm_serve_status',
    description:
      'Report whether the bldout\\browserpub static server (servepub.py) is reachable on 127.0.0.1:5235.',
    inputSchema: { type: 'object', properties: {} },
  },
];

function runNode(script, args, timeoutMs) {
  return new Promise((resolve) => {
    const child = spawn(process.execPath, [path.join(CAPTURE, script), ...args], {
      cwd: REPO,
      stdio: ['ignore', 'pipe', 'pipe'],
    });
    let out = '';
    const CHUNK_LIMIT = 200_000;
    const timer = setTimeout(() => {
      child.kill();
      out += `\n[timeout after ${timeoutMs} ms — process killed]`;
    }, timeoutMs);
    child.stdout.on('data', (d) => { if (out.length < CHUNK_LIMIT) out += d; });
    child.stderr.on('data', (d) => { if (out.length < CHUNK_LIMIT) out += d; });
    child.on('close', (code) => {
      clearTimeout(timer);
      resolve({ code, output: out || `(no output, exit ${code})` });
    });
    child.on('error', (err) => {
      clearTimeout(timer);
      resolve({ code: -1, output: `spawn failed: ${err.message}` });
    });
  });
}

async function checkServe() {
  const ctrl = new AbortController();
  const timer = setTimeout(() => ctrl.abort(), 5000);
  try {
    const res = await fetch(DEFAULT_URL + '/', { signal: ctrl.signal });
    clearTimeout(timer);
    return { url: DEFAULT_URL, reachable: true, statusCode: res.status };
  } catch (err) {
    clearTimeout(timer);
    return { url: DEFAULT_URL, reachable: false, error: String(err.cause || err.message || err) };
  }
}

async function callTool(name, args = {}) {
  if (name === 'wasm_serve_status') {
    return checkServe();
  }
  if (name === 'wasm_page_probe' || name === 'wasm_capture_frames') {
    const script = name === 'wasm_page_probe' ? 'visprobe.mjs' : 'framegrab.mjs';
    const waitMs = Number(args.waitMs ?? (name === 'wasm_page_probe' ? 30000 : 60000));
    const url = String(args.url ?? DEFAULT_URL);
    const r = await runNode(script, [url, String(waitMs)], waitMs + 90_000);
    return { script, url, waitMs, exitCode: r.code, output: r.output };
  }
  throw new Error(`Unknown tool: ${name}`);
}

function reply(id, result) {
  process.stdout.write(JSON.stringify({ jsonrpc: '2.0', id, result }) + '\n');
}
function replyErr(id, code, message) {
  process.stdout.write(JSON.stringify({ jsonrpc: '2.0', id, error: { code, message } }) + '\n');
}

let inbuf = '';
process.stdin.on('data', (chunk) => {
  inbuf += chunk;
  let nl;
  while ((nl = inbuf.indexOf('\n')) >= 0) {
    const line = inbuf.slice(0, nl).trim();
    inbuf = inbuf.slice(nl + 1);
    if (!line) continue;
    let msg;
    try { msg = JSON.parse(line); } catch { continue; }
    handle(msg);
  }
});

async function handle(msg) {
  const { id, method, params } = msg;
  try {
    if (method === 'initialize') {
      reply(id, {
        protocolVersion: params?.protocolVersion === '2025-03-26' ? '2025-03-26' : '2024-11-05',
        capabilities: { tools: {} },
        serverInfo: { name: 'wasm-mcp-server', version: '1.0.0' },
      });
    } else if (method === 'tools/list') {
      reply(id, { tools: TOOL_DEFS });
    } else if (method === 'tools/call') {
      const name = params?.name;
      const result = await callTool(name, params?.arguments || {});
      reply(id, { content: [{ type: 'text', text: JSON.stringify(result, null, 1) }] });
    } else if (method === 'ping') {
      reply(id, {});
    } else if (id !== undefined && id !== null) {
      replyErr(id, -32601, `Method not found: ${method}`);
    }
    // Notifications (no id) are ignored except ping above.
  } catch (err) {
    if (id !== undefined && id !== null) replyErr(id, -32000, String(err?.message || err));
  }
}

// Drain pending async tool calls before exiting on stdin EOF.
const pending = new Set();
const _handle = handle;
handle = async (msg) => {
  const p = _handle(msg).finally(() => pending.delete(p));
  pending.add(p);
  await p;
};
process.stdin.on('end', async () => {
  await Promise.allSettled([...pending]);
  process.exit(0);
});