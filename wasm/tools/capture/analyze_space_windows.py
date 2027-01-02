import json, collections

base = r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture"
hits = json.load(open(base + r"\bp_nz_sync_hits.json", encoding="utf-8"))
nz = json.load(open(base + r"\bp_nz_sync_nz.json", encoding="utf-8"))

# find nz bands for specific target values
def bands_for(target, tol=60):
    out = []
    start = None
    prev = None
    for n in nz:
        if abs(n["nz"] - target) <= tol:
            if start is None:
                start = n["t"]
            prev = n["t"]
        else:
            if start is not None:
                out.append((start, prev))
                start = None
    if start is not None:
        out.append((start, prev))
    # merge bands separated by < 6s
    merged = []
    for b in out:
        if merged and b[0] - merged[-1][1] < 6:
            merged[-1] = (merged[-1][0], b[1])
        else:
            merged.append(b)
    return merged

space_bands = bands_for(2906)
grad_bands = bands_for(48640)
print("space (2906) bands:", [(round(a,1), round(b,1)) for a, b in space_bands])
print("gradient (48640) bands:", [(round(a,1), round(b,1)) for a, b in grad_bands])

def in_bands(t, bands, pad=2.0):
    return any(a - pad <= t <= b + pad for a, b in bands)

sites = collections.defaultdict(lambda: collections.Counter())
for h in hits:
    key = f"{h['cs']:#06x}:{h['ip']:#06x}"
    if in_bands(h["t"], space_bands):
        sites[key]["space"] += 1
    elif in_bands(h["t"], grad_bands):
        sites[key]["gradient"] += 1
    else:
        sites[key]["other"] += 1

print("\nwriter sites classified by nz context:")
for key, c in sorted(sites.items(), key=lambda kv: -(kv[1]["space"] + kv[1]["gradient"] + kv[1]["other"])):
    print(f"  {key}: space={c['space']} gradient={c['gradient']} other={c['other']}")