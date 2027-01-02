"""catch_fb_writer.py — MEMORY_WRITE BP on one FB offset; catch the writer(s).

Sets a write breakpoint on A000:<off> (linear = 0xA000*16+off), resumes, and each
time it fires records CS:IP + ES + DS + DI + the bytes at the BP, then disasms a
window around the writer. Runs for a bounded time / hit count so the demo keeps
looping. This identifies which routine writes the space-scene star FB indices and
what ES it stages (0xA000 FB-direct vs 0x30D4 heap).

Usage: python -X utf8 catch_fb_writer.py [port] [fb_off_hex] [max_hits] [max_wait_s]
"""
import sys, os, time, json, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from mcp_oracle import Oracle

port = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
fb_off = int(sys.argv[2], 16) if len(sys.argv) > 2 else 0x1e28
max_hits = int(sys.argv[3]) if len(sys.argv) > 3 else 6
max_wait = int(sys.argv[4]) if len(sys.argv) > 4 else 360

linear = 0xA000 * 16 + fb_off
o = Oracle(url=f"http://127.0.0.1:{port}/mcp")

bp = o.call("add_breakpoint", {"address": linear, "type": "MEMORY_WRITE", "condition": None})
bp_id = bp.get("Id") if isinstance(bp, dict) else bp
print("BP id:", bp_id, "linear:", linear, hex(linear), flush=True)

writers = collections.Counter()
samples = {}
o.call("resume_emulator")
t0 = time.time()
hits = 0
while time.time() - t0 < max_wait and hits < max_hits:
    st = o.call("pause_emulator")
    # pause_emulator returns Already paused (BP fired or already paused) / Paused (we paused)
    msg = st.get("Message", "") if isinstance(st, dict) else str(st)
    if isinstance(st, dict) and st.get("Success") and msg.lower().startswith("already"):
        # BP fired: read state
        cpu = o.call("read_cpu_state")
        cs = cpu.get("CS"); ip = cpu.get("IP"); es = cpu.get("ES"); ds = cpu.get("DS")
        di = cpu.get("DI"); si = cpu.get("SI"); ax = cpu.get("AX")
        def hx(v):
            try: return hex(int(v, 16)) if isinstance(v, str) and v.lower().startswith("0x") else hex(int(v))
            except: return str(v)
        key = (hx(cs), hx(ip), hx(es))
        writers[key] += 1
        if key not in samples:
            samples[key] = (hx(cs), hx(ip), hx(es), hx(ds), hx(di), hx(si), hx(ax))
            print(f"HIT#{hits}: CS={hx(cs)} IP={hx(ip)} ES={hx(es)} DS={hx(ds)} DI={hx(di)} SI={hx(si)} AX={hx(ax)}", flush=True)
        hits += 1
        # leave it paused briefly, then resume to catch the next write
        o.call("resume_emulator")
    else:
        # running; nudge
        o.call("resume_emulator")
    time.sleep(0.4)

print("writers (CS,IP,ES) -> count:", flush=True)
for k, v in writers.most_common():
    print("  ", k, "->", v, flush=True)
# remove BP
try:
    o.call("remove_breakpoint", {"id": bp_id})
except Exception as e:
    print("remove err:", e, flush=True)
o.call("resume_emulator")
print("done", flush=True)