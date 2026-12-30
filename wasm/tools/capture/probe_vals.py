"""Dump distinct palette-index values+counts for selected repro dumps and oracle samples.

Usage: python probe_vals.py repro.jsonl oracle.jsonl [repro_secs] [oracle_ts]
"""
import json, re, sys, collections

repro_p, oracle_p = sys.argv[1], sys.argv[2]
want_r = set(int(x) for x in sys.argv[3].split(",")) if len(sys.argv) > 3 else None
want_o = set(float(x) for x in sys.argv[4].split(",")) if len(sys.argv) > 4 else None

def show(name, fb):
    c = collections.Counter(fb)
    nz = sum(v for k, v in c.items() if k)
    print(f"{name}: uniq={len(c)} nzbytes={nz} vals={sorted((k, v) for k, v in c.items())[:24]}")

dumps = []
cur = None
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
        show(f"repro sec={sec} clock={clock}", fb)

for ln in open(oracle_p, encoding="utf-8", errors="replace"):
    ln = ln.strip()
    if not ln:
        continue
    r = json.loads(ln)
    t = r.get("t", 0)
    if want_o is None or t in want_o:
        fb = bytes.fromhex(r.get("fb", ""))[:64000]
        show(f"oracle t={t}", fb)