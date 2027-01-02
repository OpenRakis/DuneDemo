"""CPU_EXECUTION breakpoint stack-trace catcher.

Precise-pause alternative to the racy MEMORY_WRITE BP: pauses exactly AT the
breakpointed instruction, then dumps SS:SP stack words to reconstruct the call
chain that reached it. Use to identify real writers/callers during a scene window.

Args: port seg_hex ip_hex wait_s [maxhits]
Output: bp_stacktrace.jsonl (one JSON per hit, appended live)
"""
import json
import sys
import time
from datetime import datetime
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
from mcp_oracle import Oracle

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3782
SEG = int(sys.argv[2], 16) if len(sys.argv) > 2 else 0x1CFC
IP = int(sys.argv[3], 16) if len(sys.argv) > 3 else 0xB12
WAIT_S = float(sys.argv[4]) if len(sys.argv) > 4 else 300.0
MAXHITS = int(sys.argv[5]) if len(sys.argv) > 5 else 40

linear = SEG * 16 + IP
o = Oracle(url=f"http://localhost:{PORT}/mcp")
try:
    o.call("clear_breakpoints")
except Exception:
    pass
bp = o.call("add_breakpoint", {"address": linear, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
print("bp:", json.dumps(bp)[:160], flush=True)
o.call("resume_emulator")

out = Path(__file__).resolve().parent / "bp_stacktrace.jsonl"
if out.exists():
    out.unlink()
t0 = time.time()
hits = 0
last_ip = None
while time.time() - t0 < WAIT_S and hits < MAXHITS:
    time.sleep(0.4)
    try:
        st = o.call("pause_emulator")
    except Exception as e:
        print("poll err:", e, flush=True)
        continue
    if "Already paused" not in json.dumps(st):
        continue
    cpu = o.call("read_cpu_state")
    ss = cpu.get("SS", 0)
    sp = cpu.get("SP", cpu.get("ESP", 0)) & 0xFFFF
    wall = datetime.now().strftime("%H:%M:%S.%f")[:-3]
    rec = {
        "t": round(time.time() - t0, 1), "wall": wall,
        "cs": cpu.get("CS"), "ip": cpu.get("IP"),
        "es": cpu.get("ES"), "ds": cpu.get("DS"), "ss": ss, "sp": sp,
        "di": cpu.get("EDI"), "si": cpu.get("ESI"),
        "ax": cpu.get("EAX"), "bx": cpu.get("EBX"), "cx": cpu.get("ECX"),
        "dx": cpu.get("EDX"), "bp": cpu.get("EBP"),
        "cycles": cpu.get("Cycles"),
    }
    # dump 64 stack words from SS:SP
    try:
        stk = o.call("read_memory", {"segment": ss, "offset": sp, "length": 128})
        data = stk.get("Data") or stk.get("data")
        if isinstance(data, str):
            b = bytes.fromhex(data)
        elif data:
            b = bytes(data)
        else:
            b = b""
        words = [int.from_bytes(b[i:i+2], "little") for i in range(0, len(b) - 1, 2)]
        rec["stack"] = [f"{w:04X}" for w in words]
    except Exception as e:
        rec["stack"] = f"err {e}"
    hits += 1
    with out.open("a", encoding="utf-8") as f:
        f.write(json.dumps(rec) + "\n")
    print(json.dumps(rec)[:400], flush=True)
    o.call("resume_emulator")

print(f"done: {hits} hits -> {out}")