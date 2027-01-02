# Analyze the space-window dumps: locate star pixels in FB, check heap window content.
import sys, io, collections
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8")

BASE = r"C:\Users\noalm\source\repos\DuneDemo\logs\captures"

def load(name):
    with open(BASE + "\\" + name, "rb") as f:
        return f.read()

fb = load("spacedump_fb.bin")
fb2 = load("spacedump_fb2.bin")
heap = load("spacedump_heap30D4.bin")
win = load("spacedump_win2134.bin")

def nz_profile(data, label):
    nz = sum(1 for b in data if b)
    # per-row (320 bytes) nonzero counts
    rows = collections.Counter()
    for i, b in enumerate(data):
        if b:
            rows[i // 320] += 1
    print(f"\n=== {label}: total nz={nz} ===")
    print(f"  rows with nz>0: {len(rows)}; row range [{min(rows) if rows else '-'},{max(rows) if rows else '-'}]")
    # histogram of per-row nz
    rowhist = collections.Counter(rows.values())
    print(f"  distinct per-row nz values: {sorted(rowhist.items())[:20]}")
    return rows

fbrows = nz_profile(fb, "FB (space window)")
fb2rows = nz_profile(fb2, "FB2 (6s later)")
heaprows = nz_profile(heap, "Heap 30D4")
winrows = nz_profile(win, "Win 2134")

# Where exactly are FB nonzero pixels? Show offset ranges.
def offset_ranges(data):
    ranges = []
    start = None
    for i, b in enumerate(data):
        if b and start is None:
            start = i
        elif not b and start is not None:
            ranges.append((start, i - 1))
            start = None
    if start is not None:
        ranges.append((start, len(data) - 1))
    return ranges

print("\n=== FB nonzero byte-offset ranges (first 40) ===")
for s, e in offset_ranges(fb)[:40]:
    print(f"  A000:{s:04X}-{e:04X}  ({e-s+1} bytes)")

print("\n=== FB2 nonzero byte-offset ranges (first 40) ===")
for s, e in offset_ranges(fb2)[:40]:
    print(f"  A000:{s:04X}-{e:04X}  ({e-s+1} bytes)")

# Are the stars static between fb and fb2?
diff = sum(1 for a, b in zip(fb, fb2) if a != b)
print(f"\nFB vs FB2 differing bytes: {diff}")

# Heap window: what values? (sparse star pattern vs constant fill)
heapvals = collections.Counter(heap)
print(f"\nHeap 30D4 distinct byte values: {len(heapvals)}; top: {heapvals.most_common(10)}")
winvals = collections.Counter(win)
print(f"Win 2134 distinct byte values: {len(winvals)}; top: {winvals.most_common(10)}")
fbvals = collections.Counter(fb)
print(f"FB distinct byte values: {len(fbvals)}; top: {fbvals.most_common(12)}")