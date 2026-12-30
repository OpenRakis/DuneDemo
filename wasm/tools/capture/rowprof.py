import sys, zlib, struct, os
sys.stdout.reconfigure(encoding='utf-8', errors='replace')

def load(p):
    d = open(p, 'rb').read()
    pos = 8; idat = b''; w = h = 0; bd = ct = 0
    while pos < len(d):
        ln = struct.unpack('>I', d[pos:pos+4])[0]; typ = d[pos+4:pos+8]; data = d[pos+8:pos+8+ln]
        if typ == b'IHDR': w, h, bd, ct = struct.unpack('>IIBB', data[:10])
        elif typ == b'IDAT': idat += data
        pos += 12 + ln
    raw = zlib.decompress(idat)
    ch = 4 if ct == 6 else 3
    stride = w * ch
    out = bytearray(h * stride); prev = bytearray(stride)
    i = 0
    for y in range(h):
        f = raw[i]; i += 1
        line = bytearray(raw[i:i+stride]); i += stride
        if f == 1:
            for x in range(ch, stride): line[x] = (line[x] + line[x-ch]) & 255
        elif f == 2:
            for x in range(stride): line[x] = (line[x] + prev[x]) & 255
        elif f == 3:
            for x in range(stride):
                a = line[x-ch] if x >= ch else 0
                line[x] = (line[x] + ((a + prev[x]) >> 1)) & 255
        elif f == 4:
            for x in range(stride):
                a = line[x-ch] if x >= ch else 0; b = prev[x]; c = prev[x-ch] if x >= ch else 0
                pp = a + b - c; pa = abs(pp-a); pb = abs(pp-b); pc = abs(pp-c)
                pr = a if (pa <= pb and pa <= pc) else (b if pb <= pc else c)
                line[x] = (line[x] + pr) & 255
        out[y*stride:(y+1)*stride] = line; prev = line
    return w, h, ch, bytes(out)

def profile(p):
    w, h, ch, px = load(p)
    rows = []
    for y in range(h):
        r = g = b = 0
        for x in range(w):
            o = y*w*ch + x*ch
            r += px[o]; g += px[o+1]; b += px[o+2]
        rows.append((r//w, g//w, b//w))
    return rows

def summarize(rows, tol=6):
    groups = []
    for r in rows:
        if groups and all(abs(a-b) < tol for a, b in zip(groups[-1][0], r)):
            groups[-1][1] += 1
        else:
            groups.append([r, 1])
    return [(cnt, avg) for avg, cnt in groups]

if __name__ == '__main__':
    for p in sys.argv[1:]:
        print('==', p)
        for cnt, avg in summarize(profile(p)):
            print(f'   x{cnt:3d} {avg}')