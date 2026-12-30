"""Disassemble 95D2..9660 + the 4418/440C far targets from the live oracle."""
import sys, json

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()

def dis(seg, off, n):
    r = o.call("read_disassembly", {"segment": seg, "offset": off, "instructionCount": n})
    # structured shape: {'Instructions': [{'Address': {...}, 'Bytes':..., 'Assembly':...}], ...}
    if isinstance(r, dict) and "Instructions" in r:
        lines = []
        for ins in r["Instructions"]:
            a = ins["Address"]
            lines.append(f"{a['Offset']:04X}  {ins['Bytes']:<12} {ins['Assembly']}")
        return "\n".join(lines)
    return str(r)[:3000]

# Where do the far-pointer table slots 440C / 4418 point? Read SS:0x4400 area words.
# SS=0x3400 (oracle). Far table at DS offset 0x44xx of engine window.
st = o.call("read_cpu_state")
print("CPU:", {k: st[k] for k in ("CS", "DS", "ES", "SS", "IP")})

# engine far-pointer table (SS-relative 0x44xx): read via segment 0x3400? The
# table words are engine-DS offsets 0x4400..0x44A8. Engine DS on target is
# whatever the walk uses; the model window convention maps them at window offset.
# Instead read the far slots through the SS segment (SS:0x440C etc).
try:
    ss = st["SS"]
    for off in (0x440C, 0x4418, 0x441C, 0x4424, 0x4428, 0x4454, 0x4470, 0x4484, 0x4488, 0x4490, 0x44A8):
        b = o.call("read_memory", {"segment": ss, "offset": off, "length": 4})
        data = b if isinstance(b, bytes) else None
        if data is None:
            # read_memory may return dict
            r = b
            print(f"SS:{off:04X} shape {type(r)} {str(r)[:120]}")
            continue
        import struct
        o16, s16 = struct.unpack("<HH", data)
        print(f"far slot {off:04X}: {s16:04X}:{o16:04X}")
except Exception as e:
    print("far slot ERR", e)

out = []
out.append("=== 95D2..9660 LocalPath + 960A ===")
out.append(dis(0x017E, 0x95D2, 46))
text = "\n".join(out)
open(r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\disasm_local95d2.txt", "w").write(text)
print(text)