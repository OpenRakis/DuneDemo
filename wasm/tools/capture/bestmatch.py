"""For each repro frame, find the best-matching oracle frame (min diff frac)."""
import re
import json
import os
import numpy as np

BASE = r'C:\Users\noalm\source\repos\DuneDemo\logs\captures'
pat = re.compile(r'clock=(\d+) sec=(\d+) part=(\d+)/(\d+) ([0-9a-fA-F]+)')

def load_repro(path, maxsec=500):
    acc = {}
    with open(path, encoding='utf-8', errors='replace') as f:
        for line in f:
            m = pat.search(line)
            if not m:
                continue
            sec = int(m.group(2))
            if sec > maxsec:
                continue
            buf = acc.setdefault(sec, bytearray(64000))
            data = bytes.fromhex(m.group(5))
            off = int(m.group(3)) * len(data)
            buf[off:off + len(data)] = data
    return acc

repro = load_repro(os.path.join(BASE, 'escsync2_repro', 'fbdump.jsonl'))
oracle = {}
with open(os.path.join(BASE, 'escsync2_oracle.jsonl')) as f:
    for line in f:
        d = json.loads(line)
        oracle[int(round(d['t']))] = bytes.fromhex(d['fb'])
oracle_tl = {}
with open(os.path.join(BASE, 'oracle_tl441c.jsonl')) as f:
    for line in f:
        d = json.loads(line)
        oracle_tl[int(round(d['t']))] = bytes.fromhex(d['fb'][:128000])

opool = {}
for k, v in oracle.items():
    opool[('esc2', k)] = v
for k, v in oracle_tl.items():
    opool[('tl441c', k)] = v
otimes = sorted(opool, key=lambda k: opool[k])
frames = []
for k in otimes:
    b = bytes(opool[k])[:64000]
    if len(b) < 64000:
        b += b'\x00' * (64000 - len(b))
    frames.append(b)
omat = np.frombuffer(b''.join(frames), dtype=np.uint8).reshape(len(frames), 64000)
print('oracle pool frames:', len(otimes))

rows = []
for sec in sorted(repro):
    fb = bytes(repro[sec])
    a = np.frombuffer(fb, dtype=np.uint8)
    diffs = np.count_nonzero(omat != a[None, :], axis=1) / 64000.0
    i = int(np.argmin(diffs))
    rows.append((sec, len(set(fb)), otimes[i], diffs[i]))

print('sec uniq bestOracle bestDiff')
for sec, u, ot, d in rows:
    if sec % 3 == 0:
        print(f'{sec:4d} {u:4d}  {ot}  {d:.4f}')