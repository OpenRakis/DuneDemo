import importlib.util, json, time
spec = importlib.util.spec_from_file_location("mcpcli", r"wasm\tools\capture\mcpcli.py")
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)
m.handshake(3778)

def call(name, args=None):
    return m.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                   "params": {"name": name, "arguments": args or {}}}, port=3778)

c = (call("read_cpu_state") or {}).get("result", {}).get("structuredContent") or {}
print("cpu:", {k: c.get(k) for k in ("CS","IP","DS","ES","SS")})
ss = c.get("SS")
# far pointers live at SS:440C (440C CompareAndCopyRow), 4418 (010F), 4490 (0169)
for off in (0x440C, 0x4418, 0x4490):
    mem = call("read_memory", {"segment": ss, "offset": off, "length": 8})
    sc = (mem or {}).get("result", {}).get("structuredContent") or {}
    print(f"SS:{off:04X} ->", json.dumps(sc)[:200])