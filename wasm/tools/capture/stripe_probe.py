import sys, collections

path = r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\snap_hist3\fbdump.jsonl"
fb_by_sec = {}
with open(path, encoding="utf-8", errors="replace") as f:
    for line in f:
        i = line.find("[fbdump]")
        if i < 0: continue
        parts = line[i+len("[fbdump]"):].split()
        try:
            sec = int(parts[1].split("=")[1]); p = int(parts[2].split("=")[1].split("/")[0]); hx = parts[3]
        except Exception:
            continue
        fb_by_sec.setdefault(sec, {})[p] = bytes.fromhex(hx)

def get_fb(sec):
    d = fb_by_sec.get(sec)
    if not d or len(d) != 16: return None
    return b"".join(d[i] for i in range(16))

for sec in [10, 45]:
    fb = get_fb(sec)
    if fb is None:
        print("sec", sec, "incomplete"); continue
    h = collections.Counter(fb)
    print(f"sec {sec}: value histogram top:", sorted(h.items(), key=lambda kv: -kv[1])[:10])
    # per-column nonzero counts, first 24 columns
    colcnt = [0]*320
    for y in range(200):
        row = y*320
        for x in range(320):
            if fb[row+x] != 0: colcnt[x] += 1
    print(f"sec {sec}: col nonzero counts 0..23:", colcnt[:24])
    print(f"sec {sec}: col counts 24..47:", colcnt[24:48])
    # row profile: first 8 rows nonzero counts
    rowcnt = [sum(1 for x in range(320) if fb[y*320+x] != 0) for y in range(20)]
    print(f"sec {sec}: row nonzero 0..19:", rowcnt)
    # sample first row values
    print(f"sec {sec}: row0 first 64:", list(fb[:64]))
    print(f"sec {sec}: row1 first 64:", list(fb[320:384]))