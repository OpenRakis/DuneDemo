# For each repro sec, take a few distinctive rows and search for them anywhere
# in each oracle sec's 64000B FB (substring search). Row-aligned vs shifted tells
# us whether repro data exists in oracle at all.
import json, re, sys, collections

oracle_path = sys.argv[1]
repro_path = sys.argv[2]

oracle = {}  # sec -> fb bytes
with open(oracle_path, 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        i = line.find('{"t"')
        if i < 0: continue
        try:
            j = json.loads(line[i:])
        except Exception:
            continue
        sec = int(j['t'])
        fb = j.get('fb')
        if fb and sec not in oracle:
            oracle[sec] = bytes.fromhex(fb)

repro = {}
pat = re.compile(r'\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)')
bufs = {}
with open(repro_path, 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        m = pat.match(line)
        if not m: continue
        sec = int(m.group(2)); part = int(m.group(3)); hx = m.group(4)
        b = bufs.setdefault(sec, bytearray(65536))
        b[part*4096:part*4096+len(hx)//2] = bytes.fromhex(hx)
repro = dict(bufs)

print('oracle secs', len(oracle), 'repro secs', len(repro))
# rows: 200 rows of 320 bytes at row*320 (FB row stride assumed 320)
def rows_of(fb, stride=320):
    return [bytes(fb[r*stride:(r+1)*stride]) for r in range(200)]

# take repro secs spread across run, compare vs best-match oracle sec
for sec in sorted(repro):
    if sec % 40: continue
    rfb = bytes(bufs[sec][:65536])
    rrows = rows_of(rfb)
    # distinct nontrivial rows
    sig = [r for r in rrows if len(set(r)) > 4]
    if not sig: 
        print(f'sec={sec}: no rich rows'); continue
    best = None
    for osec, ofb in oracle.items():
        found = 0
        for r in sig[:40]:
            if ofb.find(r) >= 0: found += 1
        if best is None or found > best[1]: best = (osec, found)
    print(f'repro sec={sec}: richRows={len(sig)} bestOracleSec={best[0]} found={best[1]}/{min(len(sig),40)}')