"""Resolve far-table slots 0x4448..0x44A4 (incl. 4450/4494 used by RunScript)
from the live oracle and dump the target bodies from the local live_1cfc capture."""
import json, sys, os, http.client
from capstone import Cs, CS_ARCH_X86, CS_MODE_16

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
conn = http.client.HTTPConnection("localhost", PORT, timeout=300)

def post(body):
    conn.request("POST", "/mcp", body=json.dumps(body), headers={
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"})
    r = conn.getresponse(); r.read(); return r.status

def call(name, args=None):
    conn.request("POST", "/mcp", body=json.dumps({"jsonrpc": "2.0", "id": 1,
        "method": "tools/call", "params": {"name": name, "arguments": args or {}}}),
        headers={"Content-Type": "application/json",
                 "Accept": "application/json, text/event-stream"})
    r = conn.getresponse()
    text = r.read().decode("utf-8", "replace")
    out = None
    for line in text.splitlines():
        if line.startswith("data:"):
            out = json.loads(line[5:].strip()); break
    if out is None and text.strip():
        out = json.loads(text)
    if out and "error" in out:
        return {"err": out["error"]}
    res = out.get("result", {}) if out else {}
    return res.get("structuredContent") or res

post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}})
post({"jsonrpc": "2.0", "method": "notifications/initialized"})

# 1. CPU state (DS/SS check)
st = call("read_cpu_state")
print("CPU:", {k: st.get(k) for k in ("AX","BX","CX","DX","SI","DI","BP","SP","CS","DS","ES","SS","IP") if k in st})

# 2. Far table 0x4448..0x44A8
r = call("read_memory", {"segment": 0x0D48, "offset": 0x4448, "length": 0x64})
data = r.get("Data") if isinstance(r, dict) else None
slots = {}
if data:
    b = bytes.fromhex(data) if isinstance(data, str) else bytes(data)
    for i in range(0, len(b) - 3, 4):
        off = int.from_bytes(b[i:i+2], "little")
        seg = int.from_bytes(b[i+2:i+4], "little")
        slots[0x4448 + i] = (seg, off)
        print(f"  [{0x4448+i:04X}] -> {seg:04X}:{off:04X}")
else:
    print("read_memory failed:", r)

# 3. Local disasm of target bodies from live_1cfc.bin
live = open(os.path.join(r"C:\Users\noalm\.copilot\session-state\04f6583a-8c46-4b6d-83d3-a500af12b0b2", "live_1cfc.bin"), "rb").read()
md = Cs(CS_ARCH_X86, CS_MODE_16)

def local_disasm(seg_off, count, label):
    print(f"=== 1CFC:{seg_off:04X} {label} ===")
    n = 0
    for insn in md.disasm(live[seg_off:seg_off + count * 10], seg_off):
        print(f"  {insn.address:04X}: {insn.bytes.hex().upper():<12} {insn.mnemonic} {insn.op_str}")
        n += 1
        if n >= count:
            break
    print()

for slot in (0x4450, 0x4494, 0x4498, 0x449C, 0x44A0, 0x44A4):
    if slot in slots:
        seg, off = slots[slot]
        if seg == 0x1CFC:
            local_disasm(off, 3, f"far {slot:04X} entry stub")

local_disasm(0x0B99, 12, "ScreenOffsetFromCoords (already ported?)")
local_disasm(0x0BB3, 40, "plot helper")
local_disasm(0x39AE, 40, "far 4494 target (LFSR fill claim)")
local_disasm(0x39D9, 24, "far 4498 deferred")
local_disasm(0x17FA, 12, "tail of 1782 loop body")
local_disasm(0x1801, 40, "0x1801 region (0x1807 veneer target)")