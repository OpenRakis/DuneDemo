# Enumerate all distinct unported Seam() addresses in the repro engine.
import io, re, glob, collections, os

ROOT = r'C:\Users\noalm\source\repos\DuneDemo\wasm\DuneRepro\DuneRepro\Engine'
seams = collections.Counter()
where = collections.defaultdict(set)
pat = re.compile(r'Seam(?:AndDefaultCF)?\(\s*"([0-9A-Fa-f]{4})"\s*,\s*0x([0-9A-Fa-f]+)\s*\)')
for p in glob.glob(os.path.join(ROOT, '**', '*.cs'), recursive=True):
    t = io.open(p, encoding='utf-8', errors='replace').read()
    for m in pat.finditer(t):
        addr = m.group(1).upper()
        assert int(m.group(2), 16) == int(addr, 16), (p, addr, m.group(2))
        seams[addr] += 1
        where[addr].add(os.path.relpath(p, ROOT))
print(len(seams), 'distinct seam addresses;', sum(seams.values()), 'total call sites')
for a, c in sorted(seams.items(), key=lambda kv: (-kv[1], kv[0])):
    print(a, c, sorted(where[a]))