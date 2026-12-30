import json, sys

path = sys.argv[1] if len(sys.argv) > 1 else 'logs/captures/wasm-obs5/frames.jsonl'
n = 0
for ln in open(path, encoding='utf-8', errors='replace'):
    ln = ln.strip()
    if not ln:
        continue
    # wasmsnap writes mixed console lines; find embedded json with frame payload
    i = ln.find('{')
    if i < 0:
        print('LINE (no json):', ln[:160])
        continue
    try:
        o = json.loads(ln[i:])
    except Exception:
        print('LINE (bad json):', ln[:160])
        continue
    n += 1
    small = {k: (v if not isinstance(v, str) or len(v) < 60 else v[:60] + '...') for k, v in o.items()}
    print(small)
    if n > 20:
        break