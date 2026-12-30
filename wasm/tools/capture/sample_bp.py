"""Sample registers + stack words at a CPU breakpoint. usage:
  python sample_bp.py <port> <bp_offset_hex> <samples> <ss_off_hex> <ss_len_hex>
Pauses at the BP, records CS:IP/regs, reads SS:[ss_off..+len], resumes.
"""
import json, sys, time
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli

port = sys.argv[1]
bp_off = int(sys.argv[2], 16)
nsamples = int(sys.argv[3]) if len(sys.argv) > 3 else 8
ss_off = int(sys.argv[4], 16) if len(sys.argv) > 4 else 0x5E40
ss_len = int(sys.argv[5], 16) if len(sys.argv) > 5 else 0x20

mcpcli.handshake(port)

def call(name, args=None):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": name, "arguments": args or {}}}, port=port)
    return r.get("result", {}).get("structuredContent", {}) if r else {}

# CS of the blitter segment: find via current cpu state first
st = call("read_cpu_state")
cs = int(st.get("CS", 0))
print(f"initial CS={cs:04X} DS={int(st.get('DS',0)):04X} SS={int(st.get('SS',0)):04X} IP={int(st.get('IP',0)):04X}")
bp_linear = cs * 16 + bp_off
bp = call("add_breakpoint", {"address": bp_linear, "type": "CPU_EXECUTION_ADDRESS"})
print("breakpoint:", json.dumps(bp)[:200])

hits = 0
tries = 0
while hits < nsamples and tries < 400:
    tries += 1
    call("resume_emulator")
    time.sleep(1.5)
    call("pause_emulator")
    st = call("read_cpu_state")
    ip = int(st.get("IP", 0))
    cs2 = int(st.get("CS", 0))
    if cs2 * 16 + ip == bp_linear:
        hits += 1
        regs = {k: st.get(k) for k in ("EAX","EBX","ECX","EDX","ESI","EDI","EBP","SS","DS","ES","CS","IP")}
        parts = []
        for k, v in regs.items():
            iv = int(v or 0)
            parts.append(f"{k}={iv:04X}")
        print(f"HIT {hits}: " + " ".join(parts))
        # read stack words
        ss = int(st.get("SS", 0))
        mem = call("read_memory", {"segment": ss, "offset": ss_off, "length": ss_len})
        data = mem.get("Data") or mem.get("data") or mem.get("Bytes") or ""
        if isinstance(data, str):
            b = bytes.fromhex(data.replace(" ", ""))
            words = [int.from_bytes(b[i:i+2], "little") for i in range(0, len(b) - 1, 2)]
            print("  stack @%04X:%04X: " % (ss, ss_off) + " ".join(f"{w:04X}" for w in words))
        else:
            print("  mem:", json.dumps(mem)[:200])
    time.sleep(0.2)

call("clear_breakpoints")
call("resume_emulator")
print(f"done: {hits} hits in {tries} tries")