"""Probe the oracle at the three missing-slot call sites.

Sets CPU_EXECUTION_ADDRESS breakpoints at 017E:9687 (441C), 017E:977F (4430),
017E:979D (4428), then samples register state at each hit for a bounded time.
Prints distinct (IP, DS, ES, SS, BX, CX, DX, SI, DI, BP, AX) tuples per site.
"""
import json, sys, time
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli

PORT = 3778
mcpcli.handshake(str(PORT))

SITES = {
    0x017E * 16 + 0x9687: "441C@9687",
    0x017E * 16 + 0x977F: "4430@977F",
    0x017E * 16 + 0x979D: "4428@979D",
}

r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                  "params": {"name": "clear_breakpoints", "arguments": {}}}, port=PORT)
print("clear:", json.dumps(r)[:200] if r else None)

for lin, name in SITES.items():
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": "add_breakpoint",
                                 "arguments": {"address": lin, "type": "CPU_EXECUTION_ADDRESS",
                                               "condition": None}}}, port=PORT)
    print(name, hex(lin), "->", json.dumps(r.get("result", {}).get("structuredContent", r.get("error")))[:200] if r else None)

mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": "resume_emulator", "arguments": {}}}, port=PORT)

seen = {}
t0 = time.time()
while time.time() - t0 < 90:
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": "pause_emulator", "arguments": {}}}, port=PORT)
    txt = json.dumps(r) if r else ""
    if "Already paused" in txt or "Paused" in txt:
        st = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                          "params": {"name": "read_cpu_state", "arguments": {}}}, port=PORT)
        sc = st.get("result", {}).get("structuredContent", {}) if st else {}
        regs = sc.get("Registers") or sc.get("registers") or sc
        if isinstance(regs, dict) and "IP" in regs:
            ip = regs["IP"]
            ds = regs["DS"]
            es = regs["ES"]
            ss = regs["SS"]
            vals = tuple(regs.get(n) for n in ("EBX", "ECX", "EDX", "ESI", "EDI", "EBP", "EAX"))
            name = None
            for off, nm in ((0x9687, "441C"), (0x977F, "4430"), (0x979D, "4428")):
                if ip == off:
                    name = nm
            key = (name, ds, es, ss, vals)
            seen[key] = seen.get(key, 0) + 1
        mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": "resume_emulator", "arguments": {}}}, port=PORT)
    time.sleep(0.4)

print(f"sampled in {time.time()-t0:.0f}s")
for (name, ds, es, ss, vals), n in sorted(seen.items(), key=lambda kv: str(kv[0][0])):
    print(f"{name} x{n}: DS={ds} ES={es} SS={ss} regs={vals}")
if not seen:
    print("NO HITS — breakpoints may not have been set or demo not reaching sites")