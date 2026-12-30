import sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli

port = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
mcpcli.handshake(port)

def call(name, args):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": name, "arguments": args}}, port=port)
    if r is None:
        return None
    if "error" in r:
        return {"ERROR": r["error"]}
    return r.get("result", {}).get("structuredContent")

# scan 1CFC:0000..1FFF for disp16 patterns BD 12 ([12BD]) and 12 13 ([1312])
pat = {"12BD": b"\xbd\x12", "1312": b"\x12\x13"}
hits = {k: [] for k in pat}
for base in range(0, 0x2000, 0x1000):
    sc = call("read_memory", {"segment": 7420, "offset": base, "length": 0x1000})
    data = bytes.fromhex(sc["Data"]) if sc and "Data" in sc else b""
    for k, p in pat.items():
        i = data.find(p)
        while i != -1:
            hits[k].append(base + i)
            i = data.find(p, i + 1)

for k, v in hits.items():
    print(f"[{k}] occurrences: {len(v)}")
    print("  " + " ".join(f"{x:04X}" for x in v))

# disasm context around each hit (show preceding 6 bytes to identify the instruction)
for k, v in hits.items():
    for off in v:
        sc = call("read_memory", {"segment": 7420, "offset": max(0, off - 6), "length": 12})
        data = bytes.fromhex(sc["Data"]) if sc and "Data" in sc else b""
        print(f"[{k}] @{off:04X}: {data.hex(' ')}")