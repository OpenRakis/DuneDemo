import sys, glob, collections
from PIL import Image

pattern = sys.argv[1]
rowhits = collections.Counter()
for p in sorted(glob.glob(pattern)):
    im = Image.open(p).convert("RGB")
    W, H = im.size
    px = im.load()
    for y in range(H):
        # sample every 2 px in the row
        seen = set()
        for x in range(0, W, 2):
            seen.add(px[x, y])
            if len(seen) > 10:
                break
        if len(seen) > 10:
            rowhits[y] += 1
tot = len(glob.glob(pattern))
print("frames:", tot)
for y in sorted(rowhits):
    print(f"y={y:3d} noisy_frames={rowhits[y]:4d} ({100.0*rowhits[y]/tot:5.1f}%)")