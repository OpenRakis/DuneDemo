"""Disassemble live 1CFC:174A..1782 (the DX==0 entry block)."""
import sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
from probe_1cfc_buf import Mcp

m = Mcp(int(sys.argv[1]) if len(sys.argv) > 1 else 3778)
dis = m.call("read_disassembly", {"segment": 0x1CFC, "offset": 0x174A, "instructionCount": 16})
sc = dis.get("structuredContent", dis)
for ins in sc.get("Instructions", []):
    a = ins["Address"]
    print(f"{a['Offset']:04X}  {ins['Assembly']}")