"""Disassemble 1CFC:0DC9 (far 4418) and 1CFC:09A8 (far 440C) from the oracle."""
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
            lines.append(f"{a['Offset']:04X}  {ins['Bytes']:<16} {ins['Assembly']}")
        return "\n".join(lines)
    return str(r)[:3000]

out = []
out.append("=== 1CFC:09A8 CompareAndCopyRow (far 440C) ===")
out.append(dis(0x1CFC, 0x09A8, 40))
out.append("=== 1CFC:0DC9 (far 4418) ===")
out.append(dis(0x1CFC, 0x0DC9, 60))
text = "\n".join(out)
open(r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\disasm_blitter_targets.txt", "w").write(text)
print(text)