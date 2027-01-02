import json, collections, sys

base = r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture"
hits = json.load(open(base + r"\bp_nz_sync_hits.json", encoding="utf-8"))
nz = json.load(open(base + r"\bp_nz_sync_nz.json", encoding="utf-8"))

print("hits:", len(hits), "nz:", len(nz))
if hits:
    print("hit time span:", hits[0]["t"], "->", hits[-1]["t"])
if nz:
    print("nz time span:", nz[0]["t"], "->", nz[-1]["t"])

# Group hits by (cs, ip) writer site
sites = collections.defaultdict(list)
for h in hits:
    sites[(h["cs"], h["ip"])].append(h)

print("\nwriter sites (cs:ip count, first/last t, es/ds during hit, asm head):")
for (cs, ip), hs in sorted(sites.items(), key=lambda kv: -len(kv[1])):
    ts = [h["t"] for h in hs]
    es = collections.Counter(h["es"] for h in hs)
    ds = collections.Counter(h["ds"] for h in hs)
    asm = hs[0].get("asm", "")[:100].replace("\n", " | ")
    print(f"  {cs:#06x}:{ip:#06x} n={len(hs)} t=[{min(ts):.1f},{max(ts):.1f}] es={dict(es.most_common(3))} ds={dict(ds.most_common(3))}")
    print(f"      asm: {asm}")

# nz histogram and nz bands
nzvals = collections.Counter(n["nz"] for n in nz)
print("\nnz histogram (top):", nzvals.most_common(10))

# find nz>=2500 bands (space)
bands = []
start = None
prev_t = None
for n in nz:
    if n["nz"] >= 2500:
        if start is None:
            start = n["t"]
        prev_t = n["t"]
    else:
        if start is not None:
            bands.append((start, prev_t))
            start = None
if start is not None:
    bands.append((start, prev_t))
print("high-nz bands (>=2500):", bands[:20])

# for each hit time, nearest nz sample
def nearest_nz(t):
    best = None
    for n in nz:
        if best is None or abs(n["t"] - t) < abs(best["t"] - t):
            best = n
    return best["nz"] if best else None

print("\nhit-time nz correlation per site:")
for (cs, ip), hs in sorted(sites.items(), key=lambda kv: -len(kv[1])):
    nzs = collections.Counter(nearest_nz(h["t"]) for h in hs)
    print(f"  {cs:#06x}:{ip:#06x} n={len(hs)} nz-at-hit: {nzs.most_common(6)}")