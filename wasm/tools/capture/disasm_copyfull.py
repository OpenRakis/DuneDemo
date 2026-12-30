"""Disasm the oracle's 1CFC veneers + CopyFullFrame candidate bodies."""
import json, sys, http.client

conn = http.client.HTTPConnection("localhost", 3778, timeout=120)

def post(body):
    conn.request("POST", "/mcp", body=json.dumps(body), headers={
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"})
    r = conn.getresponse(); r.read()

def call(name, args=None):
    conn.request("POST", "/mcp", body=json.dumps({"jsonrpc": "2.0", "id": 1,
        "method": "tools/call", "params": {"name": name, "arguments": args or {}}}),
        headers={"Content-Type": "application/json",
                 "Accept": "application/json, text/event-stream"})
    r = conn.getresponse()
    text = r.read().decode("utf-8", "replace")
    if r.status != 200:
        return {"http": r.status}
    out = None
    for line in text.splitlines():
        if line.startswith("data:"):
            out = json.loads(line[5:].strip()); break
    if out is None and text.strip():
        out = json.loads(text)
    if out and "error" in out:
        return {"err": out["error"]}
    res = out.get("result", {}) if out else {}
    return res.get("structuredContent") or res

post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}})
post({"jsonrpc": "2.0", "method": "notifications/initialized"})

def dis(off, n):
    r = call("read_disassembly", {"segment": 0x1CFC, "offset": off, "instructionCount": n})
    print(f"--- 1CFC:{off:04X} ---")
    print(json.dumps(r)[:4000])

# veneers
dis(0x0121, 6)
dis(0x0127, 6)
dis(0x012D, 6)
# bodies
dis(0x1759, 12)
dis(0x1807, 12)
dis(0x1815, 8)
dis(0x1817, 8)