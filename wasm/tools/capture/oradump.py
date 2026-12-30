"""Dump oracle DS-slot words + a heap region over MCP, phase-independent.

usage: python oradump.py <port> <out.json>
Reads: cpu state (DS etc.), DS words 54AC/54AE/54B0/54C0/5FF0/5FF4/5FD7/5FD9,
then the conventional-memory heap window at segment DS for 512KB (as available).
"""
import json, sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mcpcli

port = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
out = sys.argv[2] if len(sys.argv) > 2 else r"logs\captures\ora_heap.json"
mcpcli.handshake(port)
post = mcpcli.post

def call(name, args=None):
    r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": name, "arguments": args or {}}})
    return (r or {}).get("result", {}).get("structuredContent", {})

cpu = call("read_cpu_state")
print("cpu:", {k: cpu.get(k) for k in list(cpu)[:14]})
ds = None
for k in ("DS", "Ds"):
    if k in cpu:
        ds = cpu[k]
        break
print("DS =", ds)
slots = {}
for off in (0x54AC, 0x54AE, 0x54B0, 0x54C0, 0x5FF0, 0x5FF4, 0x5FD7, 0x5FD9, 0x00CF, 0x547D):
    r = call("read_memory", {"segment": ds, "offset": off, "length": 2})
    sc = r.get("Data") if isinstance(r, dict) else None
    slots[hex(off)] = sc
print("slots:", slots)
json.dump({"cpu": cpu, "slots": slots}, open(out, "w"))
print("wrote", out)