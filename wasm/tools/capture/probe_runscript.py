"""Disassemble oracle RunScript (017E:2D51..) and probe command-stream staging."""
import json
import sys

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
from probe_957f import Mcp

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778


def main():
    m = Mcp(PORT)
    m.call("pause_emulator")
    cpu = m.call("read_cpu_state").get("structuredContent", {})
    cs = cpu["CS"]
    ds = cpu["DS"]
    dis = m.call("read_disassembly", {"segment": cs, "offset": 0x2D51, "instructionCount": 90})
    for ins in dis.get("structuredContent", {}).get("Instructions", []):
        a = ins["Address"]
        print(f"{a['Offset']:04X}  {ins['Bytes']:<20} {ins['Assembly']}")
    m.call("resume_emulator")


if __name__ == "__main__":
    main()