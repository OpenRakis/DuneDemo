"""At the 4430 call site: sample the full 0xFA00 source (DS=0x30D4) and dest
(ES=0x2134) extents + read the 5FD7/5FD9/5FEC/5FF0/5FF4 window words.
usage: python probe_extent.py <port> <seconds>
"""
import json, sys, time
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
DUR = float(sys.argv[2]) if len(sys.argv) > 2 else 60
mcpcli.handshake(str(PORT))
BP = 0x017E * 16 + 0x977F  # call far SS:[4430]

mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": "clear_breakpoints", "arguments": {}}}, port=PORT)
mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": "add_breakpoint",
                         "arguments": {"address": BP, "type": "CPU_EXECUTION_ADDRESS",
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


def nzcount(hexstr):
    return sum(1 for i in range(0, len(hexstr), 2) if hexstr[i:i + 2] != "00")


hits = 0
t0 = time.time()
while time.time() - t0 < DUR and hits < 3:
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": "pause_emulator", "arguments": {}}}, port=PORT)
    txt = json.dumps(r) if r else ""
    if "Already paused" in txt or "Paused" in txt:
        st = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                          "params": {"name": "read_cpu_state", "arguments": {}}}, port=PORT)
        sc = st.get("result", {}).get("structuredContent", {}) if st else {}
        if sc.get("IP") == 0x977F - 0x17E0 + 0x17E0:  # ip is offset within CS? check raw
            pass
        ip = sc.get("IP")
        # oracle IP appears to be the raw offset (0x977F) per earlier probes
        if ip in (0x977F, 0x977F - 0x17E0):
            hits += 1
            ds, es = sc.get("DS"), sc.get("ES")
            print(f"--- hit #{hits} at {time.time()-t0:.0f}s: DS={ds:04X} ES={es:04X} IP={ip:X}")
            # window words in engine window (SS=0xD48)
            for w in (0x5FD7, 0x5FD9, 0x5FEC, 0x5FEE, 0x5FF0, 0x5FF4):
                raw = readmem(0xD48, w, 2)
                print(f"  [{w:04X}] = {raw}")
            # sample source & dest extents
            for name, seg in (("src DS", ds), ("dst ES", es)):
                total_nz = 0
                for off in (0, 0x1000, 0x4000, 0x8000, 0xC000, 0xF000, 0xF900):
                    chunk = readmem(seg, off, 256)
                    n = nzcount(chunk)
                    total_nz += n
                    if n:
                        print(f"  {name} @{off:04X}: {n}/128 words nonzero: {chunk[:32]}")
                print(f"  {name}: sampled nonzero bytes={total_nz}")
        mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": "resume_emulator", "arguments": {}}}, port=PORT)
    time.sleep(0.3)
print(f"done, {hits} hits")