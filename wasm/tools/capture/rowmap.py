"""Positional row-equality map between a repro FB sec and an oracle FB dump.

usage: python rowmap.py <repro_fbdump.jsonl> <sec> <oracle.bin>
Prints, for each row 0..199, whether the row bytes are positionally identical
to the oracle's row at the same index, as run-length encoded bands.
"""
import re, sys
from collections import defaultdict

fbdump, sec, obin = sys.argv[1], int(sys.argv[2]), sys.argv[3]
parts = defaultdict(dict)
for line in open(fbdump, errors="ignore"):
    m = re.match(r"\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9a-fA-F]+)", line)
    if m:
        parts[int(m.group(2))][int(m.group(3))] = m.group(4)
d = parts[sec]
fb = b"".join(bytes.fromhex(d[p]) for p in sorted(d))
ob = open(obin, "rb").read()

def rows(buf):
    return [buf[r * 320:(r + 1) * 320] for r in range(200)]

rr, orow = rows(fb), rows(ob)
eq = [rr[r] == orow[r] for r in range(200)]
bands = []
start = 0
for r in range(1, 201):
    if r == 200 or eq[r] != eq[start]:
        bands.append((start, r - 1, eq[start]))
        start = r
for s, e, v in bands:
    print(f"rows {s:3d}-{e:3d} {'EQ' if v else 'NE'}  ({e - s + 1} rows)")