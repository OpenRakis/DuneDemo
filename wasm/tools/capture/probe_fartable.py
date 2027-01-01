import sys, os, json, struct
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mcpcli
PORT = 3778
mcpcli.handshake(PORT)
def call(name, args):
    rr = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": name, "arguments": args}}, port=PORT)
    if rr is None: return None
    if "error" in rr:
        print("ERROR", json.dumps(rr["error"])[:200]); return None
    return rr.get("result", {}).get("structuredContent")

r = call("read_memory", {"segment": 0x0D48, "offset": 0x4400, "length": 176})
data = r["Data"] if isinstance(r, dict) and "Data" in r else None
if data is None:
    print("keys:", list(r.keys()) if isinstance(r, dict) else r)
else:
    b = bytes.fromhex(data) if isinstance(data, str) else bytes(data)
    for off in range(0, 176, 2):
        w = b[off] | (b[off+1] << 8)
        seg_off = 0x4400 + off
        marker = ""
        if seg_off in (0x4410, 0x4414, 0x4494, 0x4498, 0x44A8, 0x44AC):
            marker = "  <<<"
        print("%04X: %04X%s" % (seg_off, w, marker))
print("resume:", json.dumps(call("resume_emulator", {}))[:80])
