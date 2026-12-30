"""Read the oracle's live segment state + window slots, ONE keep-alive connection."""
import json, sys, http.client

HOST, PORT = "localhost", 3778

conn = http.client.HTTPConnection(HOST, PORT, timeout=60)

def post(body, tag=""):
    conn.request("POST", "/mcp", body=json.dumps(body), headers={
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"})
    r = conn.getresponse()
    text = r.read().decode()
    if r.status != 200:
        print(f"!! {tag} HTTP {r.status}: {text[:300]}", file=sys.stderr)
        raise SystemExit(1)
    out = None
    for line in text.splitlines():
        if line.startswith("data:"):
            out = json.loads(line[5:].strip())
    return out

post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}}, "init")
post({"jsonrpc": "2.0", "method": "notifications/initialized"}, "initialized")

def call(name, args=None):
    r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": name, "arguments": args or {}}})
    if r is None or "error" in r:
        raise SystemExit(f"MCP error for {name}: {r}")
    res = r.get("result", {})
    return res.get("structuredContent") or res

cpu = call("read_cpu_state")
print("CPU:", json.dumps(cpu))