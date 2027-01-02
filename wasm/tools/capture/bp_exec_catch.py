"""Record N CPU_EXECUTION hits at an address with CPU state + memory context.

Usage: python -X utf8 bp_exec_catch.py [port] [linear_addr] [wait_s] [maxhits]
"""
import json
import sys
import time
from datetime import datetime
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
from mcp_oracle import Oracle

PORT = int(sys.argv[1], 0) if len(sys.argv) > 1 else 3778
ADDR = int(sys.argv[2], 0) if len(sys.argv) > 2 else 0x20AC0  # 1CFC:0B00
WAIT_S = float(sys.argv[3]) if len(sys.argv) > 3 else 240.0
MAXHITS = int(sys.argv[4]) if len(sys.argv) > 4 else 12
OUT = Path(__file__).resolve().parent / ("_bpcatch_%X.jsonl" % ADDR)

o = Oracle(url=f"http://localhost:{PORT}/mcp")
try:
    o.call("clear_breakpoints")
except Exception:
    pass
bp = o.call("add_breakpoint", {"address": ADDR, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
print("bp:", json.dumps(bp)[:120], flush=True)
o.call("resume_emulator")

t0 = time.time()
hits = []
with open(OUT, "w", encoding="utf-8") as f:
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
                "cs": cpu.get("CS"), "ip": cpu.get("IP"),
                "es": cpu.get("ES"), "ds": cpu.get("DS"), "ss": cpu.get("SS"),
                "ax": cpu.get("EAX"), "bx": cpu.get("EBX"), "cx": cpu.get("ECX"),
                "dx": cpu.get("EDX"), "si": cpu.get("ESI"), "di": cpu.get("EDI"),
                "bp": cpu.get("EBP"), "sp": cpu.get("ESP"),
                "cycles": cpu.get("Cycles"),
            }
            hits.append(rec)
            f.write(json.dumps(rec) + "\n")
            f.flush()
            print(json.dumps(rec), flush=True)
            o.call("resume_emulator")
print("total hits:", len(hits), "->", OUT)