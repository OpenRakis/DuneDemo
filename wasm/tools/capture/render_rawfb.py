import re
import numpy as np
from PIL import Image

LOG = 'wasm/tools/capture/logs_console4.txt'
fb = {}
pal = {}
with open(LOG, encoding='utf8', errors='replace') as fh:
    for l in fh:
        m = re.search(r'\[fbdump\] clock=\d+ sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)', l)
        if m:
            h = m.group(3)
            if len(h) % 2:
                h += '0'
            ba = fb.setdefault(int(m.group(1)), bytearray(64000))
            b = bytes.fromhex(h)
            off = int(m.group(2)) * 4000
            ba[off:off + len(b)] = b
            continue
        m = re.search(r'\[fbpal\] clock=\d+ sec=(\d+) len=\d+ ([0-9A-Fa-f]+)', l)
        if m:
            pal[int(m.group(1))] = bytes.fromhex(m.group(2))

lut = np.array([(v * 255 + 31) // 63 for v in range(64)], dtype=np.uint8)
secs = sorted(fb)
cols, rows = 4, (len(secs) + 3) // 4
mont = Image.new('RGB', (320 * cols, 200 * rows), (0, 0, 0))
for i, sec in enumerate(secs):
    a = np.frombuffer(bytes(fb[sec]), dtype=np.uint8).reshape(200, 320)
    p = np.frombuffer(pal.get(sec, bytes(768)), dtype=np.uint8)
    out = np.zeros((200, 320, 3), dtype=np.uint8)
    if p.size:
        idx = a.reshape(-1).astype(np.int64)
        rgb = np.stack([lut[p[idx * 3 + 2]], lut[p[idx * 3 + 1]], lut[p[idx * 3 + 0]]], axis=1)
        out = rgb.reshape(200, 320, 3)
    else:
        out = np.stack([lut[a[:, :, 0]], lut[a[:, :, 1]], lut[a[:, :, 2]]], axis=2) if False else out
    mont.paste(Image.fromarray(out, 'RGB'), ((i % cols) * 320, (i // cols) * 200))
mont.save('logs/captures/repro_rawfb_montage.png')
print('secs', secs[0], '..', secs[-1], 'count', len(secs))