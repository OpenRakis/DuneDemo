import os, re
from collections import Counter
d = r'logs\captures\wasm-p2'
fb = os.path.join(d, 'fbdump.jsonl')
pat = re.compile(r'\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/(\d+) ([0-9a-fA-F]+)\s*$')
clocks = {}
hexlens = Counter()
bad = 0
with open(fb, encoding='utf-8', errors='replace') as fh:
    for line in fh:
        m = pat.match(line)
        if not m:
            continue
        clock = int(m.group(1)); part = int(m.group(3)); hexs = m.group(5)
        hexlens[len(hexs)] += 1
        clocks.setdefault(clock, {})[part] = hexs
print('hex part lengths (len->count):', dict(hexlens))
print('num distinct clocks:', len(clocks))
if clocks:
    ks = sorted(clocks)
    print('clock range:', ks[0], '..', ks[-1])

# For each clock, reassemble and characterize
rows = []
for clock in sorted(clocks):
    parts = clocks[clock]
    nparts = max(parts) + 1
    data = bytearray()
    for p in range(nparts):
        h = parts.get(p)
        if h is None:
            continue
        try:
            data.extend(bytes.fromhex(h))
        except ValueError:
            bad += 1
    nz = sum(1 for b in data if b != 0)
    uniq = len(set(data))
    rows.append((clock, len(data), nz, uniq))

# Summarize: show clocks with content vs uniform
print('\nclock  bytes  nonzero  uniq   (showing every clock, compact)')
for clock, bl, nz, uniq in rows:
    tag = ''
    if uniq <= 2:
        tag = 'UNIFORM'
    elif nz == 0:
        tag = 'BLACK'
    elif nz > bl * 0.5 and uniq <= 8:
        tag = 'near-solid'
    print(f'{clock:6d} {bl:7d} {nz:8d} {uniq:6d}  {tag}')
print('\nbad hex parts:', bad)