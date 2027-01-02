"""Find who writes the space-scene star pixels into A000, and the DAC port writers.

Waits for the oracle's space window (fb nz in 2500..3500), then:
  1. reads the FULL A000 framebuffer (16x4096, concatenated) -> per-row nz profile
  2. sets a MEMORY_WRITE breakpoint on a star pixel address (linear A000*16+y*320+x)
  3. sets an IO_WRITE breakpoint on port 0x3C8 (DAC write index)
  4. polls pause_emulator with CORRECT semantics:
       "Already paused"  => a breakpoint fired (emulator was paused before our call)
       other              => our own pause; resume immediately, not counted
  and records writer CS:IP + ES/DS distributions, capped at CAP events.

usage: python -X utf8 probe_space_writers.py [port=3778] [max_wait=420] [collect=20] [cap=400]
"""
import http.client, json, sys, time, collections

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
MAX_WAIT = float(sys.argv[2]) if len(sys.argv) > 2 else 420.0
COLLECT = float(sys.argv[3]) if len(sys.argv) > 3 else 20.0
CAP = int(sys.argv[4]) if len(sys.argv) > 4 else 400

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


def fb_read_all():
    buf = bytearray()
    for chunk in range(16):
        r = tool("read_memory", {"segment": 0xA000, "offset": chunk * 4096, "length": 4096})
        data = r.get("Data") if isinstance(r, dict) else None
        if isinstance(data, str):
            try:
                buf += bytes.fromhex(data)
            except ValueError:
                pass
    return bytes(buf)


# make sure the emulator is running before we start waiting
try:
    tool("resume_emulator")
except Exception:
    pass

print("waiting for space window (nz in 2500..3500)...", flush=True)
t0 = time.time()
buf = b""
while time.time() - t0 < MAX_WAIT:
    buf = fb_read_all()
    nz = sum(1 for b in buf if b)
    if 2500 <= nz <= 3500:
        print(f"SPACE WINDOW at t={time.time()-t0:.1f} nz={nz}", flush=True)
        break
    time.sleep(1.0)
else:
    print("no space window observed within max_wait", flush=True)
    sys.exit(1)

# --- 1. full row profile ---
rows = [sum(1 for b in buf[y * 320:(y + 1) * 320] if b) for y in range(200)]
nz_rows = [(y, n) for y, n in enumerate(rows) if n]
print(f"fb rows with nz>0: {len(nz_rows)}  total={sum(n for _, n in nz_rows)}", flush=True)
print("row profile:", nz_rows, flush=True)

# pick a watch address: first non-zero byte of the row with the most nz
if nz_rows:
    wy, _ = max(nz_rows, key=lambda yn: yn[1])
else:
    wy = 100
wx = next((x for x in range(320) if buf[wy * 320 + x]), 0)
watch_lin = 0xA000 * 16 + wy * 320 + wx
print(f"watch MEMORY_WRITE at A000:{wy*320+wx:04X} (row {wy}, col {wx}) lin=0x{watch_lin:X}", flush=True)

# --- 2/3. breakpoints ---
print("clear:", json.dumps(tool("clear_breakpoints"))[:80], flush=True)
r = tool("add_breakpoint", {"address": watch_lin, "type": "MEMORY_WRITE", "condition": None})
print("mem BP:", json.dumps(r)[:160], flush=True)
r = tool("add_breakpoint", {"address": 0x3C8, "type": "IO_WRITE", "condition": None})
print("io BP 3C8:", json.dumps(r)[:160], flush=True)

# --- 4. poll with correct pause semantics ---
writers = collections.Counter()
es_ds = collections.Counter()
stacks = collections.defaultdict(collections.Counter)
n_mem = n_io = n_other = 0
t1 = time.time()
events = 0
while time.time() - t1 < COLLECT and events < CAP:
    st = tool("pause_emulator")
    msg = st.get("Message", "") if isinstance(st, dict) else str(st)
    if msg == "Already paused":
        # a breakpoint fired (emulator was already paused when we called)
        c = tool("read_cpu_state") or {}
        cs, ip = int(c.get("CS", 0)), int(c.get("IP", 0))
        es, ds = int(c.get("ES", 0)), int(c.get("DS", 0))
        lin = cs * 16 + ip
        kind = "mem" if lin == watch_lin else "?"
        if kind == "mem":
            n_mem += 1
        else:
            n_io += 1
        writers[(cs, ip)] += 1
        es_ds[(es, ds)] += 1
        if events < 60:
            try:
                sp = int(c.get("SP", 0))
                stk = tool("read_stack", {"segment": int(c.get("SS", 0)), "offset": sp, "count": 3})
                vals = stk.get("Values") if isinstance(stk, dict) else None
                if isinstance(vals, list) and vals:
                    stacks[(cs, ip)][tuple(vals[:3])] += 1
            except Exception:
                pass
        tool("resume_emulator")
        events += 1
    else:
        # our own pause call succeeded -> emulator was running -> not a BP hit
        try:
            tool("resume_emulator")
        except Exception:
            pass
        time.sleep(0.02)

print(f"\n--- {COLLECT}s collection: {events} BP-hit events (memBP={n_mem}, other={n_io}) ---", flush=True)
for (cs, ip), n in writers.most_common(20):
    print(f"{n:8d}  {cs:04X}:{ip:04X}  lin=0x{cs*16+ip:X}", flush=True)
print("\n--- ES/DS at hits ---", flush=True)
for (es, ds), n in es_ds.most_common(10):
    print(f"{n:8d}  ES={es:04X} DS={ds:04X}", flush=True)
print("\n--- stack tops per writer ---", flush=True)
for (cs, ip), ctr in stacks.items():
    for vals, n in ctr.most_common(3):
        print(f"{n:6d}  from {cs:04X}:{ip:04X}: {[hex(v) for v in vals]}", flush=True)
print("clear:", json.dumps(tool("clear_breakpoints"))[:80], flush=True)