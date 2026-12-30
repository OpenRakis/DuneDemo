"""Row-multiset comparison: repro FB dumps (vis4428d) vs oracle FB dumps (vis4428/oracleFB).

For each repro FB (grouped by emulated sec), for each oracle dump: how many of the
repro's distinct 320-byte rows appear in the oracle dump, and vice versa.
"""
import os, sys, collections, re
from PIL import Image

REPRO = r'logs\captures\vis4428d\fbdump.jsonl'
ORAD = r'logs\captures\vis4428\oracleFB'

# group repro fbdump lines by sec -> 64000-byte FB
groups = collections.defaultdict(dict)
order = []
for line in open(REPRO, encoding='utf-8', errors='replace'):
    if '[fbdump]' not in line:
        continue
    # [fbdump] clock=123 sec=4 part=3/16 HEX
    m = re.search(r'sec=(\d+)\s+part=(\d+)/16\s+([0-9A-Fa-f]+)', line)
    if not m:
        continue
    sec = int(m.group(1))
    part = int(m.group(2))
    hexs = m.group(3)
    g = groups[sec]
    g[part] = bytes.fromhex(hexs)
    if sec not in order:
        order.append(sec)

repro_fbs = {}
for sec in order:
    g = groups[sec]
    if len(g) == 16:
        repro_fbs[sec] = b''.join(g[p] for p in range(16))
print(f'repro FBs: {len(repro_fbs)} secs: {sorted(repro_fbs)[:5]} ... {sorted(repro_fbs)[-5:]}')

ora = {}
for f in sorted(os.listdir(ORAD)):
    raw = open(os.path.join(ORAD, f), 'rb').read()[:64000]
    ora[f[:-4]] = raw

def rows(fb):
    return [fb[y*320:(y+1)*320] for y in range(200)]

for sec in sorted(repro_fbs):
    rfb = repro_fbs[sec]
    rrows = rows(rfb)
    rset = collections.Counter(rrows)
    best = None
    for name, ofb in ora.items():
        orows = rows(ofb)
        oset = collections.Counter(orows)
        common = sum(min(rset[r], oset[r]) for r in rset if r in oset)
        # also: distinct-row overlap
        dist_common = len(set(rset) & set(oset))
        if best is None or common > best[1]:
            best = (name, common, dist_common, len(rset), len(oset))
    print(f'sec={sec:4d} best oracle={best[0]} sharedBytes={best[1]} sharedDistinctRows={best[2]} (repro distinct={best[3]}, ora distinct={best[4]})')