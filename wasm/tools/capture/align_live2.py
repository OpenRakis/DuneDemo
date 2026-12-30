"""Deeper live alignment: distinguish trivial (all-black) matches from genuine scene matches.

For each repro second: best oracle match (row identity) + whether the repro frame is
all-zero + how many unique rows the repro frame has. Also cluster repro frames by
content and report which oracle seconds each cluster maps to.
"""
import hashlib
import os
import re
import sys

import numpy as np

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


def rowhash(a):
    return [hashlib.md5(a[k].tobytes()).digest() for k in range(H)]


def main():
    repro_p = sys.argv[1] if len(sys.argv) > 1 else r"logs\captures\live_repro\fbdump.jsonl"
    ora_d = sys.argv[2] if len(sys.argv) > 2 else r"logs\captures\live_oracle"
    repro = parse_fbdump(repro_p)
    ora = load_oracle(ora_d)
    ora_hashes = {k: rowhash(v) for k, v in ora.items()}
    ora_secs = sorted(ora)
    print("repro secs:", len(repro), "oracle:", len(ora))

    # classify repro frames
    clusters = {}  # frame md5 -> [secs]
    for rs in sorted(repro):
        ra = np.frombuffer(bytes(repro[rs]), dtype=np.uint8)
        h = hashlib.md5(ra.tobytes()).hexdigest()
        clusters.setdefault(h, []).append(rs)
    print("unique repro frames:", len(clusters))

    ora_clusters = {}
    for os_ in ora_secs:
        h = hashlib.md5(ora[os_].tobytes()).hexdigest()
        ora_clusters.setdefault(h, []).append(os_)
    print("unique oracle frames:", len(ora_clusters))

    # exact frame-level matches
    exact = 0
    for h, secs in clusters.items():
        if h in ora_clusters:
            exact += len(secs)
    print(f"repro frames with an EXACT whole-frame oracle twin: {exact}/{sum(len(v) for v in clusters.values())}")

    # per repro frame: best row identity, and is repro frame all-zero?
    results = []
    for rs in sorted(repro):
        ra = np.frombuffer(bytes(repro[rs]), dtype=np.uint8).reshape(H, W)
        allzero = not ra.any()
        rh = rowhash(ra)
        best = None
        for os_ in ora_secs:
            ident = sum(1 for a, b in zip(rh, ora_hashes[os_]) if a == b)
            if best is None or ident > best[1]:
                best = (os_, ident)
        results.append((rs, best[0], best[1], allzero))

    print("\nrepro sec -> best oracle sec, ident, reproAllZero:")
    for rs, os_, ident, az in results:
        tag = "ZERO" if az else ""
        print(f"  {rs:4d} -> {os_:4d}  {ident:3d}  {tag}")


if __name__ == "__main__":
    main()