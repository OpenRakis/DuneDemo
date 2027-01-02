# Focus: which watched addresses receive writes DURING the space window (nz=2906)?
import json, collections, sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")

LO, HI = 185.0, 200.5
ev = collections.Counter()
es_by = collections.defaultdict(collections.Counter)
tmin = {}
tmax = {}
with open(r"logs\captures\corr-watches.jsonl", encoding="utf-8") as f:
    for line in f:
        line = line.strip()
        if not line:
            continue
        try:
            e = json.loads(line)
        except json.JSONDecodeError:
            continue
        t = e.get("t")
        if t is None or t < LO or t > HI:
            continue
        key = (e.get("cs", 0), e.get("ip", 0))
        ev[key] += 1
        es_by[key][e.get("es", 0)] += 1
        tmin[key] = min(tmin.get(key, 1e9), t)
        tmax[key] = max(tmax.get(key, -1), t)

print(f"=== watch events with t in [{LO},{HI}] (space window) ===")
for key in sorted(ev, key=lambda k: tmin[k]):
    cs, ip = key
    ess = ",".join(f"{x:04X}x{n}" for x, n in es_by[key].most_common(3))
    print(f"  {cs:04X}:{ip:04X}  n={ev[key]:5d}  t=[{tmin[key]:.2f},{tmax[key]:.2f}]  ES=[{ess}]")

# Also: total watched-event count per second across the whole run, to see the space window quiet
print("\n=== watched writes per second (whole run) ===")
persec = collections.Counter()
with open(r"logs\captures\corr-watches.jsonl", encoding="utf-8") as f:
    for line in f:
        line = line.strip()
        if not line:
            continue
        try:
            e = json.loads(line)
        except json.JSONDecodeError:
            continue
        t = e.get("t")
        if t is None:
            continue
        persec[int(t)] += 1
for s in sorted(persec):
    bar = "#" * min(60, persec[s])
    mark = "  <-- SPACE nz=2906" if 187 <= s <= 197 else ""
    print(f"  t={s:4d}s  n={persec[s]:5d}  {bar}{mark}")