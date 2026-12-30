"""Minimal MCP client for Spice86 oracle (port 3778), tolerant of stray HTTP 500."""
import json, sys, urllib.request, urllib.error

URL = "http://localhost:3778/mcp"

def rpc(method, params, notify=False, rid=1):
    body = {"jsonrpc": "2.0", "id": rid, "method": method, "params": params} if not notify else \
           {"jsonrpc": "2.0", "method": method, "params": params}
    req = urllib.request.Request(URL, data=json.dumps(body).encode(),
        headers={"Content-Type": "application/json", "Accept": "application/json, text/event-stream"})
    try:
        raw = urllib.request.urlopen(req, timeout=30).read().decode("utf-8", "replace")
    except urllib.error.HTTPError as e:
        raw = e.read().decode("utf-8", "replace")
    for line in raw.splitlines():
        if line.startswith("data:"):
            raw = line[5:].strip()
            break
    if not raw.strip():
        return None
    try:
        j = json.loads(raw)
    except Exception:
        return {"raw": raw[:2000]}
    return j

def handshake():
    rpc("initialize", {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}, rid=0)
    rpc("notifications/initialized", {}, notify=True, rid=0)

def call(name, args=None):
    j = rpc("tools/call", {"name": name, "arguments": args or {}})
    if not isinstance(j, dict):
        return j
    if "error" in j:
        return {"error": j["error"]}
    r = j.get("result", {})
    if isinstance(r, dict) and "structuredContent" in r:
        return r["structuredContent"]
    return r

if __name__ == "__main__":
    handshake()
    if len(sys.argv) > 1:
        name = sys.argv[1]
        args = json.loads(sys.argv[2]) if len(sys.argv) > 2 else {}
        print(json.dumps(call(name, args))[:4000])