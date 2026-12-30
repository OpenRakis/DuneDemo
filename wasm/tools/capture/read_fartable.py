"""Read the live far-pointer table (SS:0x4400..0x44C3) from the oracle via MCP."""
import json, urllib.request

PORT = 3778
URL = f'http://localhost:{PORT}/mcp'

def rpc(payload):
    req = urllib.request.Request(URL, data=json.dumps(payload).encode(),
                                 headers={'Content-Type': 'application/json',
                                          'Accept': 'application/json, text/event-stream'})
    with urllib.request.urlopen(req) as r:
        body = r.read().decode()
    if body.startswith('event:') or '\ndata: ' in body:
        for line in body.splitlines():
            if line.startswith('data: '):
                return json.loads(line[6:])
    return json.loads(body)

rpc({"jsonrpc":"2.0","id":0,"method":"initialize","params":{"protocolVersion":"2025-03-26","clientInfo":{"name":"cli","version":"1.0"}}})
rpc({"jsonrpc":"2.0","method":"notifications/initialized"})

res = rpc({"jsonrpc":"2.0","id":1,"method":"tools/call","params":{"name":"read_memory","arguments":{"segment":3400,"offset":0x4400,"length":200}}})
sc = res.get('result', {}).get('structuredContent') if isinstance(res.get('result'), dict) else None
if sc is None:
    print('RAW:', json.dumps(res)[:400]); raise SystemExit(1)
# find hex bytes in structuredContent
txt = json.dumps(sc)
print('keys:', list(sc.keys()) if isinstance(sc, dict) else type(sc))
print(txt[:300])