"""Zoom-crop a region of a frame for pixel-level inspection.

usage: python zoomcrop.py <src.png> <out.png> [x0 y0 x1 y1] [scale]
"""
import sys
from PIL import Image

src, out = sys.argv[1], sys.argv[2]
x0, y0, x1, y1 = (int(v) for v in sys.argv[3:7]) if len(sys.argv) > 6 else (0, 0, 80, 50)
scale = int(sys.argv[7]) if len(sys.argv) > 7 else 8

im = Image.open(src).convert("RGB").crop((x0, y0, x1, y1))
im = im.resize((im.width * scale, im.height * scale), Image.NEAREST)
im.save(out)
print("wrote", out, im.size)