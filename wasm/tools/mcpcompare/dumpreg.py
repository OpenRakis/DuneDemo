import sys, collections

def load(path):
    d = collections.defaultdict(set)
    counts = collections.defaultdict(int)
    with open(path) as f:
        for line in f:
            line = line.strip()
            if not line: continue
            parts = line.split(':')
            if len(parts) < 2: continue
            try:
                idx = int(parts[0], 16); val = int(parts[1], 16)
            except ValueError:
                continue
            d[idx].add(val); counts[idx]+=1
    return d, counts

model, mcount = load(sys.argv[1])
oracle, ocount = load(sys.argv[2])
regs = [int(x,16) for x in sys.argv[3].split(',')]
for idx in regs:
    m = sorted(model.get(idx,set())); o = sorted(oracle.get(idx,set()))
    print(f"=== idx 0x{idx:02X}  (model {mcount.get(idx,0)} writes / {len(m)} distinct ; oracle {ocount.get(idx,0)} writes / {len(o)} distinct) ===")
    print(f"  model  : {[hex(v) for v in m]}")
    print(f"  oracle : {[hex(v) for v in o]}")
    print(f"  oracle-only: {[hex(v) for v in o if v not in model.get(idx,set())]}")
    print(f"  model-only : {[hex(v) for v in m if v not in oracle.get(idx,set())]}")