import json, re, sys, collections

oracle_path = sys.argv[1]
repro_path = sys.argv[2]

oracle = {}
with open(oracle_path, 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        i = line.find('{"t"')
        if i < 0: continue
        j = json.loads(line[i:])
        fb = j.get('fb')
        if fb and j['t'] not in oracle:
            oracle[int(j['t'])] = bytes.fromhex(fb)

pat = re.compile(r'\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)')
bufs = {}
with open(repro_path, 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        m = pat.match(line)
        if not m: continue
        sec = int(m.group(2))
        b = bufs.setdefault(sec, bytearray(65536))
        b[int(m.group(3))*4096:] = bytes.fromhex(m.group(4))

def rowset(fb, stride=320):
    s = set()
    for r in range(200):
        row = bytes(fb[r*stride:(r+1)*stride])
        if len(set(row)) > 4:
            s.add(row)
    return s

# For every repro sec: find oracle sec with max row overlap; report top-5
results = []
for sec in sorted(bufs):
    rs = rowset(bytes(bufs[sec]))
    if len(rs) < 5: continue
    best = []
    for osec, ofb in oracle.items():
        os_ = rowset(ofb)
        ov = len(rs & os_)
        best.append((ov, osec))
    best.sort(reverse=True)
    results.append((sec, len(rs), best[:3]))

for sec, nr, top in results:
    print(f'repro={sec} richRows={nr} bestOracle={top}')