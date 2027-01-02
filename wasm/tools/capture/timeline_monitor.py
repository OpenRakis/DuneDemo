"""Timeline monitor: sample the live oracle's scene phases over a wall-clock
window and record A000 nonzero-byte counts + screenshots so the real phase
timeline (with --Cycles 3000 pacing) can be established empirically.

usage: python -X utf8 timeline_monitor.py [port=3782] [duration_sec=700]
       [interval_sec=4] [outprefix=logs\captures\tl]
Writes <outprefix>.jsonl (t, nz, cs, ip, es, ds, paused) and screenshots
<outprefix>_tNNNN.png when the nz regime changes or every 10th sample.
"""
import sys, time, json, os, shutil, glob
sys.path.insert(0, os.path.join(os.path.dirname(__file__), "..", "..", "tools"))
from mcp_oracle import Oracle, cpu_state, read_mem

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3782
DUR = float(sys.argv[2]) if len(sys.argv) > 2 else 700.0
INT = float(sys.argv[3]) if len(sys.argv) > 3 else 4.0
PREFIX = sys.argv[4] if len(sys.argv) > 4 else r"logs\captures\tl"

o = Oracle(url=f"http://localhost:{PORT}/mcp")
t0 = time.time()
out = open(PREFIX + ".jsonl", "a", encoding="utf8")
last_nz = None
shot_i = 0

def shot(tag):
    global shot_i
    shot_i += 1
    sc = o.call("screenshot")
    fp = sc.get("FilePath")
    if fp and os.path.exists(fp):
        dst = f"{PREFIX}_t{shot_i:04d}_{tag}.png"
        shutil.copy(fp, dst)
        return dst
    return None

while time.time() - t0 < DUR:
    ts = time.time() - t0
    try:
        st = cpu_state(o)
        nz = 0
        for off in range(0, 0x10000, 4096):
            b = read_mem(o, 0xA000, off, 4096)
            nz += sum(1 for x in b if x)
        rec = {"t": round(ts, 2), "nz": nz,
               "cs": st.get("CS"), "ip": st.get("IP"),
               "es": st.get("ES"), "ds": st.get("DS"),
               "cycles": st.get("Cycles")}
        out.write(json.dumps(rec) + "\n")
        out.flush()
        regime = (nz == 0, 0 < nz < 800, 800 <= nz < 2000, nz >= 2000)
        if regime != last_nz:
            tag = "R" + "".join("1" if r else "0" for r in regime)
            print(f"t={ts:7.1f} nz={nz:6d} regime change -> {tag}")
            shot(tag)
            last_nz = regime
        elif shot_i % 10 == 0:
            shot("p")
    except Exception as e:
        print(f"t={ts:7.1f} ERR {e}")
        time.sleep(2)
    time.sleep(max(0.0, INT - (time.time() - t0) % INT))
out.close()
print("done; samples in", PREFIX + ".jsonl")