# Extract every generated-override method body (both signature forms) from the
# CfgGeneratedOverrides.017E.*.cs files into one file per address under ovfuncs\.
# Usage: python ov_extract2.py
import io, os, re, glob

SRCDIR = r'C:\Users\noalm\source\repos\DuneDemo\A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89\spice86dumpCfgGeneratedOverrides'
OUTDIR = r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture\wasm-probe-tmp\ovfuncs'
os.makedirs(OUTDIR, exist_ok=True)

# Method definitions look like:
#   public virtual Action NAME() {          <- Action form
#   public virtual (uint result, ...) NAME() {   <- tuple form
# followed by an indented body ending at a line that is exactly "    }"
DEF = re.compile(r'^\s*(?:public|private|protected)[^\n]*?\b(unknown_017E_[0-9A-F]+_[0-9A-F]+|provided_interrupt_handler[^ (]*)\(([^)]*)\)\s*\{')

def brace_scan(lines, start):
    """start = index of line containing '{'. Return end index of matching '}'."""
    depth = 0
    for i in range(start, len(lines)):
        depth += lines[i].count('{') - lines[i].count('}')
        if depth == 0 and i > start or (depth == 0 and '{' in lines[i] and i == start and lines[i].strip() == '{'):
            pass
        if i > start and depth <= 0:
            return i
        if i == start and depth > 0:
            # scan forward
            for j in range(i + 1, len(lines)):
                depth2 = 0
                for k in range(i, j + 1):
                    depth2 += lines[k].count('{') - lines[k].count('}')
                if depth2 <= 0:
                    return j
            return len(lines) - 1
    return len(lines) - 1

def extract_body(lines, defidx):
    depth = 0
    for i in range(defidx, len(lines)):
        depth += lines[i].count('{') - lines[i].count('}')
        if depth == 0:
            return i
    return len(lines) - 1

bodies = {}
for path in sorted(glob.glob(os.path.join(SRCDIR, 'CfgGeneratedOverrides.017E.*.cs'))):
    lines = io.open(path, encoding='utf-8', errors='replace').read().splitlines()
    for idx, line in enumerate(lines):
        m = DEF.match(line)
        if not m:
            continue
        name = m.group(1)
        end = extract_body(lines, idx)
        body = '\n'.join(lines[idx:end + 1])
        key = name
        if key not in bodies or len(body) > len(bodies[key]):
            bodies[key] = body

for name, body in bodies.items():
    io.open(os.path.join(OUTDIR, name + '.cs.txt'), 'w', encoding='utf-8').write(body + '\n')
print('total methods:', len(bodies))
# report the tranche-1 set specifically
for a in ['4232', '76FB', '76AC', '76F8', '7760', '7C6E', '7CB9', '7E0B', '7E10', '7E4E', '7E91', '7F32', '97D0', '97AA', '9836', '9849', 'A720', '146D', '94A0', '94A7', '950E', '950F']:
    hits = [n for n in bodies if '_' + a + '_' in n]
    print(a, '->', hits)