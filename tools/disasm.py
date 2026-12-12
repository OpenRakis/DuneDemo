# Linear/recursive 16-bit x86 disassembly harness for DUNEDEM reconstruction.
# Usage:
#   python tools\disasm.py <exe> <start_file_off> <end_file_off> [-o out.txt] [-m linear|recursive]
# All addresses in output are FILE offsets; image offset = file_off - 0x200.
import sys
from capstone import *

def main():
    args = sys.argv[1:]
    exe = args[0]; start = int(args[1], 0); end = int(args[2], 0)
    out = None; mode = 'linear'
    i = 3
    while i < len(args):
        if args[i] == '-o': out = args[i+1]; i += 2
        elif args[i] == '-m': mode = args[i+1]; i += 2
        else: i += 1
    data = open(exe, 'rb').read()
    md = Cs(CS_ARCH_X86, CS_MODE_16)
    md.detail = True
    lines = []
    if mode == 'linear':
        # byte-skipping sweep: on undecodable byte emit db and advance 1
        addr = start
        end = min(end, len(data))
        while addr < end:
            gen = md.disasm(data[addr:end], addr, count=1)
            ins = next(gen, None)
            if ins is not None and ins.size:
                lines.append(f"{ins.address:05X}: {ins.bytes.hex(' '):<24} {ins.mnemonic} {ins.op_str}")
                addr += ins.size
            else:
                lines.append(f"{addr:05X}: {data[addr]:02X} db 0x{data[addr]:02X} ; <undecodable>")
                addr += 1
    else:
        # recursive: follow direct jumps/calls within range
        seen = set()
        stack = [start]
        while stack:
            addr = stack.pop()
            while addr in range(start, end) and addr not in seen:
                seen.add(addr)
                gen = md.disasm(data[addr:end], addr, count=1)
                chunk = next(gen, None)
                if chunk is None or not chunk.size:
                    lines.append(f"{addr:05X}: {data[addr:end][addr:start].hex() if False else ''} db {data[addr]:02X} ; <undecodable>")
                    addr += 1
                    continue
                ins = chunk
                lines.append(f"{ins.address:05X}: {ins.bytes.hex(' '):<20} {ins.mnemonic} {ins.op_str}")
                nxt = ins.address + ins.size
                mn = ins.mnemonic
                if mn.startswith('j'):
                    # resolve direct jump target (imm)
                    op = ins.operands[0] if ins.operands else None
                    if op and op.type == X86_OP_IMM:
                        tgt = op.imm
                        if start <= tgt < end: stack.append(tgt)
                        addr = nxt
                        continue
                elif mn == 'call':
                    op = ins.operands[0] if ins.operands else None
                    if op and op.type == X86_OP_IMM:
                        tgt = op.imm
                        if start <= tgt < end: stack.append(tgt)
                elif mn == 'ret' or mn == 'retf' or mn == 'iret':
                    addr = nxt
                    break
                addr = nxt
        lines.sort(key=lambda s: int(s.split(':')[0], 16))
    text = '\n'.join(lines) + '\n'
    if out:
        open(out, 'w').write(text)
        print(f"wrote {len(lines)} lines to {out}")
    else:
        sys.stdout.write(text)

if __name__ == '__main__':
    main()