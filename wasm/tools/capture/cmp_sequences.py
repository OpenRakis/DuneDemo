import json, re

def runs(ids):
    out = []
    if not ids:
        return out
    cur = ids[0]; n = 1
    for x in ids[1:]:
        if x == cur:
            n += 1
        else:
            out.append((cur, n)); cur = x; n = 1
    out.append((cur, n))
    return out

# oracle dumper (old run, EMS 386 era?)
ora = [json.loads(l) for l in open(r'logs\captures\ora_bp_dump.jsonl')]
ora_ids = [h['id'] for h in ora]
ora_ts = [h['t'] for h in ora]

# repro console: hdr events
repro_ids = []
repro_ts = []
pat = re.compile(r'\[\+([\d.]+)s\].*hdr id=([0-9A-Fa-f]{3})')
for line in open(r'logs\captures\repro_hi_console.txt'):
    m = pat.search(line)
    if m:
        repro_ts.append(float(m.group(1)))
        repro_ids.append(int(m.group(2), 16))

print('oracle hits:', len(ora_ids), 't:', ora_ts[0], '->', ora_ts[-1])
print('oracle runs:', runs(ora_ids))
print()
print('repro hdr events:', len(repro_ids), 't:', repro_ts[0] if repro_ts else None, '->', repro_ts[-1] if repro_ts else None)
print('repro runs:', runs(repro_ids))
print()
# compare id multisets in time windows
import collections
def window(ids, ts, t0, t1):
    return [x for x, t in zip(ids, ts) if t0 <= t < t1]
for t0, t1 in [(0, 60), (60, 300), (300, 600), (600, 900), (900, 1200)]:
    o = window(ora_ids, ora_ts, t0, t1)
    r = window(repro_ids, repro_ts, t0, t1)
    print(f'window {t0}-{t1}s: oracle {len(o)} hits {collections.Counter(o).most_common(12)}')
    print(f'                  repro  {len(r)} hits {collections.Counter(r).most_common(12)}')