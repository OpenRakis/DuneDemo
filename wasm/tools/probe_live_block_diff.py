"""Dump the live block region (8E02) in <=4096 chunks, find FFFF words,
and diff against the decoded CRYO.bin / INTDS payload if available."""
import sys
sys.path.insert(0, r"wasm\tools")
from mcp_oracle import Oracle

o = Oracle()

SEG = 0x8E02
TOTAL = 0x8000
buf = bytearray(TOTAL)
off = 0
while off < TOTAL:
    n = min(4096, TOTAL - off)
    r = o.call("read_memory", {"segment": SEG, "offset": off, "length": n})
    hexs = r.get("Data", r.get("data", r if isinstance(r, str) else ""))
    if isinstance(hexs, str):
        chunk = bytes.fromhex(hexs.replace(" ", ""))
    else:
        chunk = bytes(hexs)
    buf[off:off + len(chunk)] = chunk
    off += n

print("dumped", len(buf), "bytes of live block at", hex(SEG))
print("first 64:", buf[:64].hex(" "))

# find 0xFFFF words (byte pattern FF FF) at even offsets
ffff = [i for i in range(0, len(buf) - 1, 2) if buf[i] == 0xFF and buf[i + 1] == 0xFF]
print("FFFF word count:", len(ffff), "first 20 even-offs:", [hex(x) for x in ffff[:20]])
print("all odd-offs count:", sum(1 for i in range(1, len(buf) - 1, 2) if buf[i] == 0xFF and buf[i + 1] == 0xFF))

# compare with decoded CRYO.bin
cryo = open(r"wasm\tools\sqzcheck\bin\Release\net11.0\cs_out\CRYO.bin", "rb").read()
print("decoded CRYO size:", len(cryo))
# search live buf for the first 16 bytes of cryo
pat = cryo[:16]
idx = buf.find(pat)
print("cryo[:16] found in live block at:", hex(idx) if idx >= 0 else None)
# longest common prefix between live block at 0 and cryo at 0
n = 0
while n < min(len(buf), len(cryo)) and buf[n] == cryo[n]:
    n += 1
print("common prefix live@0 vs cryo@0:", n, "bytes; live:", buf[max(0,n-8):n+8].hex(" "), "cryo:", cryo[max(0,n-8):n+8].hex(" "))

# entropy profile: 1KB blocks, count nonzero
print("nonzero profile (per 1KB):", [sum(1 for b in buf[i:i+1024] if b) for i in range(0, 0x4000, 1024)])