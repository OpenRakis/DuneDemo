"""At each hit of 1CFC:1807/1817 (CopyFullFrame/CopyStridedRows), read the
far return address off the stack (SS:SP) to identify the ENGINE caller function.
This maps which target call sites (9776/97AF/97E3/97F3/9826) actually fire,
in what order, with which ES/DS staging."""
import json, sys, time, http.client

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
N_HITS = int(sys.argv[2]) if len(sys.argv) > 2 else 20
WAIT = float(sys.argv[3]) if len(sys.argv) > 3 else 2.0

conn = http.client.HTTPConnection("localhost", PORT, timeout=300)

def post(body):
    conn.request("POST", "/mcp", body=json.dumps(body), headers={
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"})
    r = conn.getresponse(); r.read(); return r.status

def call(name, args=None):
    conn.request("POST", "/mcp", body=json.dumps({"jsonrpc": "2.0", "id": 1,
        "method": "tools/call", "params": {"name": name, "arguments": args or {}}}),
        headers={"Content-Type": "application/json",
                 "Accept": "application/json, text/event-stream"})
    r = conn.getresponse()
    text = r.read().decode("utf-8", "replace")
    out = None
    for line in text.splitlines():
        if line.startswith("data:"):
            out = json.loads(line[5:].strip()); break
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
_shape_printed = [False]
base = 0x1CFC * 16
for off in (0x1807, 0x1817):
    r = call("add_breakpoint", {"address": base + off, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
    print("bp", hex(off), "->", r)

call("resume_emulator")

hits = 0
t0 = time.time()
while hits < N_HITS and time.time() - t0 < 900:
    cpu = call("read_cpu_state")   # auto-pauses
    ip = cpu.get("IP")
    if ip in (0x1807, 0x1817):
        hits += 1
        ds, es, ss = cpu.get("DS"), cpu.get("ES"), cpu.get("SS")
        sp = cpu.get("ESP")
        # far call pushed return IP then CS at SS:SP (IP low, CS high)
        ret = call("read_memory", {"segment": ss, "offset": sp, "length": 4})
        rd = None
        if isinstance(ret, dict):
            for k in ("Data", "data", "Bytes", "bytes", "Hex", "hex", "Value", "value"):
                if k in ret:
                    rd = ret[k]; break
            if rd is None and _shape_printed[0] is False:
                print("read_memory shape:", json.dumps(ret)[:400]); _shape_printed[0] = True
        caller_ip = caller_cs = None
        if rd:
            b = bytes.fromhex(rd) if isinstance(rd, str) else bytes(rd)
            caller_ip = int.from_bytes(b[0:2], "little")
            caller_cs = int.from_bytes(b[2:4], "little")
        print(f"HIT {hits}: blit={ip:04X} DS={ds:04X} ES={es:04X} SS={ss:04X} SP={sp:04X} "
              f"caller={caller_cs:04X}:{caller_ip:04X}" if caller_ip is not None
              else f"HIT {hits}: blit={ip:04X} DS={ds:04X} ES={es:04X} ret=?")
        time.sleep(WAIT)
        call("resume_emulator")
    else:
        call("resume_emulator")
        time.sleep(0.2)

print("done; hits =", hits, "elapsed", round(time.time() - t0, 1))
print("clear:", call("clear_breakpoints"))
print("final:", call("pause_emulator"))