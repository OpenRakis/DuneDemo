"""Compare live repro fbdump frames vs live oracle FB captures by content alignment.

Raw-row identity first; falls back to per-row best horizontal shift to expose shear.
usage: python compare_live.py [repro_jsonl] [oracle_dir]
"""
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
    import hashlib
    return [hashlib.md5(a[k].tobytes()).digest() for k in range(H)]

def main():
    repro_p = sys.argv[1] if len(sys.argv) > 1 else r"logs\captures\live_repro\fbdump.jsonl"
    ora_d = sys.argv[2] if len(sys.argv) > 2 else r"logs\captures\live_oracle"
    repro = parse_fbdump(repro_p)
    ora = load_oracle(ora_d)
    print("repro secs:", sorted(repro)[:8], "...", sorted(repro)[-4:], "count", len(repro))
    print("oracle frames:", len(ora))
    ora_hashes = {k: rowhash(v) for k, v in ora.items()}
    ora_secs = sorted(ora)
    rows_out = []
    for rs in sorted(repro):
        ra = np.frombuffer(bytes(repro[rs]), dtype=np.uint8).reshape(H, W)
        rh = rowhash(ra)
        best = None
        for os_ in ora_secs:
            oh = ora_hashes[os_]
            ident = sum(1 for a, b in zip(rh, oh) if a == b)
            if best is None or ident > best[1]:
                best = (os_, ident)
        rows_out.append((rs, best))
    rows_out.sort(key=lambda t: -t[1][1])
    print("\nTop repro->oracle raw-row identity:")
    for rs, best in rows_out[:15]:
        print(f"  repro {rs:4d} -> oracle {best[0]:4d}  ident={best[1]}/{H}")
    print("\nWorst:")
    for rs, best in rows_out[-8:]:
        print(f"  repro {rs:4d} -> oracle {best[0]:4d}  ident={best[1]}/{H}")

    # distribution of best identity over all repro frames
    idents = sorted(b[1] for _, b in rows_out)
    print("\nidentity quantiles:", [idents[int(q * (len(idents) - 1))] for q in (0, 0.25, 0.5, 0.75, 0.9, 1.0)])

if __name__ == "__main__":
    main()