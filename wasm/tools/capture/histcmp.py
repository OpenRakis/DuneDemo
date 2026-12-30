import json, re, sys, collections

oracle_path = sys.argv[1]
repro_path = sys.argv[2]

def hist(fb):
    c = collections.Counter(fb)
    return c

oracle_h = collections.Counter()
oracle_uniq = {}
with open(oracle_path, 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        i = line.find('{"t"')
        if i < 0: continue
        j = json.loads(line[i:])
        fb = j.get('fb')
        if not fb: continue
        sec = int(j['t'])
        if sec in oracle_uniq: continue
        b = bytes.fromhex(fb)
        oracle_uniq[sec] = len(set(b))
        oracle_h.update(b)

pat = re.compile(r'\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)')
bufs = {}
with open(repro_path, 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        m = pat.match(line)
        if not m: continue
        sec = int(m.group(2))
        if sec in bufs: continue
        b = bytearray(65536)
        bufs[sec] = b
        # only accumulate first occurrence per sec
print('sampled secs')
with open(repro_path, 'r', encoding='utf8', errors='replace') as f:
    seen=set()
    for line in f:
        m = pat.match(line)
        if not m: continue
        sec = int(m.group(2))
        if sec in seen: continue
        seen.add(sec)
        part=int(m.group(3)); hx=m.group(4)
        if part==0:
            pass
# simpler: reconstruct per sec fully for a few secs of interest
import collections as C2
want = {40,120,160,200,240,280,320,400}
bufs2={}
with open(repro_path,'r',encoding='utf8',errors='replace') as f:
    for line in f:
        m=pat.match(line)
        if not m: continue
        sec=int(m.group(2))
        if sec not in want: continue
        part=int(m.group(3)); hx=m.group(4)
        b=bufs2.setdefault(sec,bytearray(65536))
        b[part*4096:part*4096+len(hx)//2]=bytes.fromhex(hx)

print('ORACLE uniq-per-frame distribution:')
u=collections.Counter(oracle_uniq.values())
print(sorted(u.items())[:10], '...', sorted(u.items())[-5:])
print('ORACLE value histogram top15:')
print(oracle_h.most_common(15))
for sec in sorted(want):
    b=bytes(bufs2.get(sec,b''))
    h=collections.Counter(b)
    print(f'repro sec={sec} uniq={len(h)} top8={h.most_common(8)}')