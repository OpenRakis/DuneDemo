import re, sys, os
from collections import Counter

path = sys.argv[1] if len(sys.argv) > 1 else r'logs\captures\wasm-dihist\fbdump.jsonl'
# lines: [fbdump] clock=N sec=N part=P/16 <hex>
pat = re.compile(r'clock=(\d+)\s+sec=(\d+)\s+part=(\d+)/(\d+)\s+([0-9a-fA-F]+)')
samples = {}  # sec -> list of (part, hex)
maxpart = {}
with open(path, 'r', errors='replace') as f:
    for line in f:
        m = pat.search(line)
        if not m: continue
        clock, sec, part, nparts, hexs = m.groups()
        sec = int(sec); part = int(part); nparts = int(nparts)
        samples.setdefault(sec, {})[part] = hexs
        maxpart[sec] = max(maxpart.get(sec,0), nparts)

print("samples by sec:", len(samples))
# For each sec, assemble FB and compute stats
rows = []
for sec in sorted(samples):
    parts = samples[sec]
    np = max(parts)+1 if parts else 0
    fb = bytearray()
    for p in range(np):
        fb.extend(bytes.fromhex(parts.get(p, '00'*4000)))
    c = Counter(fb)
    uniq = len(c)
    top = c.most_common(3)
    rows.append((sec, len(fb), uniq, top))

for sec, ln, uniq, top in rows:
    tops = " ".join("%02x:%d" % (v, n) for v, n in top)
    print("sec=%3d len=%6d uniq=%3d top: %s" % (sec, ln, uniq, tops))