import sys, time
sys.path.insert(0, '..')
from mcp_oracle import Oracle, read_mem

# Monitor FB non-zero count every second (no BP -> normal demo speed) to map
# the scene sequence and locate the space window (nz~2906).
o = Oracle()
DUR = float(sys.argv[1]) if len(sys.argv) > 1 else 280.0

def fb_nz():
    n = 0
    for off in range(0, 0xFA00, 4096):
        n += sum(1 for b in read_mem(o, 0xA000, off, 4096) if b)
    return n

start = time.time()
prev = None
o.call("resume_emulator")  # ensure the demo is actually running (fresh --Debug start pauses)
with open('nz_monitor.log', 'w') as f:
    while time.time() - start < DUR:
        n = fb_nz()
        o.call("resume_emulator")  # read_memory leaves the emulator paused; keep it running
        t = time.time() - start
        f.write(f'{t:.1f} {n}\n'); f.flush()
        if n != prev:
            print(f't={t:.1f} nz={n}', flush=True)
            prev = n
        time.sleep(1.0)
print('done', flush=True)