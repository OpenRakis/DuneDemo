"""Probe the live oracle: segment registers at CopyStridedRows entry (1CFC:1817).

The original rep movs ES:[DI],DS:[SI] uses the LIVE DS at call time; the repro
bridge hardwires the Ds window as source. This samples DS/ES + the source bytes
at the strided-copy destination offsets across hits, to see which window the
original promotes from. Emulator left RUNNING at exit.
"""
import http.client
import json
import sys
import time

HOST, PORT = "localhost", 3778
BP_LINEAR = 0x1CFC * 16 + 0x1817  # 1CFC:1817 CopyStridedRows row-loop entry


def send(conn, body, expect_response=True):
    conn.request("POST", "/mcp", body=json.dumps(body), headers={
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream",
    })
    resp = conn.getresponse()
    text = resp.read().decode("utf-8", "replace")
    if not expect_response:
        return None
    obj = None
    for line in text.splitlines():
        if line.startswith("data:"):
            obj = json.loads(line[5:].strip())
            break
    if obj is None and text.strip():
        obj = json.loads(text)
    return obj


conn = http.client.HTTPConnection(HOST, PORT, timeout=120)
send(conn, {"jsonrpc": "2.0", "id": 0, "method": "initialize",
            "params": {"protocolVersion": "2025-03-26",
                       "clientInfo": {"name": "probe", "version": "1.0"}}})
send(conn, {"jsonrpc": "2.0", "method": "notifications/initialized"},
     expect_response=False)


def call(name, args=None):
    r = send(conn, {"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                    "params": {"name": name, "arguments": args or {}}})
    if r is None:
        return None
    if "error" in r:
        return {"__error": r["error"]}
    return r.get("result", {}).get("structuredContent", r.get("result"))


def call_text(name, args=None):
    r = send(conn, {"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                    "params": {"name": name, "arguments": args or {}}})
    if r is None:
        return ""
    if "error" in r:
        return "ERR " + json.dumps(r["error"])
    parts = [c.get("text", "") for c in r.get("result", {}).get("content", [])
             if c.get("type") == "text"]
    return " ".join(parts).strip()


print("pause status:", (call("pause_emulator") or {}).get("Message"))
bp = call("add_breakpoint", {"address": BP_LINEAR,
                             "type": "CPU_EXECUTION_ADDRESS",
                             "condition": None})
print("breakpoint:", json.dumps(bp)[:200])

samples = 0
deadline = time.time() + float(sys.argv[1]) if len(sys.argv) > 1 else time.time() + 90
while samples < 24 and time.time() < deadline:
    time.sleep(0.4)
    msg = (call("pause_emulator") or {}).get("Message", "")
    if "Already paused" not in msg:
        call("resume_emulator")  # we paused it without a hit; keep going
        continue
    cpu = call("read_cpu_state")
    if isinstance(cpu, dict):
        get = lambda k: cpu.get(k)
        print("hit DS=%s ES=%s CS=%s IP=%s ESI=%s EDI=%s EBX=%s EDX=%s EAX=%s ECX=%s EBP=%s" % (
            get("DS"), get("ES"), get("CS"), get("IP"), get("ESI"), get("EDI"),
            get("EBX"), get("EDX"), get("EAX"), get("ECX"), get("EBP")))
        ds = get("DS")
        if isinstance(ds, int) and ds != 3400:
            slots = call("read_memory", {"segment": 3400, "offset": 0x5FF0,
                                         "length": 8})
            print("   DGROUP[5FF0..5FF6] =", json.dumps(slots)[:260])
        if isinstance(ds, int):
            mem = call("read_memory", {"segment": ds, "offset": 0x1F40,
                                       "length": 32})
            print("   DS:1F40 =", json.dumps(mem)[:220])
    samples += 1
    call_text("resume_emulator")

print("samples:", samples)
print("clear:", call_text("clear_breakpoints"))
print("resume:", call_text("resume_emulator"))
conn.close()