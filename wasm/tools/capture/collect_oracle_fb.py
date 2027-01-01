"""Collect oracle FB (A0000, 64000 B) every INTERVAL seconds for DURATION sec.

usage: python collect_oracle_fb.py <outdir> <port> <duration_sec> [interval_sec]
Writes <outdir>/ora_<sec>.bin (paused read -> resume).
"""
import sys, os, time, json

import http.client

outdir = sys.argv[1]
port = sys.argv[2]
duration = int(sys.argv[3])
interval = int(sys.argv[4]) if len(sys.argv) > 4 else 2
os.makedirs(outdir, exist_ok=True)

# One persistent keep-alive connection: the MCP server charges ~2.2 s of
# per-connection setup, so urllib's fresh-connection-per-call pattern caps
# collection at ~1 sample / 37 s. A persistent connection makes reads ~1000x
# faster (16x4096 B in 0.03 s measured).
HDRS = {"Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"}
_conn = http.client.HTTPConnection("localhost", port, timeout=120)


def _rpc(body):
    _conn.request("POST", "/mcp", json.dumps(body).encode(), HDRS)
    resp = _conn.getresponse()
    text = resp.read().decode("utf-8", "replace")
    if "data:" in text:
        text = "\n".join(l[5:].lstrip() for l in text.splitlines()
                         if l.startswith("data:"))
    return json.loads(text) if text.strip() else None


def call_retry(name, args, attempts=6):
    """Retry across transient server errors and dead connections."""
    global _conn
    for i in range(attempts):
        try:
            r = _rpc({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": name, "arguments": args}})
            if r is not None and "error" not in r:
                return r
        except (OSError, http.client.HTTPException):
            try:
                _conn.close()
            except OSError:
                pass
            _conn = http.client.HTTPConnection("localhost", port, timeout=120)
        time.sleep(0.5 * (i + 1))
    return None


_rpc({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "capabilities": {},
                 "clientInfo": {"name": "collect", "version": "1"}}})
_rpc({"jsonrpc": "2.0", "method": "notifications/initialized"})


t0 = time.time()
n = 0
while time.time() - t0 < duration:
    call_retry("pause_emulator", {})
    raw = bytearray()
    ok = True
    for off in range(0, 64000, 4096):
        r = call_retry("read_memory",
                       {"segment": 0xA000, "offset": off, "length": 4096})
        sc = (r or {}).get("result", {}).get("structuredContent", {})
        hexs = sc.get("Data") if isinstance(sc, dict) else None
        if not hexs:
            ok = False
            break
        raw.extend(bytes.fromhex(hexs))
    if ok:
        open(os.path.join(outdir, f"ora_{int(time.time()-t0):04d}.bin"), "wb").write(bytes(raw))
        n += 1
    call_retry("resume_emulator", {})
    time.sleep(interval)
print("collected", n, "oracle FBs into", outdir)