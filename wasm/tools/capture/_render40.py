import json, re
oracle_path = r'logs\captures\escsync3_oracle.jsonl'
repro_path = r'logs\captures\escsync3_repro\fbdump.jsonl'
want = {40, 60, 100}
oracle = {}
with open(oracle_path, 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        i = line.find('{"t"')
        if i < 0: continue
        j = json.loads(line[i:])
        s = int(j['t'])
        if s in want and s not in oracle:
            oracle[s] = bytes.fromhex(j['fb'])
pat = re.compile(r'\[fbdump\] clock=(\d+) sec=(\d+) part=(\d+)/16 ([0-9A-Fa-f]+)')
bufs = {s: bytearray(65536) for s in want}
with open(repro_path, 'r', encoding='utf8', errors='replace') as f:
    for line in f:
        m = pat.match(line)
        if not m: continue
        s = int(m.group(2))
        if s not in want: continue
        p = int(m.group(3)); hx = m.group(4)
        bufs[s][p*4096:p*4096+len(hx)//2] = bytes.fromhex(hx)

try:
    from PIL import Image
    def save(fb, path):
        img = Image.new('L', (320, 200))
        img.putdata(list(fb[:64000]))
        img.convert('RGB').save(path)
    for s in oracle: save(oracle[s], f'logs/captures/o_{s}.png')
    for s in bufs: save(bytes(bufs[s]), f'logs/captures/r_{s}.png')
    print('ok PIL')
except ImportError:
    print('no PIL')