"""Value histograms: repro FB per sec vs oracle FB per t."""
import json, re, sys
from collections import Counter

def load_repro(path):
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

rep = load_repro(sys.argv[1])
ora = load_oracle(sys.argv[2])

def hist(fb):
    c = Counter(fb)
    return c.most_common(8)

secs = sorted(set(rep.keys()) & set(ora.keys()))
print("matched secs:", len(secs))
for sec in secs:
    if sec % 8 and sec not in (1,2,3,4):
        continue
    rh = hist(rep[sec])
    oh = hist(ora[sec])
    print("sec=%3d REPRO %s" % (sec, rh))
    print("        ORACE %s" % (oh,))