import re
p = r'wasm\DuneRepro\DuneRepro\Engine\Video\RleDecoder.cs'
lines = open(p, encoding='utf-8').read().split('\n')
out = []
i = 0
while i < len(lines):
    l = lines[i]
    if 'RleWatch(' in l and 'private static void' not in l:
        i += 1
        continue  # drop misplaced line; re-insert after '{'
    out.append(l)
    if l.strip() == 'for (;;)':
        j = i + 1
        while j < len(lines) and lines[j].strip() == '':
            j += 1
        if j < len(lines) and lines[j].strip() == '{':
            indent = (len(l) - len(l.lstrip())) * ' '
            out.append(indent + '    RleWatch(0, "for@L" + (i + 1).ToString());')
    i += 1
open(p, 'w', encoding='utf-8').write('\n'.join(out))
print('done')