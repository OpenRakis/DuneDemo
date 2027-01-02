"""Catch the oracle instruction that writes space-scene star pixels into A000.

Sets a MEMORY_WRITE breakpoint on one star-row byte (linear 0xA0000+off) from
the moment the emulator is resumed, then polls pause_emulator until it fires.
On fire: reads CPU state (CS:IP of the writer, AFTER the writing instruction)
and dumps surrounding memory + register context to a file.

Usage: python -X utf8 probe_star_writer.py <port> <collectSec> <out.txt> [starOff=0x1E00]
"""
import json
import sys
import time
import urllib.request

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
COLLECT = float(sys.argv[2]) if len(sys.argv) > 2 else 240
OUT = sys.argv[3] if len(sys.argv) > 3 else r"logs\captures\star_writer.txt"
STAR_OFF = int(sys.argv[4], 0) if len(sys.argv) > 4 else 0x1E00  # row 24 first byte
LINEAR = 0xA0000 + STAR_OFF


def post(tool, args=None, _id=1):
    body = {"jsonrpc": "2.0", "id": _id, "method": "tools/call",
            "params": {"name": tool, "arguments": args or {}}}
    req = urllib.request.Request(
        f"http://localhost:{PORT}/mcp",
        data=json.dumps(body).encode(),
        headers={"Content-Type": "application/json",
                 "Accept": "application/json, text/event-stream"})
    with urllib.request.urlopen(req, timeout=30) as r:
        raw = r.read().decode("utf-8", "replace")
    # SSE: extract data: lines
    for line in raw.splitlines():
        if line.startswith("data:"):
            try:
                return json.loads(line[5:].strip())
            except Exception:
                pass
    try:
        return json.loads(raw)
    except Exception:
        return {"raw": raw[:500]}


def main():
    out = open(OUT, "w", encoding="utf-8")
    def log(s):
        out.write(s + "\n"); out.flush()
        print(s[:200])

    # initialize handshake
    init = {"jsonrpc": "2.0", "id": 0, "method": "initialize",
            "params": {"protocolVersion": "2025-03-26", "capabilities": {},
                       "clientInfo": {"name": "starwriter", "version": "1"}}}
    req = urllib.request.Request(
        f"http://localhost:{PORT}/mcp", data=json.dumps(init).encode(),
        headers={"Content-Type": "application/json",
                 "Accept": "application/json, text/event-stream"})
    with urllib.request.urlopen(req, timeout=30) as r:
        r.read()
    nb = {"jsonrpc": "2.0", "method": "notifications/initialized"}
    req = urllib.request.Request(
        f"http://localhost:{PORT}/mcp", data=json.dumps(nb).encode(),
        headers={"Content-Type": "application/json",
                 "Accept": "application/json, text/event-stream"})
    try:
        urllib.request.urlopen(req, timeout=10).read()
    except Exception:
        pass

    log(f"watch MEMORY_WRITE linear=0x{LINEAR:X} (A000:{STAR_OFF:04X}) port={PORT}")
    # clear old BPs, add ours
    log("clear_breakpoints: " + json.dumps(post("clear_breakpoints"))[:200])
    r = post("add_breakpoint", {"address": LINEAR, "type": "MEMORY_WRITE"})
    log("add_breakpoint: " + json.dumps(r)[:300])

    t0 = time.time()
    hits = 0
    first_state = None
    while time.time() - t0 < COLLECT:
        time.sleep(0.25)
        r = post("pause_emulator")
        msg = ""
        try:
            sc = r.get("result", {}).get("structuredContent", {})
            msg = sc.get("Message", "") or json.dumps(r)[:120]
        except Exception:
            msg = json.dumps(r)[:120]
        if "Already paused" in str(msg) or "paused" in str(msg).lower():
            hits += 1
            if first_state is None:
                st = post("read_cpu_state")
                first_state = st
                log(f"HIT #{hits} t={time.time()-t0:.2f} cpu_state: " + json.dumps(st)[:600])
                # disassemble around IP
                try:
                    sc = st.get("result", {}).get("structuredContent", {})
                    ip = sc.get("IP")
                    cs = sc.get("CS")
                    log(f"  CS={cs} (0x{cs:04X}) IP={ip} (0x{ip:04X})")
                except Exception:
                    pass
                # grab a memory window around the writer code
                try:
                    cs = first_state.get("result", {}).get("structuredContent", {}).get("CS", 0x1CFC)
                    ip = first_state.get("result", {}).get("structuredContent", {}).get("IP", 0)
                    seg = cs if cs else 0x1CFC
                    m = post("read_memory", {"segment": seg, "offset": max(0, ip - 64), "length": 256})
                    log("  mem around IP: " + json.dumps(m)[:800])
                except Exception as e:
                    log("  mem read err: " + str(e)[:120])
            log(f"HIT #{hits} t={time.time()-t0:.2f}")
        if hits and time.time() - t0 > 30 and hits >= 3:
            break
        time.sleep(0.1)
    log(f"done hits={hits}")
    out.close()


if __name__ == "__main__":
    main()