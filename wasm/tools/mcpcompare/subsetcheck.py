import sys, collections

def load(path):
    d = collections.defaultdict(set)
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
            d[idx].add(val)
    return d

model = load(sys.argv[1])
oracle = load(sys.argv[2])
allidx = sorted(set(model) | set(oracle))

oracle_subset = 0          # oracle ⊆ model  (windowing-consistent)
oracle_violations = []     # oracle has values model never writes  (REAL divergence)
model_violations = 0       # model has values oracle never writes (expected: windowing)

for idx in allidx:
    m = model.get(idx, set())
    o = oracle.get(idx, set())
    if o and not o.issubset(m):
        oracle_violations.append((idx, sorted(o - m)))
    if o.issubset(m):
        oracle_subset += 1
    if m and not m.issubset(o):
        model_violations += 1

print(f"indices total            : {len(allidx)}")
print(f"indices oracle-subset-of-model : {oracle_subset}")
print(f"indices model-not-subset-of-oracle: {model_violations}  (expected: model window is larger)")
print(f"REAL violations (oracle has value model never writes): {len(oracle_violations)}")
for idx, extra in oracle_violations:
    print(f"  idx {idx:02X}: oracle-only values = {[hex(v) for v in extra]}")