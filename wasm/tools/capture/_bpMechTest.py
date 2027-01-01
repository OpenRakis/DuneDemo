"""Does the MCP CPU_EXECUTION_ADDRESS breakpoint mechanism actually pause?
BP the hot loop 1CFC:0B12 (random sampling says the demo executes it constantly)
and check whether paused states land on it disproportionately."""
import http.client, json, sys, time, collections

PORT = 3782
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
    if r is None or "error" in (r or {}):
        return None
    return r.get("result", {}).get("structuredContent")


tool("clear_breakpoints")
BP = 0x1CFC * 16 + 0x0B12
print("bp:", json.dumps(tool("add_breakpoint", {"address": BP, "type": "CPU_EXECUTION_ADDRESS", "condition": None}))[:160])

ips = collections.Counter()
t0 = time.time()
n = 0
while time.time() - t0 < 45 and n < 60:
    st = tool("pause_emulator")
    msg = (st or {}).get("Message", "") if isinstance(st, dict) else str(st)
    if msg == "Already paused":
        cst = tool("read_cpu_state") or {}
        ips[(cst.get("CS"), cst.get("IP"))] += 1
        n += 1
        tool("resume_emulator")
    else:
        time.sleep(0.2)

print("paused-state sample histogram (top 10):")
for (cs, ip), k in ips.most_common(10):
    mark = "  <<< BP ADDRESS" if cs * 16 + ip == BP or (ip is not None and cs == 0x1CFC and 0x0B10 <= ip <= 0x0B14) else ""
    print(f"  CS={cs} IP={ip} x{k}{mark}")