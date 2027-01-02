"""Disassemble the target's 017E:004D (the retry give-up tail target) and read
the retry-drive bytes [54BB]/[54BC] live, plus a window around 004D."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mcpcli

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
mcpcli.handshake(PORT)


def call(name, args):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": name, "arguments": args}}, port=PORT)
    if r is None:
        return None
    if "error" in r:
        return {"ERROR": r["error"]}
    return r.get("result", {}).get("structuredContent")


st = call("read_cpu_state", {})
print("CPU:", {k: st.get(k) for k in ("CS", "DS", "ES", "SS", "IP", "Cycles")} if st else st)

# Disassemble 017E:004D (segment 382) — the tail-jump give-up target
dis = call("read_disassembly", {"segment": 382, "offset": 0x4D, "instructionCount": 40})
print("\n=== 017E:004D disasm ===")
print(dis)

# Also a bit before 004D (0040) for context
dis2 = call("read_disassembly", {"segment": 382, "offset": 0x30, "instructionCount": 24})
print("\n=== 017E:0030 disasm ===")
print(dis2)

# retry bytes
gb = call("read_memory", {"segment": 3400, "offset": 0x54BB, "length": 4})
print("\n=== [54BB..54BE] ===")
print(gb)