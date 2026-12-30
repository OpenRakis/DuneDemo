"""Capture 1CFC:16EE (far-4450 target) + 1CFC:39D9 (far-4498) bodies + 52AF tail."""
import json
import sys

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
from probe_scriptstream import Mcp


def main():
    m = Mcp(3778)
    for seg, off, n in ((0x1CFC, 0x16EE, 80), (0x1CFC, 0x39D9, 40), (0x017E, 0x52AF, 60)):
        d = m.call("read_disassembly", {"segment": seg, "offset": off,
                                        "instructionCount": n})
        s = d.get("structuredContent", d)
        ins = s.get("Instructions", [])
        print(f"\n=== {seg:04X}:{off:04X} ({len(ins)} insns) ===")
        for i in ins:
            a = i["Address"]
            print(f"{a['Segment']:04X}:{a['Offset']:04X}  {i['Bytes']:<16} {i['Assembly']}")


if __name__ == "__main__":
    main()