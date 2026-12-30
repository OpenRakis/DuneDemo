import re, json
import numpy as np

pat = re.compile(r'clock=(\d+) sec=(\d+) part=(\d+)/(\d+) ([0-9a-fA-F]+)')
FB = 64000
repro = {}
with open(r'C:\Users\noalm\source\repos\DuneDemo\logs\captures\wasm441c\fbdump.jsonl', encoding='utf-8', errors='replace') as f:
    for line in f:
        m = pat.search(line)
        if not m:
            continue
        sec = int(m.group(2))
        buf = repro.setdefault(sec, bytearray(FB))
        data = bytes.fromhex(m.group(5))
        off = int(m.group(3)) * len(data)
        buf[off:off + len(data)] = data

oracle = {}
for l in open(r'C:\Users\noalm\source\repos\DuneDemo\logs\captures\oracle_tl441c.jsonl'):
    j = json.loads(l)
    oracle[int(j['t'])] = np.frombuffer(bytes.fromhex(j['fb'])[:FB], dtype=np.uint8).reshape(200, 320)

ra = np.frombuffer(bytes(repro[60]), dtype=np.uint8).reshape(200, 320)
oa = oracle[108]

print('repro_row -> best oracle_row (mismatch frac)')
for y in range(0, 200, 4):
    best = None
    for y2 in range(200):
        s = np.mean(ra[y] != oa[y2])
        if best is None or s < best[1]:
            best = (y2, s)
    print(f'{y:3d} -> {best[0]:3d}  ({best[1]:.3f})')