import sys, os, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mcpcli
PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
mcpcli.handshake(PORT)
def call(name, args):
    rr = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": name, "arguments": args}}, port=PORT)
    if rr is None: return None
    if "error" in rr:
        print("ERROR", json.dumps(rr["error"])[:300]); return None
    return rr.get("result", {}).get("structuredContent")
regions = [(0x0A00, 60, "lead-in"), (0x0AE8, 40, "WriteDacPixels vicinity"), (0x0B39, 40, "after 0B39")]
for (off, cnt, tag) in regions:
    rr = call("read_disassembly", {"segment": 0x1CFC, "offset": off, "instructionCount": cnt})
    print("=== 1CFC:%04X (%s) ===" % (off, tag))
    if not rr: continue
    ins = rr.get("Instructions") if isinstance(rr, dict) else None
    if not ins:
        print(json.dumps(rr)[:400]); continue
    for it in ins:
        a = it.get("Address", {})
        print("%04X:%04X  %-24s %s" % (a.get("Segment",0), a.get("Offset",0), it.get("Bytes",""), it.get("Assembly","")))
