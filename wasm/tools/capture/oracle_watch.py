"""Sample the oracle's video state + screenshot on an interval.

usage: oracle_watch.py <port> <seconds> <outPrefix> <intervalSec>
Writes <outPrefix>_state.log (video state samples) and <outPrefix>_tNNN.png shots.
"""
import sys, time, json, base64, os, urllib.request

port = sys.argv[1] if len(sys.argv) > 1 else "3778"
seconds = int(sys.argv[2]) if len(sys.argv) > 2 else 120
prefix = sys.argv[3] if len(sys.argv) > 3 else r"logs\captures\oracle_watch"
interval = float(sys.argv[4]) if len(sys.argv) > 4 else 5.0
os.makedirs(os.path.dirname(prefix) or ".", exist_ok=True)

URL = f"http://localhost:{port}/mcp"
HDRS = {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"}


def post(body):
    req = urllib.request.Request(URL, data=json.dumps(body).encode(), headers=HDRS)
    try:
        with urllib.request.urlopen(req, timeout=30) as r:
            text = r.read().decode("utf-8", "replace")
    except urllib.error.HTTPError as e:  # initialize returns 500 on this build; tolerate
        text = e.read().decode("utf-8", "replace") if e.fp else ""
    if "data:" in text:
        text = "\n".join(l[5:].lstrip() for l in text.splitlines() if l.startswith("data:"))
    try:
        return json.loads(text) if text.strip() else None
    except json.JSONDecodeError:
        return None


def call(name, args=None):
    return post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                 "params": {"name": name, "arguments": args or {}}})


# handshake
post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}})
post({"jsonrpc": "2.0", "method": "notifications/initialized"})

t0 = time.time()
i = 0
with open(prefix + "_state.log", "w", encoding="utf-8") as log:
    while time.time() - t0 < seconds:
        t = time.time() - t0
        r = call("read_video_state_detailed")
        res = r.get("result") if r else None
        sc = None
        if res:
            sc = res.get("structuredContent") or (res.get("content") or [{}])[0].get("data")
        log.write(f"t={t:.1f} state={json.dumps(sc)[:400]}\n")
        log.flush()
        r = call("screenshot")
        res = r.get("result") if r else None
        if res:
            content = res.get("content") or []
            data = None
            for c in content:
                if c.get("type") == "image" or c.get("data"):
                    data = c.get("data")
            if data:
                with open(f"{prefix}_t{int(t):04d}.png", "wb") as f:
                    f.write(base64.b64decode(data))
        time.sleep(max(0.0, interval - (time.time() - t0)))
print("done")