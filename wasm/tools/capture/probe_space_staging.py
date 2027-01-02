"""Space-scene ES-staging ground truth.

Waits for the oracle's space window (fb nz==2906 band), then:
  1. reads the ES staging slots DS:5FEC/5FEE/5FF0 (and the 5FE0-5FFF block)
  2. sets CPU_EXECUTION breakpoints on the candidate star producers
     (1CFC:39AE LFSR fill, 1CFC:0B00 WriteDacPixels, 1CFC:0BD0 PlotPixel)
     and records ES/DS + stack-top return addresses at each hit
  3. profiles the A000 framebuffer rows (nz per row) during the window

usage: python -X utf8 probe_space_staging.py [port=3778] [max_wait=420] [collect=12]
"""
import http.client, json, sys, time, collections

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
MAX_WAIT = float(sys.argv[2]) if len(sys.argv) > 2 else 420.0
COLLECT = float(sys.argv[3]) if len(sys.argv) > 3 else 12.0

_c = http.client.HTTPConnection("localhost", PORT, timeout=120)
HDRS = {"Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"}


def post(body):
    global _c
    for attempt in range(6):
        try:
            _c.request("POST", "/mcp", json.dumps(body), HDRS)
            r = _c.getresponse()
            text = r.read().decode("utf-8", "replace")
            if "data:" in text:
                text = "\n".join(l[5:].lstrip() for l in text.splitlines()
                                 if l.startswith("data:"))
            return json.loads(text) if text.strip() else None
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
    if r is None:
        return None
    if "error" in r:
        return {"ERROR": r["error"]}
    return r.get("result", {}).get("structuredContent")


post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "probe", "version": "1"}}})
post({"jsonrpc": "2.0", "id": 0, "method": "notifications/initialized"})


def fb_nz():
    nz = 0
    for chunk in range(16):
        r = tool("read_memory", {"segment": 0xA000, "offset": chunk * 4096, "length": 4096})
        data = r.get("Data") if isinstance(r, dict) else None
        if isinstance(data, str):
            try:
                nz += sum(1 for b in bytes.fromhex(data) if b)
            except ValueError:
                pass
    return nz


print("waiting for space window (nz in 2500..3500)...", flush=True)
t0 = time.time()
found = False
while time.time() - t0 < MAX_WAIT:
    nz = fb_nz()
    if 2500 <= nz <= 3500:
        found = True
        print(f"SPACE WINDOW at t={time.time()-t0:.1f} nz={nz}", flush=True)
        break
    time.sleep(1.0)

if not found:
    print("no space window observed within max_wait", flush=True)
    sys.exit(1)

# --- 1. ES staging slots ---
r = tool("read_memory", {"segment": 0x017E, "offset": 0x5FE0, "length": 0x20})
data = bytes.fromhex(r["Data"]) if r and isinstance(r.get("Data"), str) else b""
slots = {0x5FEC: data[0xC] | (data[0xD] << 8) if len(data) > 0xD else None,
         0x5FEE: data[0xE] | (data[0xF] << 8) if len(data) > 0xF else None,
         0x5FF0: data[0x10] | (data[0x11] << 8) if len(data) > 0x11 else None}
print("ES staging slots during space:", {hex(k): (hex(v) if v is not None else None) for k, v in slots.items()}, flush=True)

# --- 2. row profile ---
rows = []
for chunk in range(16):
    r = tool("read_memory", {"segment": 0xA000, "offset": chunk * 4096, "length": 4096})
    data = bytes.fromhex(r["Data"]) if r and isinstance(r.get("Data"), str) else b""
    for y in range(chunk * 4096 // 320, min((chunk + 1) * 4096 // 320, 200)):
        row = data[y * 320:(y + 1) * 320]
        rows.append(sum(1 for b in row if b))
nz_rows = [(y, n) for y, n in enumerate(rows) if n]
print(f"fb rows with nz>0: {len(nz_rows)}  total={sum(n for _, n in nz_rows)}", flush=True)
print("row profile (y:nz) first 40:", nz_rows[:40], flush=True)
print("row profile (y:nz) last 20:", nz_rows[-20:], flush=True)

# --- 3. BP probe on candidate producers ---
SITES = {
    0x1CFC * 16 + 0x39AE: "1CFC:39AE LfsrFill",
    0x1CFC * 16 + 0x0B00: "1CFC:0B00 WriteDacPixels",
    0x1CFC * 16 + 0x0BD0: "1CFC:0BD0 PlotPixel",
}
print("clear:", json.dumps(tool("clear_breakpoints"))[:80], flush=True)
for lin in SITES:
    r = tool("add_breakpoint", {"address": lin, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
    print(f"bp {SITES[lin]} lin=0x{lin:X} ->", json.dumps(r)[:120], flush=True)

hits = collections.Counter()
es_tuples = collections.Counter()
caller_stack = collections.Counter()
t1 = time.time()
while time.time() - t1 < COLLECT:
    st = tool("pause_emulator")
    msg = st.get("Message", "") if isinstance(st, dict) else str(st)
    if msg == "Already paused":
        c = tool("read_cpu_state") or {}
        cs, ip = c.get("CS"), c.get("IP")
        lin = cs * 16 + ip
        site = next((lbl for a, lbl in SITES.items() if a == lin), f"other {cs:04X}:{ip:04X}")
        hits[site] += 1
        es_tuples[(site, c.get("DS"), c.get("ES"))] += 1
        if site == "1CFC:39AE LfsrFill":
            try:
                sp = c.get("SP")
                stk = tool("read_stack", {"segment": c.get("SS"), "offset": sp, "count": 4})
                vals = stk.get("Values") if isinstance(stk, dict) else None
                if isinstance(vals, list) and vals:
                    caller_stack[tuple(v if isinstance(v, int) else 0 for v in vals[:3])] += 1
            except Exception:
                pass
        tool("resume_emulator")
    else:
        time.sleep(0.2)

print(f"\n--- {COLLECT}s BP collection ---", flush=True)
for k, v in hits.most_common():
    print(f"{v:8d}  {k}", flush=True)
print("\n--- (site, DS, ES) tuples ---", flush=True)
for (site, ds, es), n in es_tuples.most_common(20):
    print(f"{n:8d}  {site}  DS={ds} ES={es}", flush=True)
print("\n--- 39AE stack tops (SS:SP words) ---", flush=True)
for vals, n in caller_stack.most_common(10):
    print(f"{n:8d}  {[hex(v) for v in vals]}", flush=True)
print("clear:", json.dumps(tool("clear_breakpoints"))[:80], flush=True)