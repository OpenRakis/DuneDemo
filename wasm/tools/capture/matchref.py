"""Compare a captured frame against all dos-fresh reference frames (MSE, downsampled)."""
import os, sys
from findnoise import load_png_rgb

def downsample(px, w, h, ch, f=4):
    W, H = w // f, h // f
    out = bytearray(W * H * 3)
    for y in range(H):
        for x in range(W):
            # average block
            r = g = b = n = 0
            for yy in range(y*f, (y+1)*f):
                for xx in range(x*f, (x+1)*f):
                    o = (yy*w+xx)*ch
                    r += px[o]; g += px[o+1]; b += px[o+2]; n += 1
            o = (y*W+x)*3
            out[o] = r//n; out[o+1] = g//n; out[o+2] = b//n
    return out

def mse(a, b):
    s = 0
    for i in range(len(a)):
        d = int(a[i]) - int(b[i])
        s += d*d
    return s / len(a)

refdir = r'C:\Users\noalm\source\repos\DuneDemo\logs\captures\dos-fresh'
q = sys.argv[1]
w, h, ch, px = load_png_rgb(q)
qd = downsample(px, w, h, ch)
results = []
for f in sorted(os.listdir(refdir)):
    if not f.endswith('.png'): continue
    rw, rh, rch, rpx = load_png_rgb(os.path.join(refdir, f))
    rd = downsample(rpx, rw, rh, rch)
    results.append((mse(qd, rd), f))
results.sort()
for m, f in results[:5]:
    print(f'{m:12.1f}  {f}')