import sys, json
sys.path.insert(0, '..')
from mcp_oracle import Oracle

o = Oracle()
print('remove BP6:', str(o.call('remove_breakpoint', {'id': '6'}))[:80])
print('BPs now:', str(o.call('list_breakpoints'))[:120])

# Disasm the routine around 1CFC:2C1F backwards to find its entry.
print('=== 1CFC:2B80..2C45 ===')
d = o.call('read_disassembly', {'segment': 0x1CFC, 'offset': 0x2B80, 'instructionCount': 56})
ins = d.get('Instructions', d) if isinstance(d, dict) else d
for i in ins:
    off = i['Address']['Offset'] if isinstance(i.get('Address'), dict) else i.get('Offset', 0)
    print('%04X  %-12s %s' % (off, i.get('Bytes', ''), i.get('Assembly', '')))