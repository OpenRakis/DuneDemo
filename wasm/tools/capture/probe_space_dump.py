"""Detect the oracle space window (FB nz ~2906) and dump FB + heap window there.

Settles star-data provenance: are the sparse stars a loaded resource in the heap
window (30D4), or procedural? Dumps FB A000:0000-F9FF and heap 30D4:0000-FFFF
when nz is in the space band, plus a second dump a few seconds later.

usage: python probe_space_dump.py <port> <out_prefix> [wait_sec] [nz_lo] [nz_hi]
"""
import sys, os, time, json

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle  # noqa: E402

port = sys.argv[1] if len(sys.argv) > 1 else "3778"
prefix = sys.argv[2] if len(sys.argv) > 2 else r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\spacedump"
wait_sec = float(sys.argv[3]) if len(sys.argv) > 3 else 400.0
nz_lo = int(sys.argv[4]) if len(sys.argv) > 4 else 2700
nz_hi = int(sys.argv[5]) if len(sys.argv) > 5 else 3100

o = Oracle(f"http://localhost:{port}/mcp")


def read_seg(segment, length=0x10000):
    """Read `length` bytes from segment:0 via 4096-byte MCP reads; return bytes."""
    out = bytearray()
    off = 0
    while off < length:
        ln = min(4096, length - off)
        r = o.call("read_memory", {"segment": segment, "offset": off, "length": ln})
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
        if not isinstance(data, (bytes, bytearray)):
            raise RuntimeError(f"read_memory seg={segment:04X} off={off} returned {str(r)[:120]}")
        out += data
        off += ln
    return bytes(out)


def fb_nz():
    nz = 0
    for chunk in range(16):
        r = o.call("read_memory", {"segment": 0xA000, "offset": chunk * 4096, "length": 4096})
        data = None
        if isinstance(r, dict):
            for k in ("Data", "data", "bytes", "hex", "content"):
                if k in r:
                    data = r[k]
                    break
        if isinstance(data, str):
            data = bytes.fromhex(data)
        if isinstance(data, (bytes, bytearray)):
            nz += sum(1 for b in data if b)
    return nz


t0 = time.time()
detected = False
second_dumped = False
detect_t = 0.0
while time.time() - t0 < wait_sec:
    try:
        nz = fb_nz()
    except Exception as e:
        print("nz fail:", e)
        time.sleep(1)
        continue
    ts = time.time() - t0
    if nz_lo <= nz <= nz_hi and not detected:
        detected = True
        detect_t = ts
        print(f"[t={ts:.2f}] SPACE window detected nz={nz}; dumping FB + heap 30D4 + win 2134")
        try:
            fb = read_seg(0xA000, 0x10000)
            with open(prefix + "_fb.bin", "wb") as fh:
                fh.write(fb)
            heap = read_seg(0x30D4, 0x10000)
            with open(prefix + "_heap30D4.bin", "wb") as fh:
                fh.write(heap)
            win = read_seg(0x2134, 0x10000)
            with open(prefix + "_win2134.bin", "wb") as fh:
                fh.write(win)
            print(f"  dumped fb={len(fb)} heap={len(heap)} win={len(win)}")
        except Exception as e:
            print("  dump fail:", e)
    elif detected and not second_dumped and ts - detect_t >= 6.0:
        second_dumped = True
        try:
            fb = read_seg(0xA000, 0x10000)
            with open(prefix + "_fb2.bin", "wb") as fh:
                fh.write(fb)
            print(f"[t={ts:.2f}] second FB dump (6s later)")
        except Exception as e:
            print("  dump2 fail:", e)
    if detected and second_dumped:
        break
    time.sleep(0.5)

if not detected:
    print("space window NOT detected in", wait_sec, "s")
else:
    print("done")