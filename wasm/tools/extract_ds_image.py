# extract_ds_image.py — pull the DS-page init image out of the byte-exact build.
#
# ResourceDirectoryData.cs documents "file = DS + 0xBEA0" for the directory
# region. Verify that mapping empirically (anchor on an ASCIIZ name), then dump
# the whole data-segment init image (DS 0x0000..0x44C3) to ds_init_image.bin
# and survey it: where the walk word lists (DS 0x14A0..0x1580, 0x3A84..) live.
import struct

EXE = r"build\DUNEDEM.EXE"
OUT = r"wasm\tools\ds_init_image.bin"

data = open(EXE, "rb").read()
print("exe size", hex(len(data)))

anchor = b"tablat.bin\x00"
x = data.find(anchor)
print("anchor 'tablat.bin' at file", hex(x))
base = x - 0x3EC3
print("implied file base (file = DS + base):", hex(base))

a2 = data.find(b"\xfc\x04icones.hif\x00")
print("icones.hif record at file", hex(a2), "-> DS", hex(a2 - base), "(expect 0x3FD4)")

img = data[base:base + 0x44C4]
assert len(img) == 0x44C4, hex(len(img))
open(OUT, "wb").write(img)
print("wrote", OUT, hex(len(img)), "bytes (DS 0x0000..0x44C3)")

def words(off, n):
    return [hex(w) for w in struct.unpack_from("<%dH" % n, img, off)]
print("DS:0x14A0:", words(0x14A0, 24))
print("DS:0x14D6:", words(0x14D6, 12))
print("DS:0x14F0:", words(0x14F0, 12))
print("DS:0x1516:", words(0x1516, 12))
print("DS:0x152A:", words(0x152A, 12))
print("DS:0x153E:", words(0x153E, 12))
print("DS:0x154C:", words(0x154C, 12))
print("DS:0x1572:", words(0x1572, 12))
print("DS:0x1590:", words(0x1590, 12))
print("DS:0x3A84:", words(0x3A84, 12))
print("DS:0x3A8C:", words(0x3A8C, 12))
print("DS:0x54AC..:", words(0x54AC, 10))
print("DS:0x5FD7..:", words(0x5FD7, 17))
print("DS:0x3E0C:", words(0x3E0C, 4))
