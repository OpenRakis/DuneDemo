import re, json, sys
import numpy as np
from PIL import Image

pat = re.compile(r'clock=(\d+) sec=(\d+) part=(\d+)/(\d+) ([0-9a-fA-F]+)')
FB = 64000
repro = {}
with open(r'C:\Users\noalm\source\repos\DuneDemo\logs\captures\wasm441c\fbdump.jsonl', encoding='utf-8', errors='replace') as f:
    for line in f:
        m = pat.search(line)
        if not m:
            continue
        sec = int(m.group(2))
        buf = repro.setdefault(sec, bytearray(FB))
        data = bytes.fromhex(m.group(5))
        off = int(m.group(3)) * len(data)
        buf[off:off + len(data)] = data

oracle = {}
for l in open(r'C:\Users\noalm\source\repos\DuneDemo\logs\captures\oracle_tl441c.jsonl'):
    j = json.loads(l)
    oracle[int(j['t'])] = j['fb']

d = r'C:\Users\noalm\source\repos\DuneDemo\logs\captures\cmp441c'

def toimg(fb):
    if isinstance(fb, (bytes, bytearray)):
        fb = bytes(fb)
    else:
        fb = bytes.fromhex(fb)
    a = np.frombuffer(fb, dtype=np.uint8)[:FB]
    if len(a) < FB:
        a = np.concatenate([a, np.zeros(FB - len(a), np.uint8)])
    return a.reshape(200, 320)

def save_pair(rs, ot, name):
    ra = toimg(bytes(repro[rs]))
    oa = toimg(oracle[ot])
    diff = (ra != oa)
    frac = diff.mean()
    print(f'{name}: repro t={rs} vs oracle t={ot}  diff-frac={frac:.4f}')
    canvas = np.zeros((200, 320 * 2 + 8), np.uint8)
    canvas[:, :320] = ra
    canvas[:, 328:] = oa
    Image.fromarray(canvas, 'L').convert('RGB').resize(((320 * 2 + 8) * 2, 800), Image.NEAREST).save(d + f'\\pair_{name}.png')

# desert scene: repro 54..66 vs oracle +49 => 103..115 (sampled every 3s)
save_pair(60, 108, 'desert_060_108')
save_pair(54, 105, 'desert_054_105')
# city scene: repro 228-254 (149) ... oracle? offset+49 => 277-303
save_pair(240, 288, 'city_240_288')
save_pair(250, 297, 'city_250_297')