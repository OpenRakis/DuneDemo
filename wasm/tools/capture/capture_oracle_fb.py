"""Capture oracle VGA FB (A000:0000, 64000 B) once per second for N seconds.

usage: python capture_oracle_fb.py [seconds] [port]
Writes logs\captures\live_oracle\ora_<t>.bin
"""
import os
import sys
import time

sys.path.insert(0, r"wasm\tools")
from mcp_oracle import Oracle  # noqa: E402

secs = int(sys.argv[1]) if len(sys.argv) > 1 else 200
port = sys.argv[2] if len(sys.argv) > 2 else "3778"
out = r"logs\captures\live_oracle"
os.makedirs(out, exist_ok=True)

o = Oracle(f"http://localhost:{port}/mcp")
FB = 64000
CH = 4096
t0 = time.time()
for i in range(secs):
    frame = bytearray()
    off = 0
    while off < FB:
        n = min(CH, FB - off)
        r = o.call("read_memory", {"segment": 0xA000, "offset": off, "length": n})
        sc = r.get("structuredContent", r) if isinstance(r, dict) else r
        data = sc.get("Data") if isinstance(sc, dict) else None
        if not data:
            print("read fail at", off, r if not isinstance(r, dict) else sc)
            break
        frame += bytes.fromhex(data)
        off += n
    data = bytes(frame) if len(frame) == FB else None
    if data:
        with open(os.path.join(out, f"ora_{i:04d}.bin"), "wb") as f:
            f.write(data)
    el = time.time() - t0
    target = i + 1
    if el < target:
        time.sleep(target - el)
print("done", secs, "frames")