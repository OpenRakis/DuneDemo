"""Side-by-side engine frame vs oracle shot at given emulated seconds.

usage: python sbs.py <engineDecDir> <oraclePrefix> <t1,t2,...>
Writes one PNG per moment: engine left, oracle right, 2x zoom.
"""
import glob, os, sys
from PIL import Image

dec = sys.argv[1]
prefix = sys.argv[2]
moments = [int(v) for v in sys.argv[3].split(",")]

frames = {}
for p in sorted(glob.glob(os.path.join(dec, "f*_t*.png"))):
    t = int(os.path.basename(p).split("_t")[1].split(".")[0])
    frames[t] = p

oracle = {}
for p in sorted(glob.glob(prefix + "_t*.png")):
    s = int(os.path.basename(p).split("_t")[1].split(".")[0])
    oracle[s] = p

for ms in moments:
    s = ms // 1000
    # nearest engine frame
    et = min(frames, key=lambda t: abs(t - ms))
    a = Image.open(frames[et]).convert("RGB")
    b = Image.open(oracle[s]).convert("RGB") if s in oracle else Image.new("RGB", (320, 200), (40, 40, 40))
    W, H = 320, 200
    out = Image.new("RGB", (W * 2 + 8, H), (255, 255, 0))
    out.paste(a, (0, 0))
    out.paste(b, (W + 8, 0))
    out = out.resize((out.width * 2, out.height * 2), Image.NEAREST)
    name = os.path.join(dec, f"sbs_{ms:07d}.png")
    out.save(name)
    print(name, "engine t=", et, "oracle s=", s)