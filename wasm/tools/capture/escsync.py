"""Synchronized dual-timeline capture.

Launches the repro in visible Chrome (wasmsnap.mjs, ESC_ON_BOOT=1 -> the repro
sends itself an Escape as its demo starts). As soon as the repro's first
[fbdump] sec=0/1 line lands on disk, we Esc-reset the ORACLE too, so both demo
loops start at the same wall-clock moment. Then sample the oracle's A000 FB
every second for the capture duration.

usage: python escsync.py <durationSec> <outPrefix>
  outPrefix: e.g. logs\captures\escsync  -> writes <prefix>_oracle.jsonl and
  uses logs\captures\escsync_repro\fbdump.jsonl for the repro side.
"""
import json
import os
import re
import subprocess
import sys
import time
import urllib.request
from collections import Counter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = r'C:\Users\noalm\source\repos\DuneDemo'
PORT = 3778
CDP = 9336

duration = float(sys.argv[1]) if len(sys.argv) > 1 else 400
prefix = sys.argv[2] if len(sys.argv) > 2 else os.path.join(REPO, r'logs\captures\escsync')
reproDir = prefix + '_repro'
os.makedirs(os.path.dirname(prefix) or '.', exist_ok=True)


def mcp(body, timeout=30):
    req = urllib.request.Request(
        f'http://127.0.0.1:{PORT}/mcp',
        data=json.dumps(body).encode(),
        headers={'Content-Type': 'application/json',
                 'Accept': 'application/json, text/event-stream'})
    last = None
    for _ in range(6):
        try:
            with urllib.request.urlopen(req, timeout=timeout) as r:
                text = r.read().decode('utf-8', 'replace')
            for line in text.splitlines():
                if line.startswith('data:'):
                    return json.loads(line[5:].strip())
            return json.loads(text)
        except urllib.error.HTTPError as e:
            last = e
            time.sleep(0.4)
    raise last


# 1. launch the repro capture (visible chrome; self-Escs on boot)
env = dict(os.environ, ESC_ON_BOOT='1')
snap = subprocess.Popen(
    ['node', os.path.join(HERE, 'wasmsnap.mjs'),
     'http://127.0.0.1:5235/', '1', str(int(duration) + 30), reproDir, str(CDP)],
    cwd=REPO, env=env,
    stdout=open(prefix + '_snap.log', 'w'), stderr=subprocess.STDOUT)
print('wasmsnap launched, pid', snap.pid)

# 2. wait for the repro's first fbdump sec=0/1 line (= demo start; wasmsnap
#    sends the repro's Esc at that moment)
fbdump = os.path.join(reproDir, 'fbdump.jsonl')
pat = re.compile(r'sec=([01])\b')
t_launch = time.time()
oracleEscWall = None
while time.time() - t_launch < 180:
    try:
        with open(fbdump, 'r', encoding='utf-8', errors='replace') as f:
            head = f.read(200000)
        if pat.search(head):
            oracleEscWall = time.time()
            break
    except OSError:
        pass
    time.sleep(0.5)

if oracleEscWall is None:
    print('ERROR: repro never produced sec=0/1 fbdump lines')
    snap.kill()
    sys.exit(1)

print(f'repro demo start seen at +{oracleEscWall - t_launch:.1f}s; Esc-resetting oracle now')
r = mcp({'jsonrpc': '2.0', 'id': 1, 'method': 'tools/call',
          'params': {'name': 'send_keyboard_key',
                     'arguments': {'key': 'Escape', 'isPressed': True}}})
print('oracle esc down ->', json.dumps(r)[:200])
r = mcp({'jsonrpc': '2.0', 'id': 2, 'method': 'tools/call',
          'params': {'name': 'send_keyboard_key',
                     'arguments': {'key': 'Escape', 'isPressed': False}}})
print('oracle esc up   ->', json.dumps(r)[:200])
r = mcp({'jsonrpc': '2.0', 'id': 3, 'method': 'tools/call',
          'params': {'name': 'resume_emulator', 'arguments': {}}})
print('resume ->', json.dumps(r)[:120])

# 3. sample the oracle FB every second, timed from the oracle Esc
out = open(prefix + '_oracle.jsonl', 'w')
t0 = oracleEscWall
next_t = t0
n = 0
while time.time() - t0 < duration:
    ts = time.time() - t0
    next_t += 1.0
    fb = bytearray()
    ok = True
    for off in range(0, 64000, 4096):
        r = mcp({'jsonrpc': '2.0', 'id': 10 + n, 'method': 'tools/call',
                  'params': {'name': 'read_memory',
                             'arguments': {'segment': 0xA000, 'offset': off, 'length': 4096}}})
        sc = r.get('result', {}).get('structuredContent', {}) if isinstance(r, dict) else {}
        hexs = sc.get('Data') or sc.get('data') or ''
        if not hexs:
            print('chunk failed', ts, json.dumps(r)[:200])
            ok = False
            break
        fb.extend(bytes.fromhex(hexs))
    if ok:
        uniq = len(Counter(fb))
        out.write(json.dumps({'t': round(ts, 2), 'uniq': uniq, 'fb': fb.hex()}) + '\n')
        out.flush()
        n += 1
        if n % 10 == 0:
            print(f'oracle sample {n} t={ts:6.1f} uniq={uniq}')
    time.sleep(max(0.0, next_t - time.time()))
out.close()
print('done:', n, 'oracle samples ->', prefix + '_oracle.jsonl')
snap.wait(timeout=60)
print('wasmsnap exited')