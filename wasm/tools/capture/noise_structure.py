import re
import numpy as np

LOG = 'wasm/tools/capture/logs_console4.txt'
fb = {}
with open(LOG, encoding='utf8', errors='replace') as fh:
    for l in fh:
        m = re.search(r'\[fbdump\] clock=\d+ sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)', l)
        if m:
            h = m.group(3)
            if len(h) % 2:
                h += '0'
            ba = fb.setdefault(int(m.group(1)), bytearray(64000))
            b = bytes.fromhex(h)
            off = int(m.group(2)) * 4000
            ba[off:off + len(b)] = b

secs = sorted(fb)
A = {s: np.frombuffer(bytes(fb[s]), dtype=np.uint8).reshape(200, 320) for s in secs}

print('== consecutive diffs (bytes differing) ==')
for s in secs[:20]:
    if s + 1 in A:
        print(s, int((A[s] != A[s + 1]).sum()))

s = 40
a = A[s]
print('== column 0..7, rows 0..23 ==')
for x in range(8):
    print('x=', x, ' '.join(f'{v:02X}' for v in a[:24, x]))
print('== row 0..3, cols 0..31 ==')
for y in range(4):
    print('y=', y, ' '.join(f'{v:02X}' for v in a[y, :32]))
# periodicity: period of column pattern
col = a[:, 0]
for p in (1, 2, 3, 4, 5, 6, 8, 16, 32):
    eq = np.array_equal(col, np.roll(col, p))
    print(f'col0 period {p}: {eq}')
row = a[0, :]
for p in (1, 2, 3, 4, 5, 6, 8, 16, 32):
    print(f'row0 period {p}: {np.array_equal(row, np.roll(row, p))}')
# value distribution
vals, cnts = np.unique(a, return_counts=True)
top = np.argsort(-cnts)[:12]
print('top values:', [(int(vals[i]), int(cnts[i])) for i in top])