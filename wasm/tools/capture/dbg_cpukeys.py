import json, sys, http.client
PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
conn = http.client.HTTPConnection("localhost", PORT, timeout=300)
def post(body):
    conn.request("POST", "/mcp", body=json.dumps(body), headers={
        "Content-Type": "application/json", "Accept": "application/json, text/event-stream"})
    r = conn.getresponse(); r.read(); return r.status
def call(name, args=None):
    conn.request("POST", "/mcp", body=json.dumps({"jsonrpc": "2.0", "id": 1,
        "method": "tools/call", "params": {"name": name, "arguments": args or {}}}),
        headers={"Content-Type": "application/json", "Accept": "application/json, text/event-stream"})
    r = conn.getresponse(); text = r.read().decode("utf-8", "replace")
    out = None
    for line in text.splitlines():
        if line.startswith("data:"):
            out = json.loads(line[5:].strip()); break
    if out is None and text.strip(): out = json.loads(text)
    if out and "error" in out: return {"err": out["error"]}
    res = out.get("result", {}) if out else {}
    return res.get("structuredContent") or res
post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}})
post({"jsonrpc": "2.0", "method": "notifications/initialized"})
cpu = call("read_cpu_state")
print("CPU keys:", json.dumps(cpu)[:800])
ss = cpu.get("SS"); sp = cpu.get("SP")
print("SS=", ss, "SP=", sp)
r = call("read_memory", {"segment": ss, "offset": sp, "length": 8})
print("stack read:", json.dumps(r)[:300])