"""oracle_seq.py — capture N oracle screenshots spaced S seconds apart, montage them.

usage: python oracle_seq.py <count> <spacingSec> <prefix>
"""
import sys, os, time, shutil, glob
import numpy as np
from PIL import Image

sys.path.insert(0, os.path.join(os.path.dirname(__file__), ".."))
import mcp_oracle

count = int(sys.argv[1]) if len(sys.argv) > 1 else 10
spacing = float(sys.argv[2]) if len(sys.argv) > 2 else 5.0
prefix = sys.argv[3] if len(sys.argv) > 3 else os.path.join(
    os.path.dirname(__file__), "..", "..", "..", "logs", "captures", "oracleseq")

o = mcp_oracle.Oracle()
tmpdir = os.path.expandvars(r"%LOCALAPPDATA%\Temp\spice86-mcp-screenshots")
tiles = []
for i in range(count):
    before = set(glob.glob(os.path.join(tmpdir, "*.png"))) if os.path.isdir(tmpdir) else set()
    res = o.call("screenshot", {})
    sc = res.get("structuredContent", res) if isinstance(res, dict) else {}
    fp = sc.get("FilePath") if isinstance(sc, dict) else None
    if not fp or not os.path.exists(fp):
        after = set(glob.glob(os.path.join(tmpdir, "*.png"))) if os.path.isdir(tmpdir) else set()
        new = after - before
        fp = max(new, key=os.path.getmtime) if new else None
    if fp and os.path.exists(fp):
        img = Image.open(fp).convert("RGB")
        tiles.append(img)
        print(f"shot {i}: {img.size}")
    else:
        print(f"shot {i}: FAILED")
    if i < count - 1:
        time.sleep(spacing)
o.call("resume_emulator", {})
print("resumed oracle")

if tiles:
    w, h = tiles[0].size
    cols = min(4, len(tiles))
    rowsN = (len(tiles) + cols - 1) // cols
    mon = Image.new("RGB", (cols * w, rowsN * h), (16, 16, 16))
    for k, im in enumerate(tiles):
        r, c = divmod(k, cols)
        mon.paste(im, (c * w, r * h))
    mon.save(prefix + "_montage.png")
    print("montage ->", prefix + "_montage.png", mon.size)