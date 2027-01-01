"""Check pause_emulator message semantics: poll repeatedly on a running oracle."""
import http.client, json, sys, time

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3782
HDRS = {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"}
c = http.client.HTTPConnection("localhost", PORT, timeout=120)


def post(body):
    c.request("POST", "/mcp", json.dumps(body), HDRS)
    r = c.getresponse()
    text = r.read().decode("utf-8", "replace")
    if "data:" in text:
        text = "\n".join(l[5:].lstrip() for l in text.splitlines() if l.startswith("data:"))
    return json.loads(text) if text.strip() else None


post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "capabilities": {},
                 "clientInfo": {"name": "probe", "version": "1"}}})
post({"jsonrpc": "2.0", "id": 0, "method": "notifications/initialized"})


def tool(name, args=None):
    r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": name, "arguments": args or {}}})
    if r is None:
        return None
    if "error" in r:
        return {"ERROR": r["error"]}
    return r.get("result", {}).get("structuredContent")


print("resume:", json.dumps(tool("resume_emulator"))[:100])
for i in range(12):
    time.sleep(0.4)
    st = tool("pause_emulator")
    print(i, "pause->", json.dumps(st)[:120])
cst = tool("read_cpu_state") or {}
print("cpu:", {k: cst.get(k) for k in ("CS", "IP", "DS", "ES", "SS")})
print("resume:", json.dumps(tool("resume_emulator"))[:100])