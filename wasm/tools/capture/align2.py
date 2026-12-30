"""Align escsync2 repro uniq timeline vs oracle uniq timeline."""
import json
import os
import re
from collections import Counter, defaultdict

BASE = r'C:\Users\noalm\source\repos\DuneDemo\logs\captures'

# repro: parse fbdump, uniq per clock sec
pat = re.compile(r'clock=(\d+) sec=(\d+) part=(\d+)/(\d+) ([0-9a-fA-F]+)')
acc = defaultdict(list)   # sec -> list of (part, bytes)
with open(os.path.join(BASE, 'escsync2_repro', 'fbdump.jsonl'), encoding='utf-8', errors='replace') as f:
    for line in f:
        m = pat.search(line)
        if not m:
            continue
        clock, sec, part, nparts, hexs = m.groups()
        if int(sec) > 500:
            continue
        acc[int(sec)].append((int(part), bytes.fromhex(hexs)))

repro_uniq = {}
for sec, parts in acc.items():
    parts.sort()
    fb = b''.join(p[1] for p in parts)
    repro_uniq[sec] = len(Counter(fb[:64000]))

# oracle: uniq per integer second
oracle_uniq = {}
with open(os.path.join(BASE, 'escsync2_oracle.jsonl')) as f:
    for line in f:
        d = json.loads(line)
        t = int(round(d['t']))
        oracle_uniq[t] = d['uniq']

rs = sorted(repro_uniq)
print('repro secs:', rs[0], '..', rs[-1], 'n=', len(rs))
print('oracle secs:', min(oracle_uniq), '..', max(oracle_uniq))

rseq = [repro_uniq[s] for s in rs]
os_ = sorted(oracle_uniq)
oseq = [oracle_uniq[s] for s in os_]

# cross-correlate: shift rseq by delta (oracle_t = repro_sec + delta)
best = []
for delta in range(-60, 61):
    n = match = 0
    for i, s in enumerate(rs):
        ot = s + delta
        if ot in oracle_uniq:
            n += 1
            if abs(repro_uniq[s] - oracle_uniq[ot]) <= max(2, 0.15 * max(repro_uniq[s], 1)):
                match += 1
    frac = match / n if n else 0
    best.append((frac, delta))
best.sort(reverse=True)
print('top offsets (frac, delta=oracle_repro):')
for frac, delta in best[:8]:
    print(f'  {frac:.3f}  {delta:+d}')

# dump both timelines for eyeballing at the best offset
frac, delta = best[0]
print('using delta', delta)
out = []
for s in rs:
    ot = s + delta
    out.append((s, repro_uniq[s], oracle_uniq.get(ot)))
with open(os.path.join(BASE, 'escsync2_align.txt'), 'w') as f:
    for s, r, o in out:
        f.write(f'{s}\t{r}\t{o if o is not None else "-"}\n')
# contact sheets: repro every N sec vs oracle every N sec
import numpy as np
from PIL import Image, ImageDraw

def fb_from_repro(sec):
    parts = acc.get(sec)
    if not parts:
        return None
    parts.sort()
    return b''.join(p[1] for p in parts)[:64000]

oracle_fbs = {}
with open(os.path.join(BASE, 'escsync2_oracle.jsonl')) as f:
    for line in f:
        d = json.loads(line)
        oracle_fbs[int(round(d['t']))] = bytes.fromhex(d['fb'])

def toimg(fb):
    a = np.frombuffer(fb, dtype=np.uint8)[:64000]
    if len(a) < 64000:
        a = np.concatenate([a, np.zeros(64000 - len(a), np.uint8)])
    return a.reshape(200, 320)

def sheet(times, getter, outpng, cols=6, scale=1):
    rows = (len(times) + cols - 1) // cols
    W, H = 320 * scale, 200 * scale
    canvas = Image.new('L', (cols * (W + 2), rows * (H + 12)), (30, ))
    dr = ImageDraw.Draw(canvas)
    for i, t in enumerate(times):
        fb = getter(t)
        if fb is None:
            continue
        img = Image.fromarray(toimg(fb), 'L')
        if scale != 1:
            img = img.resize((W, H), Image.NEAREST)
        x = (i % cols) * (W + 2)
        y = (i // cols) * (H + 12)
        canvas.paste(img, (x, y))
        dr.text((x + 2, y + H + 1), f't={t}', fill=255)
    canvas.save(outpng)
    print('saved', outpng)

step = 6
sheet(list(range(0, 240, step)), fb_from_repro, os.path.join(BASE, 'escsync2_sheet_repro.png'))
sheet(list(range(0, 240, step)), lambda t: oracle_fbs.get(t), os.path.join(BASE, 'escsync2_sheet_oracle.png'))