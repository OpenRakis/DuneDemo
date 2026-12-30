import importlib.util, json, time
spec = importlib.util.spec_from_file_location("mcpcli", r"wasm\tools\capture\mcpcli.py")
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)
m.handshake(3778)

def call(name, args=None):
    return m.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                   "params": {"name": name, "arguments": args or {}}}, port=3778)

print("breakpoints:", json.dumps(call("list_breakpoints"))[:400])
# poll pause status a few times without reading cpu
for i in range(6):
    r = call("pause_emulator")
    print(i, "pause_emulator ->", json.dumps(r)[:120])
    time.sleep(1.0)
cpu = call("read_cpu_state")
c = (cpu or {}).get("result", {}).get("structuredContent") or {}
print("cpu after:", {k: c.get(k) for k in ("CS","IP","DS","ES","SS","ECX","EAX","ESI","EDI","Cycles")})
time.sleep(2)
cpu2 = call("read_cpu_state")
c2 = (cpu2 or {}).get("result", {}).get("structuredContent") or {}
print("cpu +2s:", {k: c2.get(k) for k in ("CS","IP","DS","ES","SS","ECX","EAX","ESI","EDI","Cycles")})