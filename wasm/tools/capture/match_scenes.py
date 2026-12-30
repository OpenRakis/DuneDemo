"""Match repro FB dumps against oracle FB samples by palette-index histogram.

Usage: python match_scenes.py <repro-fbdump.jsonl> <oracle-tl.jsonl> [--rows]

For each repro dump: best oracle match (histogram intersection), distance,
row-profile correlation. Reports unmatched scenes on both sides.
"""
import json, re, sys, collections

repro_p = sys.argv[1]
oracle_p = sys.argv[2]
show_rows = "--rows" in sys.argv

def hist(fb):
    c = collections.Counter(fb)
    return c

def hist_intersect(a, b):
    # sum of min counts per index
    if len(a) > len(b):
        a, b = b, a
    return sum(min(c, b.get(k, 0)) for k, c in a.items())

def row_nz(fb):
    # 200 rows x 320 cols -> nonzero count per row
    return [sum(1 for b in fb[r * 320:(r + 1) * 320] if b) for r in range(200)]

# ---- repro dumps ----
dumps = []  # (clock, sec, fb)
cur = None
cur_parts = None
for ln in open(repro_p, encoding="utf-8", errors="replace"):
    s = ln.strip()
    if not s.startswith("[fbdump] "):
        continue
    body = s[len("[fbdump] "):]
    try:
        hdr, hexpart = body.rsplit(" ", 1)
    except ValueError:
        continue
    fields = dict(kv.split("=", 1) for kv in hdr.split(" ") if "=" in kv)
    part = int(fields.get("part", "0").split("/")[0])
    if part == 0:
        cur = bytearray()
        dumps.append((int(fields.get("clock", 0)), fields.get("sec", "?"), cur))
    if cur is not None and len(hexpart) > 0:
        cur.extend(bytes.fromhex(hexpart))

dumps = [(c, s, bytes(fb)) for c, s, fb in dumps if len(fb) == 64000]
print(f"repro dumps: {len(dumps)}")

# ---- oracle samples ----
oracle = []  # (t, fb)
for ln in open(oracle_p, encoding="utf-8", errors="replace"):
    ln = ln.strip()
    if not ln:
        continue
    try:
        r = json.loads(ln)
    except Exception:
        continue
    fb = bytes.fromhex(r.get("fb", ""))
    if len(fb) >= 64000:
        oracle.append((r.get("t", 0), fb[:64000]))
print(f"oracle samples: {len(oracle)}")

if not dumps or not oracle:
    sys.exit(1)

oh = [(t, hist(fb), row_nz(fb)) for t, fb in oracle]

print("\n== repro dump -> best oracle match ==")
unmatched_repro = []
for clock, sec, fb in dumps:
    h = hist(fb)
    best_t, best_idx, best_d = None, None, -1
    for oi, (t, ohh, _) in enumerate(oh):
        d = hist_intersect(h, ohh)
        if d > best_d:
            best_d, best_t, best_idx = d, t, oi
    total = sum(h.values())
    frac = best_d / max(total, 1)
    rn = row_nz(fb)
    onz = oh[best_idx][2] if best_idx is not None else None
    rowcorr = None
    if onz:
        # correlation of row nonzero profiles
        import statistics
        mr = statistics.mean(rn); mo = statistics.mean(onz)
        num = sum((a - mr) * (b - mo) for a, b in zip(rn, onz))
        den = (sum((a - mr) ** 2 for a in rn) * sum((b - mo) ** 2 for b in onz)) ** 0.5
        rowcorr = num / den if den else None
    print(f"clock={clock:>9} sec={sec:>6} uniq={len(h):3d} nz={sum(1 for b in fb if b):6d} "
          f"-> oracle t={best_t:>6} overlap={frac:5.2%} rowcorr={rowcorr if rowcorr is None else round(rowcorr,3)}")
    if frac < 0.5:
        unmatched_repro.append((clock, sec, fb))

print(f"\nunmatched repro dumps (overlap<50%): {len(unmatched_repro)}")

# ---- oracle samples with no repro counterpart ----
rh = [hist(fb) for _, _, fb in dumps]
print("\n== oracle samples with poor repro coverage ==")
for t, ohh, _ in oh:
    best = max((hist_intersect(ohh, rhh) / max(sum(ohh.values()), 1) for rhh in rh), default=0)
    if best < 0.5:
        tops = " ".join(f"{k:02x}:{v}" for k, v in ohh.most_common(4))
        print(f"  oracle t={t:>6} uniq={len(ohh):3d} bestReproOverlap={best:5.2%} top={tops}")

if show_rows and unmatched_repro:
    clock, sec, fb = unmatched_repro[0]
    print(f"\n== row profile of first unmatched repro dump (clock={clock} sec={sec}) ==")
    rn = row_nz(fb)
    for r in range(0, 200, 4):
        print(f"row {r:3d}: nz={rn[r]:3d}")