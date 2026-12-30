"""Scan the oracle's buffer windows (0x30D4, 0x2134, 0xA000, heap blocks)
for nonzero density at several offsets. usage: python -X utf8 oracle_scan_windows.py [port]"""
import sys, json
import mcpcli

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
mcpcli.handshake(PORT)

def read_mem(seg, off, length):
    r = mcpcli.post({'jsonrpc': '2.0', 'id': 1, 'method': 'tools/call',
                     'params': {'name': 'read_memory',
                                'arguments': {'segment': seg, 'offset': off, 'length': length}}}, port=PORT)
    if r is None or 'error' in (r or {}):
        return None
    sc = r.get('result', {}).get('structuredContent') or {}
    data = sc.get('Data') or sc.get('data') or ''
    try:
        return bytes.fromhex(data)
    except ValueError:
        return None

def nz(b):
    return sum(1 for x in b if x)

windows = [
    (0x30D4, '[5FEC]/[5FEE] A-buffer'),
    (0x2134, '[5FF4] B-buffer'),
    (0xA000, 'FB'),
    (0x9746, 'heap data (repro seg)'),
]
for seg, name in windows:
    total = 0
    parts = []
    for off in (0, 0x1000, 0x7D00, 0xF000, 0xF900):
        b = read_mem(seg, off, 512)
        if b is None:
            parts.append(f'{off:#06x}:ERR')
            continue
        c = nz(b)
        total += c
        parts.append(f'{off:#06x}:{c}/512')
    print(f'{name} seg={seg:#06x} linear={seg*16:#07x} -> ' + ' '.join(parts))

# Also: what does the oracle's own heap-top/slot state say?
for off in (0x54AC, 0x54AE, 0x54B0, 0x5FD7, 0x5FD9, 0x5FEC, 0x5FEE, 0x5FF0, 0x5FF4):
    b = read_mem(0xD48, off, 2)
    if b and len(b) >= 2:
        print(f'[5{off-0x5F00:02X}]={b[0] | (b[1] << 8):#06x}', end='  ')
print()