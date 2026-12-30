"""Render repro + oracle FB frames to PNG montage for visual inspection.

usage: python render_frames.py
"""
import os
import re

import numpy as np
from PIL import Image

FB = 64000
W = 320
H = 200
SCALE = 2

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

def to_png(arr):
    img = Image.fromarray(arr, mode="L").convert("RGB")
    return img.resize((W * SCALE, H * SCALE), Image.NEAREST)

def main():
    repro = parse_fbdump(r"logs\captures\vis4428e\fbdump.jsonl")
    repro_secs = sorted(repro)
    ora = {}
    d = r"logs\captures\vis4428\oracleFB"
    for f in sorted(os.listdir(d)):
        if f.endswith(".bin"):
            sec = int(f.split("_")[1].split(".")[0])
            ora[sec] = np.frombuffer(open(os.path.join(d, f), "rb").read()[:FB], dtype=np.uint8).reshape(H, W)

    out = r"logs\captures\vis4428e\frames_png"
    os.makedirs(out, exist_ok=True)
    for s in repro_secs:
        arr = np.frombuffer(bytes(repro[s]), dtype=np.uint8).reshape(H, W)
        to_png(arr).save(os.path.join(out, f"repro_{s:04d}.png"))
    for s in sorted(ora):
        to_png(ora[s]).save(os.path.join(out, f"oracle_{s:04d}.png"))
    print("wrote", len(repro_secs), "repro +", len(ora), "oracle PNGs to", out)

    # montage: repro frames of interest in a grid
    want_repro = [2, 31, 64, 88, 110, 120, 131, 148, 163, 180, 195, 210]
    cols = 4
    rows = (len(want_repro) + cols - 1) // cols
    montage = Image.new("RGB", (cols * W * SCALE, rows * H * SCALE), (40, 40, 40))
    for i, s in enumerate(want_repro):
        if s in repro:
            arr = np.frombuffer(bytes(repro[s]), dtype=np.uint8).reshape(H, W)
            img = to_png(arr)
            montage.paste(img, ((i % cols) * W * SCALE, (i // cols) * H * SCALE))
    montage.save(os.path.join(out, "montage_repro.png"))
    print("montage_repro.png written")

if __name__ == "__main__":
    main()