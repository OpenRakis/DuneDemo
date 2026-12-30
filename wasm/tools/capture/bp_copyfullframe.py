"""Ground truth for the CopyFullFrame windows: BP at 1CFC:1759 and 1CFC:1807.

When the target executes the full-frame rep movs, what are DS and ES, and does
the source region hold data? Reads CPU state + DS:0/ES:0 heads at the hit.
"""
import json, sys, time, http.client

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
SEGS = {"1759": 0x1759, "1807": 0x1807}

conn = http.client.HTTPConnection("localhost", PORT, timeout=300)

def post(body):
    conn.request("POST", "/mcp", body=json.dumps(body), headers={
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"})
    r = conn.getresponse()
    r.read()
    return r.status

def call(name, args=None):
    # one connection stays alive across the whole script
    conn.request("POST", "/mcp", body=json.dumps({"jsonrpc": "2.0", "id": 1,
        "method": "tools/call", "params": {"name": name, "arguments": args or {}}}),
        headers={"Content-Type": "application/json",
                 "Accept": "application/json, text/event-stream"})
    r = conn.getresponse()
    text = r.read().decode("utf-8", "replace")
    if r.status != 200:
        return {"http": r.status, "text": text[:200]}
    out = None
    for line in text.splitlines():
        if line.startswith("data:"):
            out = json.loads(line[5:].strip())
            break
    if out is None and text.strip():
        out = json.loads(text)
    if out and "error" in out:
        return {"err": out["error"]}
    res = out.get("result", {}) if out else {}
    return res.get("structuredContent") or res

# handshake
post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}})
post({"jsonrpc": "2.0", "method": "notifications/initialized"})

base = 0x1CFC * 16
bps = {}
for tag, off in SEGS.items():
    lin = base + off
    r = call("add_breakpoint", {"address": lin, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
    print("bp", tag, hex(lin), "->", r)
    bps[tag] = r

call("resume_emulator")

# Detect hits by IP, not pause status (pause_emulator 'Already paused' is
# ambiguous once WE have paused the emulator once).
hit = None
t0 = time.time()
while time.time() - t0 < 120:
    cpu = call("read_cpu_state")   # auto-pauses
    ip = cpu.get("IP")
    if ip in (SEGS["1759"], SEGS["1807"]):
        hit = cpu
        break
    call("resume_emulator")
    time.sleep(0.5)

if not hit:
    print("NO HIT within 120s")
    sys.exit(1)

cpu = hit
print("CPU at hit:", json.dumps(cpu))
ds, es = cpu["DS"], cpu["ES"]
for seg, tag in ((ds, "DS"), (es, "ES")):
    r = call("read_memory", {"segment": seg, "offset": 0, "length": 64})
    data = r.get("Data") if isinstance(r, dict) else None
    print(f"{seg:04X}:0 head:", data[:128] if data else r)

# where is IP now?
print("IP:", hex(cpu["IP"]), "CS:", hex(cpu["CS"]))
print("pause status after:", call("pause_emulator"))