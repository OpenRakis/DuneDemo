"""Score a series of PNGs for content richness (non-black pixels, unique colors).

Usage: python richness.py <glob-pattern>
"""
import sys, glob, os
from PIL import Image
from collections import Counter

pat = sys.argv[1]
files = sorted(glob.glob(pat))
print(f"{len(files)} files")
for f in files:
    try:
        im = Image.open(f).convert("RGB")
        px = list(im.getdata())
        n = len(px)
        nb = sum(1 for p in px if p != (0, 0, 0))
        uniq = len(set(px))
        top = Counter(px).most_common(3)
        print(f"{os.path.basename(f)}: size={im.size} nonblack={nb}/{n} ({100*nb//max(n,1)}%) uniq={uniq} top={top}")
    except Exception as e:
        print(f"{os.path.basename(f)}: ERR {e}")