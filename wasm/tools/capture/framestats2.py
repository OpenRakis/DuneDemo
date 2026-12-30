import os, struct, zlib, sys

def parse(p):
    b = open(p, 'rb').read()
    i = 8; idat = b''; ihdr = None
    while i + 8 <= len(b):
        ln = struct.unpack('>I', b[i:i+4])[0]; typ = b[i+4:i+8]
        if typ == b'IHDR': ihdr = struct.unpack('>II', b[i+8:i+16])
        if typ == b'IDAT': idat += b[i+8:i+8+ln]
        i += 12 + ln
    w, h = ihdr
    raw = zlib.decompress(idat)
    stride = 1 + w*3
    rows = [raw[y*stride+1:(y+1)*stride] for y in range(h)]
    return w, h, rows

def stats(p):
    w, h, rows = parse(p)
    nonzero = sum(1 for r in rows if any(r))
    cols = set()
    for r in rows[::10]:
        for x in range(0, w*3, 3):
            cols.add((r[x], r[x+1], r[x+2]))
    return nonzero, h, len(cols)

d = sys.argv[1] if len(sys.argv) > 1 else 'logs/captures/desktop-tranche'
for f in sorted(os.listdir(d)):
    if f.endswith('.png'):
        nz, h, nc = stats(os.path.join(d, f))
        print(f, 'nonzeroRows=%d/%d' % (nz, h), 'colors~%d' % nc)