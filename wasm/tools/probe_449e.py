# Probe the oracle for the 449E cs:/string-table question.
# 449E: Si = W[C414]; loop lodsb over "code image"; table pattern expected
# {0001,0066,013E,0098} somewhere (ConstTable3418 guess was wrong file-wise).
# Questions: where does W[C414] live at runtime, what points where, and where
# is the string table that the loop scans?
import json, sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from mcp_oracle import Oracle, cpu_state, read_mem

URL = "http://localhost:8081/mcp"

def words(b):
    return [int.from_bytes(b[i:i+2], "little") for i in range(0, len(b) - 1, 2)]

def hexs(b):
    return b.hex(" ")

o = Oracle(url=URL)
st = cpu_state(o)
print("CPU:", json.dumps(st))
ds = st.get("DS", st.get("ds"))
cs = st.get("CS", st.get("cs"))
ds = int(ds, 16) if isinstance(ds, str) else ds
cs = int(cs, 16) if isinstance(cs, str) else cs
print(f"DS=0x{ds:04X} CS=0x{cs:04X}")

# 1) W[C414] and the movsw destination area C40C..C42B in the DS window
for off in (0xC400, 0xC40C, 0xC414):
    try:
        b = read_mem(o, ds, off, 32)
        print(f"DS:{off:04X}: words = " + " ".join(f"{w:04X}" for w in words(b)))
    except Exception as e:
        print(f"DS:{off:04X} ERR {e}")

# 2) CS window around 0x3418 (the file-mapped guess)
for seg in (cs, 0x017E):
    try:
        b = read_mem(o, seg, 0x3400, 64)
        print(f"SEG:3400 (seg=0x{seg:04X}): " + hexs(b))
    except Exception as e:
        print(f"seg 0x{seg:04X}:3400 ERR {e}")

# 3) Search DS window and CS window for the expected table pattern
#    00 00 01 00 66 00 3E 01 98 00  (words 0001,0066,013E,0098)
pat = bytes([0x00, 0x00, 0x01, 0x00, 0x66, 0x00, 0x3E, 0x01, 0x98, 0x00])
for label, seg in (("DS", ds), ("CS", cs)):
    try:
        # search_memory MCP tool scans conventional RAM given segment+pattern
        r = o.call("search_memory", {"segment": seg, "pattern": pat.hex(" ")})
        print(f"search_memory {label}: {json.dumps(r)[:400]}")
    except Exception as e:
        print(f"search {label} ERR {e}")