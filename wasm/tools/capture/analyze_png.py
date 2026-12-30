import os, glob, json
from collections import Counter
try:
    from PIL import Image
    PIL = True
except Exception:
    PIL = False
print('PIL available:', PIL)

d = r'logs\captures\wasm-p2'
if PIL:
    print('=== PNG screenshots (browser canvas) ===')
    for f in sorted(glob.glob(os.path.join(d, 't00*.png'))):
        im = Image.open(f).convert('RGB')
        w, h = im.size
        data = im.tobytes()
        px = Counter()
        for i in range(0, len(data), 3):
            px[data[i:i+3]] += 1
        nonblack = sum(c for k, c in px.items() if k != b'\x00\x00\x00')
        top = [(k.hex(), c) for k, c in px.most_common(4)]
        print(f'{os.path.basename(f)} {w}x{h} unique={len(px)} nonblack={nonblack} top={top}')

print('\n=== fbdump.jsonl format peek ===')
fb = os.path.join(d, 'fbdump.jsonl')
with open(fb, encoding='utf-8', errors='replace') as fh:
    for i, line in enumerate(fh):
        if i >= 3:
            break
        print(f'line{i} len={len(line)} :: {line[:200]}')

print('\n=== frames.jsonl format peek ===')
fr = os.path.join(d, 'frames.jsonl')
with open(fr, encoding='utf-8', errors='replace') as fh:
    for i, line in enumerate(fh):
        if i >= 2:
            break
        print(f'line{i} len={len(line)} :: {line[:160]}')