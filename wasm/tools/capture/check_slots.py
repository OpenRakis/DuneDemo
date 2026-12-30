import json, sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli

port = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
mcpcli.handshake(port)

def call(name, args):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": name, "arguments": args}}, port=port)
    if r is None:
        return None
    if "error" in r:
        return {"ERROR": r["error"]}
    return r.get("result", {}).get("structuredContent")

# 1) Live disasm around both store sites
for off, n, label in ((0x0DA0, 20, "Dispatch0D99 store site (port says 0DB3 [12BD])"),
                      (0x11E0, 20, "11DE store site (live says [1312])")):
    sc = call("read_disassembly", {"segment": 7420, "offset": off, "instructionCount": n})
    print(f"--- 1CFC:{off:04X} ({label}) ---")
    if not sc:
        print("  (none)"); continue
    for i in sc.get("Instructions", []):
        a = i.get("Address", {})
        o = a.get("Offset") if isinstance(a, dict) else 0
        print(f"  {o:04X}  {i.get('Bytes',''):12} {i.get('Assembly','')}")

# 2) Current values of the two slots
for off in (0x12BD, 0x1312):
    sc = call("read_memory", {"segment": 7420, "offset": off, "length": 4})
    print(f"1CFC:{off:04X} = {sc.get('Data') if sc else sc}")