import sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf8', errors='replace')
base = r'C:\Users\noalm\source\repos\DuneDemo\wasm\DuneRepro\DuneRepro'

def show(path, pats, label):
    print('=' * 20, label)
    src = open(path, encoding='utf8').read().splitlines()
    for i, l in enumerate(src, 1):
        if any(p in l for p in pats):
            print(i, l.rstrip()[:170])

show(base + r'\Engine\Video\VideoFarBridge.cs',
     ['RleDecoder.', 'EsSeg', 'EsLinear', 'Screen', '_rleSource', '_heapSource', 'Dispatch', 'ClipWrap'], 'VideoFarBridge decoder call sites')
show(base + r'\Engine\Video\BlockOps.cs',
     ['EsSeg', 'esSeg', 'toScreen', 'Screen.Segment', 'Framebuffer', '0xA000'], 'BlockOps ES routing')
show(base + r'\Engine\Video\VgaScreen.cs', ['Segment', 'Framebuffer', 'class', 'public'], 'VgaScreen surface')
show(base + r'\Engine\Runtime\MemSource.cs', ['class', 'public', 'this['], 'MemSource shape')