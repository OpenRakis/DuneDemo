import json
import urllib.request

def post(body, port=3778):
    req = urllib.request.Request(
        f'http://127.0.0.1:{port}/mcp',
        data=json.dumps(body).encode(),
        headers={'Content-Type': 'application/json',
                 'Accept': 'application/json, text/event-stream'})
    last = None
    for attempt in range(5):
        try:
            with urllib.request.urlopen(req, timeout=30) as r:
                text = r.read().decode('utf-8', 'replace')
            for line in text.splitlines():
                if line.startswith('data:'):
                    return json.loads(line[5:].strip())
            return json.loads(text)
        except urllib.error.HTTPError as e:
            last = e
            import time
            time.sleep(0.5)
    raise last

post({'jsonrpc': '2.0', 'id': 0, 'method': 'initialize',
      'params': {'protocolVersion': '2025-03-26', 'clientInfo': {'name': 'cli', 'version': '1.0'}}})
post({'jsonrpc': '2.0', 'method': 'notifications/initialized'})
r = post({'jsonrpc': '2.0', 'id': 1, 'method': 'tools/list'})
tools = r.get('result', {}).get('tools', [])
for t in tools:
    print(t['name'], '-', t.get('description', '')[:80])