"""sample_window_stack.py — high-rate IP/stack sampler aimed at a demo scene window.

Polls read_cpu_state at N Hz; records IP/ES/DS/SP/DI/SI/BX/CX/AX/DX per sample.
When the sampled IP falls inside a target code band (default 1CFC:0A00-0C00,
the ScanRunsAndOutputDac/WriteDacPixels region), also reads 32 stack bytes at
SS:SP and records them raw — the CALL-pushed return addresses identify callers.

Usage: python -X utf8 sample_window_stack.py <port> <duration_s> <out.jsonl> [hz] [band_lo] [band_hi]
"""
import sys, os, time, json

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle, read_mem  # noqa: E402

port = sys.argv[1] if len(sys.argv) > 1 else "3778"
duration = int(sys.argv[2]) if len(sys.argv) > 2 else 420
outpath = sys.argv[3] if len(sys.argv) > 3 else r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\window_stack.jsonl"
hz = float(sys.argv[4]) if len(sys.argv) > 4 else 10.0
band_lo = int(sys.argv[5], 0) if len(sys.argv) > 5 else 0x0A00
band_hi = int(sys.argv[6], 0) if len(sys.argv) > 6 else 0x0C00

o = Oracle(f"http://localhost:{port}/mcp")
interval = 1.0 / hz
t0 = time.time()
n = 0
band_hits = 0
with open(outpath, "w", encoding="utf-8") as fh:
    while time.time() - t0 < duration:
        ts = time.time() - t0
        try:
            st = o.call("read_cpu_state")
        except Exception as e:
            print("cpu fail:", e)
            time.sleep(1)
            continue
        if not isinstance(st, dict):
            fh.write(json.dumps({"t": round(ts, 3), "raw": str(st)[:160]}) + "\n")
            continue
        cs = int(st.get("CS", 0)); ip = int(st.get("IP", 0))
        rec = {
            "t": round(ts, 3), "cs": cs, "ip": ip,
            "es": int(st.get("ES", 0)), "ds": int(st.get("DS", 0)),
            "ss": int(st.get("SS", 0)), "sp": int(st.get("SP", 0)),
            "di": int(st.get("DI", 0)), "si": int(st.get("SI", 0)),
            "bp": int(st.get("BP", 0)), "bx": int(st.get("BX", 0)),
            "cx": int(st.get("CX", 0)), "ax": int(st.get("AX", 0)),
            "dx": int(st.get("DX", 0)),
        }
        # stack capture when IP in band and CS is the blitter lib segment
        if cs == 0x1CFC and band_lo <= ip <= band_hi:
            band_hits += 1
            try:
                sp = rec["sp"] & 0xFFFF
                rec["stack"] = read_mem(o, rec["ss"], sp, 32).hex()
            except Exception as e:
                rec["stack_err"] = str(e)[:80]
        fh.write(json.dumps(rec) + "\n")
        n += 1
        time.sleep(max(0.0, interval - (time.time() - t0) % interval))
print(f"done: {n} samples, {band_hits} band hits -> {outpath}")