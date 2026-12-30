import sys, re
sys.path.insert(0, r'wasm\tools\capture')
import mcpclient as m
m.handshake()

targets = [b'VIRGIN', b'GAMES', b'CRYO', b'production', b'DUNE DUNE']
LIMIT = 0xA0000  # first 640 KB conventional
CH = 4096
found = {t: [] for t in targets}
overlap = 16
prev_tail = b''
hits_by_seg = {}
for seg in range(0, LIMIT, 0x100):
    r = None
    for attempt in range(5):
        r = m.call('read_memory', {'segment': seg, 'offset': 0, 'length': CH})
        if isinstance(r, dict) and isinstance(r.get('Data'), str):
            break
    if r is None or not isinstance(r.get('Data'), str):
        print('read fail at seg', hex(seg), str(r)[:120]); continue
    data = bytes.fromhex(r['Data'])
    for t in targets:
        i = data.find(t)
        while i >= 0:
            found[t].append(seg * 16 + i)
            i = data.find(t, i + 1)

for t, hits in found.items():
    print(t.decode(), len(hits), [hex(h) for h in hits[:20]])