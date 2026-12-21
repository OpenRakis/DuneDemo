# build_glossary.py - merge docs\re\_namemap-*.csv into docs\re\GLOSSARY.md
# (proposed semantic names, per-function, with collision detection).
import csv, glob, os
from collections import defaultdict

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "docs", "re", "GLOSSARY.md")

rows = []
for path in sorted(glob.glob(os.path.join(ROOT, "docs", "re", "_namemap-*.csv"))):
    src = os.path.basename(path)[len("_namemap-"):-4]
    with open(path, newline="", encoding="utf-8-sig") as f:
        for r in csv.reader(f):
            if r:
                rows.append((src,) + tuple(r[:6]))

by_name = defaultdict(list)
for src, name, seg, off, lin, proposed, conf in rows:
    by_name[proposed].append((src, name, seg, off, lin, conf))

lines = []
lines.append("# DUNEDEM.EXE — proposed semantic-name glossary")
lines.append("")
lines.append("Merged from `docs\\re\\_namemap-*.csv` by `tools\\build_glossary.py` (do not edit by hand).")
lines.append(f"**{len(rows)} rows** covering every documented function. Names are *candidate* semantic names:")
lines.append("high confidence = behavior understood; medium = role known, details open; low = tentative.")
lines.append("")
dupes = {k: v for k, v in by_name.items() if len(v) > 1}
lines.append(f"Distinct proposed names: **{len(by_name)}**; names reused by more than one function: **{len(dupes)}** (listed below with all their functions).")
lines.append("")
lines.append("| Proposed name | n | Functions (source · segment:offset · linear · confidence) |")
lines.append("|---|---|---|")
for name in sorted(by_name, key=str.lower):
    entries = sorted(by_name[name], key=lambda e: (e[1], int(e[3], 16)))
    cells = "; ".join(f"`{e[1]}` ({e[0]}, {e[2]}:{e[3]}, {e[4]}, {e[5]})" for e in entries)
    lines.append(f"| `{name}` | {len(entries)} | {cells} |")
lines.append("")

with open(OUT, "w", encoding="utf-8") as f:
    f.write("\n".join(lines))
print(f"wrote {OUT}: {len(rows)} rows, {len(by_name)} distinct names, {len(dupes)} reused")