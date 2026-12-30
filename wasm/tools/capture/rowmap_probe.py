# For a given (repro_sec, oracle_sec) pair, compute for each repro FB row which
# oracle FB rows contain an exact match. Reveals vertical scale/offset mapping.
import json, re, sys

oracle_path = r'logs\captures\escsync3_oracle.jsonl'
repro_path = r'logs\captures\escsync3_repro\fbdump.jsonl'

want_o = {int(x) for x in sys.argv[1].split(',')}
want_r = {int(x) for x in sys.argv[2].split(',')}

oracle = {}
with open(oracle_path, 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        i = line.find('{"t"')
        if i < 0: continue
        j = json.loads(line[i:])
        s = int(j['t'])
        if s in want_o and s not in oracle:
            oracle[s] = bytes.fromhex(j['fb'])

pat = re.compile(r'\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)')
bufs = {s: bytearray(65536) for s in want_r}
with open(repro_path, 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        m = pat.match(line)
        if not m: continue
        s = int(m.group(2))
        if s not in want_r: continue
        p = int(m.group(3)); hx = m.group(4)
        bufs[s][p*4096:p*4096+len(hx)//2] = bytes.fromhex(hx)

def rows(fb, stride=320):
    return [bytes(fb[r*stride:(r+1)*stride]) for r in range(65536//stride)]

for rs in sorted(bufs):
    rr = rows(bytes(bufs[rs]))
    for os_ in sorted(oracle):
        orr = rows(oracle[os_])
        omap = {}
        for k, orow in enumerate(orr):
            if len(set(orow)) > 4:
                omap.setdefault(orow, []).append(k)
        mapping = []
        matched = 0
        for r, rrow in enumerate(rr):
            if len(set(rrow)) <= 4: continue
            hits = omap.get(rrow)
            if hits:
                matched += 1
                mapping.append((r, hits[:4]))
        print(f'repro={rs} vs oracle={os_}: matched {matched}/{sum(1 for x in rr if len(set(x))>4)}')
        # print first 20 mappings compressed: repro row -> oracle rows
        print('  ', mapping[:24])