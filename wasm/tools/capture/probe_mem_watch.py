"""Generic MCP watchpoint probe: watch memory-write addresses, classify writer IPs.

usage: python -X utf8 probe_mem_watch.py <collectSec> <cap> <watchHex,...>
  watchHex entries: linear addresses to MEMORY_WRITE-watch, e.g. AB2C5,17E02
Prints per-writer CS:IP hit counts, ES/DS, and stack tops (first occurrences).
"""
import http.client, json, sys, time, collections

COLLECT = float(sys.argv[1]) if len(sys.argv) > 1 else 60.0
CAP = int(sys.argv[2]) if len(sys.argv) > 2 else 400
WATCHES = [int(x, 16) for x in sys.argv[3].split(",")] if len(sys.argv) > 3 else []

_c = http.client.HTTPConnection("localhost", 3778, timeout=120)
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
            _c = http.client.HTTPConnection("localhost", 3778, timeout=120)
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
try:
    tool("resume_emulator")
except Exception:
    pass

print("clear:", json.dumps(tool("clear_breakpoints"))[:80], flush=True)
for lin in WATCHES:
    r = tool("add_breakpoint", {"address": lin, "type": "MEMORY_WRITE", "condition": None})
    print(f"watch 0x{lin:X} ->", json.dumps(r)[:120], flush=True)

writers = collections.Counter()
es_ds = collections.Counter()
stacks = collections.defaultdict(collections.Counter)
events = 0
t0 = time.time()
first_hit_t = {}
while time.time() - t0 < COLLECT and events < CAP:
    st = tool("pause_emulator")
    msg = st.get("Message", "") if isinstance(st, dict) else str(st)
    if msg == "Already paused":
        c = tool("read_cpu_state") or {}
        cs, ip = int(c.get("CS", 0)), int(c.get("IP", 0))
        es, ds = int(c.get("SS", 0)), int(c.get("DS", 0))
        writers[(cs, ip)] += 1
        es_ds[(es, ds)] += 1
        if (cs, ip) not in first_hit_t:
            first_hit_t[(cs, ip)] = round(time.time() - t0, 2)
        try:
            sp = int(c.get("SP", 0))
            stk = tool("read_stack", {"segment": int(c.get("SS", 0)), "offset": sp, "count": 4})
            vals = stk.get("Values") if isinstance(stk, dict) else None
            if isinstance(vals, list) and vals:
                stacks[(cs, ip)][tuple(int(v) for v in vals[:4])] += 1
        except Exception:
            pass
        tool("resume_emulator")
        events += 1
    else:
        try:
            tool("resume_emulator")
        except Exception:
            pass
        time.sleep(0.02)

print(f"\n--- {COLLECT}s: {events} BP-hit events ---", flush=True)
for (cs, ip), n in writers.most_common(25):
    print(f"{n:8d}  {cs:04X}:{ip:04X}  lin=0x{cs*16+ip:X}  first_t={first_hit_t.get((cs,ip))}", flush=True)
print("\n--- ES/DS at hits ---", flush=True)
for (es, ds), n in es_ds.most_common(10):
    print(f"{n:8d}  ES={es:04X} DS={ds:04X}", flush=True)
print("\n--- stack tops per writer (top 3 each) ---", flush=True)
for (cs, ip), ctr in stacks.items():
    for vals, n in ctr.most_common(3):
        print(f"{n:6d}  from {cs:04X}:{ip:04X}: {[hex(v) for v in vals]}", flush=True)
print("clear:", json.dumps(tool("clear_breakpoints"))[:80], flush=True)