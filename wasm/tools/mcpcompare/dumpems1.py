"""Dump EMS handle 1 (decoded WORMINTR?) and compare vs model wormintr.dec."""
import json
import mcpcall


def call(tool, args):
    body = json.dumps({
        "jsonrpc": "2.0", "id": 1, "method": "tools/call",
        "params": {"name": tool, "arguments": args},
    })
    out = json.loads(mcpcall.post(body))
    if "error" in out:
        raise SystemExit("MCP error: " + json.dumps(out["error"]))
    return out["result"].get("structuredContent", {})


def hexstr_to_bytes(h):
    h = h.replace(" ", "").replace("\r", "").replace("\n", "")
    return bytes.fromhex(h)


# Dump all pages of handle 1
def read_chunked(handle, page, total, chunk=4096):
    out = bytearray()
    off = 0
    while off < total:
        n = min(chunk, total - off)
        sc = call("read_ems_memory", {"handle": handle, "logicalPage": page, "offset": off, "length": n})
        if "Data" not in sc:
            raise SystemExit(f"read failed at handle={handle} page={page} off={off}: {sc}")
        out += hexstr_to_bytes(sc["Data"])
        off += n
    return bytes(out)


pages = []
for p in range(3):
    b = read_chunked(1, p, 16384)
    print(f"handle1 page {p}: {len(b)} bytes")
    pages.append(b)
full = b"".join(pages)
open("ems-handle1.bin", "wb").write(full)

# Dump handle 2 page 6 first 2048 bytes (resource-pool record w/ compressed+decoded headers)
h2p6 = read_chunked(2, 6, 2048)
open("ems-h2p6-head.bin", "wb").write(h2p6)
print("h2p6 head:", h2p6[:64].hex())

# Compare vs model decoded blob
model = open("wormintr.dec", "rb").read()
print(f"model wormintr.dec: {len(model)} bytes")
print(f"ems handle1 dump:   {len(full)} bytes")

# Find model blob inside handle1 dump
sig = model[:16]
idx = full.find(sig)
print(f"model header sig found in handle1 at offset: {idx}")
if idx >= 0:
    region = full[idx:idx + len(model)]
    if region == model:
        print("IDENTICAL: oracle EMS decoded blob == model wormintr.dec (full length)")
    else:
        diff = sum(1 for a, b in zip(region, model) if a != b)
        print(f"DIFFERENT: {diff} / {len(model)} bytes differ")
        # first difference
        for i, (a, b) in enumerate(zip(region, model)):
            if a != b:
                print(f"first diff at {i}: oracle={a:02X} model={b:02X}")
                print(f"  oracle ctx: {region[max(0,i-8):i+8].hex()}")
                print(f"  model  ctx: {model[max(0,i-8):i+8].hex()}")
                break