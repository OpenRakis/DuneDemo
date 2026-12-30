"""Is repro FB == oracle FB minus a constant background byte?

Reads paired escsync dumps, picks shared seconds, and for each:
  - counts differing bytes
  - histograms (ora-rep)&0xFF at differing positions
  - value histograms of both (distinct count, top values)
usage: python analyze_957f_delta.py <repro fbdump> <oracle jsonl> [secs...]
"""
import json
import re
import sys
from collections import Counter

pat = re.compile(r"\[fbdump\] clock=\d+ sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)")


def load_repro_secs(path, want):
    parts = {}
    with open(path, encoding="utf-8", errors="replace") as f:
        for line in f:
            m = pat.search(line)
            if not m:
                continue
            sec, part, hx = int(m.group(1)), int(m.group(2)), m.group(3)
            if sec in want:
                parts.setdefault(sec, {})[part] = bytes.fromhex(hx)
    return {s: b"".join(pd[i] for i in range(16)) for s, pd in parts.items() if len(pd) == 16}


def load_oracle_secs(path, want):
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
            t = int(j.get("t", -1))
            if t in want and j.get("fb"):
                out[t] = bytes.fromhex(j["fb"])
    return out


def main():
    repro_path, ora_path = sys.argv[1], sys.argv[2]
    secs = [int(a) for a in sys.argv[3:]] or [5, 15, 25, 35, 45]
    want = set(secs)
    rep = load_repro_secs(repro_path, want)
    ora = load_oracle_secs(ora_path, want)
    print("repro secs:", sorted(rep), "oracle secs:", sorted(ora))
    for sec in sorted(want):
        if sec not in rep or sec not in ora:
            print(f"sec {sec}: missing ({'rep' if sec in rep else 'ora'})")
            continue
        a, b = rep[sec], ora[sec]
        n = min(len(a), len(b))
        diffs = [i for i in range(n) if a[i] != b[i]]
        deltas = Counter((b[i] - a[i]) & 0xFF for i in diffs)
        ra = Counter(a)
        rb = Counter(b)
        print(f"sec {sec}: len rep={len(a)} ora={len(b)} diffs={len(diffs)}/{n} "
              f"distinct rep={len(ra)} ora={len(rb)}")
        print("  top deltas:", deltas.most_common(6))
        print("  rep top vals:", ra.most_common(6))
        print("  ora top vals:", rb.most_common(6))
        if diffs:
            first = diffs[0]
            print(f"  first diff @ {first:#06x}: rep={a[first]:02x} ora={b[first]:02x} "
                  f"delta={(b[first]-a[first])&0xFF:02x}")


if __name__ == "__main__":
    main()