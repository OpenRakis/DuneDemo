"""Align live repro fbdump frames vs live oracle FB bins by raw-row identity.

For each repro second, find the best oracle second (most exactly-identical rows).
Then for the top pairs, report the per-row mapping: which oracle rows equal each
repro row, exposing shear / row-reordering / stride defects.

usage: python align_live.py [repro_jsonl] [oracle_dir] [topN]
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
    topN = int(sys.argv[3]) if len(sys.argv) > 3 else 10
    repro = parse_fbdump(repro_p)
    ora = load_oracle(ora_d)
    print("repro secs:", len(repro), "oracle frames:", len(ora))
    ora_hashes = {k: rowhash(v) for k, v in ora.items()}
    ora_secs = sorted(ora)

    rows_out = []
    for rs in sorted(repro):
        ra = np.frombuffer(bytes(repro[rs]), dtype=np.uint8).reshape(H, W)
        rh = rowhash(ra)
        best = None
        for os_ in ora_secs:
            ident = sum(1 for a, b in zip(rh, ora_hashes[os_]) if a == b)
            if best is None or ident > best[1]:
                best = (os_, ident)
        rows_out.append((rs, best[0], best[1]))

    rows_out.sort(key=lambda t: -t[2])
    print("\nTop repro->oracle raw-row identity:")
    for rs, os_, ident in rows_out[:topN]:
        print(f"  repro {rs:4d} -> oracle {os_:4d}  ident={ident}/{H}")

    idents = sorted(t[2] for t in rows_out)
    print("identity quantiles:", [idents[int(q * (len(idents) - 1))] for q in (0, 0.25, 0.5, 0.75, 0.9, 1.0)])

    # For the best pair, show the row mapping: for each repro row, does the
    # identically-matching oracle row sit at the same index? Report runs.
    if rows_out:
        rs, os_, ident = rows_out[0]
        ra = np.frombuffer(bytes(repro[rs]), dtype=np.uint8).reshape(H, W)
        oa = ora[os_]
        same = [bool(np.array_equal(ra[k], oa[k])) for k in range(H)]
        # compress into runs
        runs = []
        k = 0
        while k < H:
            j = k
            while j + 1 < H and same[j + 1] == same[k]:
                j += 1
            runs.append((k, j, same[k]))
            k = j + 1
        print(f"\nRow-match runs for repro {rs} vs oracle {os_} (start,end,match):")
        print(" ", [(a, b, m) for a, b, m in runs])

        # Where do identical rows actually live in the oracle frame?
        rh = rowhash(ra)
        oh = ora_hashes[os_]
        locs = [k for k in range(H) if rh[k] in set(oh)]
        if locs:
            print(f"  repro rows with an exact twin anywhere in oracle frame: {len(locs)}/{H}")
            # sample mapping repro row -> first oracle row index with same hash
            ohset = {}
            for k, h in enumerate(oh):
                ohset.setdefault(h, []).append(k)
            sample = []
            for k in range(0, H, 20):
                twin = ohset.get(rh[k])
                sample.append((k, twin[0] if twin else None))
            print("  row 20k -> oracle row (first twin):", sample)


if __name__ == "__main__":
    main()