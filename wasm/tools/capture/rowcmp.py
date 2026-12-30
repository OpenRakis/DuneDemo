"""Compare row multisets / row content between repro FB and oracle FB dumps.

usage: python rowcmp.py <repro_fbdump.jsonl> <sec> <oracleFB dir>
Prints per-row nz profile comparison and row-multiset overlap.
"""
import re, sys, glob, os
from collections import defaultdict, Counter

fbdump, sec, odir = sys.argv[1], int(sys.argv[2]), sys.argv[3]
parts = defaultdict(dict)
for line in open(fbdump):
    m = re.match(r"\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9a-fA-F]+)", line)
    if m:
        parts[int(m.group(2))][int(m.group(3))] = m.group(4)
d = parts.get(sec)
fb = b"".join(bytes.fromhex(d[p]) for p in sorted(d)) if d and len(d) == 16 else None
if fb is None:
    print("repro sec incomplete"); sys.exit(1)

def rows(buf):
    return [buf[r * 320:(r + 1) * 320] for r in range(200)]

rrows = rows(fb)
print(f"repro sec {sec}: rows nz>0:", sum(1 for r in rrows if any(r)))
prof = Counter(sum(1 for x in r if x) for r in rrows)
print("repro row-nz histogram:", dict(sorted(prof.items())[:12]))

for p in sorted(glob.glob(os.path.join(odir, "ora_*.bin")))[:10]:
    ob = open(p, "rb").read()
    orows = rows(ob)
    onz = sum(1 for r in orows if any(r))
    oprof = Counter(sum(1 for x in r if x) for r in orows)
    rset = Counter(rrows)
    oset = Counter(orows)
    shared = sum(min(rset[k], oset[k]) for k in rset if k in oset)
    print(f"{os.path.basename(p)}: rows nz>0={onz} hist={dict(sorted(oprof.items())[:6])} shared_rows_with_repro={shared}")