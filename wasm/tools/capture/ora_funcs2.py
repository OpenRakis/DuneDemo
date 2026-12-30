import importlib.util, json
spec = importlib.util.spec_from_file_location("mcpcli", r"wasm\tools\capture\mcpcli.py")
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)
m.handshake(3778)
r = m.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
            "params": {"name": "list_functions", "arguments": {}}}, port=3778)
print(json.dumps(r)[:2500])