"""Disassemble the original 017E:2A80-2C10 region from the live oracle.

Ground truth for the [51E1]/[51E0] branch that gates Block2BAB (440C
CompareAndCopyRow) vs Block2BCB (449C CopyRowToDisplay) in the repro.
"""
import json
import sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()

def disasm(seg, off, count):
    r = o.call("read_disassembly", {"segment": seg, "offset": off, "instructionCount": count})
    if isinstance(r, dict) and r.get("isError"):
        return f"ERROR {json.dumps(r)[:200]}"
    return r

# 017E:2A80 .. 2C10 — the pattern/blit branch region
r = disasm(0x017E, 0x2A80, 120)
print(json.dumps(r, indent=1)[:6000] if not isinstance(r, str) else r)