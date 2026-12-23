"""Dump the model's seeded tables from the decoded DUNEADL image.

Replicates AdlibModulePlayer.SeedTables (image index = DS offset - 0x100):
  0x132  9 words  operator register pairs   -> image 0x32..0x42
  0x144 12 words  note frequency table       -> image 0x44..0x5B
  0x15C  9 words  stored voice frequency     -> image 0x5C..0x6B
  0x16E  9 bytes  operator slot low          -> image 0x6E..0x76
  0x177  9 bytes  operator slot high         -> image 0x77..0x7F
  0x180 23 bytes  xlat tables                -> image 0x80..0x96
"""
import sys

path = sys.argv[1] if len(sys.argv) > 1 else \
    r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\sqzcheck\bin\Release\net11.0\cs_out\DUNEADL.bin"
img = open(path, "rb").read()
print(f"image length: {len(img)} (0x{len(img):X})")


def word(ds_off):
    idx = ds_off - 0x100
    return img[idx] | (img[idx + 1] << 8)


def byte(ds_off):
    return img[ds_off - 0x100]


print("\n_operatorRegisterPairs (DS 0x132, 9 words):")
print("  " + " ".join(f"{word(0x132 + 2 * i):04X}" for i in range(9)))
print("\n_noteFrequencyTable (DS 0x144, 12 words):")
print("  " + " ".join(f"{word(0x144 + 2 * i):04X}" for i in range(12)))
print("\n_storedVoiceFrequency (DS 0x15C, 9 words):")
print("  " + " ".join(f"{word(0x15C + 2 * i):04X}" for i in range(9)))
print("\n_operatorSlotLow (DS 0x16E, 9 bytes):")
print("  " + " ".join(f"{byte(0x16E + i):02X}" for i in range(9)))
print("\n_operatorSlotHigh (DS 0x177, 9 bytes):")
print("  " + " ".join(f"{byte(0x177 + i):02X}" for i in range(9)))
print("\n_xlatTables (DS 0x180, 23 bytes):")
print("  " + " ".join(f"{byte(0x180 + i):02X}" for i in range(23)))