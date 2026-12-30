import sys, glob, collections
from PIL import Image

pattern = sys.argv[1]
for p in sorted(glob.glob(pattern)):
    im = Image.open(p).convert("RGB")
    small = im.resize((160, 100))
    cols = collections.Counter(small.getdata())
    top = cols.most_common(3)
    frac = sum(c for _, c in top) / len(list(small.getdata())) if False else sum(c for _, c in top) / (160 * 100)
    tag = ""
    if len(cols) > 60:
        tag = "NOISE?"
    print(f"{p.split('frame_')[-1]:12s} colors={len(cols):5d} topfrac={frac:5.2f} top={top} {tag}")