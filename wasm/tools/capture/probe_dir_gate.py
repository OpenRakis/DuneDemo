"""Read the TARGET's live resource directory + RLE gate byte from the engine DS window.

Engine window DS=0xD48 (3400). Resource directory base = DS:0x42A7 (16-bit entries).
Gate byte = DS:0x54B6. Reads:
  - directory ids 0..47 (words at 0x42A7 + id*2)
  - gate byte and neighbours at 0x54B6
Prints as a table so it can be diffed against the WASM side.
"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mcpcli

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
mcpcli.handshake(PORT)


def read_mem(segment, offset, length):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": "read_memory",
                                "arguments": {"segment": segment, "offset": offset, "length": length}}}, port=PORT)
    if r is None or "error" in (r or {}):
        return None
    sc = r.get("result", {}).get("structuredContent")
    return sc


def cpu():
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": "read_cpu_state", "arguments": {}}}, port=PORT)
    sc = r.get("result", {}).get("structuredContent") if r else None
    return sc


st = cpu()
print("CPU state:", st)
DS = 3400  # 0xD48 engine window

# Directory: 48 words at 0x42A7
dirblk = read_mem(DS, 0x42A7, 48 * 2)
print("\n=== resource directory DS:0x42A7 (48 words) ===")
if isinstance(dirblk, dict):
    # figure out which key holds the bytes
    print("keys:", list(dirblk.keys()))
    print(dirblk)
else:
    print(dirblk)

# Gate byte region 0x54B0..0x54C0
gateblk = read_mem(DS, 0x54B0, 16)
print("\n=== gate region DS:0x54B0 (16 bytes) ===")
print("keys:" , list(gateblk.keys()) if isinstance(gateblk, dict) else gateblk)
if isinstance(gateblk, dict):
    print(gateblk)