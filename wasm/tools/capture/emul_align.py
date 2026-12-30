"""Distance per engine emulated-time second vs oracle shot at same emulated second.

usage: python emul_align.py <engineDecDir> <oraclePrefix> [deltaMs]
"""
import glob, os, sys
from PIL import Image

dec = sys.argv[1]
prefix = sys.argv[2]
delta = int(sys.argv[3]) if len(sys.argv) > 3 else 0

frames = {}
for p in sorted(glob.glob(os.path.join(dec, "f*_t*.png"))):
    t = int(os.path.basename(p).split("_t")[1].split(".")[0])
    frames[t] = p

oracle = {}
for p in sorted(glob.glob(prefix + "_t*.png")):
    s = int(os.path.basename(p).split("_t")[1].split(".")[0])
    oracle[s] = p


def sig(im):
    return im.convert("RGB").resize((64, 40)).tobytes()


def dist(a, b):
    return sum(abs(x - y) for x, y in zip(a, b)) // len(a)


osig = {s: sig(Image.open(p)) for s, p in oracle.items()}
print("engine frames:", len(frames), "oracle shots:", len(osig))
prev_s = None
for t in sorted(frames):
    s = t // 1000 + delta // 1000
    if s not in osig:
        continue
    d = dist(osig[s], sig(Image.open(frames[t])))
    flag = "  <<<" if d > 20 else ""
    print(f"eng_t={t:7d} oracle_s={s:4d} d={d:6d}{flag}")