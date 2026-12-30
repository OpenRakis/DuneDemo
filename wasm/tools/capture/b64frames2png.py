"""b64frames2png.py — render captured full [frame] RGB24 base64 lines to PNGs + montage.

usage: python b64frames2png.py fullframes.txt outprefix [max]
"""
import sys, os
import numpy as np
from PIL import Image

W, H = 320, 200

def main():
    src = sys.argv[1]
    prefix = sys.argv[2]
    maxn = int(sys.argv[3]) if len(sys.argv) > 3 else 12
    rows = []
    with open(src, 'r', encoding='utf-8', errors='replace') as f:
        for line in f:
            line = line.strip()
            if not line or '\t' not in line:
                continue
            t, b64 = line.split('\t', 1)
            rows.append((t, b64))
    print('frames captured:', len(rows))
    # sample up to maxn evenly
    if len(rows) > maxn:
        idx = [round(i * (len(rows) - 1) / (maxn - 1)) for i in range(maxn)] if maxn > 1 else [0]
    else:
        idx = list(range(len(rows)))
    tiles = []
    for i in idx:
        t, b64 = rows[i]
        try:
            raw = np.frombuffer(__import__('base64').b64decode(b64), dtype=np.uint8)
        except Exception as e:
            print('decode fail', i, e); continue
        n = W * H * 3
        if len(raw) < n:
            raw = np.concatenate([raw, np.zeros(n - len(raw), np.uint8)])
        img = raw[:n].reshape(H, W, 3)
        out = f'{prefix}_{i:03d}_t{t}.png'
        Image.fromarray(img).save(out)
        tiles.append((out, img))
        nz = int((raw[:n].reshape(-1, 3).any(axis=1)).sum())
        print(f'frame {i} t={t}ms bytes={len(raw)} nonzeroPixels={nz} -> {out}')
    if not tiles:
        return
    # montage: 4 per row
    cols = 4
    rowsN = (len(tiles) + cols - 1) // cols
    tw, th = W, H
    mon = Image.new('RGB', (cols * tw, rowsN * th), (16, 16, 16))
    for k, (_, img) in enumerate(tiles):
        r, c = divmod(k, cols)
        mon.paste(Image.fromarray(img), (c * tw, r * th))
    mpath = prefix + '_montage.png'
    mon.save(mpath)
    print('montage ->', mpath)

if __name__ == '__main__':
    main()