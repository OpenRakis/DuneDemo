"""Exact-byte match repro fbdump FBs against collected oracle FBs.

usage: python match_repro_oracle.py <repro_fbdump.jsonl> <oracleFB dir>
Reassembles each per-second repro FB (16 parts) and looks for byte-exact
matches among oracle dumps. Prints per-repro-sec match status and coverage.
"""
import re, sys, os, glob, hashlib
from collections import defaultdict

fbdump = sys.argv[1]
odir = sys.argv[2]

parts = defaultdict(dict)
for line in open(fbdump):
    m = re.match(r"\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9a-fA-F]+)", line)
    if not m:
        continue
    parts[int(m.group(2))][int(m.group(3))] = m.group(4)

repro = {}
for sec, d in parts.items():
    if len(d) != 16:
        continue
    repro[sec] = b"".join(bytes.fromhex(d[p]) for p in sorted(d))

oracle = {}
for p in sorted(glob.glob(os.path.join(odir, "ora_*.bin"))):
    b = open(p, "rb").read()
    if len(b) >= 64000:
        oracle[hashlib.md5(b[:64000]).hexdigest()] = os.path.basename(p)

print(f"repro secs complete: {len(repro)}; oracle dumps: {len(oracle)}")
matched = 0
for sec in sorted(repro):
    h = hashlib.md5(repro[sec][:64000]).hexdigest()
    nz = sum(1 for x in repro[sec][:64000] if x)
    if h in oracle:
        matched += 1
        print(f"sec {sec:4d} nz={nz:6d}  EXACT match -> {oracle[h]}")
    else:
        print(f"sec {sec:4d} nz={nz:6d}  no exact match")
print(f"exact-matched secs: {matched}/{len(repro)}")