import re, sys, io
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf8', errors='replace')

base = r'C:\Users\noalm\source\repos\DuneDemo\wasm\DuneRepro\DuneRepro'

def scan(path, pats, ctx=0):
    print('=' * 20, path)
    src = open(path, encoding='utf8').read().splitlines()
    for i, l in enumerate(src, 1):
        if any(p in l for p in pats):
            print(i, l.rstrip()[:160])

scan(base + r'\Engine\Video\RleDecoder.cs',
     ['Framebuffer', 'Stosb', 'stosb', 'ES:[DI]', 'EsSeg', 'Screen.', 'screen.', 'MemSource', '_mem', 'source'])