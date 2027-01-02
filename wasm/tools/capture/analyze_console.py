# analyze_console.py — summarize a console_all.mjs capture for freeze/progression checks.
# Usage: python -X utf8 analyze_console.py <jsonl> [more...]
import json, re, sys, collections

def load(path):
    out = []
    with open(path, encoding='utf-8') as f:
        for line in f:
            line = line.strip()
            if not line:
                continue
            try:
                out.append(json.loads(line))
            except Exception:
                pass
    return out

def summarize(path):
    L = load(path)
    txt = [x.get('text', '') for x in L]
    print(f"=== {path} ===")
    print("lines", len(txt))
    pe = [t for t in txt if 'pageerror' in t.lower()]
    # open MISS paths (freeze signature)
    miss = [t for t in txt if 'open MISS' in t]
    paths = collections.Counter()
    for t in miss:
        m = re.search(r"path='([^']+)'", t)
        if m:
            paths[m.group(1)] += 1
    print("open MISS total", len(miss), "paths:", dict(paths))
    frm = [t for t in txt if 'frm1' in t.lower() or 'frm2' in t.lower() or 'frm3' in t.lower()]
    print("frm* mentions", len(frm))
    # engine time progression from [stage] t=NNN
    ts = []
    for t in txt:
        m = re.search(r't=(\d+)', t)
        if m:
            ts.append(int(m.group(1)))
    if ts:
        print("engine t max", max(ts), "min", min(ts))
    # frame lines
    frames = [t for t in txt if t.startswith('[frame]')]
    print("frame lines", len(frames))
    if frames:
        print("  first:", frames[0][:90])
        print("  last :", frames[-1][:90])
    # fbdump lines
    fbd = [t for t in txt if t.startswith('[fbdump]')]
    print("fbdump lines", len(fbd))
    if fbd:
        print("  last:", fbd[-1][:90])
    # distinct [stage] scene ids seen
    stages = collections.Counter()
    for t in txt:
        m = re.search(r'\[stage\] t=\d+ (s\d+)[<>]', t)
        if m:
            stages[m.group(1)] += 1
    print("stage ids:", dict(stages.most_common(20)))

for p in sys.argv[1:]:
    summarize(p)