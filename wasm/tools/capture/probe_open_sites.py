"""BP the target's two file-open sites (8744 graceful / BB5B retry-loop) on the
live oracle and capture which filenames the TARGET actually opens, for a bounded
window. Decisive test for the frm1.sqz freeze: does the target ever open it?

Usage: python -X utf8 wasm\tools\capture\probe_open_sites.py [seconds] [port]
"""
import sys, time, json, collections
sys.path.insert(0, r"wasm\tools\capture")
from mcpcli import Oracle  # type: ignore

DUR = float(sys.argv[1]) if len(sys.argv) > 1 else 120.0
PORT = sys.argv[2] if len(sys.argv) > 2 else "3778"

o = Oracle(url=f"http://localhost:{PORT}/mcp")
o.handshake()

SEG = 0x017E
BASE = SEG * 16
SITES = {
    8744: BASE + 0x8744,   # graceful open (filename in DI)
    "BB5B": BASE + 0xBB5B, # infinite retry open loop (filename in DX)
}
lin = {v: k for k, v in SITES.items()}

for k, addr in SITES.items():
    r = o.call("add_breakpoint", {"address": addr, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
    print("BP site", k, "->", json.dumps(r)[:120])

def read_asciiz(seg, off, maxlen=32):
    r = o.call("read_memory", {"segment": seg, "offset": off, "length": maxlen})
    data = None
    if isinstance(r, dict):
        for k2 in ("Data", "data", "bytes", "hex", "content"):
            if k2 in r:
                v = r[k2]
                if isinstance(v, str):
                    try:
                        data = bytes.fromhex(v); break
                    except ValueError:
                        import base64; data = base64.b64decode(v); break
                else:
                    data = bytes(v); break
    if data is None:
        return "<unreadable>"
    end = data.find(b"\x00")
    if end >= 0:
        data = data[:end]
    try:
        return data.decode("latin-1")
    except Exception:
        return repr(data)

counts = collections.Counter()
frm1_hits = 0
t0 = time.time()
last_report = t0
while time.time() - t0 < DUR:
    st = o.call("pause_emulator")
    # pause_emulator returns "Already paused" if paused (BP hit), "Paused"/"Resumed" otherwise.
    # If a BP is hit the emulator is paused; detect via read of IP.
    cs = o.call("read_cpu_state")
    ip = cs.get("IP")
    ds = cs.get("DS")
    # read_cpu_state auto-pauses; if it returns and IP matches a site, we're at a BP.
    if ip in (BASE + 0x8744, BASE + 0xBB5B):
        # determine filename pointer register
        if ip == BASE + 0x8744:
            ptr = cs.get("EDI") if cs.get("EDI") is not None else cs.get("DI")
            regname = "DI"
        else:
            ptr = cs.get("EDX") if cs.get("EDX") is not None else cs.get("DX")
            regname = "DX"
        fn = read_asciiz(ds, ptr) if ptr is not None else "<no ptr>"
        counts[(ip == BASE + 0x8744 and "8744" or "BB5B", fn)] += 1
        if "frm1" in fn.lower() or "frm2" in fn.lower() or "frm3" in fn.lower():
            frm1_hits += 1
        o.call("resume_emulator")
    else:
        time.sleep(0.05)
    if time.time() - last_report > 15:
        print("... elapsed %.0fs, distinct opens=%d, frm_hits=%d" % (time.time()-t0, len(counts), frm1_hits))
        last_report = time.time()

o.call("clear_breakpoints")
print("=== distinct (site, filename) counts ===")
for (site, fn), c in sorted(counts.items(), key=lambda x: -x[1]):
    print("%6d  %-6s  %s" % (c, site, fn))
print("frm*.sqz hits:", frm1_hits)