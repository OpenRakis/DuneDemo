import os
from PIL import Image
import sys

base = sys.argv[1]
frames = []
for f in sorted(os.listdir(base)):
    if not f.endswith('.png') or f.startswith('montage'):
        continue
    p = os.path.join(base, f)
    im = Image.open(p).convert('RGB')
    # metric: number of distinct colors and std dev
    g = im.resize((80, 50))
    small = list(g.getdata())
    ncolors = len(set(small))
    frames.append((f, ncolors, im))

print(f"{'frame':12s} {'colors':>7s}")
for f, nc, _ in frames:
    print(f"{f:12s} {nc:7d}")

# montage all in a grid
n = len(frames)
cols = min(8, n)
rows = (n + cols - 1) // cols
W, H = 160, 100
sheet = Image.new('RGB', (cols * W + cols + 1, rows * H + rows + 1), (30, 30, 30))
for i, (_, _, im) in enumerate(frames):
    r, c = divmod(i, cols)
    sheet.paste(im.resize((W, H)), (c * (W + 1) + 1, r * (H + 1) + 1))
out = os.path.join(base, 'montage.png')
sheet.save(out)
print('montage:', out, 'n=', n)