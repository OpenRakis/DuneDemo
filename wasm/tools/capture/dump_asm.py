"""Dump oracle disasm at given segment:offset ranges. usage: python dump_asm.py <port> <seg_dec> <off_hex> <count> [...]
Pairs: each arg is off_hex:count. Prints all sequentially."""
import json, sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli

port = sys.argv[1]
seg = int(sys.argv[2])
mcpcli.handshake(port)
for spec in sys.argv[3:]:
    off_s, cnt = spec.split(":")
    off = int(off_s, 16)
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": "read_disassembly",
                                "arguments": {"segment": seg, "offset": off,
                                              "instructionCount": int(cnt)}}}, port=port)
    sc = r.get("result", {}).get("structuredContent", {}) if r else {}
    ins = sc.get("Instructions", [])
    print(f"=== {seg:04X}:{off_s} ({len(ins)} insns) ===")
    for i in ins:
        a = i.get("Address", {})
        o = a.get("Offset") if isinstance(a, dict) else 0
        print(f"{o:04X}  {i.get('Bytes',''):10} {i.get('Assembly','')}")
    if not ins:
        print("NO INSTRUCTIONS:", json.dumps(r)[:300])