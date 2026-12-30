"""Read the engine far-pointer table entries 4430..4444 from the oracle and
disassemble each target. Engine DS window = 0x0D48 (verified: slots at 5FEC
read back as 30D4/A000/30D4/0000/2134)."""
import json, sys, http.client

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
conn = http.client.HTTPConnection("localhost", PORT, timeout=300)

def post(body):
    conn.request("POST", "/mcp", body=json.dumps(body), headers={
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"})
    r = conn.getresponse(); r.read(); return r.status

def call(name, args=None):
    conn.request("POST", "/mcp", body=json.dumps({"jsonrpc": "2.0", "id": 1,
        "method": "tools/call", "params": {"name": name, "arguments": args or {}}}),
        headers={"Content-Type": "application/json",
                 "Accept": "application/json, text/event-stream"})
    r = conn.getresponse()
    text = r.read().decode("utf-8", "replace")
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

r = call("read_memory", {"segment": 0x0D48, "offset": 0x4430, "length": 20})
data = r.get("Data") if isinstance(r, dict) else None
print("table 4430..4444 raw:", data)
if data:
    b = bytes.fromhex(data) if isinstance(data, str) else bytes(data)
    for i in range(0, len(b) - 3, 4):
        off = int.from_bytes(b[i:i+2], "little")
        seg = int.from_bytes(b[i+2:i+4], "little")
        print(f"  [{0x4430+i:04X}] = {seg:04X}:{off:04X}")

for entry in (0x4430, 0x4434, 0x4438, 0x443C, 0x4440):
    r = call("read_memory", {"segment": 0x0D48, "offset": entry, "length": 4})
    d = r.get("Data") if isinstance(r, dict) else None
    if d:
        b = bytes.fromhex(d) if isinstance(d, str) else bytes(d)
        off = int.from_bytes(b[0:2], "little"); seg = int.from_bytes(b[2:4], "little")
        print(f"[{entry:04X}] -> {seg:04X}:{off:04X}")
        # disasm 6 instructions at the target
        r2 = call("read_disassembly", {"segment": seg, "offset": off, "instructionCount": 8})
        print("   disasm:", json.dumps(r2)[:400])