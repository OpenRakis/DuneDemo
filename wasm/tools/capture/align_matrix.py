"""Full repro x oracle row-identity matrix + shear characterization.

usage: python align_matrix.py
"""
import os
import re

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
            clock, sec, part, total, hexs = m.groups()
            sec = int(sec)
            buf = frames.setdefault(sec, bytearray(FB))
            data = bytes.fromhex(hexs)
            off = int(part) * len(data)
            buf[off:off + len(data)] = data
    return frames

def main():
    repro = parse_fbdump(r"logs\captures\vis4428e\fbdump.jsonl")
    ora = {}
    d = r"logs\captures\vis4428\oracleFB"
    for f in sorted(os.listdir(d)):
        if f.endswith(".bin"):
            sec = int(f.split("_")[1].split(".")[0])
            raw = open(os.path.join(d, f), "rb").read()[:FB]
            ora[sec] = np.frombuffer(raw, dtype=np.uint8).reshape(H, W)

    repro_bin = {s: (np.frombuffer(bytes(b), dtype=np.uint8).reshape(H, W) != 0) for s, b in repro.items()}
    ora_bin = {s: (a != 0) for s, a in ora.items()}

    ora_secs = sorted(ora_bin)
    print("repro secs:", sorted(repro_bin))
    print("\nrow-identity fraction (shift-0) matrix, rows=repro sec, cols=oracle sec:")
    print("      " + "".join(f"{o:>7d}" for o in ora_secs))
    for rs in sorted(repro_bin):
        ra = repro_bin[rs]
        row = []
        for os_ in ora_secs:
            rb = ora_bin[os_]
            # fraction of rows identical
            ident = float(np.sum(np.all(ra == rb, axis=1))) / H
            row.append(ident)
        print(f"{rs:6d}" + "".join(f"{v:7.3f}" for v in row))

if __name__ == "__main__":
    main()