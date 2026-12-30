"""Disassemble scan + dispatch + 960A regions from the live oracle; write to file."""
import sys

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()

def dis(seg, off, n):
    r = o.call("read_disassembly", {"segment": seg, "offset": off, "instructionCount": n})
    if isinstance(r, dict):
        for k in ("Disassembly", "disassembly", "Lines", "lines", "Text", "text", "content"):
            if k in r:
                v = r[k]
                if isinstance(v, list):
                    return "\n".join(str(x) for x in v)
                return str(v)
        return str(r)[:4000]
    return str(r)

out = []
out.append("=== 9522 scan loop (want es-prefixed lodsw?) ===")
out.append(dis(0x017E, 0x9520, 24))
out.append("=== 9594 dispatch ===")
out.append(dis(0x017E, 0x9594, 30))
text = "\n".join(out)
open(r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\disasm_scan_dispatch.txt", "w").write(text)
print(text)