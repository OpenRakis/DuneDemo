# Histogram oracle IPs during the space window (t=187-197) to find the driving 017E scene code.
import json, collections, sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")
LO, HI = 186.5, 198.0
ip017e = collections.Counter()
ipall = collections.Counter()
n = 0
with open(r"logs\captures\corr-ip.jsonl", encoding="utf-8") as f:
    for line in f:
        line = line.strip()
        if not line:
            continue
        try:
            r = json.loads(line)
        except json.JSONDecodeError:
            continue
        t = r.get("t")
        if t is None or t < LO or t > HI:
            continue
        ip = r.get("ip")
        cs = r.get("cs")
        if ip is None:
            continue
        n += 1
        ipall[(cs, ip)] += 1
        if cs == 0x017E:
            ip017e[ip] += 1
print(f"space-window IP samples: {n}")
print("\n=== 017E IPs during space window (count) ===")
for ip, c in ip017e.most_common(40):
    print(f"  017E:{ip:04X}  {c}")
print("\n=== all-segment IPs during space window (top 30) ===")
for (cs, ip), c in ipall.most_common(30):
    print(f"  {cs:04X}:{ip:04X}  {c}")