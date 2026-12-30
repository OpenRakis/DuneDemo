"""Probe the oracle at 1CFC:0D99 (RLE dispatcher) to learn the true source
convention: which segment register + SI indexes the compressed RLE stream."""
import sys, time, json
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()
BP = 0x1CFC * 16 + 0x0D99  # linear 0x1DD59

print("pause:", o.call("pause_emulator"))
r = o.call("add_breakpoint", {"address": BP, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
print("bp:", json.dumps(r))
print("resume:", o.call("resume_emulator"))

hit = False
for i in range(120):
    time.sleep(0.5)
    st = o.call("pause_emulator")
    if isinstance(st, str) and "already paused" in st.lower():
        hit = True
        break
    if isinstance(st, dict):
        s = json.dumps(st).lower()
        if "already paused" in s:
            hit = True
            break
print("hit:", hit, "after", i * 0.5, "s")
if not hit:
    sys.exit(1)

cpu = o.call("read_cpu_state")
print("CPU:", json.dumps(cpu)[:600])

def segval(v):
    if isinstance(v, str):
        return int(v, 16) if v.lower().startswith("0x") else int(v, 16)
    return int(v)

ds = segval(cpu.get("DS", cpu.get("ds", 0)))
es = segval(cpu.get("ES", cpu.get("es", 0)))
cs = segval(cpu.get("CS", cpu.get("cs", 0)))
si = segval(cpu.get("SI", cpu.get("si", 0)))
di = segval(cpu.get("DI", cpu.get("di", 0)))
cx = segval(cpu.get("CX", cpu.get("cx", 0)))
print(f"CS={cs:04X} DS={ds:04X} ES={es:04X} SI={si:04X} DI={di:04X} CX={cx:04X}")

for name, seg in (("DS", ds), ("ES", es), ("CS", cs)):
    try:
        b = o.call("read_memory", {"segment": seg, "offset": si, "length": 32})
        if isinstance(b, dict):
            for k in ("Data", "data", "bytes", "hex", "content"):
                if k in b:
                    v = b[k]
                    b = bytes.fromhex(v) if isinstance(v, str) and all(c in "0123456789abcdefABCDEF" for c in v) else bytes(v)
                    break
        b = bytes(b)
        nz = sum(1 for x in b if x)
        print(f"{name}:SI -> {b.hex()}  nonzero={nz}/32")
    except Exception as e:
        print(f"{name}:SI read failed: {e}")

# also DS:SI+? maybe source is at a fixed offset; dump around si
try:
    b = o.call("read_memory", {"segment": ds, "offset": max(0, si - 16), "length": 64})
    if isinstance(b, dict):
        for k in ("Data", "data", "bytes", "hex", "content"):
            if k in b:
                v = b[k]
                b = bytes.fromhex(v) if isinstance(v, str) and all(c in "0123456789abcdefABCDEF" for c in v) else bytes(v)
                break
    b = bytes(b)
    print(f"DS:SI-16..+48 -> {b.hex()}")
except Exception as e:
    print("ctx read failed:", e)

o.call("clear_breakpoints")
print("resume:", o.call("resume_emulator"))