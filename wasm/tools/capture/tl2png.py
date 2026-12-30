"""Render oracle timeline jsonl FB samples to grayscale PNGs (index as luma).

Usage: python tl2png.py <oracle-tl.jsonl> <outDir> [t1 t2 ...]
Renders samples whose t is in the list, or every 4th sample if no list given.
"""
import json, os, struct, sys, zlib, collections

src = sys.argv[1]
outdir = sys.argv[2]
wanted = set(int(a) for a in sys.argv[3:]) if len(sys.argv) > 3 else None
os.makedirs(outdir, exist_ok=True)

def chunk(tag, data):
    c = tag + data
    return struct.pack(">I", len(data)) + c + struct.pack(">I", zlib.crc32(c) & 0xFFFFFFFF)

def write_png_gray(path, fb, w=320, h=200):
    raw = bytearray()
    for r in range(h):
        raw.append(0)  # filter none
        for x in range(w):
            raw.append(fb[r * w + x] & 0xFF)
    png = b"\x89PNG\r\n\x1a\n"
    png += chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 0, 0, 0, 0))
    png += chunk(b"IDAT", zlib.compress(bytes(raw), 6))
    png += chunk(b"IEND", b"")
    with open(path, "wb") as fh:
        fh.write(png)

n = 0
for ln in open(src, encoding="utf-8", errors="replace"):
    ln = ln.strip()
    if not ln:
        continue
    try:
        r = json.loads(ln)
    except Exception:
        continue
    fb = bytes.fromhex(r.get("fb", ""))[:64000]
    if len(fb) != 64000:
        continue
    t = int(r.get("t", 0))
    if wanted is not None and t not in wanted:
        continue
    write_png_gray(os.path.join(outdir, f"oc-t{t:04d}.png"), fb)
    n += 1
print(f"wrote {n} pngs -> {outdir}")