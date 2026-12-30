"""fbrender_next.py — render repro fbdump.jsonl frames to PNGs using per-second [fbpal].

usage: python -X utf8 fbrender_next.py [fbdump.jsonl] [outDir] [secs csv|all]
"""
import re, sys, os, collections
from PIL import Image

path = sys.argv[1] if len(sys.argv) > 1 else r'logs\captures\wasm\fbdump.jsonl'
out = sys.argv[2] if len(sys.argv) > 2 else r'logs\captures\wasm_fb'
sel = sys.argv[3] if len(sys.argv) > 3 else 'all'

pat = re.compile(r'\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)')
patpal = re.compile(r'\[fbpal\] clock=(\d+) sec=(\d+) len=(\d+) ([0-9A-Fa-f]+)')
frames = collections.defaultdict(bytearray)
pal = {}
with open(path, encoding='utf-8', errors='replace') as f:
    for line in f:
        line = line.strip()
        m = pat.match(line)
        if m:
            sec = int(m.group(2)); part = int(m.group(3)); raw = bytes.fromhex(m.group(4))
            buf = frames[sec]; off = part * 4000
            if len(buf) < off + len(raw):
                buf.extend(bytearray(off + len(raw) - len(buf)))
            buf[off:off + len(raw)] = raw
            continue
        m = patpal.match(line)
        if m:
            pal[int(m.group(2))] = bytes.fromhex(m.group(4))

os.makedirs(out, exist_ok=True)
secs = sorted(frames)
want = secs if sel == 'all' else [int(x) for x in sel.split(',')]
for s in want:
    if s not in frames:
        print('missing', s); continue
    buf = frames[s]
    p = pal.get(s)
    img = Image.new('RGB', (320, 200))
    px = img.load()
    if p and len(p) >= 768:
        for y in range(200):
            base = y * 320
            for x in range(320):
                v = buf[base + x]
                px[x, y] = (p[v * 3], p[v * 3 + 1], p[v * 3 + 2])
    else:
        for y in range(200):
            base = y * 320
            for x in range(320):
                v = buf[base + x]
                px[x, y] = (v, v, v)
    img.save(os.path.join(out, f'fb_s{s:04d}.png'))
print('rendered', len(want), 'frames to', out)
