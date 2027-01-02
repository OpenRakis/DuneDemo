import re
p = r'wasm\DuneRepro\DuneRepro\Engine\Video\RleDecoder.cs'
src = open(p, encoding='utf-8').read()
lines = src.split('\n')
out = []
fn = None
names = {'Rle0BBC':'rle0bbc','Rle0C47':'rle0c47','Rle0E3F':'rle0e3f','Rle0F3B':'rle0f3b',
         'ClipWrap10AF':'clipwrap10af','ClipWrap118B':'clipwrap118b','Rle12BC':'rle12bc',
         'Rle131FFamily':'rle131f','Rle13B2':'rle13b2','Rle1425Family':'rle1425'}
wid = 0
for l in lines:
    m = re.search(r'(?:static|public|private)[^=]*?\b(Rle[0-9A-Fa-f]+|ClipWrap[0-9A-Fa-f]+)\s*\(', l)
    if m:
        fn = m.group(1)
    out.append(l)
    if re.match(r'^\s*for \(;;\)\s*$', l):
        wid += 1
        indent = (len(l) - len(l.lstrip())) * ' '
        tag = names.get(fn, fn or '?')
        out.append(indent + f'RleWatch({wid}, "{tag}");')
open(p, 'w', encoding='utf-8').write('\n'.join(out))
print('inserted', wid)