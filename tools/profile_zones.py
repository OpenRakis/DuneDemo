"""Profile each asm-re zone file: size, code-vs-data mix, file-offset range.

Reads the RAW generated zone_NN.asm files (not the semantic outputs) and reports,
per zone: line count, instruction lead-comments, db rows, times runs, and the
min/max file offset seen. Helps plan semantic naming + region banners.
"""
import re
import sys
from pathlib import Path

ASM = Path(__file__).resolve().parent.parent / 'asm-re'
LEAD = re.compile(r'^;\s*([0-9A-Fa-f]{5}):')
TRAIL = re.compile(r'^\s*db\b.*;\s*([0-9A-Fa-f]{5}):')
TIMES = re.compile(r'^\s*times\b.*;\s*([0-9A-Fa-f]{5})\.\.([0-9A-Fa-f]{5})')


def profile(path: Path):
    lines = path.read_text(encoding='utf-8', errors='replace').splitlines()
    offs = []
    n_instr = n_db = n_times = 0
    for ln in lines:
        m = LEAD.match(ln)
        if m:
            offs.append(int(m.group(1), 16)); n_instr += 1; continue
        m = TRAIL.match(ln)
        if m:
            offs.append(int(m.group(1), 16)); n_db += 1; continue
        m = TIMES.match(ln)
        if m:
            offs.append(int(m.group(1), 16)); n_times += 1; continue
    if offs:
        return (len(lines), n_instr, n_db, n_times, min(offs), max(offs))
    return (len(lines), n_instr, n_db, n_times, None, None)


def main():
    zones = sorted(ASM.glob('zone_*.asm'))
    print(f"{'zone':10} {'lines':>6} {'instr':>6} {'db':>6} {'times':>6} {'min':>8} {'max':>8}  span")
    for z in zones:
        L, I, D, T, lo, hi = profile(z)
        span = f"0x{lo:05X}..0x{hi:05X}" if lo is not None else "-"
        print(f"{z.stem:10} {L:>6} {I:>6} {D:>6} {T:>6} "
              f"{(f'0x{lo:05X}' if lo is not None else '-'):>8} "
              f"{(f'0x{hi:05X}' if hi is not None else '-'):>8}  {span}")


if __name__ == '__main__':
    main()