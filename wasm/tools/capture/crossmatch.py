"""Cross-match every complete repro FB second against every oracle FB dump.

usage: python crossmatch.py <repro_fbdump.jsonl> <oracleFB dir>
For each repro sec with all 16 parts, compute the row multiset (200 rows of
320 bytes) and report, per oracle dump, the multiset overlap (shared rows).
A repro sec that equals an oracle dump => identical decoded content (phase
alignment found). All-zero overlap everywhere => content differs globally.
"""
import re, sys, glob, os
from collections import defaultdict, Counter

fbdump, odir = sys.argv[1], sys.argv[2]
parts = defaultdict(dict)
for line in open(fbdump, errors="ignore"):
    m = re.match(r"\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9a-fA-F]+)", line)
    if m:
        parts[int(m.group(2))][int(m.group(3))] = m.group(4)

def rows(buf):
    return [buf[r * 320:(r + 1) * 320] for r in range(200)]

oracle = {}
for p in sorted(glob.glob(os.path.join(odir, "ora_*.bin"))):
    oracle[os.path.basename(p)] = Counter(rows(open(p, "rb").read()))

print(f"{len(parts)} repro secs, {len(oracle)} oracle dumps")
best = []
for sec in sorted(parts):
    d = parts[sec]
    if len(d) != 16:
        continue
    fb = b"".join(bytes.fromhex(d[p]) for p in sorted(d))
    rset = Counter(rows(fb))
    line = [f"sec {sec:4d}"]
    top = 0
    for name, oset in oracle.items():
        shared = sum(min(c, oset[k]) for k, c in rset.items() if k in oset)
        empty = rset.get(b"\x00" * 320, 0)
        oempty = oset.get(b"\x00" * 320, 0)
        top = max(top, shared)
        line.append(f"{name[4:8]}:{shared:3d}({min(empty, oempty)}+{shared - min(empty, oempty)})")
    best.append((top, sec))
    print(" ".join(line))
best.sort(reverse=True)
print("top overlaps:", best[:8])