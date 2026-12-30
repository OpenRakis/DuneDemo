import re, json
import numpy as np

pat = re.compile(r'clock=(\d+) sec=(\d+) part=(\d+)/(\d+) ([0-9a-fA-F]+)')
FB = 64000
repro = {}
with open(r'C:\Users\noalm\source\repos\DuneDemo\logs\captures\wasm441c\fbdump.jsonl', encoding='utf-8', errors='replace') as f:
    for line in f:
        m = pat.search(line)
        if not m:
            continue
        sec = int(m.group(2))
        buf = repro.setdefault(sec, bytearray(FB))
        data = bytes.fromhex(m.group(5))
        off = int(m.group(3)) * len(data)
        buf[off:off + len(data)] = data

ru = np.array([len(set(bytes(repro[s]))) for s in sorted(repro)], dtype=float)
ou = np.array([json.loads(l)['uniq'] for l in open(r'C:\Users\noalm\source\repos\DuneDemo\logs\captures\oracle_tl441c.jsonl')], dtype=float)

repro3 = np.array([ru[i] for i in range(0, len(ru), 3)])
lr = np.log1p(repro3)
lo = np.log1p(ou)
lr -= lr.mean()
lo -= lo.mean()

best = None
for off in range(-90, 91):
    n = min(len(lr), len(lo))
    if off >= 0:
        a = lr[off:off + n]
        b = lo[:n]
    else:
        a = lr[:n]
        b = lo[-off:-off + n]
    m = min(len(a), len(b))
    c = float(np.mean(a[:m] * b[:m]))
    if best is None or c > best[1]:
        best = (off, c)
print('best offset (oracle_t = repro_t + off):', best)

# print aligned pair table around best
off = best[0]
print('\nrepro_t repro_u | oracle_t oracle_u')
for i in range(0, min(len(repro3), len(ou)), 2):
    j = i + off
    if 0 <= j < len(ou):
        print(f'{i*3:5d} {repro3[i]:8.0f} | {ou[j]:5.0f}   {"*" if abs(repro3[i]-ou[j])<=6 else ""}')