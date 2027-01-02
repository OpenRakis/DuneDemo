"""Report non-zero-pixel (nz) distribution for a framegrab capture directory.

Reads fb_NNNN.bin (raw 64000-byte A000 framebuffer samples) and prints, per
sample, the wall-clock sec and nz count, plus a histogram of nz values. Flags
samples in the space-starfield band (nz ~2906, tol configurable).

Usage: python -X utf8 nz_dist.py <captureDir> [spaceTarget] [tol]
"""
import os
import re
import sys
from collections import Counter


def main():
    capdir = sys.argv[1]
    space_target = int(sys.argv[2]) if len(sys.argv) > 2 else 2906
    tol = int(sys.argv[3]) if len(sys.argv) > 3 else 200

    files = [f for f in os.listdir(capdir) if re.fullmatch(r"fb_\d+\.bin", f)]
    if not files:
        print("no fb_*.bin samples in", capdir)
        return

    rows = []
    for f in files:
        m = re.fullmatch(r"fb_(\d+)\.bin", f)
        sec = int(m.group(1))
        with open(os.path.join(capdir, f), "rb") as fh:
            data = fh.read()
        nz = sum(1 for b in data if b)
        rows.append((sec, nz, len(data)))

    rows.sort()
    print(f"samples: {len(rows)}  (space target {space_target} +/- {tol})")
    dist = Counter()
    for sec, nz, ln in rows:
        # bucket nz into bands for a coarse distribution
        dist[nz] += 1
    print("\nper-sample (sec, nz, len):")
    for sec, nz, ln in rows:
        flag = ""
        if abs(nz - space_target) <= tol:
            flag = "  <<< SPACE?"
        print(f"  t={sec:4d}  nz={nz:6d}  len={ln}{flag}")

    print("\nnz value histogram (value:count), top 20:")
    for val, cnt in dist.most_common(20):
        marker = "  <<< space band" if abs(val - space_target) <= tol else ""
        print(f"  {val:6d}: {cnt}{marker}")

    space = [(s, n) for s, n, _ in rows if abs(n - space_target) <= tol]
    print(f"\nspace-band samples: {len(space)}")
    if space:
        print("  t-range:", space[0][0], "..", space[-1][0])


if __name__ == "__main__":
    main()