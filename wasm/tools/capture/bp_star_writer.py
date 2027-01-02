"""Catch the starfield writer: MEMORY_WRITE BP on a known star address in A000.

The catcher (catch_space_window.py) proved the space-window framebuffer is
byte-identical across windows: star offsets are deterministic. So a
MEMORY_WRITE breakpoint on one star address must fire on the NEXT space
window (~178 s cadence). On hit we dump CPU state (the writer's CS:IP,
ES/DS, DI/SI) and the code around it.

Usage: python -X utf8 bp_star_writer.py [port] [star_offset_hex] [wait_s]
"""
import json
import sys
import time
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))  # wasm\tools
from mcp_oracle import Oracle

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3782
STAR_OFF = int(sys.argv[2], 16) if len(sys.argv) > 2 else 0x1E28  # 7720
WAIT_S = float(sys.argv[3]) if len(sys.argv) > 3 else 300.0

o = Oracle(url=f"http://localhost:{PORT}/mcp")

linear = 0xA000 * 16 + STAR_OFF
print(f"BP on star offset {STAR_OFF:#06x} -> linear {linear} (0x{linear:X})")
bp = o.call("add_breakpoint", {"address": linear, "type": "MEMORY_WRITE", "condition": None})
print("breakpoint:", json.dumps(bp)[:200])

r = o.call("resume_emulator")
print("resume:", str(r)[:80])

t0 = time.time()
hit = False
while time.time() - t0 < WAIT_S:
    time.sleep(2.0)
    try:
        st = o.call("pause_emulator")
    except Exception as e:
        print("poll error:", e)
        continue
    msg = json.dumps(st)
    if "Already paused" in msg:
        hit = True
        break
    # if paused for another reason (shouldn't be), resume
    elif "Paused" in msg:
        o.call("resume_emulator")

if not hit:
    print("TIMEOUT: no BP hit within budget")
    sys.exit(1)

print(f"*** BP HIT at t+{time.time()-t0:.1f}s ***")
cpu = o.call("read_cpu_state")
print("cpu:", json.dumps(cpu)[:600])

out = {"hit_t": time.time() - t0, "cpu": cpu}
try:
    dis = o.call("read_disassembly", {"segment": cpu.get("CS", cpu.get("Cs", 0)),
                                       "offset": cpu.get("IP", cpu.get("Ip", 0)),
                                       "instructionCount": 40})
    out["disasm"] = dis
    print("disasm:", json.dumps(dis)[:1500])
except Exception as e:
    print("disasm failed:", e)

Path(__file__).resolve().parent.joinpath("bp_star_writer.json").write_text(json.dumps(out, indent=1))
print("saved bp_star_writer.json")

# leave the emulator PAUSED at the BP for inspection, then resume
print("leaving paused; run read_memory manually or resume now")
o.call("resume_emulator")
print("resumed")