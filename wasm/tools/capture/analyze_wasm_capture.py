"""Analyze a framegrab capture dir: per-second fb nz regime timeline + row profiles.

usage: python -X utf8 analyze_wasm_capture.py <captureDir> [nzBandLo=2500] [nzBandHi=3500]

Prints: regime transitions (nz changes), a per-regime row profile summary, and
flags seconds whose nz falls inside the space band (default 2500-3500).
"""
import json, os, sys, collections

d = sys.argv[1] if len(sys.argv) > 1 else r"logs\captures\wasm-fresh1"
BAND_LO = int(sys.argv[2]) if len(sys.argv) > 2 else 2500
BAND_HI = int(sys.argv[3]) if len(sys.argv) > 3 else 3500

idx = os.path.join(d, "state_index.jsonl")
rows = []
with open(idx, encoding="utf-8") as fh:
    for line in fh:
        line = line.strip()
        if line:
            rows.append(json.loads(line))

def nz_of(fname):
    p = os.path.join(d, fname)
    if not os.path.exists(p):
        return None
    with open(p, "rb") as fh:
        data = fh.read()
    return sum(1 for b in data if b), data

print("seconds:", len(rows))
prev = None
regimes = []  # (startSec, endSec, nz)
cur_start = None
cur_nz = None
space_secs = []
profiles = collections.defaultdict(list)
for r in rows:
    sec = r["sec"]
    res = nz_of(r["framebuffer"])
    if res is None:
        continue
    nz, data = res
    if nz != cur_nz:
        if cur_start is not None:
            regimes.append((cur_start, sec - 1, cur_nz))
        cur_start = sec
        cur_nz = nz
    if BAND_LO <= nz <= BAND_HI:
        space_secs.append(sec)
        if len(profiles[nz]) < 3:
            profiles[nz].append((sec, data))

print("\nNZ regimes (start-end sec, nz, duration):")
for a, b, nz in regimes:
    print("  %5d-%5d  nz=%6d  (%ds)" % (a, b, nz, b - a + 1))

print("\nSpace-band seconds:", space_secs if space_secs else "NONE")
for nz, samples in sorted(profiles.items()):
    for sec, data in samples[:1]:
        # row profile: 320-byte rows over the first 64000 bytes
        rows_nz = []
        for row in range(200):
            c = sum(1 for b in data[row * 320:(row + 1) * 320] if b)
            if c:
                rows_nz.append((row, c))
        print("  nz=%d @sec=%d rows:" % (nz, sec))
        print("   ", rows_nz[:40])

# palette presence
pals = [r.get("palette") for r in rows if r.get("palette")]
print("\npalette files:", len(pals), "first:", pals[0] if pals else None)
if pals:
    p = os.path.join(d, pals[0])
    if os.path.exists(p):
        print("  palette size:", os.path.getsize(p))