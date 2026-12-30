"""Extract the 8x8 tiled cell pattern from repro FB sec 3."""
import re
import numpy as np
from PIL import Image

pat = re.compile(r'sec=(\d+) part=(\d+)/(\d+) ([0-9a-fA-F]+)')
rep = {}
with open('logs/captures/snap_fresh/fbdump.jsonl', encoding='utf-8') as f:
    for line in f:
        m = pat.search(line)
        if m:
            rep.setdefault(int(m.group(1)), []).append((int(m.group(2)), m.group(4)))

def load(sec):
    parts = sorted(rep[sec])
    hx = ''.join(p[1] for p in parts)
    return np.frombuffer(bytes.fromhex(hx), dtype=np.uint8)

a = load(3).reshape(200, 320)
# verify tiling: cell at (r,c) = a[r%8? ...] check row-period 8 by comparing rows r and r+8 in noise area
# Build cell: assume period 8 rows; columns period 8 in noise area
cellrows = set()
for r0 in range(0, 8):
    # pick column block 0
    sub = a[r0::8, 0:8]
    cellrows.add(tuple(map(tuple, sub)))
print('distinct cells across row-phases (first 8 cols):', len(cellrows))
cell = a[0:8, 0:8]
print('cell rows 0-8 x cols 0-8:')
for r in range(8):
    print(list(a[r, 0:8]))
# check all cells identical? sample a few blocks
blocks = set()
for br in range(0, 200, 8):
    for bc in range(0, 320, 8):
        blocks.add(tuple(map(tuple, a[br:br+8, bc:bc+8])))
print('distinct 8x8 blocks:', len(blocks))
# render one block enlarged
b = next(iter(blocks))
Image.fromarray(np.array(b, dtype=np.uint8), 'L').resize((256, 256), Image.NEAREST).save('logs/captures/noise_cell.png')
print('saved logs/captures/noise_cell.png')