"""Compare engine frame timeline vs oracle shot timeline by content distance.

usage: python cmp_timelines.py <engineDecDir> <oraclePrefix> [offSec]
Prints per-oracle-second the best engine-frame distance (windowed) and flags divergence.
"""
import glob, os, sys
from PIL import Image

dec = sys.argv[1]
prefix = sys.argv[2]
off = float(sys.argv[3]) if len(sys.argv) > 3 else 0.0

frames = []
for p in sorted(glob.glob(os.path.join(dec, "f*_t*.png"))):
    base = os.path.basename(p)
    try:
        t = int(base.split("_t")[1].split(".")[0])
    except ValueError:
        continue
    frames.append((t, p))
frames.sort()

oracle = {}
for p in sorted(glob.glob(prefix + "_t*.png")):
    base = os.path.basename(p)
    s = int(base.split("_t")[1].split(".")[0])
    oracle[s] = p


def sig(im):
    return im.convert("RGB").resize((64, 40)).tobytes()


def dist(a, b):
    return sum(abs(x - y) for x, y in zip(a, b)) // len(a)


osig = {s: sig(Image.open(p)) for s, p in oracle.items()}
fsig = [(t, sig(Image.open(p))) for t, p in frames]

print("oracle seconds:", len(osig), "engine frames:", len(fsig))
worst = []
for s in sorted(osig):
    target = (s + off) * 1000.0
    best = None
    for t, fs in fsig:
        d = dist(osig[s], fs)
        if best is None or d < best[0]:
            best = (d, t)
    worst.append((s, best[0], best[1]))

for s, d, t in worst:
    bar = "#" * min(60, d // 4)
    print(f"o={s:3d} eng_t={t:7d} d={d:6d} {bar}")