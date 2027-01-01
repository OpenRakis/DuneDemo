"""Read oracle SS far-table slots 440C..44AC and resolve where 4410/4414 point."""
import http.client, json, sys

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3782
HDRS = {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"}
c = http.client.HTTPConnection("localhost", PORT, timeout=120)


def post(b):
    c.request("POST", "/mcp", json.dumps(b), HDRS)
    r = c.getresponse()
    t = r.read().decode("utf8", "replace")
    if "data:" in t:
        t = "\n".join(l[5:].lstrip() for l in t.splitlines() if l.startswith("data:"))
    return json.loads(t) if t.strip() else None


post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "capabilities": {},
                 "clientInfo": {"name": "p", "version": "1"}}})
post({"jsonrpc": "2.0", "id": 0, "method": "notifications/initialized"})


def tool(name, args=None):
    r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": name, "arguments": args or {}}})
    if r is None:
        return None
    if "error" in r:
        return {"ERROR": r["error"]}
    return r.get("result", {}).get("structuredContent")


cpu = tool("read_cpu_state") or {}
ss = cpu.get("SS")
print("SS =", ss, "ES =", cpu.get("ES"), "DS =", cpu.get("DS"))
mem = tool("read_memory", {"segment": ss, "offset": 0x440C, "length": 164})
data = bytes.fromhex(mem["Data"])
for i in range(0, len(data), 4):
    off = 0x440C + i
    w0 = data[i] | (data[i + 1] << 8)
    w1 = data[i + 2] | (data[i + 3] << 8)
    mark = " <<<" if off in (0x4410, 0x4414) else ""
    print(f"SS:{off:04X} -> {w1:04X}:{w0:04X}{mark}")