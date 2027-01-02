"""Correlate CPU_EXECUTION_ADDRESS breakpoint hits with fb-nz scene phase.

usage: python -X utf8 probe_bp_phase_corr.py <collectSec> <bpHex,...> [port=3778] [pollHz=4]
  bpHex entries: linear addresses (segment*16+offset), e.g. 2096E = 1CFC:39AE
Prints hit times + CS:IP, and the fb-nz regime timeline, so we can see which
loop phase actually executes each address.
"""
import http.client, json, sys, time

COLLECT = float(sys.argv[1]) if len(sys.argv) > 1 else 240.0
BPS = [int(x, 16) for x in sys.argv[2].split(",")] if len(sys.argv) > 2 else [0x2096E]
PORT = int(sys.argv[3]) if len(sys.argv) > 3 else 3778
POLL_HZ = float(sys.argv[4]) if len(sys.argv) > 4 else 4.0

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
      "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "bp-phase", "version": "1"}}})
post({"jsonrpc": "2.0", "id": 0, "method": "notifications/initialized"})
tool("resume_emulator")
print("clear:", json.dumps(tool("clear_breakpoints"))[:80], flush=True)
for lin in BPS:
    r = tool("add_breakpoint", {"address": lin, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
    print(f"bp 0x{lin:X} ->", json.dumps(r)[:120], flush=True)

t0 = time.time()
hits = []
nz_log = []
last_nz = t0
while time.time() - t0 < COLLECT:
    time.sleep(1.0 / POLL_HZ)
    r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": "pause_emulator", "arguments": {}}})
    msg = ""
    if r:
        sc = r.get("result", {}).get("structuredContent", {})
        if isinstance(sc, dict):
            msg = str(sc.get("Message", sc.get("message", "")))
    post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
          "params": {"name": "resume_emulator", "arguments": {}}})
    if "already paused" in msg.lower():
        hits.append(time.time() - t0)
        st = tool("read_cpu_state") or {}
        ip = st.get("InstructionPointer", st.get("instructionPointer", "?"))
        cs = st.get("CodeSegment", st.get("codeSegment", "?"))
        print("HIT t=%.2f cs=%s ip=%s" % (hits[-1], cs, ip), flush=True)
    if time.time() - last_nz >= 2.0:
        nz = 0
        ok = False
        for chunk in range(16):
            r = tool("read_memory", {"segment": 0xA000, "offset": chunk * 4096, "length": 4096})
            data = None
            if isinstance(r, dict):
                for k in ("Data", "data", "bytes", "hex", "content"):
                    if k in r:
                        data = r[k]
                        break
            if isinstance(data, str):
                try:
                    data = bytes.fromhex(data)
                except ValueError:
                    data = None
            if isinstance(data, (bytes, bytearray)):
                nz += sum(1 for b in data if b)
                ok = True
        if ok:
            nz_log.append((time.time() - t0, nz))
        last_nz = time.time()

print("\nNZ timeline regime changes:", flush=True)
prev = None
for t, nz in nz_log:
    if nz != prev:
        print("  t=%7.1f nz=%d" % (t, nz), flush=True)
        prev = nz
print("\nTotal BP hits: %d" % len(hits), flush=True)
if hits:
    print("first=%.2f last=%.2f" % (hits[0], hits[-1]), flush=True)
print("clear:", json.dumps(tool("clear_breakpoints"))[:80], flush=True)