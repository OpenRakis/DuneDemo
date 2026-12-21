# build_re_inventory.py - build a SQLite inventory of every function in DUNEDEM.EXE.
#
# Sources (all read-only):
#   A43A6F7F...\spice86dumpGhidraSymbols.txt      - Ghidra label list (name, linear, kind)
#   A43A6F7F...\spice86dumpCfgGeneratedOverrides\ - Spice86-generated pseudocode per code segment
#   A43A6F7F...\spice86dumpCfgGeneratedOverrides\manifest.json - per-method register outputs
#
# Output: tools\re_inventory.db
#   functions(name, seg, off, linear, source_file, doc_inputs, body, n_untested, is_asm_wrapper)
#   calls(caller, callee, kind, site_offset)      kind: near|far|ref|fail
#   ghidra(name, linear, kind)
#
# Usage: python tools\build_re_inventory.py

import json
import os
import re
import sqlite3
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DUMP = os.path.join(ROOT, "A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89")
OVR = os.path.join(DUMP, "spice86dumpCfgGeneratedOverrides")
DB = os.path.join(ROOT, "tools", "re_inventory.db")

FN_RE = re.compile(
    r"public virtual [^\r\n]*?\b(?P<name>(?:unknown|entry)_[0-9A-Fa-f]{4}_[0-9A-Fa-f]{4}_[0-9A-Fa-f]+(?:_Asm)?)\s*\("
)
DOC_RE = re.compile(r"/// <summary>(?P<doc>[^\r\n]*)</summary>")
FAIL_RE = re.compile(r"FailAsUntested\s*\(\s*(?P<msg>[^\r\n]*?)\s*\)\s*;")
CALL_RE = re.compile(r"(NearCall|FarCall)\s*\(\s*(cs\d+)?\s*,\s*(?:\(ushort\))?(?P<site>0x[0-9A-Fa-f]+)\s*,\s*(?P<target>[^\r\n,]*)")
REF_RE = re.compile(r"\(\)\s*=>\s*(?P<target>unknown_[0-9A-Fa-f]+_[0-9A-Fa-f]+_[0-9A-Fa-f]+)")


def parse_override_file(path):
    """Yield (name, doc, body) for each virtual function in a generated override file."""
    with open(path, "r", encoding="utf-8-sig") as f:
        text = f.read()
    lines = text.splitlines()
    # Locate each function declaration line; body = balanced-brace block from the decl line.
    for i, line in enumerate(lines):
        m = FN_RE.search(line)
        if not m:
            continue
        name = m.group("name")
        # Grab the XML doc comment directly above, if any.
        doc = ""
        j = i - 1
        while j >= 0 and lines[j].strip().startswith("///"):
            dm = DOC_RE.search(lines[j])
            if dm:
                doc = dm.group("doc").strip()
            j -= 1
        # Brace-match the body starting at the declaration line.
        depth = 0
        started = False
        body_lines = []
        for k in range(i, len(lines)):
            body_lines.append(lines[k])
            depth += lines[k].count("{") - lines[k].count("}")
            if "{" in lines[k]:
                started = True
            if started and depth <= 0:
                break
        yield name, doc, "\n".join(body_lines)


def main():
    if os.path.exists(DB):
        os.remove(DB)
    con = sqlite3.connect(DB)
    con.executescript(
        """
        CREATE TABLE ghidra(name TEXT PRIMARY KEY, linear INTEGER, kind TEXT);
        CREATE TABLE functions(name TEXT PRIMARY KEY, seg INTEGER, off INTEGER, linear INTEGER,
                               source_file TEXT, doc_inputs TEXT, body TEXT,
                               n_untested INTEGER, is_asm_wrapper INTEGER);
        CREATE TABLE calls(caller TEXT, callee TEXT, kind TEXT, site TEXT);
        CREATE TABLE manifest_outputs(name TEXT, register TEXT, type TEXT);
        """
    )

    # 1) Ghidra symbols.
    gh = os.path.join(DUMP, "spice86dumpGhidraSymbols.txt")
    n = 0
    with open(gh, "r", encoding="utf-8-sig") as f:
        for line in f:
            parts = line.split()
            if len(parts) >= 3:
                con.execute("INSERT OR REPLACE INTO ghidra VALUES (?,?,?)", (parts[0], int(parts[1], 16), parts[2]))
                n += 1
    print(f"ghidra symbols: {n}")

    # 2) manifest outputs.
    with open(os.path.join(OVR, "manifest.json"), "r", encoding="utf-8-sig") as f:
        man = json.load(f)
    for meth in man.get("methods", []):
        for out in meth.get("outputs", []):
            con.execute("INSERT INTO manifest_outputs VALUES (?,?,?)",
                        (meth["name"], out.get("register", ""), out.get("type", "")))
    print(f"manifest methods: {len(man.get('methods', []))}")

    # 3) override bodies.
    fn_rows, call_rows = [], []
    for fname in sorted(os.listdir(OVR)):
        if not (fname.startswith("CfgGeneratedOverrides.") and fname.endswith(".cs")):
            continue
        if "Support" in fname or "Supplier" in fname:
            continue  # generator scaffolding, documented separately
        path = os.path.join(OVR, fname)
        for name, doc, body in parse_override_file(path):
            m = re.match(r"(?:unknown|entry)_([0-9A-Fa-f]{4})_([0-9A-Fa-f]{4})_([0-9A-Fa-f]+)", name)
            seg, off, lin = int(m.group(1), 16), int(m.group(2), 16), int(m.group(3), 16)
            n_untested = len(FAIL_RE.findall(body))
            is_asm = 1 if name.endswith("_Asm") else 0
            fn_rows.append((name, seg, off, lin, fname, doc, body, n_untested, is_asm))
            for cm in CALL_RE.finditer(body):
                target = cm.group("target").strip()
                kind = cm.group(1).lower()
                call_rows.append((name, target, kind, cm.group("site")))
            for rm in REF_RE.finditer(body):
                call_rows.append((name, rm.group("target"), "ref", ""))
            for fm in FAIL_RE.finditer(body):
                call_rows.append((name, "<untested>", "fail", fm.group("msg")[:200]))
    con.executemany("INSERT INTO functions VALUES (?,?,?,?,?,?,?,?,?)", fn_rows)
    con.executemany("INSERT INTO calls VALUES (?,?,?,?)", call_rows)
    con.commit()

    # Summary.
    for row in con.execute(
        "SELECT printf('%04X',seg), count(*), sum(is_asm_wrapper), sum(case when n_untested>0 then 1 else 0 end) "
        "FROM functions GROUP BY seg"
    ):
        print(f"segment {row[0]}: {row[1]} decls ({row[2]} asm wrappers, {row[3]} with untested paths)")
    total = con.execute("SELECT count(*) FROM functions WHERE is_asm_wrapper=0").fetchone()[0]
    print(f"total non-wrapper functions: {total}")
    con.close()


if __name__ == "__main__":
    main()