"""Poll the oracle's CPU state at ~10 Hz, recording (t, CS:IP, ES, DS, DI, SP)
plus an FB-nonzero sample every N seconds, to a JSONL file.

Covers startup + full loops; used to build the live execution map (which code
runs when) without breakpoints.usage:
  python sample_ip_poll.py <port> <duration_sec> <out.jsonl> [poll_hz] [fb_every_sec]
"""
import sys, os, time, json

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle  # noqa: E402

port = sys.argv[1] if len(sys.argv) > 1 else "3782"
duration = int(sys.argv[2]) if len(sys.argv) > 2 else 420
outpath = sys.argv[3] if len(sys.argv) > 3 else r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\ip_poll.jsonl"
hz = float(sys.argv[4]) if len(sys.argv) > 4 else 10.0
fb_every = int(sys.argv[5]) if len(sys.argv) > 5 else 2

o = Oracle(f"http://localhost:{port}/mcp")
interval = 1.0 / hz
t0 = time.time()
last_fb = -1e9
n = 0
with open(outpath, "w", encoding="utf-8") as fh:
    while time.time() - t0 < duration:
        ts = time.time() - t0
        try:
            st = o.call("read_cpu_state")
        except Exception as e:
            print("cpu fail:", e)
            time.sleep(1)
            continue
        if isinstance(st, dict):
            rec = {
                "t": round(ts, 3),
                "cs": int(st.get("CS", 0)), "ip": int(st.get("IP", 0)),
                "es": int(st.get("ES", 0)), "ds": int(st.get("DS", 0)),
                "di": int(st.get("DI", 0)), "si": int(st.get("SI", 0)),
                "sp": int(st.get("SP", 0)), "ss": int(st.get("SS", 0)),
                "cx": int(st.get("CX", 0)), "ax": int(st.get("AX", 0)),
            }
        else:
            rec = {"t": round(ts, 3), "raw": str(st)[:120]}
        fh.write(json.dumps(rec) + "\n")
        n += 1
        # FB nz sample every fb_every sec (paused read -> resume handled by MCP)
        if ts - last_fb >= fb_every:
            last_fb = ts
            try:
                nz = 0
                for chunk in range(16):
                    r = o.call("read_memory", {"segment": 0xA000, "offset": chunk * 4096, "length": 4096})
                    data = None
                    if isinstance(r, dict):
                        for k in ("Data", "data", "bytes", "hex", "content"):
                            if k in r:
                                data = r[k]
                                break
                    if isinstance(data, str):
                        try:
                            data = bytes.fromhex(data)
                        except ValueError:
                            data = None
                    if isinstance(data, (bytes, bytearray)):
                        nz += sum(1 for b in data if b)
                fh.write(json.dumps({"t": round(ts, 3), "fb_nz": nz}) + "\n")
            except Exception as e:
                fh.write(json.dumps({"t": round(ts, 3), "fb_err": str(e)[:80]}) + "\n")
        time.sleep(max(0.0, interval - (time.time() - t0 - n * interval) / max(n, 1)))
print("samples:", n, "->", outpath)