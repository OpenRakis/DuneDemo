import sys
from capstone import Cs, CS_ARCH_X86, CS_MODE_16

path = r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\sqzcheck\bin\Release\net11.0\cs_out\DUNEADL.bin"
data = open(path, "rb").read()
print(f"DUNEADL decoded: {len(data)} bytes (0x{len(data):X}); segment offset = index + 0x100")

start = int(sys.argv[1], 16) if len(sys.argv) > 1 else 0x550
end = int(sys.argv[2], 16) if len(sys.argv) > 2 else 0x650
# segment offsets given on cmdline; convert to file index (offset-0x100)
md = Cs(CS_ARCH_X86, CS_MODE_16)
md.detail = False

for base_off in range(start, end, 16):
    idx = base_off - 0x100
    chunk = data[idx:idx+16]
    if not chunk:
        break
    print(f"\n--- 209E:{base_off:04X} (file {idx:04X}: {chunk.hex(' ')}) ---")
    for ins in md.disasm(chunk, base_off):
        print(f"  {ins.address:04X}: {ins.mnemonic} {ins.op_str}")