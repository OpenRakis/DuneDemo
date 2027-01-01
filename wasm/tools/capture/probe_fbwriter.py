"""Histogram the CS:IP of code that writes to the VGA FB (A000:0000) on the oracle.

Adds a MEMORY_WRITE BP at linear 0xA0000, samples writer CS:IP on hits.
usage: python probe_fbwriter.py [samples] [port]
"""
import collections
import sys
import time

sys.path.insert(0, r"wasm\tools")
from mcp_oracle import Oracle  # noqa: E402

port = sys.argv[2] if len(sys.argv) > 2 else "3778"
want = int(sys.argv[1]) if len(sys.argv) > 1 else 40
duration = int(sys.argv[3]) if len(sys.argv) > 3 else 120

o = Oracle(f"http://localhost:{port}/mcp")
addr = 0xA0000
r = o.call("add_breakpoint", {"address": addr, "type": "MEMORY_WRITE", "condition": None})
print("bp:", r)
hist = collections.Counter()
samples = 0
t0 = time.time()
while samples < want and time.time() - t0 < duration:
    st = o.call("pause_emulator")
    msg = st.get("Message", "") if isinstance(st, dict) else str(st)
    # pause returns 'Already paused' when it hit, 'Paused' when it was running
    if "Already paused" in msg:
        cs = o.call("read_cpu_state")
        sc = cs.get("structuredContent", cs) if isinstance(cs, dict) else cs
        # fields may vary; dump keys once
        if samples == 0:
            print("cpu keys:", sorted(sc.keys()) if isinstance(sc, dict) else sc)
        ip = sc.get("IP") if isinstance(sc, dict) else None
        csseg = sc.get("CS") if isinstance(sc, dict) else None
        es = sc.get("ES") if isinstance(sc, dict) else None
        di = sc.get("DI") if isinstance(sc, dict) else None
        hist[(csseg, ip, es, (di >> 8) if isinstance(di, int) else None)] += 1
        samples += 1
        o.call("resume_emulator")
    else:
        o.call("resume_emulator")
    time.sleep(0.4)
for k, v in hist.most_common(20):
    print(f"CS={k[0]:>6} IP={k[1]:>8} ES={k[2]:>6} diPage={k[3]}  x{v}")
print("samples", samples)