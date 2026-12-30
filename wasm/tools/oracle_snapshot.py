"""Paused consistent snapshot of the live oracle's engine state."""
import json
import sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()
print("pause:", o.call("pause_emulator"))
st = o.call("read_cpu_state")
ds = st["DS"]
print(f"CPU: CS=0x{st['CS']:04X} IP=0x{st['IP']:04X} DS=0x{ds:04X} ES=0x{st['ES']:04X} "
      f"AX=0x{st['EAX']:04X} BX=0x{st['EBX']:04X} CX=0x{st['ECX']:04X} DX=0x{st['EDX']:04X} "
      f"SI=0x{st['ESI']:04X} DI=0x{st['EDI']:04X} BP=0x{st['EBP']:04X} SP=0x{st['ESP']:04X} Cycles={st['Cycles']}")


def words(seg, off, n):
    r = o.call("read_memory", {"segment": seg, "offset": off, "length": n * 2})
    d = bytes.fromhex(r["Data"])
    return [int.from_bytes(d[i:i + 2], "little") for i in range(0, len(d) - 1, 2)]


def raw(seg, off, n):
    r = o.call("read_memory", {"segment": seg, "offset": off, "length": n})
    return bytes.fromhex(r["Data"])


# Engine data words
for base, n, name in ((0x54A0, 24, "54A0 heap ptrs"), (0x5FB0, 48, "5FB0 stage/juggle")):
    ws = words(ds, base, n)
    print(f"DS:{base:04X} ({name}):")
    for i in range(0, len(ws), 8):
        print("  " + " ".join(f"{w:04X}" for w in ws[i:i + 8]))

# Set-element table @5E63 stride 4
tab = words(ds, 0x5E63, 122)
print("table@5E63 (offset/segment per entry):")
for i in range(0, 61):
    off_, seg_ = tab[i * 2], tab[i * 2 + 1]
    if off_ or seg_:
        print(f"  [{i:2d}] off=0x{off_:04X} seg=0x{seg_:04X}")

# Heap top segment from [54AE]; dump heap start
top = words(ds, 0x54AE, 1)[0]
cursor = words(ds, 0x54AC, 1)[0]
print(f"[54AE]=0x{top:04X} [54AC]=0x{cursor:04X}")
if top:
    hb = raw(top, 0, 64)
    print(f"heap ES=0x{top:04X}:0000: {hb.hex(' ')}")
    # cursor region
    cb = raw(top, cursor & ~1, 32)
    print(f"heap @cursor 0x{cursor:04X}: {cb.hex(' ')}")

# The walk staging: [5FD7]=offset, [5FD9]=segment -> read DS:SI word list there
w5fd7 = words(ds, 0x5FD7, 1)[0]
w5fd9 = words(ds, 0x5FD9, 1)[0]
print(f"[5FD7]=0x{w5fd7:04X} [5FD9]=0x{w5fd9:04X}")
if w5fd9:
    wl = words(w5fd9, w5fd7, 24)
    print(f"walk list @0x{w5fd9:04X}:0x{w5fd7:04X}: " + " ".join(f"{w:04X}" for w in wl))

print("resume:", o.call("resume_emulator"))