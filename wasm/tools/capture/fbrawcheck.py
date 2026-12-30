"""Check whether repro FB bytes appear verbatim in the original dunedemo data files.

usage: python fbrawcheck.py <fbdump.jsonl> <sec> <datadir>
Reassembles the repro FB at <sec>, then searches every file under <datadir>
for verbatim windows of it.
"""
import re, sys, os, glob
from collections import defaultdict

fbdump, sec, datadir = sys.argv[1], int(sys.argv[2]), sys.argv[3]
parts = defaultdict(dict)
for line in open(fbdump):
    m = re.match(r"\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9a-fA-F]+)", line)
    if not m:
        continue
    parts[int(m.group(2))][int(m.group(3))] = m.group(4)

d = parts.get(sec)
if not d or len(d) != 16:
    print(f"sec {sec} incomplete: parts={len(d) if d else 0}")
    sys.exit(1)
fb = b"".join(bytes.fromhex(d[p]) for p in sorted(d))
print(f"rebuilt {len(fb)} bytes at sec {sec}; nz={sum(1 for x in fb if x)}")

files = [p for p in glob.glob(os.path.join(datadir, "**", "*"), recursive=True)
         if os.path.isfile(p)]
print(f"{len(files)} data files")

# probe windows: 32-byte slices from several offsets in the FB
probes = []
for off in (0, 0x4000, 0x10000, 0x20000, 0x30000):
    probes.append((off, fb[off:off + 32]))

hits = 0
for path in files:
    data = open(path, "rb").read()
    for off, win in probes:
        idx = data.find(win)
        if idx >= 0:
            hits += 1
            print(f"VERBATIM {off:#x} found at {idx:#x} in {path}")
print("verbatim hits:", hits)