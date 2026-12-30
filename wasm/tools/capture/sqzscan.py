"""Decode every .SQZ in bldout\\browserpub\\wwwroot\\assets (python port of SqzDecoder.cs)
and search the decoded streams for ASCII markers."""
import glob, os, struct, sys

def decode(packed: bytes) -> bytes:
    mem = bytearray(0x10000)
    mem[:len(packed)] = packed
    ax = cx = dx = bx = bp = si = di = 0
    cx = len(packed)
    sp = 0; cf = zf = df = 0
    stack = []
    def Add16(a, b):
        nonlocal cf, zf
        r = a + b; cf = r >> 16; r &= 0xFFFF; zf = 1 if r == 0 else 0; return r
    def Sub16(a, b):
        nonlocal cf, zf
        r = a - b; cf = 1 if r < 0 else 0; r &= 0xFFFF; zf = 1 if r == 0 else 0; return r
    def Cmp8(a, imm):
        nonlocal zf, cf
        zf = 1 if a == imm else 0; cf = 1 if a < imm else 0
    def Shr1(v):
        nonlocal cf, zf
        cf = v & 1; r = v >> 1; zf = 1 if r == 0 else 0; return r
    def Rcr1(v):
        nonlocal cf
        ncf = v & 1; r = (v >> 1) | (cf << 15); cf = ncf; return r
    def Rcl1(v):
        nonlocal cf
        ncf = (v >> 15) & 1; r = ((v << 1) | cf) & 0xFFFF; cf = v >> 15; return r
    def Lodsb():
        nonlocal ax, si
        ax = (ax & 0xFF00) | mem[si]; si = (si + 1) & 0xFFFF
    def Lodsw():
        nonlocal ax, si
        ax = mem[si] | (mem[(si + 1) & 0xFFFF] << 8); si = (si + 2) & 0xFFFF
    def Movsb():
        nonlocal si, di, df
        mem[di] = mem[si]
        if df == 0: si = (si + 1) & 0xFFFF; di = (di + 1) & 0xFFFF
        else: si = (si - 1) & 0xFFFF; di = (di - 1) & 0xFFFF
    def RepMovsb():
        nonlocal cx
        while cx: Movsb(); cx -= 1
    def RepMovsw():
        nonlocal cx, si, di, df
        while cx:
            w = mem[si] | (mem[(si + 1) & 0xFFFF] << 8)
            mem[di] = w & 0xFF; mem[(di + 1) & 0xFFFF] = w >> 8
            if df == 0: si = (si + 2) & 0xFFFF; di = (di + 2) & 0xFFFF
            else: si = (si - 2) & 0xFFFF; di = (di - 2) & 0xFFFF
            cx -= 1

    stack.append(cx); stack.append(di); stack.append(0); stack.append(0); stack.pop()
    dx = di
    dx = (dx + cx) & 0xFFFF
    cx = 6; si = di; ax = 0; zf = 1
    sum8 = 0
    while True:
        Lodsb(); sum8 = (sum8 + (ax & 0xFF)) & 0xFF; cx -= 1
        if cx == 0: break
    ax = (ax & 0xFF) | (sum8 << 8)
    Cmp8(ax >> 8, 0xAB)
    if zf == 0:
        raise ValueError('bad checksum')
    si = di
    Lodsw(); di = ax            # word0 = decompressed size
    Lodsb()
    if (ax & 0xFF) != 0: raise ValueError('marker')
    Lodsw(); cx = ax            # word1 = filesize
    si = Sub16(si, 5)
    bp = si
    di = Add16(di, si)
    di = Add16(di, 0x10)
    si = Add16(si, cx)
    si -= 1; zf = 1 if si == 0 else 0
    di -= 1; zf = 1 if di == 0 else 0
    cx = Sub16(cx, 6)
    df = 1
    cx = Shr1(cx)
    if cf == 1: Movsb()
    si -= 1; zf = 1 if si == 0 else 0
    di -= 1; zf = 1 if di == 0 else 0
    RepMovsw()
    df = 0
    si = di
    si = (si + 2) & 0xFFFF
    di = bp
    bp = 0; zf = 1
    # phase 2
    while True:
        bp = Shr1(bp)
        if zf != 0:
            # BE32 refill: lodsw; stc; rcr; jb BE2F(literal)
            Lodsw(); bp = ax; cf = 1; bp = Rcr1(bp)
            if cf != 0:
                Movsb(); continue
            # cf==0 falls into run accumulation
        elif cf != 0:
            # BE29 control bit 1 -> literal
            Movsb(); continue
        # BE3A run accumulation
        cx = 0; zf = 1
        bp = Shr1(bp)
        if zf != 0:
            Lodsw(); bp = ax; cf = 1; bp = Rcr1(bp)
        # BE46
        if cf != 0:
            # alternate run form BE76
            Lodsw()
            cx = (cx & 0xFF00) | (ax & 0xFF)
            ax >>= 1; ax >>= 1; ax >>= 1
            ax = (ax & 0xFF) | ((((ax >> 8) | 0xE0) & 0xFF) << 8)
            cx = (cx & 0xFF00) | ((cx & 0xFF) & 7)
            zf = 1 if (cx & 0xFF) == 0 else 0
            if zf == 0:
                # BE63
                ax = Add16(ax, di); si, ax = ax, si
                cx += 2; RepMovsb(); si = ax; continue
            bx = ax
            Lodsb(); cx = (cx & 0xFF00) | (ax & 0xFF)
            ax = bx
            zf = 1 if (cx & 0xFF) == 0 else 0; cf = 0
            if zf == 0:
                ax = Add16(ax, di); si, ax = ax, si
                cx += 2; RepMovsb(); si = ax; continue
            # terminator
            cx = di
            stack.pop()  # ds
            di = stack.pop()
            cx = Sub16(cx, di)
            written = cx
            word0 = packed[0] | (packed[1] << 8)
            if written != word0:
                raise ValueError(f'wrote {written} != word0 {word0}')
            return bytes(mem[:written])
        # CF==0 path
        bp = Shr1(bp)
        if zf != 0:
            Lodsw(); bp = ax; cf = 1; bp = Rcr1(bp)
        cx = Rcl1(cx)
        bp = Shr1(bp)
        if zf != 0:
            Lodsw(); bp = ax; cf = 1; bp = Rcr1(bp)
        cx = Rcl1(cx)
        Lodsb()
        ax = (ax & 0xFF) | 0xFF00
        ax = Add16(ax, di)
        si, ax = ax, si
        cx += 1; cx += 1
        RepMovsb()
        si = ax
        # continue BE29 loop

markers = [b'VIRGIN', b'GAMES', b'CRYO', b'production', b'Interactive', b'DUNE']
for p in sorted(glob.glob(r'bldout\browserpub\wwwroot\assets\*.SQZ')):
    raw = open(p, 'rb').read()
    try:
        out = decode(raw)
    except Exception as e:
        print(os.path.basename(p), 'DECODE FAIL', e); continue
    hits = [m.decode() for m in markers if m in out]
    print(os.path.basename(p), len(raw), '->', len(out), hits if hits else '')