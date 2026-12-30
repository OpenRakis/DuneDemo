import json, urllib.request, urllib.error

URL = 'http://localhost:3778/mcp'
H = {'Content-Type': 'application/json', 'Accept': 'application/json, text/event-stream'}

def call(body):
    req = urllib.request.Request(URL, data=json.dumps(body).encode(), headers=H)
    try:
        with urllib.request.urlopen(req, timeout=10) as r:
            return r.status, r.read()[:400]
    except urllib.error.HTTPError as e:
        return e.code, e.read()[:400]

print('initialize:', call({'jsonrpc': '2.0', 'id': 0, 'method': 'initialize',
      'params': {'protocolVersion': '2025-03-26', 'clientInfo': {'name': 'cap', 'version': '1.0'}}}))
print('notif:', call({'jsonrpc': '2.0', 'method': 'notifications/initialized'}))
print('tools/list:', call({'jsonrpc': '2.0', 'id': 1, 'method': 'tools/list'}))
print('screenshot:', call({'jsonrpc': '2.0', 'id': 2, 'method': 'tools/call',
      'params': {'name': 'screenshot', 'arguments': {}}}))