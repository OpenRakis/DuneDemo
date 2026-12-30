"""Read the live far-pointer table of the oracle via MCP (uses mcpcli).

usage: python read_fartable.py <port> [ds_seg_hex] [start_hex] [count_bytes]
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mcpcli

port = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
start = int(sys.argv[2], 16) if len(sys.argv) > 2 else 0x4400
count = int(sys.argv[3]) if len(sys.argv) > 3 else 128

mcpcli.handshake(port)

def call(name, args):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": name, "arguments": args}}, port=port)
    return (r or {}).get("result", {}).get("structuredContent", {})

cpu = call("read_cpu_state", {})
ds = cpu.get("DS") or cpu.get("Ds") or 0xD48
print("DS =", ds, "| reading", count, "bytes at DS:", hex(start))

sc = call("read_memory", {"segment": ds, "offset": start, "length": count})
data = sc.get("Data") or sc.get("data") or ""
if isinstance(data, str) and data:
    b = bytes.fromhex(data.replace(" ", ""))
elif isinstance(data, list):
    b = bytes(data)
else:
    print("keys:", list(sc.keys()) if isinstance(sc, dict) else type(sc))
    print(repr(sc)[:300]); raise SystemExit(1)
print("got", len(b), "bytes")
for i in range(0, len(b) - 3, 4):
    off = b[i] | (b[i + 1] << 8)
    seg = b[i + 2] | (b[i + 3] << 8)
    print(f"slot {start + i:04X} -> {seg:04X}:{off:04X}")