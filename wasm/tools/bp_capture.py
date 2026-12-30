import sys, json, time
sys.path.insert(0, r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools')
from mcp_oracle import Oracle

o = Oracle()
cpu = o.call('read_cpu_state')
g = {k: cpu[k] for k in ('EAX','EBX','ECX','EDX','ESI','EDI','ESP','EBP','CS','DS','ES','SS','IP')}
print('regs:', json.dumps({k: hex(v) for k, v in g.items()}))
es, di, ax = g['ES'], g['EDI'], g['EAX']
print('ES=%04X DI=%04X AX(id)=%04X' % (es, di, ax))
# word at ES:DI (the 94E5 compare operand)
m = o.call('read_memory', {'segment': es, 'offset': di, 'length': 16})
data = bytes.fromhex(m['Data']) if isinstance(m, dict) and 'Data' in m else b''
print('ES:DI bytes:', data.hex(' '))
if len(data) >= 2:
    print('word ES:DI = 0x%04X  (cmp >2? %s)' % (data[0] | data[1] << 8, (data[0] | data[1] << 8) > 2))
# table entry for id=AX at DS:5E63+4*AX (DS=0x0D48)
ds = g['DS']
ent = o.call('read_memory', {'segment': ds, 'offset': (0x5E63 + 4 * ax) & 0xFFFF, 'length': 4})
ed = bytes.fromhex(ent['Data']) if isinstance(ent, dict) and 'Data' in ent else b''
print('table[%d] @%04X:%04X bytes:' % (ax, ds, (0x5E63 + 4 * ax) & 0xFFFF), ed.hex(' '))
# engine words
for addr in (0x3E0C, 0x54AC, 0x54AE, 0x54B0, 0x5FD7, 0x5FD9, 0x5FDB):
    w = o.call('read_memory', {'segment': ds, 'offset': addr, 'length': 2})
    d = bytes.fromhex(w['Data']) if isinstance(w, dict) and 'Data' in w else b''
    print('  [%04X] = 0x%04X' % (addr, d[0] | d[1] << 8 if len(d) >= 2 else 0))
print('cycles:', cpu.get('Cycles'))