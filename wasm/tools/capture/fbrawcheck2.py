"""Check whether repro FB contains raw compressed resource bytes (decode skipped).

usage: python fbrawcheck2.py <fbdump.jsonl> <sec> <datadir>
Searches several in-range 32-byte windows of every data file inside the
repro FB at <sec>, and a few non-zero FB windows inside every data file.
"""
import re, sys, os, glob
from collections import defaultdict

fbdump, sec, datadir = sys.argv[1], int(sys.argv[2]), sys.argv[3]
parts = defaultdict(dict)
for line in open(fbdump):
    m = re.match(r"\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9a-fA-F]+)", line)
    if m:
        parts[int(m.group(2))][int(m.group(3))] = m.group(4)

d = parts.get(sec)
if not d or len(d) != 16:
    print(f"sec {sec} incomplete"); sys.exit(1)
fb = b"".join(bytes.fromhex(d[p]) for p in sorted(d))
nz = [i for i, x in enumerate(fb) if x]
print(f"fb {len(fb)}B nz={len(nz)} first_nz={nz[0] if nz else None} last_nz={nz[-1] if nz else None}")

files = [p for p in glob.glob(os.path.join(datadir, "**", "*"), recursive=True) if os.path.isfile(p)]

def windows(buf, offs):
    return [o for o in offs if o + 32 <= len(buf) and any(buf[o:o + 32])]

fb_offs = [0x100, 0x1000, 0x4000, 0x8000, 0x20000 - 0x10000, 0x30000 - 0x20000]
fb_offs = [o for o in fb_offs if 0 <= o < len(fb)]
fbwins = [(o, fb[o:o + 32]) for o in fb_offs if any(fb[o:o + 32])]
print("fb probe windows:", [hex(o) for o, _ in fbwins])

hits = 0
for path in files:
    data = open(path, "rb").read()
    # direction 1: file bytes appear verbatim in fb
    for o in windows(data, [len(data) // 4, len(data) // 2, 0x400, 0x100]):
        if fb.find(data[o:o + 32]) >= 0:
            hits += 1
            print(f"FILE->FB verbatim: {os.path.basename(path)} @{o:#x} in fb")
            break
    # direction 2: fb bytes appear verbatim in file
    for o, win in fbwins:
        if data.find(win) >= 0:
            hits += 1
            print(f"FB->FILE verbatim: fb@{o:#x} in {os.path.basename(path)}")
            break
print("verbatim hits:", hits)