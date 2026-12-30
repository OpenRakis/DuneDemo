"""Collect oracle FB (A0000, 64000 B) every INTERVAL seconds for DURATION sec.

usage: python collect_oracle_fb.py <outdir> <port> <duration_sec> [interval_sec]
Writes <outdir>/ora_<sec>.bin (paused read -> resume).
"""
import sys, os, time

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mcpcli

outdir = sys.argv[1]
port = sys.argv[2]
duration = int(sys.argv[3])
interval = int(sys.argv[4]) if len(sys.argv) > 4 else 2
os.makedirs(outdir, exist_ok=True)
mcpcli.handshake(port)
post = mcpcli.post

t0 = time.time()
n = 0
while time.time() - t0 < duration:
    post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
          "params": {"name": "pause_emulator", "arguments": {}}})
    raw = bytearray()
    ok = True
    for off in range(0, 64000, 4096):
        r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                  "params": {"name": "read_memory",
                             "arguments": {"segment": 0xA000, "offset": off, "length": 4096}}})
        sc = (r or {}).get("result", {}).get("structuredContent", {})
        hexs = sc.get("Data") if isinstance(sc, dict) else None
        if not hexs:
            ok = False
            break
        raw.extend(bytes.fromhex(hexs))
    if ok:
        open(os.path.join(outdir, f"ora_{int(time.time()-t0):04d}.bin"), "wb").write(bytes(raw))
        n += 1
    post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
          "params": {"name": "resume_emulator", "arguments": {}}})
    time.sleep(interval)
print("collected", n, "oracle FBs into", outdir)