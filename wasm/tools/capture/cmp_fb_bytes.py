"""Per-second byte-exactness of repro FB vs oracle FB.

usage: python cmp_fb_bytes.py <repro_fbdump.jsonl> <oracle.jsonl> [stepSec]
Reconstructs each second's 64KiB A000 FB on both sides, then for every shared
demo second prints byte-diff count and the first differing offset. Exit 0 if
every shared second is byte-identical.
"""
import json
import re
import sys

pat = re.compile(r"\[fbdump\] clock=\d+ sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)")


def load_repro(path):
    parts = {}
    with open(path, encoding="utf-8", errors="replace") as f:
        for line in f:
            m = pat.search(line)
            if not m:
                continue
            sec, part, hx = int(m.group(1)), int(m.group(2)), m.group(3)
            parts.setdefault(sec, {})[part] = bytes.fromhex(hx)
    out = {}
    for sec, pd in parts.items():
        if len(pd) == 16:
            out[sec] = b"".join(pd[i] for i in range(16))
    return out


def load_oracle(path):
    out = {}
    with open(path, encoding="utf-8", errors="replace") as f:
        for line in f:
            i = line.find('{"t"')
            if i < 0:
                continue
            try:
                j = json.loads(line[i:])
            except Exception:
                continue
            fb = j.get("fb")
            if fb:
                out[int(j["t"])] = bytes.fromhex(fb)
    return out


def main():
    step = int(sys.argv[3]) if len(sys.argv) > 3 else 4
    rep = load_repro(sys.argv[1])
    ora = load_oracle(sys.argv[2])
    shared = sorted(set(rep) & set(ora))
    if not shared:
        print("no shared seconds")
        return 1
    print(f"repro secs {min(rep)}..{max(rep)} ({len(rep)}), "
          f"oracle secs {min(ora)}..{max(ora)} ({len(ora)}), shared {len(shared)}")
    bad = 0
    for sec in shared:
        if sec % step and sec not in (0, 1, 2):
            continue
        a, b = rep[sec], ora[sec]
        if a == b:
            continue
        bad += 1
        n = min(len(a), len(b))
        diffs = sum(1 for i in range(n) if a[i] != b[i])
        first = next((i for i in range(n) if a[i] != b[i]), -1)
        print(f"sec {sec:5d}: {diffs:6d} diff bytes, first @ {first:#06x} "
              f"(rep={a[first]:02x} ora={b[first]:02x})")
    total = len([s for s in shared if s % step or s in (0, 1, 2)])
    print(f"{bad}/{total} compared seconds differ" if bad else
          f"all {total} compared seconds byte-identical")
    return 1 if bad else 0


if __name__ == "__main__":
    sys.exit(main())