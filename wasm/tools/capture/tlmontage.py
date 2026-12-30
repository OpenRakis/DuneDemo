# Render a montage of frames sampled from repro and oracle captures.
# Layout: grid of 320x200 tiles, one per sampled second.
import json, re, sys
import zlib, struct

def write_png(path, w, h, rgb):
    raw = b''.join(b'\x00' + rgb[y*w*3:(y+1)*w*3] for y in range(h))
    def chunk(t, d):
        c = t + d
        return struct.pack('>I', len(d)) + c + struct.pack('>I', zlib.crc32(c))
    png = b'\x89PNG\r\n\x1a\n'
    png += chunk(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, 2, 0, 0, 0))
    png += chunk(b'IDAT', zlib.compress(raw, 6))
    png += chunk(b'IEND', b'')
    open(path, 'wb').write(png)

# Standard EGA/VGA mode-13h palette approximation: use a grayscale-ish map by index
def idx2rgb(i):
    # simple: map DAC index to gray level
    v = i * 255 // 255
    return (v, v, v)

def frames_from_oracle(path, secs):
    want = set(secs)
    out = {}
    with open(path, 'r', encoding='utf8', errors='replace') as f:
        for line in f:
            i = line.find('{"t"')
            if i < 0: continue
            j = json.loads(line[i:])
            s = int(j['t'])
            if s in want and s not in out:
                out[s] = bytes.fromhex(j['fb'])
    return out

pat = re.compile(r'\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)')
def frames_from_repro(path, secs):
    want = set(secs)
    bufs = {s: bytearray(65536) for s in want}
    with open(path, 'r', encoding='utf8', errors='replace') as f:
        for line in f:
            m = pat.match(line)
            if not m: continue
            s = int(m.group(2))
            if s not in want: continue
            b = bufs[s]
            p = int(m.group(3)); hx = m.group(4)
            b[p*4096:p*4096+len(hx)//2] = bytes.fromhex(hx)
    return bufs

def montage(frames, cols, outpath, order):
    tiles = [frames[s] for s in order if s in frames]
    tw, th = 320, 200
    W = cols * tw
    H = ((len(tiles) + cols - 1) // cols) * th
    img = bytearray(W * H * 3)
    for n, fb in enumerate(tiles):
        cx = (n % cols) * tw
        cy = (n // cols) * th
        for y in range(th):
            row = fb[y*320:(y+1)*320]
            dst = ((cy + y) * W + cx) * 3
            for x in range(tw):
                v = row[x]
                img[dst+x*3] = v
                img[dst+x*3+1] = v
                img[dst+x*3+2] = v
    write_png(outpath, W, H, bytes(img))
    print('wrote', outpath, W, H)

oracle_secs = list(range(0, 400, 20))
o = frames_from_oracle(r'logs\captures\escsync3_oracle.jsonl', oracle_secs)
montage(o, 5, r'logs\captures\montage_oracle3.png', oracle_secs)
repro_secs = list(range(0, 400, 20))
r = frames_from_repro(r'logs\captures\escsync3_repro\fbdump.jsonl', repro_secs)
montage(r, 5, r'logs\captures\montage_repro3.png', repro_secs)