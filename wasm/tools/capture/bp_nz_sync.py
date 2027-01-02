"""Cycle-keyed BP-hit + nz-regime sync capture (SINGLE poller — no concurrent pollers!).

Robust BP detection: never self-pause. Poll read_cpu_state twice ~60 ms apart;
if Cycles is frozen the MEMORY_WRITE BP paused the emulator (real hit) -> record
full state + disasm window, then resume. Also samples framebuffer nz on the same
cycle axis.

Usage: python -X utf8 bp_nz_sync.py [port] [linear_addr] [duration_s] [nz_every_s]
"""
import binascii
import json
import sys
import time
from collections import Counter
from datetime import datetime
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
from mcp_oracle import Oracle
PORT = int(sys.argv[1], 0) if len(sys.argv) > 1 else 3782
ADDR = int(sys.argv[2], 0) if len(sys.argv) > 2 else 0xA1E28
DUR = float(sys.argv[3]) if len(sys.argv) > 3 else 900.0
NZ_EVERY = float(sys.argv[4]) if len(sys.argv) > 4 else 2.5
W = 320
FB_LEN = W * 200
o = Oracle(url=f"http://localhost:{PORT}/mcp")
try:
    o.call("clear_breakpoints")
except Exception:
    pass
bp = o.call("add_breakpoint", {"address": ADDR, "type": "MEMORY_WRITE", "condition": None})
print("bp:", json.dumps(bp)[:120], flush=True)


def as_int(v):
    if isinstance(v, str):
        return int(v, 0)
    return int(v)


def cycles_now():
    cpu = o.call("read_cpu_state")
    return as_int(cpu.get("Cycles")), cpu


def read_fb_nz():
    total = 0
    rows = Counter()

    def find(obj):
        if isinstance(obj, dict):
            for k, v in obj.items():
                if k.lower() in ("bytes", "data", "content", "memory") and isinstance(v, str):
                    return v
                g = find(v)
                if g:
                    return g
        elif isinstance(obj, list):
            for v in obj:
                g = find(v)
                if g:
                    return g
        return None

    for base in range(0, FB_LEN, 4096):
        ln = min(4096, FB_LEN - base)
        r = o.call("read_memory", {"segment": 0xA000, "offset": base, "length": ln})
        raw = find(r)
        if raw is None:
            return None
        chunk = binascii.unhexlify(raw) if all(c in "0123456789abcdefABCDEF" for c in raw) else raw.encode("latin1")
        total += sum(1 for x in chunk if x)
        for i, x in enumerate(chunk):
            if x:
                rows[(base + i) // W // 8] += 1
    return total, rows


t0 = time.time()
last_nz = -1e9
hits = []
nzlog = []
while time.time() - t0 < DUR:
    now = time.time() - t0
    try:
        c1, _ = cycles_now()
        time.sleep(0.06)
        c2, cpu = cycles_now()
    except Exception as e:
        print("poll err:", e, flush=True)
        time.sleep(0.5)
        continue
    if c1 == c2:
        # frozen => BP paused the emulator: a real MEMORY_WRITE hit at ADDR.
        rec = {
            "t": round(now, 1),
            "wall": datetime.now().strftime("%H:%M:%S.%f")[:-3],
            "cs": cpu.get("CS"), "ip": cpu.get("IP"),
            "es": cpu.get("ES"), "ds": cpu.get("DS"),
            "di": cpu.get("EDI"), "si": cpu.get("ESI"),
            "ax": cpu.get("EAX"), "bx": cpu.get("EBX"),
            "cx": cpu.get("ECX"), "dx": cpu.get("EDX"),
            "cycles": as_int(cpu.get("Cycles")),
        }
        try:
            d = o.call("read_disassembly", {"segment": rec["cs"], "offset": rec["ip"], "instructionCount": 6})
            ins = d.get("Instructions", []) if isinstance(d, dict) else []
            rec["asm"] = " | ".join(i.get("Assembly", "") for i in ins)[:200]
        except Exception:
            pass
        hits.append(rec)
        print("HIT", json.dumps(rec), flush=True)
        try:
            o.call("resume_emulator")
        except Exception as e:
            print("resume err:", e, flush=True)
        time.sleep(0.05)
        continue
    # running
    if now - last_nz >= NZ_EVERY:
        last_nz = now
        try:
            got = read_fb_nz()
            if got:
                nz, rows = got
                nzlog.append({"t": round(now, 1), "cycles": c2, "nz": nz,
                              "bands": dict(rows)})
                print("NZ", json.dumps({"t": round(now, 1), "cycles": c2, "nz": nz}), flush=True)
        except Exception as e:
            print("nz err:", e, flush=True)
    time.sleep(0.15)

out_dir = Path(__file__).resolve().parent
out_dir.joinpath("bp_nz_sync_hits.json").write_text(json.dumps(hits, indent=1))
out_dir.joinpath("bp_nz_sync_nz.json").write_text(json.dumps(nzlog, indent=1))
c = Counter((as_int(h["cs"]) if h["cs"] is not None else 0,
             as_int(h["ip"]) if h["ip"] is not None else 0) for h in hits)
print(f"done: {len(hits)} hits, {len(nzlog)} nz samples")
print("distinct (cs,ip):", {f"{cs:04X}:{ip:04X}": n for (cs, ip), n in c.most_common(20)})