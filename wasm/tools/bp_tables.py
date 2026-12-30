import sys
sys.path.insert(0, r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools')
from mcp_oracle import Oracle

o = Oracle()
print('pause:', o.call('pause_emulator'))
st = o.call('read_cpu_state')
print('cpu:', {k: st[k] for k in st if k.lower() in ('cs','ds','es','ss','ip','sp','bp','si','di','ax','bx','cx','dx') } if isinstance(st, dict) else st)

def read(seg, off, ln):
    m = o.call('read_memory', {'segment': seg, 'offset': off & 0xFFFF, 'length': ln})
    if isinstance(m, dict) and 'Data' in m:
        return bytes.fromhex(m['Data'])
    return b''

ds = 0x0D48
# gate/status words
for a in (0x54AC, 0x54AE, 0x54B0, 0x54B6, 0x54BD, 0x52F4, 0x3E0C):
    d = read(ds, a, 2)
    print('[DS:%04X] = 0x%04X' % (a, d[0] | d[1] << 8 if len(d) >= 2 else 0))

# 42A7 table: 96 words (ids 0..95)
d = read(ds, 0x42A7, 96 * 2)
ws = [d[i] | d[i+1] << 8 for i in range(0, len(d) - 1, 2)]
nz = [(i, w) for i, w in enumerate(ws) if w != 0]
print('42A7 table: %d nonzero of %d' % (len(nz), len(ws)))
print('  first 32:', ' '.join('%04X' % w for w in ws[:32]))
print('  nonzero idx:', nz[:40])

# block directory CS:[0xB435] — read 0x120 bytes from CS:0xB435
d = read(0x017E, 0xB435, 0x120)
print('CS:B435 bytes:', d[:0x40].hex(' '))
ws = [d[i] | d[i+1] << 8 for i in range(0, len(d) - 1, 2)]
print('CS:B435 words:', ' '.join('%04X' % w for w in ws[:24]))

# what the alloc-path BA15 returned last time: block at 0x9630:0
d = read(0x9630, 0, 64)
print('block@9630:0:', d.hex(' '))