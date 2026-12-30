"""Disassemble the 1CFC veneer 0100..017B + the rest of 960A from the oracle."""
import sys

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()

def dis(seg, off, n):
    r = o.call("read_disassembly", {"segment": seg, "offset": off, "instructionCount": n})
    if isinstance(r, dict) and "Instructions" in r:
        lines = []
        for ins in r["Instructions"]:
            a = ins["Address"]
            lines.append(f"{a['Offset']:04X}  {ins['Bytes']:<14} {ins['Assembly']}")
        return "\n".join(lines)
    return str(r)[:3000]

out = []
out.append("=== 1CFC veneer 0100..017B ===")
out.append(dis(0x1CFC, 0x0100, 48))
out.append("=== 960A continued (0x9629..0x9660) ===")
out.append(dis(0x017E, 0x9629, 30))
text = "\n".join(out)
open(r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\disasm_veneer_960a.txt", "w").write(text)
print(text)