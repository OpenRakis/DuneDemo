"""Compare repro fbdump timeline vs oracle timeline by palette-index signatures."""
import json, re, collections, sys

repro_p = sys.argv[1] if len(sys.argv) > 1 else r"logs\captures\wasm-aligned-2026\fbdump.jsonl"
oracle_p = sys.argv[2] if len(sys.argv) > 2 else r"logs\captures\oracle_tl2.jsonl"

def sig_of(fb):
    c = collections.Counter(fb)
    return tuple(sorted(c.items(), key=lambda kv: -kv[1])[:6])

# repro: reconstruct dumps sequentially
dumps = []
cur = None
for ln in open(repro_p, encoding="utf-8", errors="replace"):
    m = re.search(r"clock=(\d+)\s+sec=([\d.]+)\s+part=(\d+)/16\s+([0-9A-Fa-f]+)", ln)
    if not m:
        continue
    part = int(m.group(3))
    if part == 0:
        cur = [int(m.group(1)), m.group(2), bytearray()]
        dumps.append(cur)
    if cur is not None:
        cur[2].extend(bytes.fromhex(m.group(4)))

print("== REPRO ==", len(dumps), "dumps")
rsigs = []
for clock, sec, fb in dumps:
    s = sig_of(fb)
    rsigs.append((clock, sec, s, len(collections.Counter(fb))))
    tops = " ".join(f"{h:02x}:{c}" for h, c in s)
    print(f"clock={clock:6d} sec={sec:>7s} uniq={len(collections.Counter(fb)):4d} top={tops}")

print("== ORACLE ==", )
osigs = []
for ln in open(oracle_p):
    r = json.loads(ln)
    fb = bytes.fromhex(r["fb"])
    s = sig_of(fb)
    osigs.append((r["t"], s, r["uniq"]))
    tops = " ".join(f"{h:02x}:{c}" for h, c in s)
    print(f"t={r['t']:6.1f} uniq={r['uniq']:4d} top={tops}")

# which oracle signatures never appear in repro, and vice versa
rset = set(s for _, _, s, _ in rsigs)
oset = set(s for _, s, _ in osigs)
print("\noracle sigs not in repro:", len(oset - rset))
for s in sorted(oset - rset, key=lambda s: -sum(c for _, c in s)):
    tops = " ".join(f"{h:02x}:{c}" for h, c in s[:4])
    print("  MISSING:", tops)
print("repro sigs not in oracle:", len(rset - oset))
for s in sorted(rset - oset, key=lambda s: -sum(c for _, c in s)):
    tops = " ".join(f"{h:02x}:{c}" for h, c in s[:4])
    print("  EXTRA  :", tops)