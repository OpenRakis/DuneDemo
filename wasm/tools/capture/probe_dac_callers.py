"""Phase A probe: who calls WriteDacPixels (1CFC:0AE8) / ScanRunsAndOutputDac
(1CFC:0A98) / LFSR fill (1CFC:39AE) during the demo loop, and with what
register + stack-return-address state?

Samples the first N hits per site (cap keeps emulated time from crawling),
writes one JSON object per hit to a JSONL file, then clears the breakpoints so
the demo runs free for the remainder of the window.

usage: python -X utf8 probe_dac_callers.py [port=3782] [duration_sec=240]
       [out=jsonl path] [cap_per_site=120]
"""
import http.client, json, sys, time, collections

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3782
DUR = float(sys.argv[2]) if len(sys.argv) > 2 else 240.0
OUT = sys.argv[3] if len(sys.argv) > 3 else r"logs\captures\dac_callers.jsonl"
CAP = int(sys.argv[4]) if len(sys.argv) > 4 else 120

HDRS = {"Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"}

_c = None
def post(body, retries=6):
    global _c
    for attempt in range(retries):
        try:
            if _c is None:
                _c = http.client.HTTPConnection("localhost", PORT, timeout=120)
            _c.request("POST", "/mcp", json.dumps(body), HDRS)
            r = _c.getresponse()
            text = r.read().decode("utf-8", "replace")
            if "data:" in text:
                text = "\n".join(l[5:].lstrip() for l in text.splitlines()
                                 if l.startswith("data:"))
            return json.loads(text) if text.strip() else None
        except (OSError, http.client.HTTPException) as e:
            sys.stderr.write(f"conn err ({e}), retry {attempt}\n")
            try:
                _c.close()
            except Exception:
                pass
            _c = None
            time.sleep(0.5 * (attempt + 1))
    return None

def tool(name, args=None):
    r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": name, "arguments": args or {}}})
    if r is None:
        return None
    if "error" in r:
        return {"ERROR": r["error"]}
    return r.get("result", {}).get("structuredContent")

post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "capabilities": {},
                 "clientInfo": {"name": "probe-dac", "version": "1"}}})
post({"jsonrpc": "2.0", "id": 0, "method": "notifications/initialized"})

SITES = {
    0x1CFC * 16 + 0x0AE8: "1CFC:0AE8 WriteDacPixels",
    0x1CFC * 16 + 0x0A98: "1CFC:0A98 ScanRunsAndOutputDac",
    0x1CFC * 16 + 0x39AE: "1CFC:39AE LfsrFill",
}
print("clear:", json.dumps(tool("clear_breakpoints"))[:120])
bp_ids = {}
for lin, label in SITES.items():
    r = tool("add_breakpoint", {"address": lin, "type": "CPU_EXECUTION_ADDRESS",
                                "condition": None})
    if isinstance(r, dict):
        bp_ids[label] = r.get("Id")
    print(f"bp {label} -> {json.dumps(r)[:120]}")

hits = collections.Counter()
cleared = set()
t0 = time.time()
out = open(OUT, "a", encoding="utf8")
while time.time() - t0 < DUR:
    st = tool("pause_emulator")
    msg = (st or {}).get("Message", "") if isinstance(st, dict) else str(st)
    if msg == "Already paused":
        c = tool("read_cpu_state") or {}
        cs, ip = c.get("CS"), c.get("IP")
        lin = (cs or 0) * 16 + (ip or 0)
        label = SITES.get(lin, f"other CS={cs} IP={ip}")
        hits[label] += 1
        if hits[label] <= CAP and label in SITES:
            # Return address: read stack at SS:SP (16 bytes = 8 words).
            ss, sp = c.get("SS"), c.get("SP", 0)
            stack = None
            try:
                mem = tool("read_memory", {"segment": ss, "offset": sp & 0xFFF0,
                                           "length": 32})
                stack = mem.get("Data") if mem else None
            except Exception:
                pass
            rec = {"t": round(time.time() - t0, 2), "site": label,
                   "cs": cs, "ip": ip,
                   "ax": c.get("AX"), "bx": c.get("BX"), "cx": c.get("CX"),
                   "dx": c.get("DX"), "si": c.get("SI"), "di": c.get("DI"),
                   "ds": c.get("DS"), "es": c.get("ES"), "ss": ss, "sp": sp,
                   "bp": c.get("BP"),
                   "stack32": stack}
            out.write(json.dumps(rec) + "\n")
            out.flush()
        elif hits[label] == CAP + 1 and label in SITES and label not in cleared:
            # Cap reached for this site: drop its breakpoint so the demo speeds up.
            bid = bp_ids.get(label)
            if bid:
                print(f"cap reached for {label}; removing bp id {bid}")
                tool("remove_breakpoint", {"id": str(bid)})
                cleared.add(label)
        tool("resume_emulator")
    else:
        time.sleep(0.05)
out.close()
tool("clear_breakpoints")
print("elapsed %.0fs" % (time.time() - t0))
for k, v in hits.most_common():
    print(f"{v:6d}  {k}")
print("wrote", OUT)