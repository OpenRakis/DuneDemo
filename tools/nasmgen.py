#!/usr/bin/env python3
"""Generate zone asm sources (asm-re\\zone_NN.asm) that reproduce build\\unpacked.exe
byte-for-byte when assembled with NASM and concatenated.

Classification: file offsets reachable by recursive descent from the entry (0x200)
via direct calls/jumps are emitted as NASM instructions; everything else is data
(db rows). Pinned offsets (build\\pins.json) are always emitted as db, for
instructions whose natural NASM encoding differs from the original bytes.
"""
import json
import os
import re
import sys

from capstone import *
from capstone.x86 import X86_OP_IMM

EXE = os.path.join('build', 'unpacked.exe')
ASM_DIR = 'asm-re'
PINS = os.path.join('build', 'pins.json')
IMAGE_START = 0x200
ZONE_SIZE = 0x1000

STRING_OPS = {
    'movsb', 'movsw', 'movsd', 'movs',
    'stosb', 'stosw', 'stosd', 'stos',
    'scasb', 'scasw', 'scas', 'scasb',
    'cmpsb', 'cmpsw', 'cmpsd', 'cmps',
    'lodsb', 'lodsw', 'lodsd', 'lodsb',
    'insb', 'insw', 'insd', 'ins',
    'outsb', 'outsw', 'outsd', 'outs',
}

# capstone 16-bit mnemonics that NASM spells differently
MNEMONIC_MAP = {
    'lcall': 'call far',
    'ljmp': 'jmp far',
}

# branch mnemonics whose operand is an absolute target we mask to 16 bits
BRANCH_MNEMS = {'jmp', 'call', 'jcxz', 'jz', 'jnz', 'ja', 'jae', 'jb', 'jbe',
                'jg', 'jge', 'jl', 'jle', 'jo', 'jno', 'js', 'jns', 'jp', 'jnp',
                'je', 'jne', 'ja', 'jae', 'jb', 'jbe', 'loop', 'loopne', 'loope',
                'jecxz', 'jmp'}

data = open(EXE, 'rb').read()
N = len(data)

md = Cs(CS_ARCH_X86, CS_MODE_16)
md.detail = True

pins = set()
if os.path.exists(PINS):
    with open(PINS) as f:
        pins = set(json.load(f))

# ---------------------------------------------------------------- reachability
# Seed the recursive-descent walk with the entry point AND every 017E offset that
# Spice86 actually traced as an executed instruction (build/listing_017E_offsets.json,
# file = 0x200 + 017E offset). The trace is authoritative for what is code: regions
# reached only via indirect dispatch (call AX / call far [table]) are invisible to
# pure direct-descent reachability, so without this seed they would be emitted as db.
reachable = bytearray(N)
stack = [IMAGE_START]
_seedList = os.path.join('build', 'listing_017E_offsets.json')
if os.path.exists(_seedList):
    with open(_seedList) as f:
        for off in json.load(f):
            if IMAGE_START <= off < N:
                stack.append(off)
instr_count = 0
while stack:
    addr = stack.pop()
    while IMAGE_START <= addr < N and not reachable[addr]:
        insn = next(md.disasm(data[addr:N], addr, count=1), None)
        if insn is None or not insn.size:
            break
        for i in range(insn.size):
            reachable[addr + i] = 1
        instr_count += 1
        nxt = addr + insn.size
        mn = insn.mnemonic
        if mn in ('call', 'jmp') or (mn.startswith('j') and mn != 'jmp'):
            if insn.operands and insn.operands[0].type == X86_OP_IMM:
                t = insn.operands[0].imm & 0xFFFF
                if IMAGE_START <= t < N:
                    stack.append(t)
        if mn in ('ret', 'retf', 'iret', 'iretf'):
            break
        addr = nxt

# reachable byte ranges
ranges = []
i = IMAGE_START
while i < N:
    if reachable[i]:
        j = i
        while j < N and reachable[j]:
            j += 1
        ranges.append((i, j))
        i = j
    else:
        i += 1

print(f"instructions decoded: {instr_count}")
print(f"reachable bytes: {sum(b - a for a, b in ranges)} / {N - IMAGE_START}")
print(f"reachable ranges: {len(ranges)}")

# ---------------------------------------------------------------- conversion
MEM_RE = re.compile(r'^(byte|word|dword)?\s*(?:ptr\s*)?((?:cs|ds|es|fs|gs|ss):)?\[(.*)\]$')
FAR_RE = re.compile(r'^0x[0-9a-fA-F]+:0x[0-9a-fA-F]+$')


def split_ops(ops):
    """Split capstone op_str on top-level commas (bracket-aware)."""
    parts, depth, cur = [], 0, []
    for ch in ops:
        if ch == '[':
            depth += 1
        elif ch == ']':
            depth -= 1
        if ch == ',' and depth == 0:
            parts.append(''.join(cur))
            cur = []
        else:
            cur.append(ch)
    if cur:
        parts.append(''.join(cur))
    return [p.strip() for p in parts]


