import sys, collections

path = r'logs\captures\repro-tel\fbdump.jsonl'
by_sec = collections.defaultdict(dict)  # sec -> part -> hex
with open(path, encoding='utf-8', errors='replace') as fh:
    for line in fh:
        s = line.strip()
        if not s.startswith('[fbdump] '):
            continue
        body = s[len('[fbdump] '):]
        # body: clock=N sec=S part=P/T <hex>
        try:
            hdr, hexpart = body.rsplit(' ', 1)
        except ValueError:
            continue
        fields = dict(kv.split('=', 1) for kv in hdr.split(' ') if '=' in kv)
        sec = int(fields.get('sec', -1))
        part = int(fields.get('part', '0/1').split('/')[0])
        by_sec[sec][part] = hexpart

def rebuild(parts):
    if not parts:
        return None
    n = max(parts) + 1
    hx = ''.join(parts.get(i, '') for i in range(n))
    data = bytes.fromhex(hx)
    return data

print("secs with non-zero FB:")
for sec in sorted(by_sec):
    data = rebuild(by_sec[sec])
    if data is None:
        continue
    nz = sum(1 for b in data if b)
    if nz:
        print(f"  sec={sec} nonzero={nz} len={len(data)}")

def rowprofile(data):
    # 200 rows x 320 cols
    for r in range(200):
        row = data[r*320:(r+1)*320]
        nz = sum(1 for b in row if b)
        vals = sorted(set(row))
        print(f"row {r:3d}: nz={nz:3d} vals={vals[:8]}{'...' if len(vals)>8 else ''}")

target = int(sys.argv[1]) if len(sys.argv) > 1 else None
if target is not None:
    data = rebuild(by_sec[target])
    if data:
        print(f"--- row profile sec={target} ---")
        rowprofile(data)