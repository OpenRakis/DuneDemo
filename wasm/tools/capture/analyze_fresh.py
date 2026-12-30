import re, os, json, collections
import numpy as np
from PIL import Image

d = 'logs/captures/snap_fresh'
# 1) frame montage from frames.jsonl ([frame] t=.. b64 RGB24)
seen = {}
with open(os.path.join(d, 'frames.jsonl'), encoding='utf8', errors='replace') as fh:
    for l in fh:
        m = re.match(r'\[frame\] t=(\d+) ([A-Za-z0-9+/=]+)', l.strip())
        if m:
            seen[int(m.group(1))] = m.group(2)
print('frame secs:', sorted(seen)[:5], '...', sorted(seen)[-3:], 'count', len(seen))
os.makedirs(os.path.join(d, 'png'), exist_ok=True)
secs = sorted(seen)
mont = Image.new('RGB', (320 * 4, 200 * ((len(secs) + 3) // 4)), (0, 0, 0))
for i, s in enumerate(secs):
    raw = bytes(__import__('base64').b64decode(seen[s] + '=='))
    if len(raw) != 320 * 200 * 3:
        print('bad len', s, len(raw)); continue
    a = np.frombuffer(raw, dtype=np.uint8).reshape(200, 320, 3)
    im = Image.fromarray(a, 'RGB')
    im.save(os.path.join(d, 'png', f'f{s:04d}.png'))
    mont.paste(im, ((i % 4) * 320, (i // 4) * 200))
mont.save('logs/captures/repro_fresh_montage.png')
print('wrote logs/captures/repro_fresh_montage.png')

# 2) fbdump analysis: line lengths + per-sec reconstruction
fb = {}
pal = {}
lens = collections.Counter()
with open(os.path.join(d, 'fbdump.jsonl'), encoding='utf8', errors='replace') as fh:
    for l in fh:
        m = re.search(r'\[fbdump\] clock=\d+ sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)', l)
        if m:
            h = m.group(3)
            lens[len(h)] += 1
            ba = fb.setdefault(int(m.group(1)), bytearray(64000))
            b = bytes.fromhex(h)
            off = int(m.group(2)) * 4000
            ba[off:off + len(b)] = b
            continue
        m = re.search(r'\[fbpal\] clock=\d+ sec=(\d+) len=(\d+) ([0-9A-Fa-f]+)', l)
        if m:
            pal[int(m.group(1))] = bytes.fromhex(m.group(3))
print('fbdump hex-part lengths:', dict(lens))
print('fbpal secs:', len(pal))
fbsecs = sorted(fb)
print('fbdump secs:', fbsecs[:3], '...', fbsecs[-3:] if fbsecs else None, 'count', len(fbsecs))
for s in fbsecs[:3] + fbsecs[-2:]:
    c = collections.Counter(fb[s])
    print(f'sec={s} top:', c.most_common(6))