# Extract the asm region for each SceneCascade seam target from asm-re tiles.
# Seam addresses are SEGMENT offsets; tile annotations are FILE offsets (seg+0x200).
import re, sys, pathlib

ROOT = pathlib.Path(__file__).resolve().parents[2]
TILES = {}
for p in sorted((ROOT / "asm-re").glob("*_tile.asm")):
    name = p.name.split("_")[0]
    TILES[name] = p

ann_re = re.compile(r";\s*([0-9A-Fa-f]{4,5}):")
label_re = re.compile(r"^f_017E_([0-9A-Fa-f]+):")

def dump(seg_off, back=2, span=120):
    file_off = seg_off + 0x200
    tile = f"{file_off >> 12:02X}"
    path = TILES.get(tile)
    if path is None:
        print(f"== {seg_off:04X}: no tile {tile}")
        return
    lines = path.read_text(encoding="utf8").splitlines()
    start = None
    for i, ln in enumerate(lines):
        m = ann_re.match(ln)
        if m and int(m.group(1), 16) == file_off:
            start = i
            break
        m2 = label_re.match(ln)
        if m2 and int(m2.group(1), 16) == seg_off:
            start = i
            break
    if start is None:
        print(f"== {seg_off:04X} (file {file_off:05X}, tile {tile}): NOT FOUND")
        return
    # start at an annotation/label line, walk back to a blank/comment boundary
    s = max(0, start - back)
    print(f"== seam {seg_off:04X} (file {file_off:05X}, tile {tile}, line {start+1}) ==")
    count = 0
    for ln in lines[s:start + span]:
        print(ln)
        count += 1
        if count > 8 and re.match(r"^\s*ret\b", ln):
            break

if __name__ == "__main__":
    targets = [int(a, 16) for a in sys.argv[1:]]
    for t in targets:
        dump(t)
        print()