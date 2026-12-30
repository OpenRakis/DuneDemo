"""Peek at the EXE's initialized DS image via the file = DS + 0xBEA0 mapping.

The resource directory (DS 0x3E80..0x44C3) maps 1:1 into the EXE file at
offset DS + 0xBEA0. If that mapping is linear across the whole DS image, the
word lists the demo walks (DS:0x1440..0x1590) are also EXE-initialized data
and live at file 0xD2E0..0xD430. This dumps those regions so we can tell
whether the word lists are static image data or runtime-built.
"""
import sys

EXE = r"C:\Users\noalm\source\repos\DuneDemo\dunedemo\DUNEDEM.EXE"
DELTA = 0xBEA0


def main():
    data = open(EXE, "rb").read()
    print("EXE size:", len(data), hex(len(data)))
    print("last byte offset:", hex(len(data) - 1), "= DS", hex(len(data) - 1 - DELTA))
    for ds_off in (0x1440, 0x14A0, 0x14F0, 0x1516, 0x152A, 0x153E,
                   0x154C, 0x1572, 0x1580, 0x1588, 0x1590,
                   0x3E80, 0x42A7):
        fo = ds_off + DELTA
        if fo + 32 > len(data):
            print(f"DS {ds_off:#06x} <-> file {fo:#06x}: OUT OF FILE")
            continue
        seg = data[fo:fo + 32]
        print(f"DS {ds_off:#06x} <-> file {fo:#06x}: {seg.hex(' ')}")

    # Words view of the word-list region DS 0x1440..0x15A0
    print("\nWords DS 0x1440..0x15A0 (file 0xD2E0..):")
    base = 0x1440 + DELTA
    for i in range(0, 0x160, 2):
        w = data[base + i] | (data[base + i + 1] << 8)
        print(f"  DS {0x1440 + i:#06x}: {w:#06x} ({w})")


if __name__ == "__main__":
    main()