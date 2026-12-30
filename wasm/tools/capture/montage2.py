import os, sys
from PIL import Image

# usage: montage2.py <dir> <start> <end> <step> <cols>
base, start, end, step, cols = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]), int(sys.argv[4]), int(sys.argv[5])
allpng = sorted(f for f in os.listdir(base) if f.endswith('.png'))
files = [f for f in allpng if not f.startswith('montage')]
def num(f):
    return int(''.join(c for c in f if c.isdigit()))
sel = [f for f in files if start <= num(f) <= end]
sel = sel[::step] if step > 1 else sel
n = len(sel)
rows = (n + cols - 1) // cols
W, H = 320, 200
sheet = Image.new('RGB', (cols * W + cols + 1, rows * H + rows + 1), (30, 30, 30))
for i, f in enumerate(sel):
    im = Image.open(os.path.join(base, f)).convert('RGB').resize((W, H))
    r, c = divmod(i, cols)
    sheet.paste(im, (c * (W + 1) + 1, r * (H + 1) + 1))
out = os.path.join(base, f'montage_{start}_{end}.png')
sheet.save(out)
print(out, [f for f in sel])