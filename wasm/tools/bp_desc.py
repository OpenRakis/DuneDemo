import sys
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
# descriptor table pointers (42A7): read 128 words
d = read(ds, 0x42A7, 128 * 2)
ws = [d[i] | d[i+1] << 8 for i in range(0, len(d) - 1, 2)]
print('42A7[0..15]:', ' '.join('%04X' % w for w in ws[:16]))
print('42A7[64..79]:', ' '.join('%04X' % w for w in ws[64:80]))
print('42A7[96..127]:', ' '.join('%04X' % w for w in ws[96:128]))

# descriptor region: DS:0x3FD5 .. 0x42A7 (the table itself starts at 42A7)
# dump first 8 descriptors as bytes
base = ws[0]
print('descriptor base DS:%04X' % base)
d = read(ds, base, 160)
for i in range(0, 160, 16):
    print('  DS:%04X  %s' % (base + i, d[i:i+16].hex(' ')))

# DOS file handles: is the demo reading files at runtime?
try:
    fh = o.call('read_dos_file_handle_table')
    print('file handles:', fh)
except Exception as e:
    print('file handles err:', e)
try:
    st = o.call('read_dos_state')
    print('dos state keys:', list(st.keys()) if isinstance(st, dict) else st)
    if isinstance(st, dict):
        for k in ('files', 'openFiles', 'handles', 'devices'):
            if k in st:
                print(k, ':', st[k])
except Exception as e:
    print('dos state err:', e)