import re, sys, glob

src = sys.argv[1] if len(sys.argv) > 1 else 'wasm/tools/capture/logs_console4.txt'
txt = open(src, encoding='utf8', errors='replace').read()
lines = [l for l in txt.splitlines() if 'heapTrace' in l]
print('telemetry lines:', len(lines))
for i, l in enumerate(lines):
    m = re.search(r'heapTrace=\[(.*)\]', l)
    seg = m.group(1) if m else l[-400:]
    parts = seg.split(' | ')
    print(f'=== telem {i}: {len(parts)} entries')
    for p in parts:
        print('   ', p[:250])