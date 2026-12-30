"""Sample ES/DS + engine slot words across multiple hits of 1CFC:1807 (CopyFullFrame).

Ground-truth question: at every 1807 hit, is ES always 0xA000 (FB) and DS the
heap segment? Also read the engine juggle slots [5FEC..5FF6] (engine DS=0x0D48
per the repro model) at each hit to see how they evolve as scenes rotate.
"""
import json, sys, time, http.client

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
N_HITS = int(sys.argv[2]) if len(sys.argv) > 2 else 8
WAIT = float(sys.argv[3]) if len(sys.argv) > 3 else 4.0

conn = http.client.HTTPConnection("localhost", PORT, timeout=300)

def post(body):
    conn.request("POST", "/mcp", body=json.dumps(body), headers={
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"})
    r = conn.getresponse()
    r.read()
    return r.status

def call(name, args=None):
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

post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}})
post({"jsonrpc": "2.0", "method": "notifications/initialized"})

print("clear:", call("clear_breakpoints"))
base = 0x1CFC * 16
lin1807 = base + 0x1807
lin1817 = base + 0x1817
r = call("add_breakpoint", {"address": lin1807, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
print("bp 1807:", r)
r = call("add_breakpoint", {"address": lin1817, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
print("bp 1817:", r)

call("resume_emulator")

hits = 0
t0 = time.time()
last_ip = None
while hits < N_HITS and time.time() - t0 < 600:
    cpu = call("read_cpu_state")   # auto-pauses
    ip = cpu.get("IP")
    if ip in (0x1807, 0x1817):
        hits += 1
        ds, es = cpu.get("DS"), cpu.get("ES")
        # engine slots at DS=0x0D48 (repro model: engine window = 0x0D48)
        slots = call("read_memory", {"segment": 0x0D48, "offset": 0x5FEC, "length": 12})
        slotdata = slots.get("Data") if isinstance(slots, dict) else None
        words = []
        if slotdata:
            b = bytes.fromhex(slotdata) if isinstance(slotdata, str) else bytes(slotdata)
            words = [int.from_bytes(b[i:i+2], "little") for i in range(0, len(b) - 1, 2)]
        # head of ES window and DS window
        eshead = call("read_memory", {"segment": es, "offset": 0, "length": 16})
        esdata = eshead.get("Data") if isinstance(eshead, dict) else None
        print(f"HIT {hits}: ip={ip:04X} DS={ds:04X} ES={es:04X} slots[5FEC..]={['%04X' % w for w in words]} es0={esdata}")
        time.sleep(WAIT)
        call("resume_emulator")
    else:
        call("resume_emulator")
        time.sleep(0.3)

print("done; hits =", hits, "elapsed", round(time.time() - t0, 1))
print("clear:", call("clear_breakpoints"))
print("final pause status:", call("pause_emulator"))