import os, sys
from PIL import Image

# usage: compare.py <times csv> e.g. 33,63,88,121,137
times = [int(x) for x in sys.argv[1].split(',')]
rows = []
for t in times:
    for base in ('logs/captures/wasm-obs5', 'logs/captures/dos-fresh'):
        # find nearest frame
        best = None
        for f in os.listdir(base):
            if not (f.endswith('.png') and f[0] in 'tf0'):
                continue
            try:
                num = int(''.join(c for c in f if c.isdigit()))
            except ValueError:
                continue
            if best is None or abs(num - t) < abs(best[0] - t):
                best = (num, f)
        p = os.path.join(base, best[1])
        im = Image.open(p).convert('RGB')
        rows.append((t, best[0], im, p))

W, H = 320, 200
sheet = Image.new('RGB', (len(times) * 2 * W + 6 * (len(times) + 1), 2 * H + 8), (40, 40, 40))
for i, (t, num, im, p) in enumerate(rows):
    r, c = divmod(i, 2)
    sheet.paste(im, (4 + c * (W + 6), 4 + r * (H + 8) if r else 4))
# layout: columns = time, left=wasm right=dos; rows as needed
sheet.save('logs/captures/compare_sheet.png')
print('saved', len(rows), 'tiles')
for t, num, im, p in rows:
    print(t, '->', p)