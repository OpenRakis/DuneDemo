# Check which seam addresses are covered by the Spice86 CFG-generated overrides,
# and whether the coverage is real code or FailAsUntested.
import io, re, glob, os, collections

OV = r'C:\Users\noalm\source\repos\DuneDemo\A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89\spice86dumpCfgGeneratedOverrides'
seams = []
import subprocess
out = subprocess.run(['python', r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture\seams_enum.py'],
                     capture_output=True, text=True).stdout
for line in out.splitlines()[1:]:
    seams.append(line.split()[0])

# Map override function definitions: unknown_017E_XXXX_YYYY -> file, and detect FailAsUntested bodies.
defs = {}
failas = collections.Counter()
for p in glob.glob(os.path.join(OV, 'CfgGeneratedOverrides.017E.*.cs')):
    t = io.open(p, encoding='utf-8', errors='replace').read()
    for m in re.finditer(r'public virtual [\w\(\), ]+ unknown_017E_([0-9A-F]{4})_[0-9A-F]+\(\)', t):
        defs.setdefault(m.group(1).upper(), os.path.basename(p))
    # count FailAsUntested per function region is hard; count total per file
    failas[os.path.basename(p)] = t.count('FailAsUntested')

print('seam addrs:', len(seams))
missing = [a for a in seams if a not in defs]
print('covered:', len(seams) - len(missing), 'missing:', missing)
print('FailAsUntested counts:', dict(failas))