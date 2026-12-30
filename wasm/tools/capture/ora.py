"""Oracle helper: python ora.py <op> [args...]
ops:
  disasm <seg> <off> <count>
  rdmem <seg> <off> <len>
  cpu
  bpadd <linear> <type>
  bplist / bpclear
  pause / resume
  call <toolName> <jsonArgs>
"""
import sys, os, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mcpcli

mcpcli.MCP = "http://localhost:3778/mcp"
mcpcli.handshake(3778)


def call(name, args):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": name, "arguments": args}}, timeout=300)
    if r is None:
        return None
    if "error" in r:
        return {"ERROR": r["error"]}
    return r.get("result", {}).get("structuredContent")


op = sys.argv[1]
if op == "disasm":
    d = call("read_disassembly", {"segment": int(sys.argv[2], 16), "offset": int(sys.argv[3], 16), "instructionCount": int(sys.argv[4])})
    for ins in d["Instructions"]:
        print("%04X %-20s %s" % (ins["Address"]["Offset"], ins["Bytes"], ins["Assembly"]))
elif op == "rdmem":
    sc = call("read_memory", {"segment": int(sys.argv[2], 16), "offset": int(sys.argv[3], 16), "length": int(sys.argv[4])})
    print(sc["Data"] if sc else "ERR")
elif op == "cpu":
    st = call("read_cpu_state", {})
    print(json.dumps({k: (hex(v) if isinstance(v, int) and k in ("CS", "DS", "ES", "SS", "IP", "SI", "DI", "BX", "AX", "CX", "DX", "BP", "SP") else v) for k, v in st.items() if k in ("CS", "DS", "ES", "SS", "IP", "SI", "DI", "BX", "AX", "CX", "DX", "BP", "SP", "Cycles")}))
elif op == "bpadd":
    print(call("add_breakpoint", {"address": int(sys.argv[2], 0), "type": sys.argv[3], "condition": None}))
elif op == "bplist":
    print(json.dumps(call("list_breakpoints", {})))
elif op == "bpclear":
    print(call("clear_breakpoints", {}))
elif op == "pause":
    print(call("pause_emulator", {}))
elif op == "resume":
    print(call("resume_emulator", {}))
elif op == "call":
    print(json.dumps(call(sys.argv[2], json.loads(sys.argv[3]) if len(sys.argv) > 3 else {}))[:4000])
else:
    print("unknown op", op)