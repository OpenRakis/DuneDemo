"""Compare repro fbdump FBs vs oracle oracle_tl FBs: per-second stats + row profile."""
import json, re, sys
from collections import Counter

def load_repro(path):
    # fbdump lines: [fbdump] clock=N sec=S part=P/16 <hex>
    parts = {}
    pat = re.compile(r'\[fbdump\] clock=\d+ sec=(\d+) part=(\d+)/16 ([0-9a-fA-F]+)')
    with open(path, 'r', encoding='utf-8', errors='replace') as f:
        for line in f:
            m = pat.search(line)
            if m:
                sec, part, hx = int(m.group(1)), int(m.group(2)), m.group(3)
                parts.setdefault(sec, {})[part] = bytes.fromhex(hx)
    out = {}
    for sec, pd in parts.items():
        if len(pd) == 16:
            out[sec] = b''.join(pd[i] for i in range(16))
    return out

def load_oracle(path):
    out = {}
    with open(path, 'r', encoding='utf-8', errors='replace') as f:
        for line in f:
            try:
                o = json.loads(line)
            except Exception:
                continue
            out[o['t']] = bytes.fromhex(o['fb'])
    return out

def rowstats(fb):
    # 320 bytes/row, 200 rows
    rows = []
    for r in range(200):
        row = fb[r*320:(r+1)*320]
        nz = sum(1 for b in row if b)
        uniq = len(set(row))
        rows.append((nz, uniq))
    return rows

def summarize(fb):
    nz = sum(1 for b in fb if b)
    uniq = len(set(fb))
    rows = rowstats(fb)
    rich = [r for r, (nzr, u) in enumerate(rows) if nzr > 100]
    return nz, uniq, (min(rich), max(rich)) if rich else None

rep = load_repro(sys.argv[1])
ora = load_oracle(sys.argv[2])
print("repro secs:", sorted(rep.keys())[:5], "...", sorted(rep.keys())[-5:] if rep else None)
print("oracle ts:", sorted(ora.keys())[:5], "...", sorted(ora.keys())[-5:] if ora else None)
print()
print("sec | repro nz/uniq/rich | ora nz/uniq/rich (t=sec)")
for sec in sorted(rep.keys()):
    if sec % 4 and sec not in (1,2,3):
        continue
    rfb = rep[sec]
    ofb = ora.get(sec)
    rn, ru, rr = summarize(rfb)
    line = "%4d | %6d %4d %s" % (sec, rn, ru, rr)
    if ofb is not None:
        on, ou, orr = summarize(ofb)
        line += " | %6d %4d %s" % (on, ou, orr)
    print(line)