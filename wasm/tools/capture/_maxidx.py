import json, sys
mx = 0
mn = 255
for path in sys.argv[1:]:
    with open(path, 'r', encoding='utf8', errors='replace') as f:
        for line in f:
            i = line.find('{"t"')
            if i < 0:
                continue
            j = json.loads(line[i:])
            fb = bytes.fromhex(j['fb'])
            mx = max(mx, max(fb))
            mn = min(mn, min(b for b in fb if b != 0) if any(b for b in fb) else 255)
print('oracle FB index range (nonzero):', mn, '-', mx)