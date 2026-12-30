"""Probe the oracle: catch 1CFC:0D99 (RLE decoder entry) and report DS/SI + source bytes.

Usage: python probe_ds.py [linear-hex] [hits]
Default linear = 0x1DA59 (1CFC:0D99). Stops after N hits (default 2).
"""
import sys, os, time, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mcpcli

PORT = 3778
mcpcli.MCP = f"http://localhost:{PORT}/mcp"
mcpcli.handshake(PORT)


def call(name, args=None, timeout=60):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": name, "arguments": args or {}}}, timeout=timeout)
    if r is None:
        return None
    if "error" in r:
        return {"ERROR": r["error"]}
    return r.get("result", {}).get("structuredContent")


linear = int(sys.argv[1], 0) if len(sys.argv) > 1 else 0x1DA59
want = int(sys.argv[2]) if len(sys.argv) > 2 else 2

print("BP at", hex(linear), "=", call("add_breakpoint", {"address": linear, "type": "CPU_EXECUTION_ADDRESS", "condition": None}))

hits = 0
t0 = time.time()
while hits < want and time.time() - t0 < 120:
    r = call("pause_emulator")
    msg = r.get("Message") if isinstance(r, dict) else r
    if msg == "Already paused":
        hits += 1
        st = call("read_cpu_state")
        ds, si = st["DS"], st["SI"]
        print(f"HIT {hits}: DS={ds:#06x} SI={si:#06x} ES={st['ES']:#06x} DI={st['DI']:#06x} CX={st['CX']:#06x} AX={st['AX']:#06x} BX={st['BX']:#06x} DX={st['DX']:#06x} BP={st['BP']:#06x}")
        # read 64 bytes at DS:SI (segment tool takes seg+off)
        m = call("read_memory", {"segment": ds, "offset": si, "length": 64})
        if m and "Data" in m:
            print("  DS:SI[0:64] =", m["Data"] if isinstance(m["Data"], str) else m["Data"].hex())
        # also read at the heap-typical base to compare: DS=0x9746 off=0
        m2 = call("read_memory", {"segment": 0x9746, "offset": 0, "length": 32})
        if m2 and "Data" in m2:
            print("  9746:0000[0:32] =", m2["Data"] if isinstance(m2["Data"], str) else m2["Data"].hex())
        # leave paused for inspection on first hit; resume afterwards
        if hits == 1:
            print("  (resuming)")
            call("resume_emulator")
        else:
            break
    else:
        # r == "Paused" means WE paused it; resume and keep polling
        call("resume_emulator")
        time.sleep(0.4)

print("hits:", hits)
print(call("clear_breakpoints"))