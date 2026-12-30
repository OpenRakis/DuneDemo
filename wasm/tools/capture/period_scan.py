import sys, collections

path = sys.argv[1] if len(sys.argv) > 1 else r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\snap_hist3\fbdump.jsonl"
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

secs = sorted(fb_by_sec)
print("secs:", len(secs), secs[:5], "...", secs[-5:])
for sec in [3, 10, 30, 60]:
    fb = get_fb(sec)
    if fb is None: continue
    # period scan: for candidate periods, fraction of i where fb[i]==fb[i+P]
    best = []
    for P in [1,2,4,8,16,64,128,160,256,320,384,512,640,1024,2560,1600,6400]:
        m = sum(1 for i in range(0, len(fb)-P, 7) if fb[i] == fb[i+P])
        best.append((m/(len(fb)-P), P))
    best.sort(reverse=True)
    print(f"sec {sec}: top periods:", [(f"{r:.3f}", p) for r, p in best[:5]])
    fb3 = get_fb(3)
    if fb is fb3:
        pat = fb[:512]
        h = collections.Counter(pat)
        print("  pattern hist:", sorted(h.items()))