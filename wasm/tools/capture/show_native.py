import json, sys

path = sys.argv[1]
start_off = int(sys.argv[2], 16)
count = int(sys.argv[3]) if len(sys.argv) > 3 else 60

d = json.load(open(path, encoding='utf-8'))
ins = d['Instructions']
start = None
for k, i in enumerate(ins):
    a = i['Address']
    o = a['Offset'] if isinstance(a, dict) else 0
    if o == start_off:
        start = k
        break
if start is None:
    start = 0
for i in ins[start:start + count]:
    a = i['Address']
    o = a['Offset'] if isinstance(a, dict) else 0
    print(f"{o:04X}  {i['Bytes']:8} {i['Assembly']}")