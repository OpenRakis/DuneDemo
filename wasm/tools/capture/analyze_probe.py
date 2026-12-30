import json
from collections import Counter

def words(hexstr):
    return [int(hexstr[i:i+4], 16) for i in range(0, len(hexstr), 4)]

lines = [json.loads(l) for l in open(r'logs\captures\ora_bp_probe.jsonl')]
print('hits:', len(lines))
prev = None
ids = []
r1s = []
for i, h in enumerate(lines):
    st = words(h['stack'])  # word k at ESP + (2k-8); ESP+0 = words[4]
    idw = st[4]
    ret = st[5]
    dx = st[6]
    bx = st[7]
    r1 = st[8]
    ids.append(idw); r1s.append(r1)
    dt = h['t'] - prev if prev is not None else 0.0
    prev = h['t']
    print(f"{i:3d} t={h['t']:8.1f} dt={dt:6.1f} id={idw:#06x} ret={ret:#06x} DX={dx:#06x} BX={bx:#06x} R1={r1:#06x} DS={h['regs']['DS']:#06x} EAX={h['regs']['EAX']:#06x} ECX={h['regs']['ECX']:#06x} EDI={h['regs']['EDI']:#06x} ESI={h['regs']['ESI']:#06x}")

print('id sequence:', [hex(x) for x in ids])
print('R1 sequence:', [hex(x) for x in r1s])

base = None
changed = 0
for i, h in enumerate(lines):
    static = words(h['static'])
    if base is None:
        base = static
    else:
        diffs = [(k, base[k], v) for k, v in enumerate(static) if base[k] != v]
        if diffs:
            changed += 1
            if changed <= 3:
                print(f'hit {i}: static changed at {len(diffs)} words')
                for k, a, b in diffs[:30]:
                    print(f'   SS:{0x1400 + 2*k:#06x}  {a:#06x} -> {b:#06x}')
print('hits with static change:', changed, 'of', len(lines)-1)