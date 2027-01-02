"""Watchpoint probe v2: watch memory-write addresses, log EVERY hit timestamped.

usage: python -X utf8 probe_mem_watch2.py <collectSec> <cap> <watchHex,...> <eventlog.jsonl>
  watchHex: linear addresses to MEMORY_WRITE-watch (e.g. A1E00,30D40,21340)
Logs each hit: t, CS:IP, ES, SS, DS, plus SS:SP stack words (read via read_memory).
Port: env ORACLE_PORT default 3778.
"""
import http.client, json, os, sys, time, collections

PORT = int(os.environ.get("ORACLE_PORT", "3778"))
COLLECT = float(sys.argv[1]) if len(sys.argv) > 1 else 60.0
CAP = int(sys.argv[2]) if len(sys.argv) > 2 else 4000
WATCHES = [int(x, 16) for x in sys.argv[3].split(",")] if len(sys.argv) > 3 else []
EVENTLOG = sys.argv[4] if len(sys.argv) > 4 else "watch2-events.jsonl"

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


def read_mem(seg, off, length):
    sc = tool("read_memory", {"segment": seg, "offset": off, "length": length})
    if not isinstance(sc, dict):
        return b""
    for k in ("Data", "data", "Bytes", "bytes", "Value", "value"):
        v = sc.get(k)
        if isinstance(v, str):
            try:
                return bytes.fromhex(v)
            except ValueError:
                pass
        if isinstance(v, list):
            return bytes(v)
    return b""


post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26",
                 "clientInfo": {"name": "probe2", "version": "1"}}})
post({"jsonrpc": "2.0", "id": 0, "method": "notifications/initialized"})
try:
    tool("resume_emulator")
except Exception:
    pass

print("clear:", json.dumps(tool("clear_breakpoints"))[:80], flush=True)
for lin in WATCHES:
    r = tool("add_breakpoint", {"address": lin, "type": "MEMORY_WRITE", "condition": None})
    print(f"watch 0x{lin:X} ->", json.dumps(r)[:120], flush=True)

writers = collections.Counter()
segments = collections.Counter()
first_hit_t = {}
events = 0
t0 = time.time()
evf = open(EVENTLOG, "w", encoding="utf-8")
while time.time() - t0 < COLLECT and events < CAP:
    st = tool("pause_emulator")
    msg = st.get("Message", "") if isinstance(st, dict) else str(st)
    if msg == "Already paused":
        c = tool("read_cpu_state") or {}
        cs, ip = int(c.get("CS", 0)), int(c.get("IP", 0))
        es, ss, ds = int(c.get("ES", 0)), int(c.get("SS", 0)), int(c.get("DS", 0))
        sp = int(c.get("SP", 0))
        writers[(cs, ip)] += 1
        segments[(es, ss, ds)] += 1
        t = round(time.time() - t0, 3)
        if (cs, ip) not in first_hit_t:
            first_hit_t[(cs, ip)] = t
        # stack words at SS:SP (6 words) via read_memory
        stk = read_mem(ss, sp & 0xFFF0, 12)
        evf.write(json.dumps({"t": t, "cs": cs, "ip": ip, "es": es, "ss": ss,
                              "ds": ds, "sp": sp,
                              "stk": stk.hex()}) + "\n")
        events += 1
        if events % 200 == 0:
            evf.flush()
            print(f"  ...{events} events, t={t}", flush=True)
        tool("resume_emulator")
    else:
        try:
            tool("resume_emulator")
        except Exception:
            pass
        time.sleep(0.02)
evf.close()

print(f"\n--- {COLLECT}s: {events} BP-hit events (log: {EVENTLOG}) ---", flush=True)
for (cs, ip), n in writers.most_common(30):
    print(f"{n:8d}  {cs:04X}:{ip:04X}  first_t={first_hit_t.get((cs,ip))}", flush=True)
print("\n--- ES/SS/DS at hits ---", flush=True)
for (es, ss, ds), n in segments.most_common(12):
    print(f"{n:8d}  ES={es:04X} SS={ss:04X} DS={ds:04X}", flush=True)
print("clear:", json.dumps(tool("clear_breakpoints"))[:80], flush=True)