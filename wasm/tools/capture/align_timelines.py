"""Cross-correlate two capture timelines by downsampled-image hash.

usage: align_timelines.py <dirA> <globA> <tA> <dirB> <globB> <tB>
  tA/tB: 'idx' (filename index seconds) or 'ms' (frame t=<ms>)
Prints lag (seconds B - A) that maximizes exact-hash match count, plus
per-timestamp match table.
"""
import sys, glob, os, re, hashlib, collections
from PIL import Image


def load(pattern):
    out = []
    for p in sorted(glob.glob(pattern)):
        name = os.path.basename(p)
        im = Image.open(p).convert("RGB")
        small = im.resize((64, 40))
        h = hashlib.md5(small.tobytes()).hexdigest()[:12]
        m = re.search(r"t(\d+)", name)
        t = int(m.group(1)) if m else None
        out.append((p, t, h))
    return out


a = load(sys.argv[1])
b = load(sys.argv[4])
print("A frames:", len(a), "B frames:", len(b))

ha = collections.Counter(h for _, _, h in a)
hb = collections.Counter(h for _, _, h in b)
common = set(ha) & set(hb)
print("shared hashes:", len(common), " A-only:", len(set(ha) - set(hb)), " B-only:", len(set(hb) - set(ha)))

# Map hash -> times on each side, then find lag that aligns most pairs.
ta = collections.defaultdict(list)
for _, t, h in a:
    if h in common and t is not None:
        ta[h].append(t)
tb = collections.defaultdict(list)
for _, t, h in b:
    if h in common and t is not None:
        tb[h].append(t)

lags = collections.Counter()
for h in common:
    for x in ta[h]:
        for y in tb[h]:
            lags[y - x] += 1
for lag, n in lags.most_common(10):
    print(f"lag={lag:8d}s matches={n}")