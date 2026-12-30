"""Find, for each oracle shot, the visually closest engine frame (mean abs diff)."""
import sys, glob, os, re
from PIL import Image, ImageChops

adir, bdir = sys.argv[1], sys.argv[2]
A = sorted(glob.glob(adir))
B = sorted(glob.glob(bdir))


def load(p, size=(64, 40)):
    im = Image.open(p).convert("RGB").resize(size)
    return list(im.getdata())


Bd = [(p, load(p)) for p in B]
out = []
for p in A:
    a = load(p)
    best = None
    for q, b in Bd:
        # subsample pixels for speed
        d = sum(abs(a[i][c] - b[i][c]) for i in range(0, len(a), 7) for c in range(3)) / (len(a) / 7 * 3)
        if best is None or d < best[1]:
            best = (q, d)
    out.append((p, best[0], best[1]))

for p, q, d in out:
    print(f"{os.path.basename(p)}  ->  {os.path.basename(q)}  dist={d:8.2f}")