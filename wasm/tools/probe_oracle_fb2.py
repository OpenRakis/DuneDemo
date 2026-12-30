"""Resume oracle, let it run, histogram its live FB in small chunks."""
import sys, collections, time
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()
# Ensure running
for m in ("resume_emulator",):
    try:
        print(m, o.call(m))
    except Exception as e:
        print(m, "err", e)
time.sleep(3)
try:
    print("pause?", o.call("pause_emulator"))
    o.call("resume_emulator")
except Exception as e:
    print("pause err", e)

def rd(seg, off, n):
    r = o.call("read_memory", {"segment": seg, "offset": off, "length": n})
    if isinstance(r, dict) and "Data" in r:
        return bytes.fromhex(r["Data"])
    if isinstance(r, dict):
        return None
    return bytes(r)

hist = collections.Counter()
total = 0
CH = 2048
for off in range(0, 0xFA00, CH):
    b = rd(0xA000, off, min(CH, 0xFA00 - off))
    if b is None:
        continue
    total += len(b)
    hist.update(b)
print(f"FB total={total} distinct={len(hist)}")
print("top20:", " ".join(f"{v:02X}:{c}" for v, c in hist.most_common(20)))

# Also check video state
try:
    vs = o.call("read_video_state")
    print("video_state:", vs)
except Exception as e:
    print("vs err", e)