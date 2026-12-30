"""Screenshot the live oracle (original DUNEDEM) several times to see ground-truth scenes."""
import sys, base64, time, os
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()
outdir = r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\oracle-now"
os.makedirs(outdir, exist_ok=True)

# canary
try:
    print("video_state:", o.call("read_video_state"))
except Exception as e:
    print("canary err:", e)

def extract(r):
    """Return PNG bytes from a screenshot response, whatever shape it is."""
    if isinstance(r, dict):
        for k in ("data", "base64", "Data", "image", "Image", "png", "Png"):
            v = r.get(k)
            if isinstance(v, str) and len(v) > 64:
                try:
                    return base64.b64decode(v)
                except Exception:
                    pass
        for k in ("FilePath", "Path", "file", "File"):
            v = r.get(k)
            if isinstance(v, str) and os.path.exists(v):
                with open(v, "rb") as f:
                    return f.read()
    if isinstance(r, (bytes, bytearray)):
        return bytes(r)
    return None

first = True
for i in range(8):
    try:
        r = o.call("screenshot", {})
    except Exception as e:
        print(i, "shot err:", e)
        time.sleep(2)
        continue
    if first:
        print("resp type:", type(r).__name__,
              "keys:" , (list(r.keys()) if isinstance(r, dict) else str(r)[:200]))
        first = False
    data = extract(r)
    if data:
        p = os.path.join(outdir, f"o{i:02d}.png")
        with open(p, "wb") as f:
            f.write(data)
        print(i, "saved", len(data), "->", p)
    else:
        print(i, "no image; resp:", str(r)[:300])
    time.sleep(2)