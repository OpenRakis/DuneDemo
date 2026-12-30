"""Pure-python PNG analysis: decode 8-bit RGB/RGBA PNG, print row profiles."""
import sys, zlib, struct

def read_png(path):
    d = open(path, 'rb').read()
    assert d[:8] == b'\x89PNG\r\n\x1a\n'
    pos = 8; idat = b''; pal = None; plte = None; trns = None
    w = h = bitd = ct = None
    while pos < len(d):
        ln = struct.unpack('>I', d[pos:pos+4])[0]; typ = d[pos+4:pos+8]
        data = d[pos+8:pos+8+ln]; pos += 12 + ln
        if typ == b'IHDR':
            w, h, bitd, ct, comp, filt, inter = struct.unpack('>IIBBBBB', data)
            assert inter == 0
        elif typ == b'PLTE': plte = data
        elif typ == b'IDAT': idat += data
        elif typ == b'IEND': break
    raw = zlib.decompress(idat)
    nch = {0:1, 2:3, 3:1, 4:2, 6:4}[ct]
    bpp = nch * bitd // 8
    stride = w * nch * bitd // 8
    out = bytearray(w*h*nch)
    prev = bytearray(stride)
    p = 0
    for y in range(h):
        f = raw[p]; p += 1
        line = bytearray(raw[p:p+stride]); p += stride
        if f == 0: pass
        elif f == 1:
            for i in range(bpp, stride): line[i] = (line[i] + line[i-bpp]) & 255
        elif f == 2:
            for i in range(stride): line[i] = (line[i] + prev[i]) & 255
        elif f == 3:
            for i in range(stride):
                a = line[i-bpp] if i >= bpp else 0
                line[i] = (line[i] + ((a + prev[i]) >> 1)) & 255
        elif f == 4:
            for i in range(stride):
                a = line[i-bpp] if i >= bpp else 0
                b = prev[i]; c = prev[i-bpp] if i >= bpp else 0
                pp = a + b - c
                pa, pb, pc = abs(pp-a), abs(pp-b), abs(pp-c)
                pr = a if (pa <= pb and pa <= pc) else (b if pb <= pc else c)
                line[i] = (line[i] + pr) & 255
        out[y*stride:(y+1)*stride] = line
        prev = line
    return w, h, nch, bytes(out), plte, ct

def px(out, w, nch, x, y, plte, ct):
    if ct == 3:
        i = out[y*w + x] * 3
        return (plte[i], plte[i+1], plte[i+2])
    i = (y*w + x)*nch
    return tuple(out[i:i+3])

if __name__ == '__main__':
    path = sys.argv[1]
    w, h, nch, out, plte, ct = read_png(path)
    print(f'{w}x{h} ct={ct}')
    # classify each row: dominant colors
    from collections import Counter
    for y in range(0, h, 1):
        c = Counter()
        for x in range(0, w, 4):
            r, g, b = px(out, w, nch, x, y, plte, ct)
            c[(r//32, g//32, b//32)] += 1
        top = c.most_common(2)
        if len(sys.argv) > 2:
            print(y, top)