"""Ground the RLE dispatcher address via the oracle CFG graph + disassembly."""
import sys, json
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()

# 1) What does the disassembler say at 1CFC:0D99 and 017E:0D99?
for seg in (0x1CFC, 0x017E):
    try:
        r = o.call("read_disassembly", {"segment": seg, "offset": 0x0D99, "instructionCount": 12})
        print(f"--- disasm {seg:04X}:0D99 ---")
        print(json.dumps(r)[:1500])
    except Exception as e:
        print(f"disasm {seg:04X} failed: {e}")

# 2) list_functions: find RLE-ish functions
try:
    r = o.call("list_functions")
    s = json.dumps(r)
    print("list_functions len:", len(s))
    print(s[:1200])
except Exception as e:
    print("list_functions failed:", e)