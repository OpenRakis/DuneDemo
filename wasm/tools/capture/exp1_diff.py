"""Plan 4.3 exp-1: diff oracle vs repro dispatched set-element id multisets.

Inputs:  logs/captures/ora_ids.json   (oracle, BP 017E:95B3, id = EBP>>1)
         logs/captures/repro_ids.json (repro, SceneSystem 9594 trace id=)
Prints per-id counts side by side and the symmetric difference of id sets.
"""
import json, collections

ora = json.load(open(r'logs\captures\ora_ids.json'))
rep = json.load(open(r'logs\captures\repro_ids.json'))

def norm(d):
    if isinstance(d, dict):
        # keys may be hex strings like "0x0" or decimal strings
        out = {}
        for k, v in d.items():
            kk = int(k, 16) if isinstance(k, str) and k.lower().startswith('0x') else int(k)
            out[kk] = out.get(kk, 0) + int(v)
        return out
    c = collections.Counter()
    for v in d:
        kk = int(v, 16) if isinstance(v, str) and v.lower().startswith('0x') else int(v)
        c[kk] += 1
    return c

o, r = norm(ora), norm(rep)
ids = sorted(set(o) | set(r))
print(f'{"id":>6} {"oracle":>8} {"repro":>8}')
for i in ids:
    print(f'{i:>6} {o.get(i,0):>8} {r.get(i,0):>8}')
print('oracle-only ids:', [hex(i) for i in sorted(set(o) - set(r))])
print('repro-only ids :', [hex(i) for i in sorted(set(r) - set(o))])
print('totals: oracle', sum(o.values()), 'repro', sum(r.values()))