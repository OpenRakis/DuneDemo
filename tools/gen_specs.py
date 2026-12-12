"""gen_specs.py - bootstrap structural annotation specs for the zone tiles.

For each zone tile (file 4 KiB slice) this writes a starting annotation spec at
tools\\annotations\\zone_NN.py containing:
  * HEADER   - file role, file-offset range, 017E segment-offset range, evidence.
  * LABELS   - one label per Ghidra-listed function entry in the tile, named with
               the project's f_017E_<offset> convention (matches c-re\\src\\funcs.h
               and code017e.c) so ASM <-> C <-> Ghidra cross-reference cleanly.
               Semantic renames are layered on top by hand once a function is
               understood (see tools\\annotations\\zone_00.py for the target style).
  * BANNERS  - section banners for zero-padding runs and data-only regions.

This is a ONE-TIME bootstrap: the generated zone_NN.py specs are the human-
maintained source of truth afterwards. Re-running does NOT overwrite a spec that
already exists (pass --force to regenerate anyway).

Byte-exactness is unaffected: specs only add comments/labels, and build.bat is
the tripwire.
"""
import argparse
import re
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
ASM = ROOT / 'asm-re'
ANN = HERE / 'annotations'
GHIDRA = (ROOT / 'A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89_REFORMED'
          / 'spice86dumpGhidraSymbols.txt')

# zone_00 is hand-authored (semantic names for the tranche-1 main-loop cluster);
# the bootstrap must not clobber it.
HAND_AUTHORED = {0}

LEAD = re.compile(r'^\s*;\s*([0-9A-Fa-f]{5}):')
TRAIL = re.compile(r'^\s*(?:db|times)\b.*;\s*([0-9A-Fa-f]{5}):')
TIMES = re.compile(r'^\s*times\b.*;\s*([0-9A-Fa-f]{5})\.\.([0-9A-Fa-f]{5})')
GHIDRA_RE = re.compile(r'^(?:unknown|entry)_017E_([0-9A-Fa-f]{4})_')


def load_017e_segoffs():
    """Return {file_offset: kind} for every Ghidra 017E function entry.

    kind is 'entry' for the real program entry, else 'func'. file offset =
    0x200 + segment offset (the 017E code segment begins at file 0x200).
    """
    out = {}
    for line in GHIDRA.read_text(encoding='utf-8', errors='replace').splitlines():
        m = GHIDRA_RE.match(line.strip())
        if not m:
            continue
        segoff = int(m.group(1), 16)
        fo = 0x200 + segoff
        kind = 'entry' if line.strip().startswith('entry_') else 'func'
        out[fo] = kind
    return out


def zone_file_range(zone):
    """(start_file, end_file) inclusive for a zone tile."""
    start = zone * 0x1000
    end = start + 0xFFF
    if zone == 16:
        end = 0x10363  # final tile runs to EOF (66,404 bytes = 0x10364)
    return start, end


def scan_zone(zone):
    """Return (offsets_in_tile, zero_runs) for a raw zone file."""
    path = ASM / f'zone_{zone:02d}.asm'
    offs = []
    zeros = []
    for ln in path.read_text(encoding='utf-8', errors='replace').splitlines():
        m = LEAD.match(ln) or TRAIL.match(ln)
        if m:
            offs.append(int(m.group(1), 16))
            continue
        m = TIMES.match(ln)
        if m:
            zeros.append((int(m.group(1), 16), int(m.group(2), 16)))
    return offs, zeros


def tile_role(zone, offs):
    """Classify a tile as code or data by instruction density."""
    n_instr = sum(1 for ln in (ASM / f'zone_{zone:02d}.asm').read_text(
        encoding='utf-8', errors='replace').splitlines() if LEAD.match(ln))
    n_db = sum(1 for ln in (ASM / f'zone_{zone:02d}.asm').read_text(
        encoding='utf-8', errors='replace').splitlines() if TRAIL.match(ln))
    return n_instr, n_db


