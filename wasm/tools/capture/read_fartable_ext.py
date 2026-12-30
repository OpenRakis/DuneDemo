"""Read the engine far-pointer table DS:0x4430..0x4460 (0x0D48 segment) on the oracle,
resolve each far pointer into the 1CFC veneer, and disasm the veneer stubs to find
which blit (1807/1817/other) each table entry reaches."""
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

def rd_hex(seg, off, length):
    r = call("read_memory", {"segment": seg, "offset": off, "length": length})
    if isinstance(r, dict) and "err" not in r:
        for k in ("Data", "data", "Bytes", "bytes", "Hex", "hex", "Value", "value"):
            if k in r:
                v = r[k]
                if isinstance(v, str):
                    return bytes.fromhex(v.replace(" ", ""))
                return bytes(v)
    return None

# table at DS:0x4430, 8 entries of 4 bytes
tab = rd_hex(0x0D48, 0x4430, 8 * 4)
print("table 4430..4450 raw:", tab.hex(" ") if tab else None)
if tab:
    for i in range(8):
        off = tab[i * 4] | (tab[i * 4 + 1] << 8)
        seg = tab[i * 4 + 2] | (tab[i * 4 + 3] << 8)
        print(f"[{0x4430 + i*4:04X}] = {seg:04X}:{off:04X}")

# disasm veneer region 1CFC:0100..0180
dis = call("read_disassembly", {"segment": 0x1CFC, "offset": 0x0100, "instructionCount": 64})
print("veneer disasm:", json.dumps(dis)[:2000])