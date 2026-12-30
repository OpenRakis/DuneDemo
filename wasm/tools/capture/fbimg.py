"""Reconstruct FB images from a fbdump jsonl (repro or oracle capture).

usage: python fbimg.py <fbdump.jsonl> <sec> <out.png>
Prints histogram summary; saves the 320x200 image (indices as gray, or
palette-colored if a pal field exists).
"""
import io
import json
import sys
from collections import Counter

from PIL import Image


import re

CONSOLE_RE = re.compile(r"\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/\d+ ([0-9A-Fa-f]+)")


def load_sec(path, sec):
    parts = {}
    with io.open(path, encoding="utf-8", errors="replace") as f:
        for ln in f:
            m = CONSOLE_RE.search(ln)
            if m:
                if int(m.group(2)) == sec:
                    parts[int(m.group(3))] = bytes.fromhex(m.group(4))
                continue
            try:
                j = json.loads(ln)
            except Exception:
                continue
            s = j.get("sec", j.get("t"))
            if s is not None and int(float(s)) == sec:
                hx = j.get("hex", j.get("data", j.get("fb")))
                if not isinstance(hx, str):
                    hx = next((v for v in j.values() if isinstance(v, str) and len(v) > 1000), "")
                b = bytes.fromhex(hx)
                if len(b) >= 64000:
                    return bytearray(b[:65536]), None
                parts[j.get("part", 0)] = b
    if not parts:
        return None, None
    buf = bytearray(65536)
    for p in sorted(parts):
        buf[p * 4096:(p + 1) * 4096] = parts[p]
    pal = None
    return buf, pal


def main():
    path, sec, out = sys.argv[1], int(sys.argv[2]), sys.argv[3]
    buf, pal = load_sec(path, sec)
    if buf is None:
        print("sec not found")
        return
    hist = Counter(buf[:0xFA00])
    print("top10:", hist.most_common(10))
    im = Image.new("RGB", (320, 200))
    px = im.load()
    for y in range(200):
        for x in range(320):
            v = buf[y * 320 + x]
            px[x, y] = (v, v, v)
    im.save(out)
    print("saved", out)


if __name__ == "__main__":
    main()