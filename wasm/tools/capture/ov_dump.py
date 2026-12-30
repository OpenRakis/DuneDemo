# Dump the Spice86 CFG-generated override C# for one or more 017E segment
# offsets, plus any SpeculativeRun_/Signature_ helpers they reference.
# usage: python ov_dump.py <addr> [addr...]   e.g. python ov_dump.py 76FB 7CB9
import io, re, glob, os, sys

OV = r'C:\Users\noalm\source\repos\DuneDemo\A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89\spice86dumpCfgGeneratedOverrides'

texts = {}
for p in glob.glob(os.path.join(OV, 'CfgGeneratedOverrides.017E.*.cs')):
    texts[os.path.basename(p)] = io.open(p, encoding='utf-8', errors='replace').read()

# Split each file into top-level method blocks (brace matching from signature lines).
def blocks(t):
    out = {}
    lines = t.splitlines()
    i = 0
    while i < len(lines):
        m = re.search(r'(public|private|internal)[^\n]*?\b(\w+)\s*\(', lines[i])
        if m and '=' not in lines[i].split('(')[0]:
            name = m.group(2)
            # collect until brace balance returns to 0
            depth = 0
            started = False
            buf = []
            j = i
            while j < len(lines):
                buf.append(lines[j])
                depth += lines[j].count('{') - lines[j].count('}')
                if '{' in lines[j]:
                    started = True
                if started and depth <= 0:
                    break
                j += 1
            out.setdefault(name, '\n'.join(buf))
            i = j + 1
        else:
            i += 1
    return out

allblocks = {}
for f, t in texts.items():
    allblocks.update(blocks(t))

want = set(a.upper() for a in sys.argv[1:])
seen = set()
queue = list(want)
while queue:
    a = queue.pop()
    if a in seen:
        continue
    seen.add(a)
    # find blocks named unknown_017E_<a>_<linear> or SpeculativeRun_<a>/Signature_<a>
    pats = [f'unknown_017E_{a}_', f'SpeculativeRun_{a}', f'Signature_{a}']
    found = False
    for name, body in allblocks.items():
        if any(p in name for p in pats):
            found = True
            print(f'===== {name} =====')
            print(body)
            # collect referenced unknown_017E_XXXX / SpeculativeRun_ / Signature_ names
            for m in re.finditer(r'unknown_017E_([0-9A-F]{4})_[0-9A-F]+', body):
                if m.group(1) not in seen:
                    queue.append(m.group(1))
            for m in re.finditer(r'(SpeculativeRun_|Signature_)([0-9A-F]{4})', body):
                key = m.group(2)
                if key not in seen:
                    queue.append(key)
    if not found:
        print(f'===== {a}: NOT FOUND in overrides =====')