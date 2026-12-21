# verify_re_docs.py - cross-check docs\re\*_namemap-*.csv against tools\re_inventory.db.
import csv, glob, os, sqlite3, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
con = sqlite3.connect(os.path.join(ROOT, "tools", "re_inventory.db"))
db = {r[0] for r in con.execute("SELECT name FROM functions WHERE is_asm_wrapper=0")}
db_all = {r[0] for r in con.execute("SELECT name FROM functions")}

documented = set()
for path in sorted(glob.glob(os.path.join(ROOT, "docs", "re", "_namemap-*.csv"))):
    names = set()
    with open(path, newline="", encoding="utf-8-sig") as f:
        for row in csv.reader(f):
            if row:
                names.add(row[0])
    documented |= names
    print(f"{os.path.basename(path)}: {len(names)} rows")

missing = sorted(db - documented)
extra = sorted(documented - db_all)
print(f"DB non-wrapper functions: {len(db)}; documented: {len(documented)}")
print(f"MISSING from docs: {len(missing)}")
for m in missing[:40]:
    print("  -", m)
print(f"EXTRA in docs (not in DB): {len(extra)}")
for e in extra[:10]:
    print("  +", e)
sys.exit(1 if missing else 0)