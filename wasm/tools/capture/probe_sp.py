"""Probe live SP + SS:0x4450/4494/4498 far-pointer slots (runtime values)."""
import json
import sys

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
from probe_scriptstream import Mcp


def seg(cpu, name):
    v = cpu.get(name) or cpu.get(name.upper()) or cpu.get(name.lower())
    if isinstance(v, str):
        return int(v, 16)
    return v or 0


def main():
    m = Mcp(3778)
    cpu = m.call("read_cpu_state").get("structuredContent", {})
    sp = seg(cpu, "ESP")
    ss = seg(cpu, "SS")
    print("SP =", hex(sp), "SS =", hex(ss))

    def mem(segment, off, length):
        r = m.call("read_memory", {"segment": segment, "offset": off, "length": length})
        s = r.get("structuredContent", r)
        for k in ("Data", "data", "bytes", "hex"):
            if isinstance(s, dict) and k in s:
                v = s[k]
                if isinstance(v, str):
                    try:
                        return bytes.fromhex(v)
                    except ValueError:
                        return v.encode()
                return bytes(v)
        return b""

    b = mem(ss, 0x4450, 0x50)
    print("SS:4450..44A0:", b.hex() if b else "?")
    for off in (0x4450, 0x4494, 0x4498):
        idx = off - 0x4450
        if len(b) >= idx + 4:
            lo = b[idx] | (b[idx + 1] << 8)
            hi = b[idx + 2] | (b[idx + 3] << 8)
            print(f"SS:{off:04X} -> far {hi:04X}:{lo:04X}")

    cpu2 = m.call("read_cpu_state").get("structuredContent", {})
    print("SP again =", hex(seg(cpu2, "ESP")))

    # live Word541F (entity-list cursor) + stub targets 1CFC:0139 / 016F
    w541f = mem(ss, 0x541F, 2)
    print("DS:541F =", w541f.hex() if w541f else "?",
          "=", hex(w541f[0] | (w541f[1] << 8)) if len(w541f) == 2 else "?")
    for stub in (0x0139, 0x016F):
        d = m.call("read_disassembly", {"segment": 0x1CFC, "offset": stub,
                                        "instructionCount": 2})
        s = d.get("structuredContent", d)
        print(f"1CFC:{stub:04X}:", json.dumps(s)[:300])


if __name__ == "__main__":
    main()