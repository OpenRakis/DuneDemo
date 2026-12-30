"""fbstat_next.py — assemble repro fbdump.jsonl frames and profile them.

usage: python -X utf8 fbstat_next.py [fbdump.jsonl] [maxSecondsPrinted]
Reports per-second: bytes, nonzero, value-population buckets, row-nonzero
profile signature, and whether the frame changed vs the previous second.
"""
import re, sys, collections

path = sys.argv[1] if len(sys.argv) > 1 else r'logs\captures\wasm\fbdump.jsonl'
maxp = int(sys.argv[2]) if len(sys.argv) > 2 else 12

pat = re.compile(r'\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)')
frames = collections.defaultdict(bytearray)
parts = collections.defaultdict(set)
with open(path, encoding='utf-8', errors='replace') as f:
    for line in f:
        m = pat.match(line.strip())
        if not m:
            continue
        sec = int(m.group(2)); part = int(m.group(3)); hx = m.group(4)
        raw = bytes.fromhex(hx)
        buf = frames[sec]
        off = part * 4000
        if len(buf) < off + len(raw):
            buf.extend(bytearray(off + len(raw) - len(buf)))
        buf[off:off + len(raw)] = raw
        parts[sec].add(part)

secs = sorted(frames)
print('seconds present:', len(secs), 'range', secs[0], '-', secs[-1])
incomplete = [s for s in secs if len(parts[s]) < 16]
print('incomplete seconds:', incomplete[:20], ('...' if len(incomplete) > 20 else ''))

def profile(buf):
    n = len(buf)
    nz = sum(1 for b in buf if b)
    b1 = sum(1 for b in buf if b <= 15)          # raw-nibble signature band
    b2 = sum(1 for b in buf if 16 <= b <= 63)
    b3 = sum(1 for b in buf if 64 <= b <= 127)
    b4 = sum(1 for b in buf if b >= 128)
    rows = [0] * 200
    for y in range(200):
        c = 0
        base = y * 320
        for x in range(base, base + 320):
            if buf[x]:
                c += 1
        rows[y] = c
    return nz, b1, b2, b3, b4, rows

prev = None
show = secs[-maxp:] if len(secs) > maxp else secs
for s in show:
    buf = frames[s]
    nz, b1, b2, b3, b4, rows = profile(buf)
    sig = tuple(rows)
    changed = '-' if prev is None else ('SAME' if sig == prev else 'chg')
    # summarize row profile: count rows that are fully 320 / partially / empty
    full = sum(1 for r in rows if r == 320)
    empty = sum(1 for r in rows if r == 0)
    prev = sig
    print(f'sec={s:4d} len={len(buf)} nz={nz:6d} <=15:{b1:6d} 16-63:{b2:6d} 64-127:{b3:6d} >=128:{b4:6d} rowsFull={full:3d} rowsEmpty={empty:3d} {changed}')
