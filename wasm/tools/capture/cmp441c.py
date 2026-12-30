"""Compare repro fbdump vs oracle timeline: per-sec uniq stats, phase alignment, PNG pairs."""
import json, re, os, sys, collections
import numpy as np
from PIL import Image

CAP = r'C:\Users\noalm\source\repos\DuneDemo\logs\captures'
FB = 64000
W, H = 320, 200
SCALE = 2

# --- repro per-sec FB ---
pat = re.compile(r'clock=(\d+) sec=(\d+) part=(\d+)/(\d+) ([0-9a-fA-F]+)')
repro = {}
with open(os.path.join(CAP, 'wasm441c', 'fbdump.jsonl'), encoding='utf-8', errors='replace') as f:
    for line in f:
        m = pat.search(line)
        if not m:
            continue
        sec = int(m.group(2))
        buf = repro.setdefault(sec, bytearray(FB))
        data = bytes.fromhex(m.group(5))
        off = int(m.group(3)) * len(data)
        buf[off:off + len(data)] = data

repro_uniq = {s: len(set(bytes(b))) for s, b in repro.items()}
print('repro secs:', len(repro), 'uniq sample:', [repro_uniq.get(s) for s in range(0, 60, 5)])

# --- oracle samples ---
ora = []
with open(os.path.join(CAP, 'oracle_tl441c.jsonl'), encoding='utf-8', errors='replace') as f:
    for line in f:
        try:
            r = json.loads(line)
        except Exception:
            continue
        fb = bytes.fromhex(r.get('fb', ''))[:FB]
        if len(fb) == FB:
            ora.append((r['t'], fb))
print('oracle samples:', len(ora))

# --- cross-correlate uniq signatures to align loops ---
ru = [repro_uniq.get(s, -1) for s in range(0, 295)]
ou = [len(set(fb)) for t, fb in ora]

def sig_score(a, b):
    n = min(len(a), len(b))
    if n < 10:
        return -1
    # normalized match of uniq sequences over overlap
    m = sum(1 for i in range(n) if a[i] == b[i])
    return m / n

best = None
for lag in range(-294, 295):
    # align repro sec s with oracle sample at 3s cadence: oracle idx = s//3 + lag
    scores = []
    for s in range(0, 295, 3):
        oi = s // 3 + lag
        if 0 <= oi < len(ou):
            scores.append(1 if ru[s] == ou[oi] else 0)
    sc = sum(scores) / max(1, len(scores))
    if best is None or sc > best[1]:
        best = (lag, sc, len(scores))
print('best uniq-seq lag:', best)

# --- render matched pairs at a few scene times ---
outdir = os.path.join(CAP, 'cmp441c')
os.makedirs(outdir, exist_ok=True)

def arr(fb):
    return np.frombuffer(fb, dtype=np.uint8).reshape(H, W)

def png(a, path):
    Image.fromarray(a, 'L').convert('RGB').resize((W * SCALE, H * SCALE), Image.NEAREST).save(path)

lag, sc, cnt = best
for s in [10, 40, 70, 100, 130, 160, 190, 220, 250, 280]:
    oi = s // 3 + lag
    if s in repro and 0 <= oi < len(ora):
        png(arr(bytes(repro[s])), os.path.join(outdir, f'repro_{s:04d}.png'))
        png(arr(ora[oi][1]), os.path.join(outdir, f'oracle_t{ora[oi][0]:04.0f}.png'))
print('rendered pairs ->', outdir)