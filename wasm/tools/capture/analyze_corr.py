# Correlate watchpoint writer first-appearance times with the oracle nz/IP timeline
# from a single paired run (corr-watches.jsonl + corr-ip.jsonl).
import json, collections, sys, io

sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")

# --- writers: first_t per (cs,ip) ---
first = {}
counts = collections.Counter()
es_by_ip = collections.defaultdict(collections.Counter)
with open(r"logs\captures\corr-watches.jsonl", encoding="utf-8") as f:
    for line in f:
        line = line.strip()
        if not line:
            continue
        try:
            ev = json.loads(line)
        except json.JSONDecodeError:
            continue
        t = ev.get("t")
        cs = ev.get("cs", 0)
        ip = ev.get("ip", 0)
        es = ev.get("es", 0)
        key = (cs, ip)
        counts[key] += 1
        es_by_ip[key][es] += 1
        if key not in first or t < first[key]:
            first[key] = t

print("=== writer first-appearance timeline (t from probe start) ===")
for key in sorted(first, key=lambda k: first[k]):
    cs, ip = key
    esstr = ",".join(f"{e:04X}x{n}" for e, n in es_by_ip[key].most_common(3))
    print(f"  t={first[key]:8.2f}  {cs:04X}:{ip:04X}  hits={counts[key]:6d}  ES=[{esstr}]")

# --- nz timeline from ip poll ---
nz_events = []
ip_hist = collections.Counter()
with open(r"logs\captures\corr-ip.jsonl", encoding="utf-8") as f:
    for line in f:
        line = line.strip()
        if not line:
            continue
        try:
            rec = json.loads(line)
        except json.JSONDecodeError:
            continue
        t = rec.get("t")
        nz = rec.get("fb_nz")
        ip = rec.get("ip")
        cs = rec.get("cs")
        if nz is not None:
            nz_events.append((t, nz))
        if ip is not None:
            ip_hist[(cs, ip)] += 1

nz_events.sort()
print("\n=== nz timeline (t, nz) — transitions only ===")
prev = None
for t, nz in nz_events:
    if nz != prev:
        print(f"  t={t:8.2f}  nz={nz}")
        prev = nz

print("\n=== hot oracle IPs overall (top 25) ===")
for (cs, ip), n in ip_hist.most_common(25):
    print(f"  {cs:04X}:{ip:04X}  {n}")