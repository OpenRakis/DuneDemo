"""Row profile comparison: which scanlines carry non-black content, engine vs oracle."""
import sys
from PIL import Image
import collections


def prof(path):
    im = Image.open(path).convert("RGB")
    w, h = im.size
    px = im.load()
    rows = []
    for y in range(h):
        cnt = collections.Counter()
        for x in range(w):
            c = px[x, y]
            if c != (0, 0, 0):
                cnt[c] += 1
        rows.append((y, sum(cnt.values()), cnt.most_common(1)[0] if cnt else None))
    return rows


a = prof(sys.argv[1])
b = prof(sys.argv[2])
print("ENGINE", sys.argv[1])
for y, n, top in a:
    if n:
        print(f"  y={y:3d} n={n:4d} top={top}")
print("ORACLE", sys.argv[2])
for y, n, top in b:
    if n:
        print(f"  y={y:3d} n={n:4d} top={top}")