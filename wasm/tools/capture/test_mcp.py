"""List MCP tool names and test read_cpu_state / read_memory / read_disassembly."""
import sys, os, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mcpcli

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
mcpcli.handshake(PORT)

# tools/list
r = mcpcli.post({"jsonrpc": "2.0", "id": 0, "method": "tools/list"}, port=PORT)
if r and "result" in r:
    names = [t["name"] for t in r["result"].get("tools", [])]
    print("TOOLS:", sorted(names))
else:
    print("tools/list failed:", r)


def call(name, args):
    rr = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": name, "arguments": args}}, port=PORT)
    return rr


for nm, args in [("read_cpu_state", {}),
                 ("read_memory", {"segment": 3400, "offset": 0x54BB, "length": 4}),
                 ("read_disassembly", {"segment": 382, "offset": 0x4D, "instructionCount": 8})]:
    rr = call(nm, args)
    if rr is None:
        print(f"{nm}: NULL (HTTP error)")
    elif "error" in rr:
        print(f"{nm}: ERROR {json.dumps(rr['error'])[:200]}")
    else:
        sc = rr.get("result", {}).get("structuredContent")
        print(f"{nm}: OK -> {json.dumps(sc)[:300] if sc is not None else rr.get('result')}")