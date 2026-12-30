"""Capture 1CFC:1782 main-loop continuation (from 0x17A2)."""
import sys

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
from probe_scriptstream import Mcp


def main():
    m = Mcp(3778)
    d = m.call("read_disassembly", {"segment": 0x1CFC, "offset": 0x17A2,
                                     "instructionCount": 70})
    s = d.get("structuredContent", d)
    for i in s.get("Instructions", []):
        a = i["Address"]
        print(f"{a['Segment']:04X}:{a['Offset']:04X}  {i['Bytes']:<16} {i['Assembly']}")


if __name__ == "__main__":
    main()