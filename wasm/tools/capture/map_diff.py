"""Map byte differences between repro FB and oracle FB for same-scene comparison."""
import re, os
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

ora = np.frombuffer(open('wasm/tools/capture/oraFB_fresh/ora_0033.bin', 'rb').read()[:64000], dtype=np.uint8)
r0 = load(0)
r1 = load(1)
r5 = load(5)

for name, a in [('repro0', r0), ('repro1', r1), ('repro5', r5)]:
    d = (a != ora).reshape(200, 320)
    print(name, 'diff', int(d.sum()))
    rows = d.sum(axis=1)
    nz = np.nonzero(rows)[0]
    print('  diff rows range:', (nz.min(), nz.max()) if len(nz) else None)
    # histogram of diffs by 10-row band
    bands = [int(d[i*10:(i+1)*10].sum()) for i in range(20)]
    print('  band diffs:', bands)
    cols = d.sum(axis=0)
    cbands = [int(d[:, i*16:(i+1)*16].sum()) for i in range(20)]
    print('  colband diffs:', cbands)
    # value pairs
    mask = a != ora
    import collections
    c = collections.Counter(zip(a[mask], ora[mask]))
    print('  (repro,oracle) value pairs top:', c.most_common(10))