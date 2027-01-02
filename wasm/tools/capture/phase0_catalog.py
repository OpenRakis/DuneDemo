"""Phase-0 catalog builder: segment an oracle sample_ip_poll.jsonl capture
into content regimes (scene+animation+transition triplets) by framebuffer-nz
change, and attribute each regime to the executing code (CS:IP / ES) seen by
the 10 Hz IP poll.

usage: python -X utf8 phase0_catalog.py <capture.jsonl> [--gap 4.0]
"""
import json, sys
from collections import Counter

path = sys.argv[1]
gap_tol = 4.0
if "--gap" in sys.argv:
    gap_tol = float(sys.argv[sys.argv.index("--gap") + 1])

ips, fbs = [], []
for line in open(path, encoding="utf-8"):
    line = line.strip()
    if not line:
        continue
    r = json.loads(line)
    if "fb_nz" in r:
        fbs.append((r["t"], r["fb_nz"]))
    elif "cs" in r:
        ips.append(r)

fbs.sort()
ips.sort(key=lambda r: r["t"])
print(f"IP samples: {len(ips)}  fb_nz samples: {len(fbs)}  "
      f"t={ips[0]['t']:.1f}..{ips[-1]['t']:.1f}" if ips else "no data")

# --- raw run-length encode of nz ---
rl = []  # [start, value, end]
for t, v in fbs:
    if rl and rl[-1][1] == v:
        rl[-1][2] = t
    else:
        rl.append([t, v, t])
print(f"\n== raw nz RLE: {len(rl)} runs ==")
for s, v, e in rl:
    print(f"  t {s:7.1f}-{e:7.1f} ({e-s:5.1f}s)  nz={v}")

# --- merge into content regimes: a SHORT run whose value reappears within
#     gap_tol after it ends is animation flicker -> bridge it ---
regimes = []  # [start, value, end, run_count]
for i, (s, v, e) in enumerate(rl):
    short = (e - s) <= gap_tol
    resumes = False
    if short:
        for s2, v2, _e2 in rl[i + 1:]:
            if s2 - e <= gap_tol and v2 == v:
                resumes = True
                break
            if s2 - e > gap_tol:
                break
    if regimes and regimes[-1][1] == v and s - regimes[-1][2] <= gap_tol:
        regimes[-1][2] = e
        regimes[-1][3] += 1
    elif short and resumes:
        regimes.append([s, v, e, 1])
    else:
        regimes.append([s, v, e, 1])

# post-pass: merge adjacent regimes whose values are equal
merged = []
for reg in regimes:
    if merged and merged[-1][1] == reg[1]:
        merged[-1][2] = reg[2]
        merged[-1][3] += 1
    else:
        merged.append(reg)
regimes = merged

print(f"\n== content regimes (gap tol {gap_tol}s): {len(regimes)} ==")
out = []
for i, (s, v, e, runs) in enumerate(regimes):
    dur = e - s
    win = [r for r in ips if s - 0.5 <= r["t"] <= e + 0.5]
    ip_hist = Counter(f"{r['cs']:04X}:{r['ip']:04X}" for r in win)
    es_hist = Counter(f"{r['es']:04X}" for r in win)
    top_ip = ip_hist.most_common(6)
    top_es = es_hist.most_common(4)
    print(f"\n[T{i:02d}] t {s:7.1f}-{e:7.1f} ({dur:5.1f}s)  nz={v}  "
          f"runs={runs}  ipSamples={len(win)}")
    print(f"      top CS:IP: " + ", ".join(f"{k}x{n}" for k, n in top_ip))
    print(f"      top ES:   " + ", ".join(f"{k}x{n}" for k, n in top_es))
    out.append({"id": f"T{i:02d}", "t_start": round(s, 1), "t_end": round(e, 1),
                "duration": round(dur, 1), "nz": v, "runs": runs,
                "top_ips": top_ip, "top_es": top_es})

with open(path.replace(".jsonl", "-catalog.json"), "w", encoding="utf-8") as fh:
    json.dump(out, fh, indent=1)
print(f"\ncatalog written: {path.replace('.jsonl', '-catalog.json')}")