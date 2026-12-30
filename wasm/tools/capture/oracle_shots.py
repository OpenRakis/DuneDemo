"""Periodically screenshot the live oracle emulator (Spice86 MCP on 3778)."""
import json, sys, time, urllib.request, base64, os

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
DUR = int(sys.argv[2]) if len(sys.argv) > 2 else 300
OUT = sys.argv[3] if len(sys.argv) > 3 else 'logs/captures/oracle'
os.makedirs(OUT, exist_ok=True)

URL = f'http://localhost:{PORT}/mcp'
HEADERS = {'Content-Type': 'application/json', 'Accept': 'application/json, text/event-stream'}

def post(body):
    req = urllib.request.Request(URL, data=json.dumps(body).encode(), headers=HEADERS)
    try:
        with urllib.request.urlopen(req, timeout=10) as r:
            text = r.read().decode()
    except urllib.error.HTTPError as e:
        raise RuntimeError(f'HTTP {e.code}: {e.read()[:300]!r}') from e
    for ln in text.splitlines():
        if ln.startswith('data:'):
            return json.loads(ln[5:].strip())
    if text.strip():
        return json.loads(text)
    return {'result': None}

# handshake (initialize may 500 on this server; tools/call works anyway)
try:
    post({'jsonrpc': '2.0', 'id': 0, 'method': 'initialize',
          'params': {'protocolVersion': '2025-03-26', 'clientInfo': {'name': 'cap', 'version': '1.0'}}})
except Exception:
    pass
post({'jsonrpc': '2.0', 'method': 'notifications/initialized'})

t0 = time.time()
n = 0
while time.time() - t0 < DUR:
    t = int(time.time() - t0)
    try:
        r = post({'jsonrpc': '2.0', 'id': 1, 'method': 'tools/call',
                  'params': {'name': 'screenshot', 'arguments': {}}})
        content = r.get('result', {}).get('content', [])
        data = next((c.get('data') for c in content if c.get('type') == 'image' or 'data' in c), None)
        if data:
            fn = os.path.join(OUT, f'orb{t:04d}.png')
            with open(fn, 'wb') as f:
                f.write(base64.b64decode(data))
            print(t, fn, flush=True)
        else:
            print(t, 'no image:', json.dumps(r)[:200], flush=True)
    except Exception as e:
        print(t, 'ERR', e, flush=True)
    time.sleep(3)
print('done')