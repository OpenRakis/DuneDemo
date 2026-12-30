"""Byte-compare repro FB vs oracle FB over rows 24-175 (content window).

Usage: python cmp_rows.py repro.jsonl oracle.jsonl <repro_sec> <oracle_t>
"""
import json, sys, collections

repro_p, oracle_p, rsec, ot = sys.argv[1], sys.argv[2], int(sys.argv[3]), float(sys.argv[4])

def get_repro(sec):
    cur = None
    out = None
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
            if int(fields.get("sec", "-1")) == sec:
                out = cur
        if cur is not None and out is not None:
            cur.extend(bytes.fromhex(hexpart))
    return bytes(out) if out else None

def get_oracle(t):
    for ln in open(oracle_p, encoding="utf-8", errors="replace"):
        ln = ln.strip()
        if not ln:
            continue
        r = json.loads(ln)
        if r.get("t") == t:
            return bytes.fromhex(r.get("fb", ""))[:64000]
    return None

a = get_repro(rsec)
b = get_oracle(ot)
if a is None or b is None:
    print("missing:", a is None, b is None)
    sys.exit(1)

print(f"repro sec={rsec} vs oracle t={ot}")
# per-row diff count over rows 24..175
diffrows = []
for r in range(200):
    ra = a[r * 320:(r + 1) * 320]
    rb = b[r * 320:(r + 1) * 320]
    d = sum(1 for x, y in zip(ra, rb) if x != y)
    if d:
        diffrows.append((r, d))
print(f"rows differing: {len(diffrows)}/200; total diff bytes={sum(d for _, d in diffrows)}")
for r, d in diffrows[:40]:
    print(f"  row {r}: {d}/320 differ")
# value-set comparison for content window
ca = collections.Counter(a[24 * 320:176 * 320])
cb = collections.Counter(b[24 * 320:176 * 320])
print("repro content vals:", sorted(ca))
print("oracle content vals:", sorted(cb))
print("overlap:", sum((ca & cb).values()), "repro total:", sum(ca.values()), "oracle total:", sum(cb.values()))