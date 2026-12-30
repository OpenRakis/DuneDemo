"""ora_shot_save.py — save N oracle MCP screenshots to disk, N seconds apart.

usage: python -X utf8 ora_shot_save.py <port> <count> <gapSec> <outPrefix>
"""
import sys, time, base64, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mcpcli

port = sys.argv[1] if len(sys.argv) > 1 else '3778'
count = int(sys.argv[2]) if len(sys.argv) > 2 else 3
gap = float(sys.argv[3]) if len(sys.argv) > 3 else 5
prefix = sys.argv[4] if len(sys.argv) > 4 else 'ora'
here = os.path.dirname(os.path.abspath(__file__))
repo = os.path.abspath(os.path.join(here, '..', '..', '..'))
out = os.path.join(repo, 'logs', 'captures')
os.makedirs(out, exist_ok=True)

mcpcli.handshake(port)
for i in range(count):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": "screenshot", "arguments": {}}}, port=port)
    data = None
    if r and 'result' in r:
        res = r['result']
        for c in res.get('content', []):
            if c.get('mimeType') == 'image/png' or 'data' in c:
                data = c.get('data'); break
        if data is None and isinstance(res.get('structuredContent'), dict):
            sc = res['structuredContent']
            data = sc.get('data') or sc.get('Data') or sc.get('base64')
    if not data:
        print(i, 'NO IMAGE', str(r)[:200]); continue
    p = os.path.join(out, f'{prefix}_shot{i}.png')
    with open(p, 'wb') as f:
        f.write(base64.b64decode(data))
    print(i, 'saved', p, len(data))
    if i < count - 1:
        time.sleep(gap)
