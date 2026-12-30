"""Pixel-diff two PNGs of the same demo phase (engine vs oracle)."""
import sys
from PIL import Image

def load(p):
    im = Image.open(p).convert("RGB")
    return im, im.load()

def main(a, b):
    ia, pa = load(a)
    ib, pb = load(b)
    print("sizes", ia.size, ib.size)
    w = min(ia.size[0], ib.size[0]); h = min(ia.size[1], ib.size[1])
    # per-row non-black count and diff count
    diffrows = []
    for y in range(h):
        na = nb = d = 0
        for x in range(w):
            ca = pa[x, y]; cb = pb[x, y]
            if ca != (0, 0, 0): na += 1
            if cb != (0, 0, 0): nb += 1
            if ca != cb: d += 1
        diffrows.append((y, na, nb, d))
    # summarize: rows where either has content
    content = [(y, na, nb, d) for (y, na, nb, d) in diffrows if na or nb or d]
    print(f"rows with any content/diff: {len(content)}")
    # print first 80 content rows compactly
    for y, na, nb, d in content[:120]:
        print(f"y={y:4d} engine={na:4d} oracle={nb:4d} diff={d:4d}")

if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])