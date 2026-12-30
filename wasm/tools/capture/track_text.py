"""Track text-pixel presence across repro run seconds.

The oracle CRYO scene has text indices 225,240,232-239 in rows 65-134.
For each repro second: count bytes in that index set, and diff vs ora_0033.
"""
import re
import numpy as np

pat = re.compile(r'sec=(\d+) part=(\d+)/(\d+) ([0-9a-fA-F]+)')
rep = {}
with open('logs/captures/snap_fresh/fbdump.jsonl', encoding='utf-8') as f:
    for line in f:
        m = pat.search(line)
        if m:
            rep.setdefault(int(m.group(1)), []).append((int(m.group(2)), m.group(4)))

ora = np.frombuffer(open('wasm/tools/capture/oraFB_fresh/ora_0033.bin', 'rb').read()[:64000], dtype=np.uint8)
TEXT = set([225, 240] + list(range(232, 240)))

prev = None
for sec in sorted(rep):
    parts = sorted(rep[sec])
    hx = ''.join(p[1] for p in parts)
    if len(hx) != 128000:
        continue
    a = np.frombuffer(bytes.fromhex(hx), dtype=np.uint8)
    d = int((a != ora).sum())
    textish = int(np.isin(a, list(TEXT)).sum())
    nz = int((a != 0).sum())
    cur = (textish, nz)
    if cur != prev:
        print(f'sec {sec}: diff={d} textish={textish} nonzero={nz}')
        prev = cur