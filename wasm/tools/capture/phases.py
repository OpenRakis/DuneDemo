import re, sys

log = sys.argv[1] if len(sys.argv) > 1 else 'logs/captures/wasm-obs6.log'
phases = []
frames = 0
last_fb = None
for ln in open(log, encoding='utf-8', errors='replace'):
    if '[frame]' in ln:
        frames += 1
    m = re.search(r'phase=(\w+) cursor=(\d+)', ln)
    if m:
        key = m.group(1)
        if not phases or phases[-1][0] != key:
            phases.append((key, int(m.group(2))))
    mfb = re.search(r'fb=(\d+)', ln)
    if mfb:
        last_fb = int(mfb.group(1))
print('frame exports:', frames, ' last fb:', last_fb)
print('phase runs:', len(phases))
for p, c in phases[-40:]:
    print(p, c)