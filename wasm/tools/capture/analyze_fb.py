"""Analyze frames.jsonl (engine FB, palette-mapped RGB24). usage: python analyze_fb.py [path]"""
import sys, base64, collections
path = sys.argv[1] if len(sys.argv) > 1 else r"logs\captures\sync-wasm\frames.jsonl"
W, H = 320, 200
rows = []
with open(path, "r", encoding="utf-8", errors="replace") as f:
    for line in f:
        line = line.strip()
        if not line.startswith("[frame] "):
            continue
        parts = line[len("[frame] "):].split(" ", 1)
        if len(parts) < 2:
            continue
        try:
            raw = base64.b64decode(parts[1].strip())
        except Exception:
            continue
        if len(raw) >= W * H * 3:
            rows.append((parts[0], raw))
print(f"decoded {len(rows)} frames")
stats = []
for tpart, raw in rows:
    cnt = collections.Counter()
    for j in range(0, len(raw), 3):
        cnt[(raw[j], raw[j+1], raw[j+2])] += 1
    nonblack = sum(v for k, v in cnt.items() if k != (0, 0, 0))
    stats.append((tpart, len(cnt), nonblack, cnt))
stats.sort(key=lambda s: s[1], reverse=True)
print("=== top 10 frames by distinct colors ===")
for tpart, n, nb, cnt in stats[:10]:
    print(f"{tpart} colors={n} nonblack={nb} top={cnt.most_common(5)}")
buck = collections.Counter()
for tpart, n, nb, cnt in stats:
    buck[min(n, 80)] += 1
print("=== color-count histogram ===")
for k in sorted(buck):
    print(f"  colors={k}: {buck[k]}")
if stats:
    tpart, n, nb, cnt = stats[0]
    raw = [r for (tp, r) in rows if tp == tpart][0]
    uniq = sorted(cnt.keys(), key=lambda c: sum(c))
    chars = " .:-=+*#%@"
    cmap = {c: chars[min(k, len(chars)-1)] for k, c in enumerate(uniq)}
    print(f"=== coarse map (8x8 blocks) of {tpart} colors={n} ===")
    for by in range(0, H, 8):
        s = ""
        for bx in range(0, W, 8):
            rs=gs=bs=nn=0
            for y in range(by, min(by+8,H)):
                for x in range(bx, min(bx+8,W)):
                    j=(y*W+x)*3; rs+=raw[j]; gs+=raw[j+1]; bs+=raw[j+2]; nn+=1
            s += cmap.get((rs//nn,gs//nn,bs//nn),"?")
        print(s)