def conv_operand(op_text, mnem, is_target):
    """Convert one capstone operand text to NASM syntax."""
    t = op_text.strip()
    m = MEM_RE.match(t)
    if m:
        size, seg, inner = m.group(1), m.group(2), m.group(3)
        out = ''
        if size:
            out += size + ' '
        if seg:
            out += seg  # already includes trailing colon
        out += '[' + inner + ']'
        return out
    if FAR_RE.match(t):
        return t.replace(':', ':')  # keep as-is; caller adds far
    # plain immediate / register
    if is_target:
        # mask sign-extended branch targets to 16 bits
        mm = re.match(r'^(0x[0-9a-fA-F]+|\d+)$', t)
        if mm:
            v = int(t, 0) & 0xFFFF
            return hex(v)
    return t


def conv_instruction(insn, addr):
    """Return NASM source line(s) for one capstone instruction, or None to use db."""
    mnem = insn.mnemonic
    ops = insn.op_str
    raw = bytes(insn.bytes)

    # string ops: drop operands (NASM encodes them implicitly in 16-bit)
    base = mnem.split()[-1] if ' ' in mnem else mnem
    if base in STRING_OPS or mnem.startswith('rep'):
        return f"    {mnem}"

    if mnem in ('lcall', 'ljmp'):
        # far call/jmp: capstone gives "[mem]" or "imm, imm" or "0:0"
        if ':' in ops:
            seg, off = ops.split(':', 1)
            return f"    {'call far' if mnem == 'lcall' else 'jmp far'} {seg}:{off}"
        if ',' in ops:
            a, b = [x.strip() for x in ops.split(',', 1)]
            return f"    {'call far' if mnem == 'lcall' else 'jmp far'} {a}:{b}"
        # memory far pointer
        return f"    {'call far' if mnem == 'lcall' else 'jmp far'} {ops}"

    # jump size modifiers from the original opcode
    mod = ''
    if mnem in ('jmp',) or mnem in ('jz', 'jnz', 'je', 'jne', 'ja', 'jae', 'jb',
                                     'jbe', 'jg', 'jge', 'jl', 'jle', 'jo', 'jno',
                                     'js', 'jns', 'jp', 'jnp'):
        op0 = raw[0]
        if op0 == 0xEB or (0x70 <= op0 <= 0x7F):
            mod = ' short'
        elif op0 == 0xE9 or (raw[0] == 0x0F and len(raw) > 1 and 0x80 <= raw[1] <= 0x8F):
            mod = ' near'
    elif mnem in ('loop', 'loopne', 'loope', 'jcxz'):
        mod = ' short'

    is_target = mnem in BRANCH_MNEMS
    parts = []
    if ops:
        for op_text in split_ops(ops):
            parts.append(conv_operand(op_text, mnem, is_target))
    body = ', '.join(parts)
    name = MNEMONIC_MAP.get(mnem, mnem)
    line = f"    {name}{mod}"
    if body:
        line += f" {body}"
    return line


def db_rows(start, end, comment_prefix=''):
    """Emit db rows for data bytes [start, end)."""
    lines = []
    addr = start
    while addr < end:
        chunk = data[addr:min(addr + 16, end)]
        vals = ', '.join(f'0x{b:02X}' for b in chunk)
        # ASCII comment when mostly printable
        txt = ''.join(chr(b) if 32 <= b < 127 else '.' for b in chunk)
        cmt = f'    ; {addr:05X}: "{txt}"' if sum(32 <= b < 127 for b in chunk) >= len(chunk) // 2 else f'    ; {addr:05X}:'
        lines.append(f'    db {vals}{cmt}')
        addr += len(chunk)
    return lines


# ---------------------------------------------------------------- zone generation
import bisect
import subprocess

os.makedirs(ASM_DIR, exist_ok=True)
n_zones = (N + ZONE_SIZE - 1) // ZONE_SIZE

# pre-decode every reachable instruction: file offset -> size
insn_at = {}
for a, b in ranges:
    addr = a
    while addr < b:
        insn = next(md.disasm(data[addr:N], addr, count=1), None)
        if insn is None or insn.size == 0:
            break
        insn_at[addr] = insn.size
        addr += insn.size

# Collapse maximal runs of zero bytes (>= 4) out of the instruction map so they
# emit as `times .. db 0x00` padding rather than a stream of `add [bx+si],al`.
# Purely cosmetic: the db/times rows reproduce the identical bytes, so the build
# stays byte-exact. Only the code/data classification of padding changes.
_zi = 0
while _zi < N:
    if data[_zi] == 0:
        _zj = _zi
        while _zj < N and data[_zj] == 0:
            _zj += 1
        if _zj - _zi >= 4:
            for _off in range(_zi, _zj):
                insn_at.pop(_off, None)
        _zi = _zj
    else:
        _zi += 1

