"""Reconstruct engine FB index census from fbdump.jsonl (reliable ring-buffer channel).

usage: python reconstruct_fb.py [fbdumpPath]
Lines look like: [fbdump] clock=X sec=N part=P/16 <hex>   (16 parts per sec)
Also parses [fbpal] for the palette.
"""
import sys, collections
path = sys.argv[1] if len(sys.argv) > 1 else r"logs\captures\sync-wasm\fbdump.jsonl"

# group parts by sec
by_sec = collections.defaultdict(dict)
pal_by_sec = {}
nlines = 0
with open(path, "r", encoding="utf-8", errors="replace") as f:
    for line in f:
        line = line.rstrip("\n")
        if not line.startswith("[fbdump] "):
            continue
        nlines += 1
        rest = line[len("[fbdump] "):]
        # fields: clock=X sec=N part=P/16 <hex>
        try:
            ci = rest.index("clock=")
            si = rest.index("sec=")
            pi = rest.index("part=")
            # hex starts after "part=P/16 "
            sp = rest.index(" ", rest.index("/", pi) + 1) + 1
            hexpart = rest[sp:].strip()
            sec = int(rest[si+4:rest.index(" ", si+4)])
            part = int(rest[pi+5:rest.index("/", pi+5)])
            by_sec[sec][part] = hexpart
        except Exception as e:
            continue
        if len(by_sec) > 100000:
            break

# also pal
with open(path, "r", encoding="utf-8", errors="replace") as f:
    for line in f:
        if line.startswith("[fbpal] "):
            try:
                si = line.index("sec=")
                sec = int(line[si+4:line.index(" ", si+4)])
                sp = line.index(" ", line.index("len=") + 1) + 1
                pal_by_sec[sec] = line[sp:].strip()
            except Exception:
                pass

print(f"parsed {nlines} fbdump lines; {len(by_sec)} distinct sec; partcounts:",
      collections.Counter(len(v) for v in by_sec.values()))
print("secs:", sorted(by_sec.keys())[:40])

def partlen(secd):
    return collections.Counter(len(h) for h in secd.values())

# For each complete sec (16 parts), reconstruct and census indices.
for sec in sorted(by_sec.keys()):
    secd = by_sec[sec]
    if len(secd) != 16:
        continue
    hexfull = "".join(secd[p] for p in range(16))
    try:
        fb = bytes.fromhex(hexfull)
    except Exception as e:
        print(f"sec={sec} hex decode fail: {e}; len={len(hexfull)}")
        continue
    cnt = collections.Counter(fb)
    nz = sum(v for k, v in cnt.items() if k != 0)
    vals = sorted(cnt.keys())
    print(f"sec={sec} bytes={len(fb)} nonzero={nz} distinct={len(cnt)} min={vals[0]} max={vals[-1]}")
    if sec == max(by_sec.keys()):
        # detail the last sec
        print(f"  last-sec value census (top 30): {cnt.most_common(30)}")
        print(f"  last-sec all distinct values: {vals}")
    break_after = False