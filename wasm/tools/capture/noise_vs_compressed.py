import glob, os, re

LOG = 'wasm/tools/capture/logs_console4.txt'
parts = {}  # sec -> {part: bytes}
with open(LOG, encoding='utf8', errors='replace') as fh:
    for l in fh:
        m = re.search(r'\[fbdump\] clock=\d+ sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)', l)
        if m:
            h = m.group(3)
            if len(h) % 2:
                h += '0'
            parts.setdefault(int(m.group(1)), {})[int(m.group(2))] = bytes.fromhex(h)

files = {os.path.basename(p).lower(): open(p, 'rb').read() for p in glob.glob('dunedemo/*.sqz')}
for sec in sorted(parts):
    if sec < 13:
        continue
    hits = []
    for part, b in sorted(parts[sec].items()):
        probe = b[8:8 + 64] if len(b) > 72 else b
        for name, data in files.items():
            idx = data.find(probe)
            if idx >= 0:
                hits.append((part, name, idx))
    print(f'sec={sec} compressed-stream hits: {hits[:8]}')