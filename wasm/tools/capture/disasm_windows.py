"""disasm_windows.py — dump disasm windows around several addresses to a file."""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from mcp_oracle import Oracle

o = Oracle(url="http://127.0.0.1:3778/mcp")
targets = [
    ("1CFC", 0x1822, 0x17E0, 32),
    ("017E", 0x946E, 0x9440, 24),
    ("017E", 0x9834, 0x9810, 24),
    ("1CFC", 0x2C1F, 0x2C00, 24),
    ("1CFC", 0x2C51, 0x2C40, 16),
]
out = []
for segname, ip, start, count in targets:
    seg = int(segname, 16)
    r = o.call("read_disassembly", {"segment": seg, "offset": start, "instructionCount": count})
    sc = r.get("structuredContent", r) if isinstance(r, dict) else r
    out.append(f"==== {segname}:{start:04X} (around {segname}:{ip:04X}) ====")
    for ins in sc.get("Instructions", []):
        a = ins["Address"]
        mark = " >>" if a["Offset"] == ip else "   "
        out.append("%s %s:%04X  %-12s %s" % (mark, segname, a["Offset"], ins["Bytes"], ins["Assembly"]))
    out.append("")
txt = "\n".join(out)
open(r"C:\Users\noalm\.copilot\session-state\d8187a73-5a98-44ab-97bf-6f18cbd808af\files\fb_writer_disasm.txt", "w").write(txt)
o.call("resume_emulator")
print(txt)