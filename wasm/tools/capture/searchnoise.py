"""Extract byte needles from an .idx capture and search assets via oplsink findstr."""
import subprocess, sys, os

idx = open(sys.argv[1], 'rb').read()
W = 320
def row(y):
    return idx[y*W:(y+1)*W]

needles = {
    'row25': bytes(row(25)),
    'row30': bytes(row(30)),
    'row40': bytes(row(40)),
    'rows25_27': bytes(row(25)) + bytes(row(26)) + bytes(row(27)),
    'rows48_50': bytes(row(48)) + bytes(row(49)) + bytes(row(50)),
}
for name, nb in needles.items():
    hexs = nb[:16].hex()
    print(f'--- {name}: {hexs}...')
    r = subprocess.run(['dotnet', 'run', '--project', r'wasm\tools\oplsink', '-c', 'Release', '--',
                        'findstr', nb.hex()],
                       capture_output=True, text=True, timeout=600)
    out = r.stdout
    hits = [l for l in out.splitlines() if ('needle@' in l) and not l.rstrip().endswith('needle@-1')]
    print('\n'.join(hits[:10]) if hits else '(no hits)')