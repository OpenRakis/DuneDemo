"""Oracle ground truth: which SS far-table slots (440C..44AC) does the ORIGINAL
actually execute during a full demo loop? Reads the live far table, sets a
CPU_EXECUTION_ADDRESS breakpoint on every veneer target, samples for a bounded
window, and reports hit counts per slot.

usage: python -X utf8 probe_veneer_usage.py [port=3782] [duration_sec=240]
"""
import http.client, json, sys, time, collections

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3782
DUR = float(sys.argv[2]) if len(sys.argv) > 2 else 240.0
HDRS = {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"}
_c = http.client.HTTPConnection("localhost", PORT, timeout=120)


def post(b):
    global _c
    for attempt in range(6):
        try:
            _c.request("POST", "/mcp", json.dumps(b), HDRS)
            r = _c.getresponse()
            t = r.read().decode("utf8", "replace")
            if "data:" in t:
                t = "\n".join(l[5:].lstrip() for l in t.splitlines() if l.startswith("data:"))
            return json.loads(t) if t.strip() else None
        except (OSError, http.client.HTTPException):
            try:
                _c.close()
            except Exception:
                pass
            _c = http.client.HTTPConnection("localhost", PORT, timeout=120)
            time.sleep(0.5)
    return None


def tool(name, args=None):
    r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": name, "arguments": args or {}}})
    if r is None or "error" in (r or {}):
        return None
    return r.get("result", {}).get("structuredContent")


post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "capabilities": {},
                 "clientInfo": {"name": "probe", "version": "1"}}})
post({"jsonrpc": "2.0", "id": 0, "method": "notifications/initialized"})

cpu = tool("read_cpu_state") or {}
ss = cpu.get("SS")
mem = tool("read_memory", {"segment": ss, "offset": 0x440C, "length": 164})
data = bytes.fromhex(mem["Data"])

# slot offset -> veneer linear address
slot_lin = {}
for i in range(0, len(data), 4):
    slot = 0x440C + i
    w0 = data[i] | (data[i + 1] << 8)   # offset
    w1 = data[i + 2] | (data[i + 3] << 8)  # segment
    lin = w1 * 16 + w0
    slot_lin[slot] = lin

tool("clear_breakpoints")
for slot, lin in sorted(slot_lin.items()):
    tool("add_breakpoint", {"address": lin, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
print(f"{len(slot_lin)} breakpoints set on veneer targets")

hits = collections.Counter()
lin2slot = {v: k for k, v in slot_lin.items()}
t0 = time.time()
while time.time() - t0 < DUR:
    st = tool("pause_emulator")
    msg = (st or {}).get("Message", "") if isinstance(st, dict) else str(st)
    if msg == "Already paused":
        c = tool("read_cpu_state") or {}
        cs, ip = c.get("CS"), c.get("IP")
        lin = cs * 16 + ip
        # a BP hit parks execution AT the veneer entry (or just past it)
        slot = None
        for s, l in slot_lin.items():
            if l - 2 <= lin <= l + 6:
                slot = s
                break
        if slot is not None:
            hits[slot] += 1
            tool("resume_emulator")
        else:
            # self-inflicted pause at a random point: resume and keep polling
            tool("resume_emulator")
    else:
        time.sleep(0.2)

print(f"\n--- {DUR}s: veneer BP hits per far slot ---")
for slot, n in sorted(hits.items()):
    print(f"SS:{slot:04X}  hits={n}  veneer=0x{slot_lin[slot]:X}")
if not hits:
    print("(no veneer-slot breakpoints fired in window)")