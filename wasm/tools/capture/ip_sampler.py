"""Fast IP sampler for the live oracle: samples CS/IP/ES/DS at high rate and
writes JSONL; used to profile what code runs during short scene windows.

usage: python -X utf8 ip_sampler.py [port=3782] [duration_sec=300] [out=...] [hz=20]
"""
import sys, os, time, json
sys.path.insert(0, os.path.join(os.path.dirname(__file__), "..", "..", "tools"))
from mcp_oracle import Oracle

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3782
DUR = float(sys.argv[2]) if len(sys.argv) > 2 else 300.0
OUT = sys.argv[3] if len(sys.argv) > 3 else r"logs\captures\ip_fast.jsonl"
HZ = float(sys.argv[4]) if len(sys.argv) > 4 else 20.0

o = Oracle(url=f"http://localhost:{PORT}/mcp")
f = open(OUT, "a", encoding="utf8")
t0 = time.time()
n = 0
while time.time() - t0 < DUR:
    ts = time.time() - t0
    try:
        st = o.call("read_cpu_state")
        f.write(json.dumps({"t": round(ts, 3), "cs": st["CS"], "ip": st["IP"],
                            "es": st["ES"], "ds": st["DS"], "ss": st["SS"],
                            "cycles": st["Cycles"]}) + "\n")
        n += 1
        if n % 200 == 0:
            f.flush()
    except Exception as e:
        print("err", e)
        time.sleep(1)
    time.sleep(max(0.0, 1.0 / HZ - (time.time() - t0) % (1.0 / HZ)))
f.close()
print("done", n, "samples ->", OUT)