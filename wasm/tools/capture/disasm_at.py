"""Disassemble the oracle at a linear address. usage:
  python disasm_at.py <port> <cs_dec> <ip_hex> <count>   e.g. 3778 382 9776 16
Prints offset/bytes/assembly for each instruction.
"""
import json, sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli

port = sys.argv[1]
cs = int(sys.argv[2])
ip = int(sys.argv[3], 16)
count = int(sys.argv[4]) if len(sys.argv) > 4 else 16
mcpcli.handshake(port)
r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                 "params": {"name": "read_disassembly",
                            "arguments": {"segment": cs, "offset": ip, "instructionCount": count}}},
                port=port)
sc = r.get("result", {}).get("structuredContent", {}) if r else {}
ins = sc.get("Instructions", [])
for i in ins:
    a = i.get("Address", {})
    o = a.get("Offset") if isinstance(a, dict) else 0
    print(f"{o:04X}  {i.get('Bytes',''):8} {i.get('Assembly','')}")
if not ins:
    print("NO INSTRUCTIONS:", json.dumps(r)[:400])