import sys, collections, threading
from concurrent.futures import ThreadPoolExecutor
sys.path.insert(0, r'wasm\tools\capture')
import mcpclient as m

m.handshake()

targets = [b'VIRGIN', b'GAMES', b'CRYO', b'production', b'DUNE DUNE', b'Interactive']
LIMIT_SEG = 0xA000  # segments 0x0000..0x9FFF -> linear first 640K
CH = 4096
found = collections.defaultdict(list)
lock = threading.Lock()

def scan_seg(seg):
    for attempt in range(3):
        r = m.call('read_memory', {'segment': seg, 'offset': 0, 'length': CH})
        if isinstance(r, dict) and isinstance(r.get('Data'), str):
            data = bytes.fromhex(r['Data'])
            for t in targets:
                i = data.find(t)
                while i >= 0:
                    with lock:
                        found[t].append(seg * 16 + i)
                    i = data.find(t, i + 1)
            return True
    with lock:
        found[b'__fails'].append(seg)
    return False

segs = list(range(0, LIMIT_SEG, 0x100))
with ThreadPoolExecutor(max_workers=8) as ex:
    for done, ok in enumerate(ex.map(scan_seg, segs), 1):
        if done % 64 == 0:
            print(f'{done}/{len(segs)}', flush=True)

for t in targets:
    hits = sorted(found.get(t, []))
    print(t.decode(), len(hits), [hex(h) for h in hits[:24]])
print('fail segs:', found.get(b'__fails', []))