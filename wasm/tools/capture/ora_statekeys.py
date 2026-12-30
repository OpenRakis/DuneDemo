import importlib.util, json
spec = importlib.util.spec_from_file_location("mcpcli", r"wasm\tools\capture\mcpcli.py")
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)
PORT = 3778
m.handshake(PORT)
r = m.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
            "params": {"name": "read_cpu_state", "arguments": {}}}, port=PORT)
sc = (r or {}).get("result", {}).get("structuredContent") or {}
print("keys:", sorted(sc.keys()))
print(json.dumps(sc)[:800])