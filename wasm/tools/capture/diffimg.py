"""Diff two frames: save a PNG where differing pixels are red, identical are dim."""
import sys
from findnoise import load_png_rgb

a_path, b_path = sys.argv[1], sys.argv[2]
out = sys.argv[3] if len(sys.argv) > 3 else a_path.replace('.png', '_diff.png')
w1, h1, c1, pa = load_png_rgb(a_path)
w2, h2, c2, pb = load_png_rgb(b_path)
assert (w1, h1) == (w2, h2), 'size mismatch'
w, h = w1, h1
buf = bytearray(w*h*4)
ndiff = 0
for i in range(w*h):
    o = i*4
    same = pa[i*c1] == pb[i*c2] and pa[i*c1+1] == pb[i*c2+1] and pa[i*c1+2] == pb[i*c2+2]
    if same:
        # dim green where identical
        buf[o] = 10; buf[o+1] = 40; buf[o+2] = 10; buf[o+3] = 255
    else:
        buf[o] = 255; buf[o+1] = 0; buf[o+2] = 0; buf[o+3] = 255
        ndiff += 1
import struct, zlib
def chunk(typ, data):
    return struct.pack('>I', len(data)) + typ + data + struct.pack('>I', zlib.crc32(typ+data) & 0xffffffff)
raw = b''
for y in range(h):
    raw += b'\x00' + bytes(buf[y*w*4:(y+1)*w*4])
png = b'\x89PNG\r\n\x1a\n'
png += chunk(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, 6, 0, 0, 0))
png += chunk(b'IDAT', zlib.compress(raw, 6))
png += chunk(b'IEND', b'')
open(out, 'wb').write(png)
print(f'{ndiff} differing px of {w*h} -> {out}')