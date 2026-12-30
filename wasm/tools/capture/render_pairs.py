"""Render selected repro/oracle FB frames as grayscale PNGs + side-by-side montage.

usage: python render_pairs.py "repro:2,3,40,63,85,110,121,150" "oracle:5,49,60,108,116"
"""
import os
import re
import sys

import numpy as np
from PIL import Image

FB = 64000
W = 320
H = 200


def parse_fbdump(path):
    frames = {}
    pat = re.compile(r"clock=(\d+) sec=(\d+) part=(\d+)/(\d+) ([0-9a-fA-F]+)")
    with open(path, "r", encoding="utf-8", errors="replace") as f:
        for line in f:
            m = pat.search(line)
            if not m:
                continue
            sec = int(m.group(2))
            part = int(m.group(3))
            buf = frames.setdefault(sec, bytearray(FB))
            data = bytes.fromhex(m.group(5))
            off = part * len(data)
            buf[off:off + len(data)] = data
    return frames


def load_oracle(d):
    out = {}
    for f in sorted(os.listdir(d)):
        if f.endswith(".bin"):
            idx = int(f.split("_")[1].split(".")[0])
            raw = open(os.path.join(d, f), "rb").read()
            out[idx] = np.frombuffer(raw[:FB], dtype=np.uint8).reshape(H, W)
    return out


def main():
    outdir = r"logs\captures\pairs"
    os.makedirs(outdir, exist_ok=True)
    repro = parse_fbdump(r"logs\captures\live_repro\fbdump.jsonl")
    ora = load_oracle(r"logs\captures\live_oracle")

    def parse_sel(s):
        if not s:
            return []
        kind, nums = s.split(":", 1)
        return (kind, [int(x) for x in nums.split(",") if x])

    sels = [parse_sel(a) for a in sys.argv[1:]]
    imgs = []
    for kind, nums in sels:
        src = repro if kind == "repro" else ora
        for n in nums:
            if n not in src:
                print("missing", kind, n)
                continue
            a = np.frombuffer(bytes(src[n]), dtype=np.uint8).reshape(H, W)
            img = Image.fromarray(a, "L").resize((W * 2, H * 2), Image.NEAREST)
            p = os.path.join(outdir, f"{kind}_{n:04d}.png")
            img.save(p)
            imgs.append(img)
            print("saved", p)

    if imgs:
        cols = min(4, len(imgs))
        rows = (len(imgs) + cols - 1) // cols
        mw, mh = W * 2, H * 2
        sheet = Image.new("L", (cols * mw, rows * mh), 0)
        for i, im in enumerate(imgs):
            sheet.paste(im, ((i % cols) * mw, (i // cols) * mh))
        sheet.save(os.path.join(outdir, "sheet.png"))
        print("sheet:", os.path.join(outdir, "sheet.png"))


if __name__ == "__main__":
    main()