import sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf8', errors='replace')

path = r'C:\Users\noalm\source\repos\DuneDemo\wasm\DuneRepro\DuneRepro\Engine\Video\RleDecoder.cs'
text = open(path, encoding='utf8').read()

def rep(old, new, expect=None):
    global text
    n = text.count(old)
    if expect is not None and n != expect:
        print(f'ABORT: {old!r} found {n}x, expected {expect}x')
        sys.exit(1)
    text = text.replace(old, new)
    print(f'{n:3d}x  {old[:70]!r}')

# 1. parameter type: VgaScreen screen -> EsStore esStore (14 signatures)
rep('VgaScreen screen, CsGlobals g', 'EsStore esStore, CsGlobals g', 14)
# 2/3. helper call sites
rep('Stosb(screen,', 'Stosb(esStore,', 33)
rep('RepStosw(screen,', 'RepStosw(esStore,', 4)
# 4-7. write expressions
rep('screen.Framebuffer[di & 0xFFFF] = (byte)al;', 'esStore.Store(di & 0xFFFF, al);', 1)
rep('screen.Framebuffer[di & 0xFFFF] = (byte)lo;', 'esStore.Store(di & 0xFFFF, lo);', 1)
rep('screen.Framebuffer[(di + 1) & 0xFFFF] = (byte)hi;', 'esStore.Store((di + 1) & 0xFFFF, hi);', 1)
rep('screen.Framebuffer[di & 0xFFFF] = (byte)v;', 'esStore.Store(di & 0xFFFF, v);', 3)
# 8. convention comment
rep('//   * DS:[SI] reads index the full 64K source image; ES:[DI] stores index\n//     VgaScreen.Framebuffer directly; CS slot accesses are CsGlobals fields.',
    '//   * DS:[SI] reads index the full 64K source image; ES:[DI] stores route\n//     through EsStore (the engine stages ES: 0xA000 -> VGA plane, any other\n//     segment -> the 1 MB heap window at (ES<<4)+off); CS slot accesses are\n//     CsGlobals fields.', 1)

# leftovers?
for bad in ['VgaScreen screen', 'screen.Framebuffer', 'Stosb(screen', 'RepStosw(screen']:
    assert bad not in text, bad
open(path, 'w', encoding='utf8', newline='').write(text)
print('OK — RleDecoder.cs transformed')