import glob
for f in glob.glob('wasm/tools/capture/*.txt'):
    n = 0
    pal = 0
    with open(f, encoding='utf8', errors='replace') as fh:
        for l in fh:
            if '[fbdump]' in l: n += 1
            elif '[fbpal]' in l: pal += 1
    print(f, 'fbdump=', n, 'fbpal=', pal)