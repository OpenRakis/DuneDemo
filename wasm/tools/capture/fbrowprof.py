"""Row-profile of FB dumps: non-black byte count per row (200 rows x 320), run-compressed.

Usage: python fbrowprof.py repro.jsonl oracle.jsonl [repro_secs] [oracle_ts]
"""
import json, sys

repro_p, oracle_p = sys.argv[1], sys.argv[2]
want_r = set(int(x) for x in sys.argv[3].split(",")) if len(sys.argv) > 3 else None
want_o = set(float(x) for x in sys.argv[4].split(",")) if len(sys.argv) > 4 else None

def rowprof(fb):
    return [sum(1 for b in fb[r * 320:(r + 1) * 320] if b) for r in range(200)]

def show(name, rows):
    runs = []
    prev, cnt, start = None, 0, 0
    for i, v in enumerate(rows):
        if v == prev:
            cnt += 1
        else:
            if prev is not None:
                runs.append((start, cnt, prev))
            prev, cnt, start = v, 1, i
    runs.append((start, cnt, prev))
    print(f"{name}: {' '.join(f'r{s}x{n}={v}' for s, n, v in runs)}")

cur = None
dumps = []
for ln in open(repro_p, encoding="utf-8", errors="replace"):
    s = ln.strip()
    if not s.startswith("[fbdump] "):
        continue
    body = s[len("[fbdump] "):]
    hdr, hexpart = body.rsplit(" ", 1)
    fields = dict(kv.split("=", 1) for kv in hdr.split(" ") if "=" in kv)
    part = int(fields.get("part", "0").split("/")[0])
    if part == 0:
        cur = bytearray()
        dumps.append((int(fields.get("clock", 0)), fields.get("sec", "?"), cur))
    if cur is not None:
        cur.extend(bytes.fromhex(hexpart))

for clock, sec, fb in dumps:
    fb = bytes(fb)
    if len(fb) != 64000:
        continue
    if want_r is None or int(sec) in want_r:
        show(f"repro sec={sec}", rowprof(fb))

for ln in open(oracle_p, encoding="utf-8", errors="replace"):
    ln = ln.strip()
    if not ln:
        continue
    r = json.loads(ln)
    t = r.get("t", 0)
    if want_o is None or t in want_o:
        fb = bytes.fromhex(r.get("fb", ""))[:64000]
        show(f"oracle t={t}", rowprof(fb))