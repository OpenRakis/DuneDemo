"""Find, for each repro second, the best-matching oracle second (min diff).

Answers: is the repro's video merely lagged (diff ~0 at some lag), or does
the content genuinely diverge at every alignment?
"""
import sys
sys.path.insert(0, __file__.rsplit('\\', 1)[0])
from cmp_fb_bytes import load_repro, load_oracle

def diff(a, b):
    n = min(len(a), len(b))
    return sum(1 for i in range(n) if a[i] != b[i]) + abs(len(a) - len(b))

def main():
    rep = load_repro(sys.argv[1])
    ora = load_oracle(sys.argv[2])
    print(f"repro secs {len(rep)}, oracle secs {len(ora)}")
    probes = sorted(rep)[::25]
    for s in probes:
        a = rep[s]
        best = None
        for t in sorted(ora):
            if abs(t - s) > 90:
                continue
            d = diff(a, ora[t])
            if best is None or d < best[1]:
                best = (t, d)
        same = diff(a, ora[s]) if s in ora else -1
        print(f"repro sec {s}: same-t diff={same}, best ora t={best[0]} "
              f"diff={best[1]} (lag {best[0] - s:+d})")

if __name__ == '__main__':
    main()