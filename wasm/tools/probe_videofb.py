"""Probe the live oracle (3778) for the video FB pipeline ground truth.

Reads: CPU state, the 1CFC veneer far-pointer table, and the region the engine
calls through (far slots 0x4404+). Per standing rules: python, use the graph.
"""
import json, sys
from mcp_oracle import Oracle

o = Oracle()
st = o.call("read_cpu_state")
print("CPU:", json.dumps(st)[:400])

# Segment registers of interest
def seg(name):
    v = st.get(name, st.get(name.lower()))
    if isinstance(v, str):
        try: return int(v, 16)
        except: return None
    return v

print("DS=%s ES=%s CS=%s SS=%s" % (seg("DS"), seg("ES"), seg("CS"), seg("SS")))

# The 1CFC veneer table: far pointers at 1CFC:0100..017B
# Each far pointer = 4 bytes (off lo,off hi, seg lo,seg hi)? Or 2-byte off + implied seg?
# Read a chunk and dump as words.
for segname in (0x1CFC,):
    try:
        b = o.call("read_memory", {"segment": segname, "offset": 0x100, "length": 0x80})
        if isinstance(b, dict):
            for k in ("Data","data","bytes","hex","content"):
                if k in b:
                    v=b[k]
                    b = bytes.fromhex(v) if isinstance(v,str) else bytes(v)
                    break
        b = bytes(b)
        print(f"\nSEG {segname:04X}:0100 .. +0x80 as words:")
        for i in range(0, len(b)-1, 2):
            w = b[i] | (b[i+1]<<8)
            print(f"  {segname:04X}:{0x100+i:04X} = {w:04X}   ({b[i]:02X} {b[i+1]:02X})")
    except Exception as e:
        print(f"read {segname:04X} ERR {e}")