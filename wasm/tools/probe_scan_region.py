"""Live-oracle probe: disasm the 94A7..9600 FetchSetElement/scan region and
find the FFFF terminator structure in the live block (4096-chunk reads)."""
import sys
sys.path.insert(0, r"wasm\tools")
from mcp_oracle import Oracle

o = Oracle()

# --- disasm 017E:94A7 through 017E:9620 ---
d = o.call("read_disassembly", {"segment": 0x017E, "offset": 0x94A7, "instructionCount": 160})
ins = d.get("Instructions", d if isinstance(d, list) else [])
for i in ins:
    a = i["Address"]
    print(f"{a['Segment']:04X}:{a['Offset']:04X}  {i['Bytes']:<20} {i['Assembly']}")