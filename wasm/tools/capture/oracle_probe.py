"""Probe the live oracle: CPU state + memory histograms.

usage: python oracle_probe.py [mcpPort]
Pauses the emulator, reads CPU state, histograms A000 FB and the current
DS/ES video-scratch windows, resumes.
"""
import collections
import json
import sys
import time
import http.client

port = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
nsamples = int(sys.argv[2]) if len(sys.argv) > 2 else 1
interval = float(sys.argv[3]) if len(sys.argv) > 3 else 10.0

conn = http.client.HTTPConnection('127.0.0.1', port, timeout=30)


def rpc(method, params):
    body = json.dumps({'jsonrpc': '2.0', 'id': 1, 'method': method,
                       'params': params})
    conn.request('POST', '/mcp', body, {
        'Content-Type': 'application/json',
        'Accept': 'application/json, text/event-stream'})
    r = conn.getresponse()
    text = r.read().decode('utf-8', errors='replace')
    if r.status != 200:
        return {'error': f'{r.status} {text[:200]}'}
    for line in text.splitlines():
        if line.startswith('data:'):
            return json.loads(line[5:].strip())
    return json.loads(text)


def call(name, args=None):
    r = rpc('tools/call', {'name': name, 'arguments': args or {}})
    if 'error' in r:
        raise SystemExit(f'MCP error: {r["error"]}')
    res = r.get('result', {})
    return res.get('structuredContent', res)


def hist(hexstr):
    c = collections.Counter()
    for i in range(0, len(hexstr), 2):
        c[hexstr[i:i + 2]] += 1
    return c.most_common(8)


rpc('initialize', {'protocolVersion': '2025-03-26',
                   'clientInfo': {'name': 'cli', 'version': '1.0'}})
rpc('notifications/initialized', {})

call('pause_emulator')
for i in range(nsamples):
    st = call('read_cpu_state')
    print(f'--- sample {i} cpu:', json.dumps(st)[:600])
    fb = call('read_memory', {'segment': 0xA000, 'offset': 0,
                              'length': 64000})
    fbhex = fb.get('Data', '') if isinstance(fb, dict) else ''
    print(f'fb hist: {hist(fbhex)}')
    if i < nsamples - 1:
        time.sleep(interval)