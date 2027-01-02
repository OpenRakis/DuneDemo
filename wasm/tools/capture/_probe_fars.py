"""Decode the demo's DS-relative far-pointer table (017E:0x44xx) from the oracle.

Each far pointer slot is 4 bytes: low word = offset, high word = segment.
Prints segment:offset for a window of slots so we can map call far DS:[0x44NN]
to its target routine.
"""
import json
import sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpclient

mcpclient.handshake()

# Read 017E:0x4400 .. 0x44CF (208 bytes = 52 far-pointer slots)
sc = mcpclient.call("read_memory", {"segment": 0x17E, "offset": 0x4400, "length": 208})
# structuredContent shape: find the hex/bytes field
if isinstance(sc, dict):
    data_hex = None
    for k in ("data", "hex", "bytes", "content", "memory"):
        if k in sc:
            data_hex = sc[k]
            break
    if data_hex is None:
        # maybe the whole thing is a list of ints
        print("keys:", list(sc.keys()))
        data_hex = sc
else:
    data_hex = sc

print("raw type:", type(data_hex))
print(json.dumps(sc)[:500] if isinstance(sc, dict) else str(sc)[:500])