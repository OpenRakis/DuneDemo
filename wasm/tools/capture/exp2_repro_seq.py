"""exp-2 repro sequence analyzer: parse the [hi] console capture and report
the hdr/fetch/load sequences, zero-header hits, and base/ent diagnostics.

Usage: python exp2_repro_seq.py [captureFile]
"""
import re, sys, collections

path = sys.argv[1] if len(sys.argv) > 1 else r'logs\captures\repro_hi_console.txt'
lines = open(path, encoding='utf-8', errors='replace').read().splitlines()

hdr_re = re.compile(r'hdr id=([0-9A-Fa-f]+) si=([0-9A-Fa-f]+) cx=([0-9A-Fa-f]+) di=([0-9A-Fa-f]+) es=([0-9A-Fa-f]+) base=([0-9A-Fa-f]+) ent=([0-9A-Fa-f]+)')
fetch_re = re.compile(r'fetch id=([0-9A-Fa-f]+) old=([0-9A-Fa-f]+)')
load_re = re.compile(r'load id=0x([0-9A-Fa-f]+) tableEntry=0x([0-9A-Fa-f]+)')

hdr = []          # (id, si, cx, di, es, base, ent) in time order
fetch = []        # (id, old)
load = []         # (id, tableEntry)
other = collections.Counter()
for ln in lines:
    m = hdr_re.search(ln)
    if m:
        hdr.append(tuple(int(g, 16) for g in m.groups()))
        continue
    m = fetch_re.search(ln)
    if m:
        fetch.append((int(m.group(1), 16), int(m.group(2), 16)))
        continue
    m = load_re.search(ln)
    if m:
        load.append((int(m.group(1), 16), int(m.group(2), 16)))
        continue
    other[ln[:80]] += 1

print(f'{len(lines)} lines: hdr={len(hdr)} fetch={len(fetch)} load={len(load)} other={sum(other.values())}')
if other:
    for k, v in other.most_common(5):
        print('  other:', v, 'x', k)

print()
print('hdr id sequence:', [h[0] for h in hdr])
zero = [h for h in hdr if h[2] == 0]
print(f'zero-cx hdr hits: {len(zero)}')
for h in zero[:20]:
    print(f'   id={h[0]} si={h[1]:04X} di={h[2]:04X} base={h[5]:04X} ent={h[6]:04X} es={h[4]:04X}')

print()
print('hdr (id, cx) multiset:', dict(sorted(collections.Counter((h[0], h[2]) for h in hdr).items())))
print('fetch id sequence:', [f[0] for f in fetch])
print('load id sequence:', [l[0] for l in load])
print('load tableEntry nonzero?:', [(f'0x{i:02X}', f'0x{e:04X}') for i, e in load if e != 0][:20])