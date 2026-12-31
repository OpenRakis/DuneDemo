# Extract the cs-image string table walked by seam 449E (017E:449E) from the
# target EXE. Mapping: code-segment offset X -> file offset 0x200+X.
# Chain: Si = imageWord(0x3420); Si = (Si + imageWord(Si)) & 0xFFFF.
# Also verifies the ConstTable3418 literal (CS:3418 = file 0x3618).
import struct, sys, pathlib

EXE = pathlib.Path(__file__).resolve().parents[2] / "dunedemo" / "DUNEDEM.EXE"
data = EXE.read_bytes()

def img_word(seg_off):
    return struct.unpack_from("<H", data, 0x200 + seg_off)[0]

def img_byte(seg_off):
    return data[0x200 + seg_off]

# Verify ConstTable3418 = { 0x0001, 0x0066, 0x013E, 0x0098 } at CS:3418
tbl = [img_word(0x3418 + 2 * i) for i in range(4)]
print(f"ConstTable3418 check: {[f'{w:04X}' for w in tbl]} (expect 0001 0066 013E 0098)")

P = img_word(0x3420)
D = img_word(P)
final = (P + D) & 0xFFFF
print(f"cs:[3420] word = {P:04X}; imageWord({P:04X}) = {D:04X}; final Si = {final:04X}")

# Dump the context around the pointer word and the table area.
def dump(seg_off, length, label):
    print(f"-- {label}: cs:{seg_off:04X}..{seg_off+length-1:04X} (file {0x200+seg_off:05X})")
    for base in range(seg_off, seg_off + length, 16):
        row = data[0x200 + base:0x200 + base + 16]
        hexs = " ".join(f"{b:02X}" for b in row)
        asc = "".join(chr(b) if 32 <= b < 127 else "." for b in row)
        print(f"  {base:04X}: {hexs}  {asc}")

dump(0x3400, 0x40, "pointer area around cs:3420")
dump(final, 0x100, "string table at final Si")

# Walk the string structure: bytes until first 0x00, marking 0x01 escapes.
print("-- string walk from final Si:")
si = final
count = 0
while count < 0x80:
    b = img_byte(si & 0xFFFF)
    if b == 0x00:
        print(f"  cs:{si:04X}: 00 (terminator) — scan ends, W[C414]={si:04X}")
        break
    print(f"  cs:{si:04X}: {b:02X} {'(escape: consumes next)' if b == 1 else ''}")
    si = (si + 1) & 0xFFFF
    count += 1