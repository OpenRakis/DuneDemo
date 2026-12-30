"""Sample the running oracle's VGA FB on an interval; save raw samples + stats.

usage: python oracle_timeline.py <port> <seconds> <intervalSec> <outPrefix>
Writes <outPrefix>.jsonl with one line per sample:
  {t, wall, uniq, top: [[r,g,b,count]...], fb: <hex 64000>}
FB is read from segment A000 in 4096-byte chunks (16 calls/sample).
"""
import sys, os, time, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mcp import Mcp

port = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
seconds = float(sys.argv[2]) if len(sys.argv) > 2 else 110
interval = float(sys.argv[3]) if len(sys.argv) > 3 else 2.0
prefix = sys.argv[4] if len(sys.argv) > 4 else r"logs\captures\oracle_tl"
os.makedirs(os.path.dirname(prefix) or ".", exist_ok=True)

m = Mcp(port)
# ensure RUNNING: resume unconditionally ("Already running" is fine)
r = m.call("resume_emulator")
print("resume ->", json.dumps(r)[:200])

PALETTE = None

def dac_lut():
    return [ (v*255+31)//63 for v in range(64) ]

def stats(fb):
    from collections import Counter
    c = Counter(fb)
    uniq = len(c)
    top = c.most_common(8)
    return uniq, top

out = open(prefix + ".jsonl", "w")
t0 = time.time()
next_t = t0
n = 0
while time.time() - t0 < seconds:
    ts = time.time() - t0
    next_t += interval
    fb = bytearray()
    ok = True
    for off in range(0, 64000, 4096):
        r = m.call("read_memory", {"segment": 0xA000, "offset": off, "length": 4096})
        sc = r if isinstance(r, dict) else {}
        hexs = sc.get("Data") or sc.get("data") or ""
        if not hexs:
            print("chunk failed", ts, json.dumps(r)[:200]); ok = False; break
        fb.extend(bytes.fromhex(hexs))
    if ok:
        uniq, top = stats(fb)
        rec = {"t": round(ts, 2), "uniq": uniq,
               "top": [[h, c] for h, c in top], "fb": fb.hex()}
        out.write(json.dumps(rec) + "\n"); out.flush()
        n += 1
        if n % 5 == 0:
            print(f"sample {n} t={ts:6.1f} uniq={uniq}")
    time.sleep(max(0.0, next_t - time.time()))
out.close()
print("done", n, "samples ->", prefix + ".jsonl")