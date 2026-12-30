"""Byte-diff repro FB seconds vs oracle FB captures.

For each oracle capture, find the repro fbdump second with the smallest
hamming distance; report distance curves and save renders of closest matches.
"""
import collections, glob, json, os
import numpy as np
from PIL import Image

od = 'wasm/tools/capture/oraFB_fresh'
ora = {}
for f in sorted(os.listdir(od)):
    b = open(os.path.join(od, f), 'rb').read()[:64000]
    ora[f[:-4]] = np.frombuffer(b, dtype=np.uint8)

# load repro fbdump
import re
pat = re.compile(r'sec=(\d+) part=(\d+)/\d+ ([0-9a-fA-F]+)$')
rep = {}
with open('logs/captures/snap_fresh/fbdump.jsonl', 'r', encoding='utf-8') as fh:
    for line in fh:
        m = pat.search(line.strip())
        if not m:
            continue
        sec = int(m.group(1))
        rep.setdefault(sec, []).append((int(m.group(2)), m.group(3)))
ok = 0
for sec in list(rep):
    parts = rep[sec]
    parts.sort()
    hx = ''.join(p[1] for p in parts)
    if len(hx) == 128000:
        rep[sec] = np.frombuffer(bytes.fromhex(hx), dtype=np.uint8)
        ok += 1
    else:
        del rep[sec]
print('repro secs complete:', ok)

def pal(a):
    return a  # raw indices; palette applied at save

for oname, ob in ora.items():
    best = []
    for sec, rb in rep.items():
        if len(rb) != len(ob):
            continue
        d = int((rb != ob).sum())
        best.append((d, sec))
    best.sort()
    top5 = best[:5]
    print(oname, 'top matches (dist,sec):', top5)
    for d, sec in top5[:2]:
        a = rep[sec].reshape(200, 320)
        Image.fromarray(a.astype(np.uint8), 'L').resize((640, 400), Image.NEAREST).save(
            f'logs/captures/diff_repro_{oname}_s{sec}_d{d}.png')