zone_offs = [[] for _ in range(n_zones)]
for off in sorted(insn_at):
    zone_offs[off // ZONE_SIZE].append(off)

# precompute the NASM text line for each instruction
insn_text = {}
for off, size in insn_at.items():
    insn = next(md.disasm(data[off:N], off, count=1))
    line = conv_instruction(insn, off)
    if line is None:
        line = '    db ' + ', '.join(f'0x{b:02X}' for b in insn.bytes)
    insn_text[off] = line

# offsets that must be emitted as raw db bytes (NASM would encode them differently)
raw = set(pins)

# instructions straddling a zone boundary are emitted truncated in their start
# zone (the remaining bytes fall into the next zone's data run), so they must be raw
for off, size in insn_at.items():
    if off % ZONE_SIZE + size > ZONE_SIZE:
        raw.add(off)


def write_zones():
    for z in range(n_zones):
        zstart = z * ZONE_SIZE
        zend = min(zstart + ZONE_SIZE, N)
        lines = []
        lines.append(f'; zone_{z:02d}.asm - file offsets 0x{zstart:05X}..0x{zend - 1:05X}')
        lines.append('; part of the byte-exact reconstruction of build\\unpacked.exe')
        lines.append('[bits 16]')
        lines.append(f'org 0x{zstart:04X}')
        lines.append('')
        offs = zone_offs[z]
        addr = zstart
        while addr < zend:
            i = bisect.bisect_left(offs, addr)
            if i < len(offs) and offs[i] == addr:
                size = insn_at[addr]
                hx = data[addr:addr + size].hex()
                lines.append(f'; {addr:05X}: {hx}')
                if addr in raw:
                    chunk = data[addr:min(addr + size, zend)]
                    vals = ', '.join(f'0x{b:02X}' for b in chunk)
                    note = insn_text[addr].strip()
                    lines.append(f'    db {vals}    ; {note} [raw: NASM encoding differs]')
                else:
                    lines.append(insn_text[addr])
                addr += size
            else:
                nxt = offs[i] if i < len(offs) else zend
                dend = min(nxt, zend)
                if all(data[x] == 0 for x in range(addr, dend)):
                    lines.append(f'    times 0x{dend - addr:X} db 0x00    ; {addr:05X}..{dend - 1:05X} zeros')
                else:
                    lines.extend(db_rows(addr, dend))
                lines.append('')
                addr = dend
        path = os.path.join(ASM_DIR, f'zone_{z:02d}.asm')
        with open(path, 'w', newline='\n') as f:
            f.write('\n'.join(lines) + '\n')


def assemble_zone(z):
    path = os.path.join(ASM_DIR, f'zone_{z:02d}.asm')
    out = path + '.bin'
    r = subprocess.run(['nasm', '-f', 'bin', path, '-o', out],
                       capture_output=True, text=True)
    if r.returncode != 0:
        seen = {}
        for line in (r.stdout + r.stderr).splitlines():
            key = line.split('error:')[-1].strip() if 'error:' in line else line
            seen[key] = seen.get(key, 0) + 1
        print(f'--- nasm failed: {path}')
        for key, cnt in sorted(seen.items(), key=lambda kv: -kv[1])[:20]:
            print(f'  [{cnt}x] {key}')
        sys.exit(1)
    return open(out, 'rb').read()


def walk_zone(z, built):
    """Classify per-instruction diffs vs the original: (size deltas, content deltas)."""
    size_delta, content_delta = set(), set()
    offs = zone_offs[z]
    bp = offs[0] - z * ZONE_SIZE if offs else 0
    prev_end = None
    for off in offs:
        osize = insn_at[off]
        if prev_end is not None:
            # data gap between the previous instruction and this one: those bytes
            # are identical db rows in both streams, so jump bp over them
            bp += off - prev_end
        ob = data[off:off + osize]
        insn = next(md.disasm(built[bp:], bp, count=1), None)
        blen = insn.size if insn else -1
        if blen != osize:
            size_delta.add(off)
            bp += blen if blen > 0 else 1
        else:
            if bytes(insn.bytes) != ob:
                content_delta.add(off)
            bp += osize
        prev_end = off + osize
    return size_delta, content_delta


# stage 1: find instructions where NASM picked a different encoding LENGTH
write_zones()
size_total = 0
for z in range(n_zones):
    sd, _cd = walk_zone(z, assemble_zone(z))
    raw |= sd
    size_total += len(sd)
print(f'stage 1: {size_total} size-delta instructions pinned raw')

# stage 2: file positions now aligned; find content-only encoding diffs
write_zones()
content_total = 0
for z in range(n_zones):
    _sd, cd = walk_zone(z, assemble_zone(z))
    raw |= cd
    content_total += len(cd)
print(f'stage 2: {content_total} content-delta instructions pinned raw')

# final: write with the full raw set and verify every zone byte-exactly
write_zones()
n_bad = 0
for z in range(n_zones):
    zstart = z * ZONE_SIZE
    zend = min(zstart + ZONE_SIZE, N)
    if assemble_zone(z) != data[zstart:zend]:
        n_bad += 1
        print(f'zone {z:02d} STILL DIFFERS')
n_insn = sum(len(v) for v in zone_offs)
print(f'instructions: {n_insn}, raw db lines: {len(raw)}, zones still differing: {n_bad}')
if n_bad:
    sys.exit(1)
print('all zones byte-exact')
