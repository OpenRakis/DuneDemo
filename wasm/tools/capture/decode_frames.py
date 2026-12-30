"""decode_frames.py — decode a pulled frames.jsonl into per-frame PNGs and a montage.

Usage: python decode_frames.py <frames.jsonl> <outDir> [step] [cols]
"""
import base64, os, sys
from PIL import Image, ImageDraw

src = sys.argv[1]
out = sys.argv[2]
step = int(sys.argv[3]) if len(sys.argv) > 3 else 1
cols = int(sys.argv[4]) if len(sys.argv) > 4 else 6
os.makedirs(out, exist_ok=True)

lines = [l for l in open(src, encoding="utf-8", errors="replace") if l.strip()]
items = []
for i, l in enumerate(lines):
    l = l.strip()
    tag = l.split(" ", 2)
    tms = tag[1][2:] if len(tag) > 2 and tag[1].startswith("t=") else "?"
    b64 = tag[2] if len(tag) > 2 else tag[0]
    raw = base64.b64decode(b64)
    im = Image.frombytes("RGB", (320, 200), raw)
    name = f"f{i:04d}_t{tms}.png"
    im.save(os.path.join(out, name))
    items.append((name, im))

print("frames:", len(items))
sel = items[::step]
W, H = 320, 200
rows = (len(sel) + cols - 1) // cols
sheet = Image.new("RGB", (cols * W, rows * (H + 16)), (20, 20, 20))
d = ImageDraw.Draw(sheet)
for i, (name, im) in enumerate(sel):
    x = (i % cols) * W
    y = (i // cols) * (H + 16)
    sheet.paste(im, (x, y))
    d.text((x + 4, y + H + 2), name, fill=(255, 255, 0))
sheet.save(os.path.join(out, "montage.png"))
print("montage:", sheet.size, "->", os.path.join(out, "montage.png"))