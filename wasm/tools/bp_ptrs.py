import sys, json
sys.path.insert(0, r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools')
from mcp_oracle import Oracle

o = Oracle()
print('pause:', o.call('pause_emulator'))
ds = 0x0D48

def word(addr):
    m = o.call('read_memory', {'segment': ds, 'offset': addr & 0xFFFF, 'length': 2})
    d = bytes.fromhex(m['Data']) if isinstance(m, dict) and 'Data' in m else b''
    return d[0] | d[1] << 8 if len(d) >= 2 else None

for addr in (0x440C, 0x4418, 0x4454, 0x5FF0, 0x5FD7, 0x5FD9, 0x3E0C, 0x3DFC, 0x52F4, 0x54C0):
    w = word(addr)
    print('[%04X] = 0x%04X' % (addr, w if w is not None else 0))

# far pointers are word pairs: [A]=offset, [A+2]=segment
for addr in (0x440C, 0x4418, 0x4454):
    off = word(addr); seg = word(addr + 2)
    print('far ptr @%04X -> %04X:%04X' % (addr, seg or 0, off or 0))

# what is at 5FF0 region: read words 5FE0..600F
m = o.call('read_memory', {'segment': ds, 'offset': 0x5FE0, 'length': 48})
d = bytes.fromhex(m['Data']) if isinstance(m, dict) and 'Data' in m else b''
ws = [d[i] | d[i+1] << 8 for i in range(0, len(d) - 1, 2)]
for i, w in enumerate(ws):
    print('  [%04X] = 0x%04X' % (0x5FE0 + i * 2, w))