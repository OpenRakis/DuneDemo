import re
import numpy as np
from PIL import Image

pal = {}
with open('wasm/tools/capture/logs_console4.txt', encoding='utf8', errors='replace') as fh:
    for l in fh:
        m = re.search(r'\[fbpal\] clock=\d+ sec=(\d+) len=\d+ ([0-9A-Fa-f]+)', l)
        if m:
            pal[int(m.group(1))] = bytes.fromhex(m.group(2))
print('fbpal secs:', sorted(pal)[:5], '...', sorted(pal)[-3:], 'count', len(pal))

fb = open('wasm/tools/capture/oracle_fb.bin', 'rb').read()
a = np.frombuffer(fb, dtype=np.uint8).reshape(200, 320)
import collections
c = collections.Counter(fb)
print('oracle fb top idx:', c.most_common(10))

def render(data, palette_hex):
    lut = np.array([(v * 255 + 31) // 63 for v in range(64)], dtype=np.uint8)
    aa = np.frombuffer(data, dtype=np.uint8)
    if palette_hex:
        p = np.frombuffer(palette_hex, dtype=np.uint8)
        idx = aa.astype(np.int64)
        rgb = np.stack([lut[p[idx * 3 + 2]], lut[p[idx * 3 + 1]], lut[p[idx * 3 + 0]]], axis=1)
        return rgb.reshape(200, 320, 3)
    return np.stack([lut[aa[:, :, 0]], lut[aa[:, :, 1]], lut[aa[:, :, 2]]], axis=2)

# render with last seen palette
last = pal[max(pal)] if pal else None
img = render(fb, last)
Image.fromarray(img, 'RGB').resize((640, 400), Image.NEAREST).save('logs/captures/oracle_fb_render.png')
print('wrote logs/captures/oracle_fb_render.png with pal sec', max(pal) if pal else None)