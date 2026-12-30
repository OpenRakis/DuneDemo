"""Simulate the 017E:950F word-list walk over a decoded .SQZ payload.

Walk rules (from live disasm):
  SI = 2
  loop:
    w = word[SI]            (little-endian, SI can be odd!)
    if w == 0x0100: SI += 3; continue          (lods already did +2)
    if w == 0xFFFF: exit
    count = (w >> 8) or 0x100                    (BH; 0 -> CH=1 -> 0x100)
    stride = count * 3
    DX = SI; SI += stride; call 440C; continue
"""
import struct
import sys


def walk(data: bytes, max_steps=50_000_000):
    n = len(data)
    si = 2
    steps = 0
    landings = []
    while steps < max_steps:
        steps += 1
        if si + 1 >= n:
            return ("ran-off-end", si, steps, landings)
        w = data[si] | (data[si + 1] << 8)
        si += 2  # lodsword advances SI past the word it read
        if w == 0x0100:
            si += 3
            continue
        if w == 0xFFFF:
            landings.append((si, steps))
            return ("FFFF-terminator", si, steps, landings)
        count = (w >> 8) & 0xFF
        if count == 0:
            count = 0x100
        stride = count * 3
        landings.append((si, steps))
        si += stride
    return ("max-steps", si, steps, landings)


if __name__ == "__main__":
    import os
    cs = r"wasm\tools\sqzcheck\bin\Release\net11.0\cs_out"
    for name in ["CRYO", "INTDS", "SHAI", "STARS", "SKY", "DUNEVGA", "BACK", "MAP"]:
        p = os.path.join(cs, name + ".bin")
        if not os.path.exists(p):
            # decode on the fly
            sys.path.insert(0, r"wasm\tools")
            import sqz_probe
            data = open(os.path.join(sqz_probe.DEMO, name + ".SQZ"), "rb").read()
            body = open(sqz_probe.EXE, "rb").read()[sqz_probe.BODY_FILE_START:sqz_probe.BODY_FILE_END + 1]
            data = bytes(sqz_probe.decode_sqz(data, body)[0:data[0] | (data[1] << 8)])
        else:
            data = open(p, "rb").read()
        outcome, si, steps, landings = walk(data)
        print(f"{name:10} len={len(data):6} -> {outcome:16} endSI={si:#x} steps={steps} landings={len(landings)}")
        print("   first landings:", [(hex(o), s) for o, s in landings[:12]])