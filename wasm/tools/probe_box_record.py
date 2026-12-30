# Probe the live oracle (port 3778): the BoxTest97A2 record at DS:0x1440 and
# the DGROUP juggle slots [5FEC..5FF6], to compare against the repro's
# DsInitImageData init image. Read-only; emulator left running.
import http.client
import json
import sys
import time

HOST, PORT = "localhost", 3778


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


def hexbytes(x):
    return bytes.fromhex(x) if isinstance(x, str) else b""


st = call("read_cpu_state")
if isinstance(st, dict):
    print("cpu:", {k: st.get(k) for k in ("CS", "DS", "ES", "IP")})

for off, ln, label in ((0x1440, 16, "box record DS:0x1440"),
                       (0x5FE0, 32, "juggle slots [5FE0..5FFF]"),
                       (0x2560, 32, "phrase region DS:0x2560")):
    m = call("read_memory", {"segment": 0x0D48, "offset": off, "length": ln})
    b = hexbytes(m.get("Data")) if isinstance(m, dict) else b""
    print(f"{label}: {b.hex(' ')}")
    if label.startswith("box"):
        print("   words:", [f"{b[i] | (b[i + 1] << 8):04X}" for i in range(0, 16, 2)])
    if label.startswith("juggle"):
        for w in (0x5FEC, 0x5FEE, 0x5FF0, 0x5FF4, 0x5FF6):
            i = w - 0x5FE0
            print(f"   [{w:04X}] = 0x{b[i] | (b[i + 1] << 8):04X}")

for _ in range(6):
    time.sleep(2.0)
    m = call("read_memory", {"segment": 0x0D48, "offset": 0x1440, "length": 8})
    b = hexbytes(m.get("Data")) if isinstance(m, dict) else b""
    print("record sample:", [f"{b[i] | (b[i + 1] << 8):04X}" for i in range(0, 8, 2)])

conn.close()
