"""Snapshot the engine DS globals (0x0D48) + live block content from the oracle.

Standing-rules probe: python, not powershell. Oracle port 3778.
"""
import json
import sys

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle, read_mem

o = Oracle()
st = o.call("read_cpu_state")
print("CPU:", {k: st[k] for k in ("CS", "DS", "ES", "SS", "IP", "ESI", "EDI", "EBX", "ECX")})

ENG_DS = 0x0D48
words = {}
for off in (0x54AC, 0x54AE, 0x54B0, 0x54B6, 0x54BC, 0x5FD7, 0x5FD9, 0x5FDB,
            0x5FEC, 0x5FEE, 0x5FF0, 0x5FF4, 0x3E0C):
    try:
        b = read_mem(o, ENG_DS, off, 2)
        words[off] = int.from_bytes(b, "little")
    except Exception as e:
        words[off] = None
        print(f"DS:{off:04X} ERR {e}")
print("engine words:", {f"{k:04X}": (f"0x{v:04X}" if v is not None else None) for k, v in words.items()})

# set-element table 5E63, stride 4, 61 entries
try:
    b = read_mem(o, ENG_DS, 0x5E63, 4 * 61)
    ents = [(int.from_bytes(b[i*4:i*4+2], "little"), int.from_bytes(b[i*4+2:i*4+4], "little")) for i in range(61)]
    nz = [(i, e) for i, e in enumerate(ents) if e != (0, 0)]
    print(f"table@5E63: {len(nz)} nonzero; sample: " +
          " ".join(f"[{i}]={e[0]:04X}/{e[1]:04X}" for i, e in nz[:10]))
except Exception as e:
    print("table ERR", e)

# Live block: DS:[5FD9] = block segment, offset DS:[5FD7]; dump first 64 words
blk_seg = words.get(0x5FD9)
blk_off = words.get(0x5FD7)
if blk_seg:
    try:
        b = read_mem(o, blk_seg, blk_off or 0, 128)
        ws = [int.from_bytes(b[i:i+2], "little") for i in range(0, len(b), 2)]
        print(f"block {blk_seg:04X}:{blk_off:04X} first words:",
              " ".join(f"{w:04X}" for w in ws))
    except Exception as e:
        print("block ERR", e)

# The ES window word [5FF0] as seen by the scan: same engine DS.
es_seg = words.get(0x5FF0)
if es_seg and es_seg != blk_seg:
    try:
        b = read_mem(o, es_seg, 0, 64)
        ws = [int.from_bytes(b[i:i+2], "little") for i in range(0, len(b), 2)]
        print(f"[5FF0] seg {es_seg:04X}:0000 first words:", " ".join(f"{w:04X}" for w in ws))
    except Exception as e:
        print("es ERR", e)