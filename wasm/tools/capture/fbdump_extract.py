import glob, os, re
import numpy as np

LOG = 'wasm/tools/capture/logs_console4.txt'
fb_by_sec = {}
pal_by_sec = {}
with open(LOG, encoding='utf8', errors='replace') as fh:
    for l in fh:
        m = re.search(r'\[fbdump\] clock=\d+ sec=(\d+) part=(\d+)/16 ([0-9A-F]+)', l)
        if m:
            sec = int(m.group(1)); part = int(m.group(2))
            fb_by_sec.setdefault(sec, bytearray(64000))
            b = bytes.fromhex(m.group(3))
            fb_by_sec[sec][part * 4000:(part + 1) * 4000] = b
            continue
        m = re.search(r'\[fbpal\] clock=\d+ sec=(\d+) len=\d+ ([0-9A-F]+)', l)
        if m:
            pal_by_sec[int(m.group(1))] = bytes.fromhex(m.group(2))

print('secs:', sorted(fb_by_sec))
# stats per sec
for sec in sorted(fb_by_sec):
    a = np.frombuffer(bytes(fb_by_sec[sec]), dtype=np.uint8)
    nz = int((a != 0).sum())
    print(f'sec={sec} nonzero={nz}')