#!/usr/bin/env python3
"""semanticize.py - turn a machine-generated zone_NN.asm into a semantic,
fully-commented, human-maintained source file, WITHOUT changing a single byte.

The transformation is comment/label-only: every `db` value, every instruction
operand form, and the assembled byte length are preserved exactly. `build.bat`
is the tripwire - after generating it must still print BYTE-EXACT MATCH.

The zone file is processed line-by-line and kept faithful. Byte lines are never
re-chunked or re-encoded; the transformer only inserts banner / function-block /
label lines BEFORE a record and optionally appends an inline comment.

Per-zone annotation spec: tools/annotations/zone_NN.py, supplying
    OUT      output file name (relative to asm-re\\)
    HEADER   list of banner lines written at the top of the file
    LABELS   {offset: 'name'}        -> emit `name:` before the record
    FUNCS    {offset: [lines]}       -> block comment before a function start
    BANNERS  [(start, title, [lines]) -> section banner before region start
    INLINE   {offset: 'text'}         -> append `  text` to a record's comment
"""
import importlib.util
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
ASM_DIR = os.path.join(HERE, '..', 'asm-re')
ANN_DIR = os.path.join(HERE, 'annotations')

# `    ; 00200: b83cfc`  - leading offset comment above an instruction line
LEAD_RE = re.compile(r'^(\s*);\s*([0-9A-Fa-f]{5}):\s*([0-9a-fA-F]*)\s*$')
# `    db 0x..    ; 00000:` or `    times .. ; 00000: ..`
TRAIL_RE = re.compile(r'^(\s*(?:db|times)\b.*?;)\s*([0-9A-Fa-f]{5}):(.*)$')
# `    times 0xN db 0x00    ; 0027D..00666 zeros` - anchor for region banners
TIMES_RE = re.compile(r'^\s*times\b.*;\s*([0-9A-Fa-f]{5})\.\.')
# original generated header lines we replace with spec.HEADER
ORIG_HEADER_RE = re.compile(r'^;\s*(zone_\d+\.asm|part of the byte-exact)')


def record_offset(line):
    """Return the file offset a generated line starts at, or None.

    Instruction lines carry a leading `; OOOOO:` comment (LEAD_RE); data lines a
    trailing `; OOOOO:` (TRAIL_RE); zero-run `times` lines `; OOOOO..OOOOO`.
    """
    m = LEAD_RE.match(line)
    if m:
        return int(m.group(2), 16)
    m = TRAIL_RE.match(line)
    if m:
        return int(m.group(2), 16)
    m = TIMES_RE.match(line)
    if m:
        return int(m.group(1), 16)
    return None


def load_spec(zone_num):
    path = os.path.join(ANN_DIR, f'zone_{zone_num:02d}.py')
    spec = importlib.util.spec_from_file_location(f'ann_zone_{zone_num:02d}', path)
    mod = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(mod)
    return mod


def banner_block(title, blines):
    out = ['', '; ' + '=' * 74, f'; {title}']
    for bl in blines:
        out.append('; ' + bl if bl else ';')
    out.append('; ' + '=' * 74)
    out.append('')
    return out


def block_comment(lines):
    out = ['']
    for l in lines:
        out.append('; ' + l if l else ';')
    return out


def append_comment(line, addition):
    m = re.match(r'^(.*?;)\s*([0-9A-Fa-f]{5}:)\s*(.*)$', line)
    if m:
        head, offc, rest = m.groups()
        return f'{head} {offc} {rest.rstrip()}  {addition}'.rstrip()
    return f'{line}    ; {addition}'


def emit(zone_num):
    spec = load_spec(zone_num)
    src = os.path.join(ASM_DIR, f'zone_{zone_num:02d}.asm')
    out_name = getattr(spec, 'OUT', f'zone_{zone_num:02d}.asm')
    labels = getattr(spec, 'LABELS', {})
    funcs = getattr(spec, 'FUNCS', {})
    inline = getattr(spec, 'INLINE', {})

    # Region banners are flushed before the first record at/after their start, so
    # a banner keyed at a non-record offset (e.g. a zero-run `times` line) is
    # never silently dropped. priority orders same-offset insertions:
    # 0 banner (region header) < 1 func block < 2 label.
    pending = []
    for (start, title, blines) in getattr(spec, 'BANNERS', []):
        pending.append((start, 0, banner_block(title, blines)))
    for (off, flines) in funcs.items():
        pending.append((off, 1, block_comment(flines)))
    for (off, name) in labels.items():
        pending.append((off, 2, [f'{name}:']))
    pending.sort(key=lambda t: (t[0], t[1]))
    pi = 0
    npend = len(pending)

    src_lines = open(src, encoding='utf-8').read().splitlines()
    result = ['; ' + h if h else ';' for h in getattr(spec, 'HEADER', [])]
    result.append('[bits 16]')
    result.append(f'org 0x{zone_num * 0x1000:04X}')
    result.append('')

    skipping_header = True
    for line in src_lines:
        if skipping_header:
            if ORIG_HEADER_RE.match(line) or line.startswith('[bits 16]') \
                    or re.match(r'^\s*org\b', line) or line.strip() == '':
                continue
            skipping_header = False
        off = record_offset(line)
        if off is not None:
            while pi < npend and pending[pi][0] <= off:
                result.extend(pending[pi][2])
                pi += 1
            if off in inline:
                line = append_comment(line, inline[off])
        result.append(line)
    while pi < npend:  # any banner past the last record
        result.extend(pending[pi][2])
        pi += 1

    dst = os.path.join(ASM_DIR, out_name)
    with open(dst, 'w', encoding='utf-8', newline='\n') as f:
        f.write('\n'.join(result) + '\n')
    print(f'zone_{zone_num:02d} -> {out_name}: {len(result)} lines '
          f'({len(labels)} labels, {len(funcs)} funcs, '
          f'{len(getattr(spec, "BANNERS", []))} banners)')
    return dst


if __name__ == '__main__':
    for z in [int(a) for a in sys.argv[1:]]:
        emit(z)