import sys, os
sys.path.insert(0, r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools')
from mcp_oracle import Oracle

o = Oracle()
print('pause:', o.call('pause_emulator'))

def read(seg, off, ln):
    m = o.call('read_memory', {'segment': seg, 'offset': off & 0xFFFF, 'length': ln})
    if isinstance(m, dict) and 'Data' in m:
        return bytes.fromhex(m['Data'])
    return b''

ds = 0x0D48
# Read the whole 42A7 table region generously: DS:0x42A7 .. 0x4400
d = read(ds, 0x42A7, 0x160)
ws = [d[i] | d[i+1] << 8 for i in range(0, len(d) - 1, 2)]
print('table words 0..111:')
for i in range(0, 112, 16):
    print('  [%2d..%2d]: %s' % (i, i+15, ' '.join('%04X' % w for w in ws[i:i+16])))

# For each table entry that looks like a descriptor pointer (0x3E00..0x4400), read the descriptor
print('\ndescriptors:')
seen = set()
for i, w in enumerate(ws[:96]):
    if 0x3E00 <= w < 0x4400 and w not in seen:
        seen.add(w)
        d2 = read(ds, w, 24)
        size = d2[0] | d2[1] << 8
        name = d2[2:d2.index(0, 2)] if 0 in d2[2:] else d2[2:]
        exists = os.path.exists(os.path.join(r'C:\Users\noalm\source\repos\DuneDemo\dunedemo', name.decode('ascii', 'replace').upper()))
        print('  id?>%2d desc@%04X size=%5d name=%-14s disk=%s' % (i, w, size, name.decode('ascii', 'replace'), exists))