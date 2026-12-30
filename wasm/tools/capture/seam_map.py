# Map every unported seam address to its docs/re candidate name and
# generated-override availability. Prints a table for porting order decisions.
import io, re, glob, os, subprocess, collections

ROOT = r'C:\Users\noalm\source\repos\DuneDemo\wasm\DuneRepro\DuneRepro\Engine'
DOCS = r'C:\Users\noalm\source\repos\DuneDemo\docs\re'
OV = r'C:\Users\noalm\source\repos\DuneDemo\A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89\spice86dumpCfgGeneratedOverrides'

# 1. seam addresses + call-site comments (the comment after Seam() names the caller)
seamsites = collections.defaultdict(list)
pat = re.compile(r'Seam(?:AndDefaultCF)?\(\s*"([0-9A-F]{4})"\s*,\s*0x[0-9A-F]+\s*\)\s*;?\s*//\s*(.*)')
for p in glob.glob(os.path.join(ROOT, '**', '*.cs'), recursive=True):
    for i, line in enumerate(io.open(p, encoding='utf-8', errors='replace').read().splitlines(), 1):
        m = pat.search(line)
        if m:
            seamsites[m.group(1)].append((os.path.basename(p), i, m.group(2).strip()))

# 2. docs candidate names: '### unknown_017E_XXXX_YYYY — candidate name: `Name`'
docsname = {}
docsfile = {}
for p in glob.glob(os.path.join(DOCS, '017E-part*.md')):
    for line in io.open(p, encoding='utf-8', errors='replace'):
        m = re.search(r'### unknown_017E_([0-9A-F]{4})_[0-9A-F]+ — candidate name: `([^`]+)`', line)
        if m:
            docsname[m.group(1)] = m.group(2)
            docsfile[m.group(1)] = os.path.basename(p)

# 3. generated override availability
ovdef = {}
for p in glob.glob(os.path.join(OV, 'CfgGeneratedOverrides.017E.*.cs')):
    t = io.open(p, encoding='utf-8', errors='replace').read()
    for m in re.finditer(r'public virtual [\w\(\), ]+ unknown_017E_([0-9A-F]{4})_[0-9A-F]+\(\)', t):
        ovdef.setdefault(m.group(1), os.path.basename(p))

print(f"{'addr':6} {'docsName':40} {'ov':10} callsites")
for a in sorted(seamsites):
    sites = seamsites[a]
    callers = sorted({s[2].split('—')[0].split(':')[0].strip() for s in sites})
    print(f"{a:6} {docsname.get(a,'?'):40} {'yes' if a in ovdef else 'NO':10} {len(sites)}  {callers[:4]}")