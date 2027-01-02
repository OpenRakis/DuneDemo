import sys, os, json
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

# pause for stable reads
print("pause:", json.dumps(call("pause_emulator", {}))[:80])

# 1CFC far veneer 0100-017B: read as disasm of pointer targets? It's data: read memory
r = call("read_memory", {"segment": 0x1CFC, "offset": 0x100, "length": 124})
print("veneer keys:", list(r.keys()) if isinstance(r, dict) else type(r))
hexs = None
if isinstance(r, dict):
    for k in ("Hex","Data","Bytes","hex"):
        if k in r: hexs = r[k]; break
print("raw:", str(hexs)[:400])

# 017E far table 0x4400-0x44B0 (data in DS)
r2 = call("read_memory", {"segment": 0x017E, "offset": 0x4400, "length": 176})
hexs2 = None
if isinstance(r2, dict):
    for k in ("Hex","Data","Bytes","hex"):
        if k in r2: hexs2 = r2[k]; break
print("table4400:", str(hexs2)[:400])

# CPU state
st = call("read_cpu_state", {})
print("cpu:", json.dumps(st)[:600])
