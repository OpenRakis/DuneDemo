"""Ground-truth probe: does the ORIGINAL execute 1CFC:156F (scroll-window clamp,
far 0x4410) and 1CFC:1627 (strided FB row blit, far 0x4414) during the space
scene? Sets CPU_EXECUTION_ADDRESS breakpoints on the oracle, samples register
state at each hit for a bounded window, prints per-site hit counts and the
distinct (CS,IP,DS,ES,SS,ES-segment) tuples.

usage: python -X utf8 probe_starfield_bp.py [port=3782] [duration_sec=90]
"""
import http.client, json, sys, time, collections

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3782
DUR = float(sys.argv[2]) if len(sys.argv) > 2 else 90.0

HDRS = {"Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"}


def conn():
    c = http.client.HTTPConnection("localhost", PORT, timeout=120)
    return c


_c = None


def post(body, retries=6):
    global _c
    for attempt in range(retries):
        try:
            if _c is None:
                _c = conn()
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


# handshake
post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "capabilities": {},
                 "clientInfo": {"name": "probe", "version": "1"}}})
post({"jsonrpc": "2.0", "id": 0, "method": "notifications/initialized"})

SITES = {
    0x1CFC * 16 + 0x156F: "1CFC:156F (far 0x4410 scroll clamp)",
    0x1CFC * 16 + 0x1627: "1CFC:1627 (far 0x4414 strided row blit)",
    0x1CFC * 16 + 0x0109: "veneer 1CFC:0109 (slot 4410 entry)",
    0x1CFC * 16 + 0x010C: "veneer 1CFC:010C (slot 4414 entry)",
    0x017E * 16 + 0xA732: "017E:A732 call far [4414]",
    0x017E * 16 + 0xA740: "017E:A740 call far [4410]",
}

print("clear:", json.dumps(tool("clear_breakpoints"))[:120])
for lin, label in SITES.items():
    r = tool("add_breakpoint", {"address": lin, "type": "CPU_EXECUTION_ADDRESS",
                                "condition": None})
    print(f"bp {label} lin=0x{lin:X} ->", json.dumps(r)[:160])

hits = collections.Counter()
tuples = collections.Counter()
t0 = time.time()
while time.time() - t0 < DUR:
    st = tool("pause_emulator")
    msg = (st or {}).get("Message", "") if isinstance(st, dict) else str(st)
    if msg == "Already paused":
        c = tool("read_cpu_state") or {}
        cs, ip = c.get("CS"), c.get("IP")
        key = None
        for lin, label in SITES.items():
            if cs * 16 + ip == lin:
                key = label
                break
        if key is None:
            key = f"other CS={cs} IP={ip}"
        hits[key] += 1
        if key in ("017E:A732 call far [4414]", "017E:A740 call far [4410]"):
            ds = c.get("DS")
            try:
                mem = tool("read_memory", {"segment": ds, "offset": 0x440C, "length": 0xB4})
                data = bytes.fromhex(mem["Data"]) if mem and "Data" in mem else b""
                row = []
                for off in (0x4410, 0x4414, 0x4450, 0x4494, 0x4498, 0x44AC):
                    i = off - 0x440C
                    if len(data) >= i + 4:
                        w0 = data[i] | (data[i + 1] << 8)
                        w1 = data[i + 2] | (data[i + 3] << 8)
                        row.append(f"{off:04X}->{w1:04X}:{w0:04X}")
                print(f"HIT {key} DS={ds} ES={c.get('ES')} SS={c.get('SS')} | {' '.join(row)}", flush=True)
            except Exception as e:
                print(f"HIT {key} table read failed: {e}", flush=True)
        tup = (c.get("DS"), c.get("ES"), c.get("SS"),
               c.get("BX"), c.get("CX"), c.get("DX"),
               c.get("SI"), c.get("DI"), c.get("BP"))
        tuples[(key, tup)] += 1
        tool("resume_emulator")
    else:
        time.sleep(0.3)

print(f"\n--- {DUR}s window, hits by site ---")
for k, v in hits.most_common():
    print(f"{v:8d}  {k}")
print("\n--- distinct register tuples (top 20) ---")
for (site, tup), n in tuples.most_common(20):
    ds, es, ss, bx, cx, dx, si, di, bp = tup
    print(f"{n:6d}  {site}  DS={ds} ES={es} SS={ss} BX={bx} CX={cx} DX={dx} SI={si} DI={di} BP={bp}")