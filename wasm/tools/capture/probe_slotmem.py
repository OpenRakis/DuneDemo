"""Sample memory at the 4430/4428 call sites: what do the [5FF0]/[5FF4]
windows contain at call time? usage: python probe_slotmem.py <port> <seconds>
"""
import json, sys, time
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
DUR = float(sys.argv[2]) if len(sys.argv) > 2 else 60
mcpcli.handshake(str(PORT))

SITES = {0x017E * 16 + 0x977F: "4430", 0x017E * 16 + 0x979D: "4428"}

r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                  "params": {"name": "clear_breakpoints", "arguments": {}}}, port=PORT)
for lin in SITES:
    mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                  "params": {"name": "add_breakpoint",
                             "arguments": {"address": lin, "type": "CPU_EXECUTION_ADDRESS",
                                           "condition": None}}}, port=PORT)
mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": "resume_emulator", "arguments": {}}}, port=PORT)


def readmem(seg, off, length):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": "read_memory",
                                 "arguments": {"segment": seg, "offset": off, "length": length}}},
                    port=PORT)
    sc = r.get("result", {}).get("structuredContent", {}) if r else {}
    return sc.get("Data", "") if isinstance(sc, dict) else ""


seen = {}
t0 = time.time()
while time.time() - t0 < DUR:
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": "pause_emulator", "arguments": {}}}, port=PORT)
    txt = json.dumps(r) if r else ""
    if "Already paused" in txt or "Paused" in txt:
        st = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                          "params": {"name": "read_cpu_state", "arguments": {}}}, port=PORT)
        sc = st.get("result", {}).get("structuredContent", {}) if st else {}
        ip = sc.get("IP")
        name = None
        for off, nm in SITES.items():
            if ip == off - 0x17E0:
                name = nm
        if name:
            ds, es = sc.get("DS"), sc.get("ES")
            if name == "4430":
                src = readmem(ds, 0, 64)
                dst = readmem(es, 0, 64)
            else:
                src = readmem(ds, 0x1440, 32)   # 1660 lods source (DS=0xD48 engine window)
                dst = readmem(es, 0, 64)        # ES=[5FF0] fill target
            nz_src = sum(1 for i in range(0, len(src), 2) if src[i:i + 2] not in ("00", "", "  "))
            key = (name, ds, es, src[:32], dst[:32])
            seen[key] = seen.get(key, 0) + 1
        mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": "resume_emulator", "arguments": {}}}, port=PORT)
    time.sleep(0.3)

print(f"sampled {time.time()-t0:.0f}s, {len(seen)} distinct states")
for (name, ds, es, src, dst), n in sorted(seen.items(), key=lambda kv: (str(kv[0][0]), -kv[1])):
    print(f"{name} x{n}: DS={ds} ES={es}")
    print(f"   src[0:16B]={src}")
    print(f"   dst[0:16B]={dst}")