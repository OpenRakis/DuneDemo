"""Resolve resource ids -> file names using the verbatim 42A7 directory
extracted from the target EXE (ResourceDirectoryData.cs)."""
import re, sys

src = open(r'wasm\DuneRepro\DuneRepro\Engine\Runtime\ResourceDirectoryData.cs', encoding='utf-8').read()
# Extract the Bytes initializer block, skipping // DS:0xXXXX comment lines
m = re.search(r'Bytes\s*=\s*\{(.*?)\};', src, re.S)
body = '\n'.join(l for l in m.group(1).splitlines() if not l.strip().startswith('//'))
vals = [int(x, 16) for x in re.findall(r'0x([0-9A-Fa-f]{2})', body)]
DS_BASE = 0x3E80
blob = bytes(vals)
print(f'directory blob: {len(blob)} bytes, DS {DS_BASE:#06x}..{DS_BASE+len(blob)-1:#06x}')

def ds_word(off):
    return blob[off - DS_BASE] | (blob[off - DS_BASE + 1] << 8)

def cstr(off):
    end = blob.index(0, off - DS_BASE)
    return blob[off - DS_BASE:end].decode('ascii', 'replace')

# 42A7 word table: table[i] = record offset of resource i
TABLE = 0x42A7
n_entries = (len(blob) - (TABLE - DS_BASE)) // 2
print(f'42A7 table words available: {n_entries}')

ids = sorted({int(a, 0) for a in sys.argv[1:]}) or list(range(0, 62))
for i in ids:
    try:
        rec = ds_word(TABLE + 2 * i)
        name = cstr(rec + 2)  # record = {size:uint16, ASCIIZ name}
        size = ds_word(rec)
        print(f'id {i:3d} ({i:#04x}): record DS:{rec:#06x} size={size:#06x} name={name!r}')
    except Exception as e:
        print(f'id {i:3d} ({i:#04x}): ERROR {e}')