import json, sys, collections

# Parse fbdump.jsonl (text lines: [fbdump] clock=N sec=N part=P/16 <hex>)
fb_by_sec = {}
with open(r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\snap_fresh\fbdump.jsonl", encoding="utf-8", errors="replace") as f:
    for line in f:
        i = line.find("[fbdump]")
        if i < 0: continue
        parts = line[i+len("[fbdump]"):].split()
        try:
            sec = int(parts[1].split("=")[1])
            p = int(parts[2].split("=")[1].split("/")[0])
            hx = parts[3]
        except Exception:
            continue
        fb_by_sec.setdefault(sec, {})[p] = bytes.fromhex(hx)

def get_fb(sec):
    d = fb_by_sec.get(sec)
    if not d or len(d) != 16: return None
    return b"".join(d[i] for i in range(16))

sec = int(sys.argv[1]) if len(sys.argv) > 1 else 3
fb = get_fb(sec)
if fb is None:
    print("sec", sec, "incomplete"); sys.exit(1)
print("sec", sec, "len", len(fb))

# period-512 check
pat = fb[:512]
match = sum(1 for i in range(len(fb)) if fb[i] == fb[i % 512])
print("period512 match:", match, "/", len(fb))

h = collections.Counter(pat)
print("pattern value histogram:", sorted(h.items()))

# render pattern as image: try shapes
from PIL import Image
for (cols, scale) in [(8, 8), (64, 4), (16, 8), (512, 1)]:
    rows = 512 // cols
    img = Image.new("L", (cols*scale, rows*scale))
    px = img.load()
    for y in range(rows):
        for x in range(cols):
            v = pat[y*cols + x]
            g = 255 if v == 0 else (0 if v in (254,255) else 128)
            for dy in range(scale):
                for dx in range(scale):
                    px[x*scale+dx, y*scale+dy] = g
    img.save(rf"C:\Users\noalm\source\repos\DuneDemo\logs\captures\pat_{cols}x{512//cols}.png")
    print("saved pat_%dx%d.png" % (cols, 512//cols))

print("pattern first 128 bytes:", pat[:128].hex())