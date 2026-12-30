"""Render repro FB at chosen seconds with the fbpal palette, side by side with oracle."""
import re
import numpy as np
from PIL import Image

pat = re.compile(r'sec=(\d+) part=(\d+)/(\d+) ([0-9a-fA-F]+)')
rep = {}
with open('logs/captures/snap_fresh/fbdump.jsonl', encoding='utf-8') as f:
    for line in f:
        m = pat.search(line)
        if m:
            rep.setdefault(int(m.group(1)), []).append((int(m.group(2)), m.group(4)))

pal_line = None
with open('logs/captures/snap_fresh/fbdump.jsonl', encoding='utf-8') as f:
    for line in f:
        if '[fbpal]' in line:
            pal_line = line.strip()
            break
# fbpal format: "[fbpal] clock=.. " + hex rgb triples? print to see
print('pal line:', pal_line[:200] if pal_line else None)

def load(sec):
    parts = sorted(rep[sec])
    hx = ''.join(p[1] for p in parts)
    return np.frombuffer(bytes.fromhex(hx), dtype=np.uint8)

secs = [3, 22, 115, 162, 200, 227, 293]
tiles = []
for s in secs:
    a = load(s).reshape(200, 320)
    tiles.append((s, Image.fromarray(a.astype(np.uint8), 'L').resize((640, 400), Image.NEAREST)))
W, H = 640, 400
sheet = Image.new('RGB', (W * 4, H * 2))
for i, (s, im) in enumerate(tiles):
    sheet.paste(im.convert('RGB'), ((i % 4) * W, (i // 4) * H))
sheet.save('logs/captures/repro_sheet.png')
print('saved', [s for s, _ in tiles])