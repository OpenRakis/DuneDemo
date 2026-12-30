import sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf8', errors='replace')
base = r'C:\Users\noalm\source\repos\DuneDemo\wasm\DuneRepro\DuneRepro'
src = open(base + r'\Engine\Video\RleDecoder.cs', encoding='utf8').read().splitlines()
# every line mentioning 'screen' (the VgaScreen param), showing distinct usage shapes
import re
shapes = {}
for i, l in enumerate(src, 1):
    if 'screen' in l.lower():
        key = re.sub(r'\d+', 'N', l.strip())[:80]
        shapes.setdefault(key, []).append(i)
for k, v in shapes.items():
    print(f'{len(v):3d}x lines {v[:6]}{"..." if len(v)>6 else ""}: {k}')
print()
print('--- RepStosw body ---')
for i in range(131, 147):
    print(i, src[i-1].rstrip()[:150])
print('--- convention comment 18-30 ---')
for i in range(18, 31):
    print(i, src[i-1].rstrip()[:150])
print('--- inline site contexts ---')
for c in (816, 1078, 1259):
    for i in range(c-4, c+3):
        print(i, src[i-1].rstrip()[:150])
    print('...')