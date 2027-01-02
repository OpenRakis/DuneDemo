"""probe_space_es.py — oracle ground truth for the space-scene starfill.

Polls the oracle FB nz count; when a space window (nz~target) is seen it captures:
  * CPU state at the moment of capture (ES/DS/CS/IP — decimal decode trap noted)
  * a heap-window sample at ES:0..ES:0x3FFF (does the heap hold star bytes?)
  * the A000 FB nz count and a sample of FB offsets around the first star run

Usage: python -X utf8 probe_space_es.py [port] [target_nz] [max_wait_s]
"""
import sys, time, os, json
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mcp_oracle import Oracle, read_mem

port = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
target_nz = int(sys.argv[2], 0) if len(sys.argv) > 2 else 2906
max_wait = int(sys.argv[3]) if len(sys.argv) > 3 else 400
tol = int(sys.argv[4]) if len(sys.argv) > 4 else 64

o = Oracle(url=f"http://127.0.0.1:{port}/mcp")

def frame_nz():
    nz = 0
    for off in range(0, 0xFA00, 4096):
        nz += sum(1 for b in read_mem(o, 0xA000, off, 4096) if b)
    return nz

t0 = time.time()
seen = 0
last_nz = None
while time.time() - t0 < max_wait:
    try:
        nz = frame_nz()
        o.call("resume_emulator")  # read_memory leaves it paused; keep the demo moving
    except Exception as e:
        print("read err:", e, flush=True); time.sleep(2); continue
    el = time.time() - t0
    if nz != last_nz:
        print(f"t={el:6.1f} nz={nz}", flush=True)
        last_nz = nz
    if abs(nz - target_nz) <= tol:
        seen += 1
        print(f"t={el:6.1f} *** SPACE WINDOW nz={nz} — probing ES/heap ***", flush=True)
        # CPU state (decimal trap: MCP returns CS/DS/ES/IP decimal)
        try:
            st = o.call("read_cpu_state")
            sc = st.get("structuredContent", st) if isinstance(st, dict) else {}
            keep = {k: v for k, v in sc.items() if k.upper() in
                    ("CS","DS","ES","SS","IP","AX","BX","CX","DX","SI","DI","BP","SP")}
            print("  cpu:", {k: (v if not isinstance(v, int) or v > 0xFFFF else hex(v))
                             for k, v in keep.items()}, flush=True)
            es = int(keep.get("ES", 0))
            # heap sample at ES:0..0x3FFF in 4KB chunks
            if es and es != 0xA000:
                nzheap = 0; sample = bytearray()
                for off in range(0, 0x4000, 4096):
                    d = read_mem(o, es, off, 4096)
                    nzheap += sum(1 for b in d if b)
                    if off < 0x100:
                        sample += d
                print(f"  heap ES={hex(es)}:0..0x3FFF nz={nzheap}", flush=True)
                print(f"  heap ES:{0:04X} first 128: {bytes(sample[:128]).hex()}", flush=True)
            # FB: first-run offsets + row profile
            rows = {}
            for off in range(0, 0xFA00, 4096):
                d = read_mem(o, 0xA000, off, 4096)
                for i, b in enumerate(d):
                    if b:
                        rows.setdefault(off + i, b)
            offs = sorted(rows)
            print(f"  fb nz addrs={len(offs)} first={hex(offs[0]) if offs else None} "
                  f"last={hex(offs[-1]) if offs else None}", flush=True)
            if offs:
                run = [offs[0]]
                for a in offs[1:200]:
                    if a - run[-1] <= 4:
                        run.append(a)
                    else:
                        break
                print(f"  first consecutive run: {len(run)} from {hex(run[0])} "
                      f"vals={[rows[a] for a in run[:20]]}", flush=True)
        except Exception as e:
            print("  probe failed:", e, flush=True)
        o.call("resume_emulator")
        if seen >= 1:
            break
        time.sleep(8)
    o.call("resume_emulator")
    time.sleep(1)
print("done, hits:", seen, flush=True)