import re, os, collections
import numpy as np

d = 'logs/captures/snap_fresh'
fb = {}
with open(os.path.join(d, 'fbdump.jsonl'), encoding='utf8', errors='replace') as fh:
    for l in fh:
        m = re.search(r'\[fbdump\] clock=\d+ sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)', l)
        if m:
            h = m.group(3)
            ba = fb.setdefault(int(m.group(1)), bytearray(64000))
            b = bytes.fromhex(h)
            off = int(m.group(2)) * 4000
            ba[off:off + len(b)] = b
secs = sorted(fb)
print('secs', secs[0], '..', secs[-1], len(secs))

def arr(s):
    return np.frombuffer(bytes(fb[s]), dtype=np.uint8).reshape(200, 320)

# find the transition: for each sec, count pixels != neighbors-median? Use: count of
# pixels whose index is NOT in the set of indices present in the earliest non-zero sec.
base = None
for s in secs:
    a = arr(s)
    if a.any():
        base = s
        break
print('first non-zero sec:', base)

# per-sec: distinct index count and "odd" count vs modal palette of the scene
for s in [base, base+1] + [x for x in secs if x % 20 == 0][:15]:
    a = arr(s)
    c = collections.Counter(a.ravel().tolist())
    print(f'sec={s}: distinct={len(c)} top={c.most_common(5)}')

# Geometry of noise in a late sec: pick sec with text scene noise (compare to f34704 era)
# column profile: fraction of pixels that differ from the modal index of that row
late = [x for x in secs if x >= 30]
if late:
    s = late[len(late)//2]
    a = arr(s).astype(np.int32)
    print('using sec', s)
    # per-column: number of distinct values down the column
    col_dist = [len(set(a[:, x].tolist())) for x in range(320)]
    row_dist = [len(set(a[y, :].tolist())) for y in range(200)]
    import statistics
    print('col distinct: min', min(col_dist), 'max', max(col_dist), 'median', statistics.median(col_dist))
    print('row distinct: min', min(row_dist), 'max', max(row_dist), 'median', statistics.median(row_dist))
    # print column distinct profile compressed: first 40 and where it changes
    print('col_dist[:40]', col_dist[:40])
    print('row_dist[:40]', row_dist[:40])