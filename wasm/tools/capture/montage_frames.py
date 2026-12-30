"""Montage engine-exported frames from frames.jsonl ([frame] t=N base64 RGB24).

usage: montage_frames.py <jsonl> <startT> <endT> <stepFrames> <cols> <out.png>
"""
import sys, base64
from PIL import Image

path, startT, endT, step, cols, out = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]), int(sys.argv[4]), int(sys.argv[5]), sys.argv[6]
frames = []
with open(path, encoding="utf-8", errors="replace") as f:
    for line in f:
        if not line.startswith("[frame] "):
            continue
        body = line[len("[frame] "):]
        # format: t=N <base64>
        sp = body.find(" ", 0)
        tpart, b64 = body[:sp], body[sp + 1:].strip()
        try:
            t = int(tpart[2:])
        except ValueError:
            continue
        if startT <= t <= endT:
            frames.append((t, b64))
frames.sort()
sel = frames[::step] if step > 1 else frames
print(len(frames), "frames in range; montage", len(sel))
W, H = 320, 200
rows = (len(sel) + cols - 1) // cols
sheet = Image.new("RGB", (cols * (W + 1) + 1, rows * (H + 1) + 1), (30, 30, 30))
for i, (t, b64) in enumerate(sel):
    raw = base64.b64decode(b64)
    im = Image.frombytes("RGB", (W, H), raw)
    r, c = divmod(i, cols)
    sheet.paste(im, (c * (W + 1) + 1, r * (H + 1) + 1))
sheet.save(out)
print(out)