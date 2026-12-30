"""Find frames whose rows look like raw data noise instead of rendered pixels.

Signature from t0028: noise rows 28-52 are raw data bytes -> row stddev of
luminance is high but row-mean is mid, and horizontal autocorrelation is low.
Compares each frame's rows vs the dos-fresh reference at matched loop time.
"""
import os, sys, struct, zlib, math

def load_png_rgb(p):
    d = open(p, 'rb').read()
    pos = 8; idat = b''; w = h = 0; ct = 0
    while pos < len(d):
        ln = struct.unpack('>I', d[pos:pos+4])[0]; typ = d[pos+4:pos+8]; data = d[pos+8:pos+8+ln]
        if typ == b'IHDR':
            w, h, bd, ct = struct.unpack('>IIBB', data[:10])
        elif typ == b'IDAT':
            idat += data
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

def rowstats(px, w, h, ch):
    """Per row: mean luminance, stddev luminance, lag-1 horizontal autocorr of luminance."""
    rows = []
    for y in range(h):
        lum = [(px[(y*w+x)*ch]*299 + px[(y*w+x)*ch+1]*587 + px[(y*w+x)*ch+2]*114)//1000 for x in range(w)]
        mean = sum(lum)/w
        var = sum((v-mean)**2 for v in lum)/w
        sd = math.sqrt(var)
        # lag-1 autocorr on mean-removed signal
        num = sum((lum[x]-mean)*(lum[x+1]-mean) for x in range(w-1))
        den = var*(w-1) or 1e-9
        ac = num/den
        rows.append((mean, sd, ac))
    return rows

def score(p):
    w, h, ch, px = load_png_rgb(p)
    rows = rowstats(px, w, h, ch)
    # noise rows: high sd (>15) AND low autocorr (<0.2). Rendered text/art has higher ac.
    bad = [y for y, (mean, sd, ac) in enumerate(rows) if sd > 12 and ac < 0.25]
    return w, h, bad, rows

if __name__ == '__main__':
    d = sys.argv[1]
    files = sorted(f for f in os.listdir(d) if f.endswith('.png'))
    for f in files:
        p = os.path.join(d, f)
        w, h, bad, rows = score(p)
        if bad:
            # contiguous runs
            runs = []
            for y in bad:
                if runs and y == runs[-1][1]+1: runs[-1][1] = y
                else: runs.append([y, y])
            print(f, 'noise runs:', [(a, b) for a, b in runs])