"""Characterize the noise geometry in repro FB sec 3 (VIRGIN GAMES era)."""
import re
import numpy as np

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
nz = (a != 0)
print('nonzero total', int(nz.sum()))
rows = nz.sum(axis=1)
cols = nz.sum(axis=0)
print('row counts (first 40):', list(rows[:40]))
print('rows with any nz:', np.nonzero(rows)[0][:80])
print('col counts sample every 8:', list(cols[::8][:40]))
vals = np.unique(a)
print('values:', vals[:40], 'count', len(vals))
# where in the 64000 buffer do noise bytes live? row-major so row index is obvious.
# Check periodicity of columns
cidx = np.nonzero(cols)[0]
print('cols with nz: first 60:', list(cidx[:60]))
if len(cidx):
    d = np.diff(cidx)
    import collections
    print('col gaps:', collections.Counter(list(d)).most_common(10))
rnz = np.nonzero(rows)[0]
if len(rnz):
    d = np.diff(rnz)
    import collections
    print('row gaps:', collections.Counter(list(d)).most_common(10))
# sample one noise column pattern
if len(cidx):
    c = cidx[len(cidx)//2]
    colv = a[:, c]
    print('middle noise col values:', list(colv[:60]))