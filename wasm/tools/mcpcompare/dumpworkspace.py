import http.client, json, sys

HOST, PORT = "localhost", 3777

def rpc(conn, method, params, rid=1, notify=False):
    body = {"jsonrpc": "2.0", "method": method, "params": params}
    if notify:
        body = {"jsonrpc": "2.0", "method": method}
    data = json.dumps(body)
    conn.request("POST", "/mcp", body=data,
                 headers={"Content-Type": "application/json",
                          "Accept": "application/json, text/event-stream"})
    resp = conn.getresponse()
    text = resp.read().decode("utf-8", "replace")
    if text.startswith("event:") or "\ndata:" in text or text.startswith("data:"):
        # strip SSE framing: take the data: line(s)
        out = []
        for line in text.splitlines():
            if line.startswith("data:"):
                out.append(line[5:].strip())
        text = "\n".join(out) if out else text
    if resp.status != 200:
        raise SystemExit(f"HTTP {resp.status}: {text[:300]}")
    return json.loads(text) if text.strip() else None

conn = http.client.HTTPConnection(HOST, PORT, timeout=30)
# handshake on same connection
rpc(conn, "initialize", {"protocolVersion": "2025-03-26",
                         "clientInfo": {"name": "py", "version": "1.0"}}, rid=0)
rpc(conn, "notifications/initialized", {}, notify=True)

def call(name, args=None):
    r = rpc(conn, "tools/call", {"name": name, "arguments": args or {}}, rid=1)
    if "error" in r:
        raise SystemExit(f"MCP error for {name}: {r['error']}")
    res = r.get("result", {})
    return res.get("structuredContent", res)

cpu = call("read_cpu_state")
# find register fields (keys vary); print all
print("CPU state keys:", list(cpu.keys()))
def g(d, *names):
    for n in names:
        if n in d: return d[n]
    return None
DS = g(cpu, "DS", "Ds", "ds")
CS = g(cpu, "CS", "Cs", "cs")
IP = g(cpu, "IP", "Ip", "ip")
print(f"DS={DS} CS={CS} IP={IP}")
if isinstance(DS, str): DS = int(DS, 16)
if isinstance(CS, str): CS = int(CS, 16)

# Read workspace region DS:0x100..0x1FF
off_arg = int(g(cpu, "offset", "Offset") or 0)
mem = call("read_memory", {"segment": DS, "offset": 0x100, "length": 0x100})
print("mem keys:", list(mem.keys()) if isinstance(mem, dict) else type(mem))
hexs = None
if isinstance(mem, dict):
    for k in ("hex", "Hex", "bytes", "data", "HexBytes", "content"):
        if k in mem:
            hexs = mem[k]; break
if hexs is None:
    hexs = mem
print("hex type:", type(hexs), "len:", len(hexs) if hasattr(hexs,'__len__') else '?')
print("raw:", repr(hexs)[:200])