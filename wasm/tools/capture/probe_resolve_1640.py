"""Resolve 1CFC:1640 region + oracle slot values (5FF0 family, 3ACB buffer)."""
import sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
from probe_1cfc_buf import Mcp

m = Mcp(int(sys.argv[1]) if len(sys.argv) > 1 else 3778)

print("=== live DS:5FEC..5FF8 ===")
r = m.call("read_memory", {"segment": 0x0D48, "offset": 0x5FEC, "length": 12})
print(r.get("structuredContent", r))

print("=== live DS:3ACB..3ACF (audio buffer ptr words) ===")
r = m.call("read_memory", {"segment": 0x0D48, "offset": 0x3ACB, "length": 8})
print(r.get("structuredContent", r))

print("=== live DS:5411..5420 (accumulator slots) ===")
r = m.call("read_memory", {"segment": 0x0D48, "offset": 0x5411, "length": 16})
print(r.get("structuredContent", r))

print("=== live 1CFC:1630..16F0 disasm ===")
dis = m.call("read_disassembly", {"segment": 0x1CFC, "offset": 0x1630, "instructionCount": 50})
sc = dis.get("structuredContent", dis)
for ins in sc.get("Instructions", []):
    a = ins["Address"]
    print(f"{a['Offset']:04X}  {ins['Assembly']}")

print("=== live 1CFC:1770..1790 disasm (174A epilogue) ===")
dis = m.call("read_disassembly", {"segment": 0x1CFC, "offset": 0x1770, "instructionCount": 10})
sc = dis.get("structuredContent", dis)
for ins in sc.get("Instructions", []):
    a = ins["Address"]
    print(f"{a['Offset']:04X}  {ins['Assembly']}")

print("=== live 1CFC:39D9 disasm (4498 target) ===")
dis = m.call("read_disassembly", {"segment": 0x1CFC, "offset": 0x39D9, "instructionCount": 24})
sc = dis.get("structuredContent", dis)
for ins in sc.get("Instructions", []):
    a = ins["Address"]
    print(f"{a['Offset']:04X}  {ins['Assembly']}")