def write_spec(zone, ghidra_in_tile, zeros, n_instr, n_db):
    start, end = zone_file_range(zone)
    seg_lo = start - 0x200 if start >= 0x200 else 0
    seg_hi = end - 0x200
    is_data = n_instr == 0 or (n_db > 0 and n_instr < n_db // 4)

    header = [
        f'{zone:02d} tile - DUNEDEM.EXE file offsets 0x{start:05X}..0x{end:05X}',
        '',
        'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
        '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
        '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
        'the result is byte-identical to build\\unpacked.exe.',
        '',
        f'Tile contents: file 0x{start:05X}..0x{end:05X}',
        f'  = code segment 017E offsets 0x{max(seg_lo,0):04X}..0x{seg_hi:04X}'
        if start >= 0x200 else '  = MS-DOS MZ header',
        f'  ({n_instr} instruction lines, {n_db} db lines in the raw generated tile).',
        '',
        'Naming: function entries use the f_017E_<offset> convention from',
        'c-re\\src\\funcs.h; semantic renames are layered on as each function is',
        'understood. Offsets in comments are FILE offsets (the byte authority).',
    ]

    labels = {}
    for fo in sorted(ghidra_in_tile):
        segoff = fo - 0x200
        labels[fo] = f'f_017E_{segoff:04X}'

    banners = []
    for (z0, z1) in zeros:
        banners.append((z0, 'zero padding', [
            f'file 0x{z0:05X}..0x{z1:05X} (017E:{z0-0x200:04X}..{z1-0x200:04X}) '
            f'is {z1-z0+1} zero bytes - unused/padding region.',
        ]))

    body = (
        f"OUT = '{zone:02d}_tile.asm'\n"
        f'\n'
        f'HEADER = [\n'
        + ''.join(f'    {h!r},\n' for h in header)
        + f']\n'
        f'\n'
        f'# Ghidra-listed function entries in this tile (file offset -> label).\n'
        f'LABELS = {{\n'
        + ''.join(f'    0x{fo:05X}: {name!r},\n' for fo, name in sorted(labels.items()))
        + f'}}\n'
        f'\n'
        f'# Section banners: (start_offset, title, [lines]).\n'
        f'BANNERS = [\n'
        + ''.join(
            f'    (0x{s:05X}, {title!r}, [\n'
            + ''.join(f'     {bl!r},\n' for bl in blines)
            + f'     ]),\n'
            for (s, title, blines) in banners)
        + f']\n'
        f'\n'
        f'# Block comments per function: {{offset: [lines]}} - fill in as understood.\n'
        f'FUNCS = {{}}\n'
        f'\n'
        f'# Inline comments appended to a record: {{offset: text}}.\n'
        f'INLINE = {{}}\n'
    )
    (ANN / f'zone_{zone:02d}.py').write_text(body, encoding='utf-8', newline='\n')
    return len(labels), len(banners)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--force', action='store_true')
    args = ap.parse_args()
    ANN.mkdir(exist_ok=True)
    ghidra = load_017e_segoffs()
    for zone in range(1, 17):
        if zone in HAND_AUTHORED and not args.force:
            print(f'zone_{zone:02d}: skipped (hand-authored)')
            continue
        spec_path = ANN / f'zone_{zone:02d}.py'
        if spec_path.exists() and not args.force:
            print(f'zone_{zone:02d}: exists, skipped (--force to overwrite)')
            continue
        offs, zeros = scan_zone(zone)
        n_instr, n_db = tile_role(zone, offs)
        in_tile = {fo: k for fo, k in ghidra.items()
                   if zone * 0x1000 <= fo <= (zone * 0x1000 + 0xFFF if zone < 16 else 0x10363)}
        nl, nb = write_spec(zone, in_tile, zeros, n_instr, n_db)
        print(f'zone_{zone:02d}: wrote spec ({nl} func labels, {nb} zero banners)')


if __name__ == '__main__':
    main()