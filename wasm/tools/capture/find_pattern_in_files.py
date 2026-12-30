import os, sys, collections

# rebuild pattern from fbdump
fb_by_sec = {}
with open(r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\snap_fresh\fbdump.jsonl", encoding="utf-8", errors="replace") as f:
    for line in f:
        i = line.find("[fbdump]")
        if i < 0: continue
        parts = line[i+len("[fbdump]"):].split()
        try:
            sec = int(parts[1].split("=")[1]); p = int(parts[2].split("=")[1].split("/")[0]); hx = parts[3]
        except Exception:
            continue
        fb_by_sec.setdefault(sec, {})[p] = bytes.fromhex(hx)
d = fb_by_sec.get(3)
if not d or len(d) != 16:
    print("incomplete"); sys.exit(1)
fb = b"".join(d[i] for i in range(16))
pat = fb[:512]

needle = pat[:64]
hits = []
roots = [r"C:\Users\noalm\source\repos\DuneDemo\dunedemo", r"C:\Users\noalm\source\repos\DuneDemo\bldout", r"C:\Users\noalm\source\repos\DuneDemo\asm-re"]
for root in roots:
    for dirpath, _, files in os.walk(root):
        for fn in files:
            p = os.path.join(dirpath, fn)
            try:
                with open(p, "rb") as f: data = f.read()
            except Exception:
                continue
            idx = data.find(needle)
            cnt = data.count(needle)
            if idx >= 0:
                hits.append((p, idx, cnt))
for p, idx, cnt in hits:
    print(p, "first at", idx, "count", cnt)
if not hits:
    print("pattern[:64] not found in any file")

# also: whole-pattern match anywhere
for root in roots:
    for dirpath, _, files in os.walk(root):
        for fn in files:
            p = os.path.join(dirpath, fn)
            try:
                with open(p, "rb") as f: data = f.read()
            except Exception:
                continue
            idx = data.find(pat)
            if idx >= 0:
                print("FULL PATTERN in", p, "at", idx)