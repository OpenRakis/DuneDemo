import json, os, glob

base = r'C:\Users\noalm\source\repos\DuneDemo\wasm\DuneRepro\DuneRepro.Browser\bin\Debug\net11.0-browser'
d = json.load(open(os.path.join(base, 'DuneRepro.Browser.staticwebassets.endpoints.json')))

missing = set()
for e in d['Endpoints']:
    af = e.get('AssetFile')
    if not af:
        continue
    p = os.path.join(base, 'wwwroot', af.replace('/', os.sep))
    if not os.path.exists(p):
        missing.add(af.replace('/', os.sep))

print('missing asset files:', len(missing))
for m in sorted(missing)[:40]:
    print(' ', m)

# Where might sources live? search obj tree for a couple of names
for probe in ['Avalonia.Base.9d2oxh332s.wasm', 'DuneRepro.8oizk8aval.wasm']:
    hits = glob.glob(r'C:\Users\noalm\source\repos\DuneDemo\wasm\DuneRepro\**' + probe, recursive=True)
    print(probe, '->', hits[:5])