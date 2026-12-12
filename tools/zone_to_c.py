r"""Convert asm\zone_NN.asm ground truth into a C byte-array source file.

Parses the `db 0x..` lines (the byte-exact record of build\unpacked.exe) and
emits c\src\zone_NN.c containing one static const array per contiguous run of
file offsets, plus offset comments. Mnemonic lines are skipped (their bytes are
already covered by the db record in the same file).

Usage: python tools\zone_to_c.py [zoneNN ...]   (default: all zones)
"""
import os
import re
import sys

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ASM = os.path.join(REPO, 'asm-re')
SRC = os.path.join(REPO, 'c-re', 'src')

DB_RE = re.compile(r'^\s*db\s+(0x[0-9A-Fa-f]{2}(?:\s*,\s*0x[0-9A-Fa-f]{2})*)\s*(?:;\s*(.*))?$')


def parse_zone(path):
    """Return list of (start_offset, bytes) runs of contiguous db-recorded data."""
    runs = []
    pos = 0            # next file offset a db line must cover
    with open(path, 'r', encoding='utf-8', errors='replace') as f:
        for line in f:
            m = DB_RE.match(line.rstrip('\r\n'))
            if not m:
                continue
            tail = m.group(2) or ''
            om = re.search(r'([0-9A-Fa-f]{5}):\s*(?:\[raw[^\]]*\]\s*)?$', tail)
            if om is None:
                om = re.search(r'([0-9A-Fa-f]{5}):', tail)
            vals = [int(v, 16) for v in re.findall(r'0x([0-9A-Fa-f]{2})', m.group(1))]
            base = int(om.group(1), 16) if om is not None else pos
            if base < pos:
                raise SystemExit('db overlap at 0x%05X in %s' % (base, path))
            runs.append((base, bytes(vals)))
            pos += len(vals)
    return runs


def emit_c(zone, runs):
    lines = []
    lines.append('/* zone_%s.c - data regions of DUNEDEM.EXE (file offsets in comments)' % zone)
    lines.append(' * Ground truth: asm\\zone_%s.asm ; target SHA256 5acf35ec...e50293.' % zone)
    lines.append(' * Gaps between runs are code regions (ported separately).')
    lines.append(' */')
    total = 0
    for n, (start, data) in enumerate(runs):
        name = 'z%s_r%02d' % (zone, n)
        lines.append('const unsigned char %s[%d] = {' % (name, len(data)))
        for i in range(0, len(data), 16):
            chunk = data[i:i + 16]
            hexes = ', '.join('0x%02X' % b for b in chunk)
            lines.append('    %s,  /* %05X */' % (hexes, start + i))
        lines.append('};')
        lines.append('')
        total += len(data)
    out = os.path.join(SRC, 'zone_%s.c' % zone)
    with open(out, 'w', encoding='ascii', newline='\r\n') as f:
        f.write('\n'.join(lines))
    gaps = sum(1 for a, b in zip(runs, runs[1:]) if a[0] + len(a[1]) != b[0])
    print('%s: %d runs, %d data bytes, %d gaps -> %s' % (zone, len(runs), total, gaps, out))


def main():
    zones = sys.argv[1:] or ['%02d' % i for i in range(17)]
    os.makedirs(SRC, exist_ok=True)
    for z in zones:
        path = os.path.join(ASM, 'zone_%s.asm' % z)
        data = parse_zone(path)
        emit_c(z, data)


if __name__ == '__main__':
    main()