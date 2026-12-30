"""Disasm 1CFC:176A, 1CFC:1817 and helpers 0BB3/0B99 on the oracle to resolve
which is the live strided-copy entry and its true semantics."""
import json, sys, http.client

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
conn = http.client.HTTPConnection("localhost", PORT, timeout=300)

def post(body):
    conn.request("POST", "/mcp", body=json.dumps(body), headers={
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"})
    r = conn.getresponse(); r.read(); return r.status

def call(name, args=None):
    conn.request("POST", "/mcp", body=json.dumps({
        "jsonrpc": "2.0", "id": 1, "method": "tools/call",
        "params": {"name": name, "arguments": args or {}}}), headers={
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"})
    r = conn.getresponse(); text = r.read().decode("utf-8", "replace")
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
      "params": {"protocolVersion": "2025-03-26",
                 "clientInfo": {"name": "cli", "version": "1.0"}}})
post({"jsonrpc": "2.0", "method": "notifications/initialized"})

def show(off, count, label):
    d = call("read_disassembly", {"segment": 0x1CFC, "offset": off, "instructionCount": count})
    print(f"===== {label} (1CFC:{off:04X}) =====")
    if isinstance(d, dict) and "Instructions" in d:
        for ins in d["Instructions"]:
            a = ins["Address"]
            print(f"{a['Offset']:04X}  {ins['Bytes']:<20} {ins['Assembly']}")
    else:
        print(json.dumps(d)[:500])

show(0x1817, 30, "live strided entry (veneer 0124/012A/0130)")
show(0x176A, 30, "repro-modeled entry")
show(0x0BB3, 30, "helper called by 1817?")
show(0x0B99, 20, "helper called by 176A?")
show(0x1807, 12, "full-frame entry")