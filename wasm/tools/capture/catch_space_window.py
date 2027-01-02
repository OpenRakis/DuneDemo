"""catch_space_window.py — poll oracle nz every second; when the space window
(nz target, default 2906) is seen, dump the full A000 frame region + MCP screenshot.

Usage: python -X utf8 catch_space_window.py [port] [target_nz] [max_wait_s] [outprefix]
"""
import sys, time, os, json
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mcp_oracle import Oracle, read_mem

port = int(sys.argv[1]) if len(sys.argv) > 1 else 3782
target_nz = int(sys.argv[2], 0) if len(sys.argv) > 2 else 2906
max_wait = int(sys.argv[3]) if len(sys.argv) > 3 else 600
prefix = sys.argv[4] if len(sys.argv) > 4 else "space"
tol = int(sys.argv[5]) if len(sys.argv) > 5 else 64

outdir = r"C:\Users\noalm\source\repos\DuneDemo\logs\captures"
o = Oracle(url=f"http://127.0.0.1:{port}/mcp")

def frame_nz():
    nz = 0
    for off in range(0, 0xFA00, 4096):
        d = read_mem(o, 0xA000, off, 4096)
        nz += sum(1 for b in d if b)
    return nz

t0 = time.time()
last_nz = None
hits = 0
while time.time() - t0 < max_wait:
    try:
        nz = frame_nz()
    except Exception as e:
        print("read err:", e); time.sleep(2); continue
    el = time.time() - t0
    if nz != last_nz:
        print(f"t={el:6.1f} nz={nz}", flush=True)
        last_nz = nz
    if abs(nz - target_nz) <= tol:
        hits += 1
        print(f"t={el:6.1f} *** SPACE WINDOW (nz={nz}) — dumping ***", flush=True)
        # dump full frame region
        fb = bytearray()
        for off in range(0, 0xFA00, 4096):
            fb += read_mem(o, 0xA000, off, 4096)
        open(os.path.join(outdir, f"{prefix}_fb_{hits}.bin"), "wb").write(bytes(fb))
        # nz map: list of (offset, value)
        addrs = [(i, b) for i, b in enumerate(fb) if b]
        with open(os.path.join(outdir, f"{prefix}_nzaddrs_{hits}.json"), "w") as f:
            json.dump(addrs, f)
        # screenshot
        try:
            r = o.call("screenshot")
            sc = r if isinstance(r, dict) else {}
            fp = sc.get("FilePath")
            print("  screenshot FilePath:", fp, flush=True)
            if fp and os.path.exists(fp):
                import shutil
                shutil.copy(fp, os.path.join(outdir, f"{prefix}_shot_{hits}.png"))
        except Exception as e:
            print("  screenshot failed:", e, flush=True)
        if hits >= 2:
            break
        time.sleep(6)  # let window pass, wait for next
    time.sleep(1)
print("done, hits:", hits)