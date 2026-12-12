# Reachability analysis: find the code footprint of build\unpacked.exe by
# recursive descent from the EXE entry (file 0x200), following direct calls/jmps.
# Reports reachable (code) vs unreachable (data) file-offset ranges.
import sys
from capstone import *
from capstone.x86 import X86_OP_IMM, X86_OP_MEM

exe = sys.argv[1] if len(sys.argv) > 1 else r'C:\Users\noalm\source\repos\DuneDemo\build\unpacked.exe'
data = open(exe, 'rb').read()
md = Cs(CS_ARCH_X86, CS_MODE_16)
md.detail = True

ENTRY = 0x200
END = len(data)
reachable = bytearray(END)  # 1 = byte is part of a decoded instruction
stack = [ENTRY]
instr_count = 0
while stack:
    addr = stack.pop()
    while ENTRY <= addr < END and not reachable[addr]:
        gen = md.disasm(data[addr:END], addr, count=1)
        ins = next(gen, None)
        if ins is None or not ins.size:
            break  # undecodable: stop this path
        for i in range(ins.size):
            reachable[addr + i] = 1
        instr_count += 1
        nxt = addr + ins.size
        mn = ins.mnemonic
        if mn.startswith('j') and mn != 'jmp':  # Jcc rel: follow both paths? just direct target
            if ins.operands and ins.operands[0].type == X86_OP_IMM:
                t = ins.operands[0].imm & 0xFFFF
                if ENTRY <= t < END: stack.append(t)
            addr = nxt
            continue
        if mn == 'jmp':
            if ins.operands and ins.operands[0].type == X86_OP_IMM:
                t = ins.operands[0].imm & 0xFFFF
                if ENTRY <= t < END: stack.append(t)
            addr = nxt
            continue
        if mn == 'call':
            if ins.operands and ins.operands[0].type == X86_OP_IMM:
                t = ins.operands[0].imm & 0xFFFF
                if ENTRY <= t < END: stack.append(t)
            addr = nxt
            continue
        if mn in ('ret', 'retf', 'iret', 'iretf'):
            addr = nxt
            break
        addr = nxt

# summarize reachable ranges
ranges = []
i = ENTRY
while i < END:
    if reachable[i]:
        j = i
        while j < END and reachable[j]: j += 1
        ranges.append((i, j))
        i = j
    else:
        i += 1

total_reach = sum(b - a for a, b in ranges)
print(f"instructions decoded: {instr_count}")
print(f"reachable bytes: {total_reach} / {END - ENTRY} image bytes ({100*total_reach/(END-ENTRY):.1f}%)")
print(f"reachable ranges: {len(ranges)}")
print("\nreachable ranges (file offsets):")
for a, b in ranges:
    print(f"  0x{a:05X}..0x{b-1:05X}  ({b-a} bytes)")