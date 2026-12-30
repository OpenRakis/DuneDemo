import pathlib, re, collections, sys

p = pathlib.Path(r'logs\captures\wasm-p2-console.log')
L = p.read_text(encoding='utf-8', errors='replace').splitlines()

def dump(name, lines, n=5, w=750):
    print(f'\n===== {name}  (count={len(lines)}) =====')
    for l in lines[:n]:
        print(l[:w])

bp = [l for l in L if 'BrowserPump' in l]
dump('BrowserPump FIRST6', bp, 6)

keys = collections.Counter()
for l in bp:
    for m in re.finditer(r'(\w+)=', l):
        keys[m.group(1)] += 1
print('\n===== BrowserPump key census =====')
print(dict(keys.most_common(40)))

dump('dbg FIRST6', [l for l in L if '[dbg]' in l], 6)
dump('fbprof', [l for l in L if 'fbprof' in l], 4)
dump('rle', [l for l in L if '[rle]' in l], 8)
dump('view', [l for l in L if '[view]' in l], 6)
dump('FAIL', [l for l in L if 'FAIL' in l], 4)
dump('w1', [l for l in L if '[w1]' in l], 6)