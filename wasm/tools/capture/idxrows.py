"""Analyze raw DAC-index framebuffer (.idx) rows of a desktop-trace capture."""
import sys, os
from collections import Counter

d = sys.argv[1]
t0 = int(sys.argv[2]) if len(sys.argv) > 2 else 0
t1 = int(sys.argv[3]) if len(sys.argv) > 3 else t0
W, H = 320, 200
for t in range(t0, t1 + 1):
    p = os.path.join(d, f't{t:04d}.idx')
    if not os.path.exists(p):
        continue
    fb = open(p, 'rb').read()
    assert len(fb) >= W * H, (t, len(fb))
    fb = fb[:W * H]
    print(f'== t{t:04d}')
    for y in range(H):
        row = fb[y*W:(y+1)*W]
        cnt = Counter(row)
        top = cnt.most_common(3)
        mn, mx = min(row), max(row)
        # is row sorted / monotonic? is it a run of sequential values?
        seq = all(row[x+1] == row[x]+1 for x in range(min(31, W-1)))
        print(f'  y={y:3d} min={mn:3d} max={mx:3d} distinct={len(cnt):3d} top={top} seq32={seq}')