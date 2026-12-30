"""Align repro FB frames (fbdump.jsonl) against oracle FB bins by row-ink profile.

Outputs: for each repro frame, best oracle match + per-row horizontal shift profile.
usage: python align_rows.py
"""
import os
import re
import sys

import numpy as np

FB = 64000
W = 320
H = 200

def parse_fbdump(path):
    frames = {}  # sec -> bytearray
    pat = re.compile(r"clock=(\d+) sec=(\d+) part=(\d+)/(\d+) ([0-9a-fA-F]+)")
    with open(path, "r", encoding="utf-8", errors="replace") as f:
        for line in f:
            m = pat.search(line)
            if not m:
                continue
            clock, sec, part, total, hexs = m.groups()
            sec = int(sec)
            part = int(part)
            buf = frames.setdefault(sec, bytearray(FB))
            data = bytes.fromhex(hexs)
            off = part * len(data)
            buf[off:off + len(data)] = data
    return frames

def row_profile(arr):
    """arr: (H,W) uint8 -> per-row ink count vs 0 and vs row mode."""
    nz = (arr != 0).sum(axis=1).astype(float)
    return nz

def best_shift_profile(a, b, max_shift=64):
    """a,b: (H,W) binary. For each row of a, find shift s maximizing match with same row of b.
    Returns list of (row, shift, score)."""
    out = []
    for k in range(H):
        ra = a[k].astype(np.int32)
        rb = b[k].astype(np.int32)
        best = (-1, 0)
        for s in range(-max_shift, max_shift + 1):
            if s >= 0:
                m = int(np.sum(ra[s:] == rb[:-s])) if s > 0 else int(np.sum(ra == rb))
            else:
                m = int(np.sum(ra[:s] == rb[-s:])) if s < 0 else int(np.sum(ra == rb))
            if m > best[0]:
                best = (m, s)
        out.append((k, best[1], best[0]))
    return out

def main():
    repro = parse_fbdump(r"logs\captures\vis4428e\fbdump.jsonl")
    print("repro frames:", len(repro), "secs:", sorted(repro.keys())[:5], "...", sorted(repro.keys())[-5:])
    ora = {}
    d = r"logs\captures\vis4428\oracleFB"
    for f in sorted(os.listdir(d)):
        if f.endswith(".bin"):
            sec = int(f.split("_")[1].split(".")[0])
            raw = open(os.path.join(d, f), "rb").read()[:FB]
            ora[sec] = np.frombuffer(raw, dtype=np.uint8).reshape(H, W)
    print("oracle frames:", sorted(ora.keys()))

    repro_arr = {s: np.frombuffer(bytes(b), dtype=np.uint8).reshape(H, W) for s, b in repro.items()}

    # match by row-ink profile correlation
    import itertools
    matches = []
    for rs in sorted(repro_arr):
        ra = row_profile(repro_arr[rs])
        best = None
        for os_ in sorted(ora):
            rb = row_profile(ora[os_])
            # correlation
            if ra.std() == 0 or rb.std() == 0:
                continue
            c = float(np.corrcoef(ra, rb)[0, 1])
            if best is None or c > best[1]:
                best = (os_, c)
        matches.append((rs, best))
    matches.sort(key=lambda t: -(t[1][1] if t[1] else -1))
    print("\nTop repro->oracle matches by row-profile correlation:")
    for rs, best in matches[:12]:
        if best:
            print(f"  repro sec {rs:4d} -> oracle sec {best[0]:4d}  corr={best[1]:.3f}")
        else:
            print(f"  repro sec {rs:4d} -> no match")

    # for top pairs, per-row shift profile
    print("\nPer-row shift profiles (row: shift) for top pairs:")
    for rs, best in matches[:6]:
        if not best:
            continue
        os_ = best[0]
        a = (repro_arr[rs] != 0).astype(np.uint8)
        b = (ora[os_] != 0).astype(np.uint8)
        prof = best_shift_profile(a, b, max_shift=48)
        summary = " ".join(f"{k}:{s}" for k, s, _ in prof[::10])
        print(f"  repro {rs} vs ora {os_}: {summary}")

if __name__ == "__main__":
    main()