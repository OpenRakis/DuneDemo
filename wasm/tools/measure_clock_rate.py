"""Measure the live target's engine-clock (DS:0x54BF) rate via MCP oracle.

Removes BP id 6 (if present), resumes, samples 54BF at two wall-clock times,
reports Hz, then re-pauses and re-adds the breakpoint.
"""
import sys, time
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle, read_mem

o = Oracle()

# Current pause state
print("pause:", o.call("pause_emulator"))

# Find BP 6
bps = o.call("list_breakpoints")
print("bps:", bps)

# Remove BP 6 if present
try:
    o.call("remove_breakpoint", {"id": "6"})
    print("removed BP 6")
except Exception as e:
    print("BP6 remove err:", e)

# Find DS from cpu state
st = o.call("read_cpu_state")
ds = st.get("DS", st.get("ds"))
if isinstance(ds, str):
    ds = int(ds, 16)
print(f"DS=0x{ds:04X} IP=0x{st.get('IP', st.get('ip')):04X}")

o.call("resume_emulator")
time.sleep(1.0)
b1 = read_mem(o, ds, 0x54BF, 4)
t1 = time.time()
v1 = int.from_bytes(b1[:2], "little")
time.sleep(5.0)
b2 = read_mem(o, ds, 0x54BF, 4)
t2 = time.time()
v2 = int.from_bytes(b2[:2], "little")
o.call("pause_emulator")

dt = t2 - t1
dv = (v2 - v1) & 0xFFFF
print(f"54BF: {v1} -> {v2} in {dt:.2f}s  => {dv/dt:.2f} Hz")

# PIT counter state via IO ports 40-43
for p in (0x40, 0x41, 0x42, 0x43):
    try:
        r = o.call("read_io_port", {"port": p})
        print(f"port {p:#04x}: {r}")
    except Exception as e:
        print(f"port {p:#04x} err: {e}")