import json, re
oracle_path = r'logs\captures\escsync3_oracle.jsonl'
repro_path = r'logs\captures\escsync3_repro\fbdump.jsonl'
want = {40}
oracle = {}
with open(oracle_path, 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        i = line.find('{"t"')
        if i < 0: continue
        j = json.loads(line[i:])
        s = int(j['t'])
        if s in want and s not in oracle:
            oracle[s] = bytes.fromhex(j['fb'])
pat = re.compile(r'\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)')
bufs = {s: bytearray(65536) for s in want}
with open(repro_path, 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        m = pat.match(line)
        if not m: continue
        s = int(m.group(2))
        if s not in want: continue
        p = int(m.group(3)); hx = m.group(4)
        bufs[s][p*4096:p*4096+len(hx)//2] = bytes.fromhex(hx)

o = oracle[40]; r = bytes(bufs[40])
# per-row nonzero counts and value sets
print('row: oracle_nz repro_nz oracle_vals(repr) repro_vals(repr)')
for y in range(200):
    orow = o[y*320:(y+1)*320]; rrow = r[y*320:(y+1)*320]
    ov = sorted(set(orow)); rv = sorted(set(rrow))
    if y % 1 == 0 and (len(ov) > 1 or len(rv) > 1):
        print(f'{y:3d}: {len(set(orow)):3d}v {len(set(rrow)):3d}v | o={ov[:8]} r={rv[:8]}')