import importlib.util, json, time, base64
spec = importlib.util.spec_from_file_location("mcpcli", r"wasm\tools\capture\mcpcli.py")
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)
m.handshake(3778)

def call(name, args=None):
    return m.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                   "params": {"name": name, "arguments": args or {}}}, port=3778)

r = call("screenshot")
res = (r or {}).get("result", {})
sc = res.get("structuredContent") or {}
content = res.get("content") or []
data = None
for c in content:
    if isinstance(c, dict) and c.get("type") == "image":
        data = c.get("data")
if data is None:
    data = sc.get("ImageBase64") or sc.get("Data") or sc.get("data")
print("keys:", list(sc.keys()) if sc else None, "content types:", [c.get("type") if isinstance(c,dict) else type(c) for c in content])
if data:
    raw = base64.b64decode(data)
    open(r"logs\captures\ora_now.png", "wb").write(raw)
    print("wrote logs\\captures\\ora_now.png", len(raw), "bytes")
else:
    print("no image:", json.dumps(r)[:400])