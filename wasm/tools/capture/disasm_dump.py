"""Dump live disassembly ranges from the MCP oracle to a text file.

Usage: python -X utf8 disasm_dump.py <outfile> <seg:off> <seg:off> ...
Each arg is SSSS:OOOO; dumps 64 instructions per range.
"""
import sys
import os

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from mcp_oracle import Oracle  # noqa: E402


def main():
    outfile = sys.argv[1]
    orc = Oracle()
    orc.handshake()
    lines = []
    for spec in sys.argv[2:]:
        seg_s, off_s = spec.split(":")
        seg = int(seg_s, 16)
        off = int(off_s, 16)
        res = orc.call("read_disassembly", {
            "segment": seg,
            "offset": off,
            "instructionCount": 64,
        })
        lines.append(f"=== {seg_s}:{off_s} ===")
        instrs = None
        if isinstance(res, dict):
            instrs = res.get("Instructions") or res.get("instructions")
        if isinstance(instrs, list):
            for ins in instrs:
                addr = ins.get("Address", {})
                off_v = addr.get("Offset", 0)
                seg_v = addr.get("Segment", 0)
                lines.append(f"{seg_v:04X}:{off_v:04X}  {ins.get('Bytes',''):<20} {ins.get('Assembly','')}")
        else:
            lines.append(str(res))
    with open(outfile, "w", encoding="utf-8") as f:
        f.write("\n".join(lines))
    print(f"wrote {outfile}: {len(lines)} sections")


if __name__ == "__main__":
    main()