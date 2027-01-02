"""Record N MEMORY_WRITE BP hits with wall-clock timestamps + CPU state.

Used to correlate writer IPs with the space-window cadence (~178 s).
Usage: python -X utf8 bp_multicatch.py [port] [linear_addr] [wait_s] [maxhits]
"""
import json
import sys
import time
from datetime import datetime
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
from mcp_oracle import Oracle

PORT = int(sys.argv[1], 0) if len(sys.argv) > 1 else 3782
ADDR = int(sys.argv[2], 0) if len(sys.argv) > 2 else 0xA1E28
WAIT_S = float(sys.argv[3]) if len(sys.argv) > 3 else 240.0
MAXHITS = int(sys.argv[4]) if len(sys.argv) > 4 else 12

o = Oracle(url=f"http://localhost:{PORT}/mcp")
try:
    o.call("clear_breakpoints")
except Exception:
    pass
bp = o.call("add_breakpoint", {"address": ADDR, "type": "MEMORY_WRITE", "condition": None})
print("bp:", json.dumps(bp)[:120], flush=True)
o.call("resume_emulator")

t0 = time.time()
hits = []
while time.time() - t0 < WAIT_S and len(hits) < MAXHITS:
    time.sleep(0.5)
    try:
        st = o.call("pause_emulator")
    except Exception as e:
        print("poll err:", e, flush=True)
        continue
    if "Already paused" in json.dumps(st):
        cpu = o.call("read_cpu_state")
        wall = datetime.now().strftime("%H:%M:%S.%f")[:-3]
        rec = {
            "t": round(time.time() - t0, 1), "wall": wall,
            "cs": cpu.get("CS"), "ip": cpu.get("IP"), "es": cpu.get("ES"),
            "ds": cpu.get("DS"), "di": cpu.get("EDI"), "si": cpu.get("ESI"),
            "ax": cpu.get("EAX"), "bx": cpu.get("EBX"), "cx": cpu.get("ECX"),
            "dx": cpu.get("EDX"), "cycles": cpu.get("Cycles"),
        }
        try:
            d = o.call("read_disassembly", {"segment": cpu.get("CS"), "offset": cpu.get("IP"), "instructionCount": 6})
            ins = d.get("Instructions", []) if isinstance(d, dict) else []
            rec["bytes"] = " ".join(i.get("Bytes", "") for i in ins)
            rec["asm"] = " | ".join(i.get("Assembly", "") for i in ins)
        except Exception:
            pass
        hits.append(rec)
        print(json.dumps(rec), flush=True)
        o.call("resume_emulator")
    else:
        # pause_emulator paused a RUNNING emulator -> that was our own pause, not a BP hit
        o.call("resume_emulator")

Path(__file__).resolve().parent.joinpath("bp_multicatch.json").write_text(json.dumps(hits, indent=1))
print(f"done: {len(hits)} hits")
# distinct ips
import collections
c = collections.Counter((h["cs"], h["ip"]) for h in hits)
print("distinct (cs,ip):", {f"{cs:04X}:{ip:04X}": n for (cs, ip), n in c.items()})