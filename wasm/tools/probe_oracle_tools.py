"""List oracle MCP tools."""
import sys, json, http.client
from urllib.parse import urlparse
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")

u = urlparse("http://localhost:3778/mcp")
conn = http.client.HTTPConnection(u.hostname, u.port, timeout=60)
def post(body):
    conn.request("POST", u.path, body=json.dumps(body), headers={
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream",
        "Connection": "keep-alive"})
    resp = conn.getresponse()
    text = resp.read().decode()
    for line in text.splitlines():
        if line.startswith("data:"):
            return json.loads(line[5:].strip())
    return json.loads(text) if text.strip() else {}

post({"jsonrpc":"2.0","id":0,"method":"initialize","params":{"protocolVersion":"2025-03-26","clientInfo":{"name":"cli","version":"1.0"}}})
post({"jsonrpc":"2.0","method":"notifications/initialized"})
r = post({"jsonrpc":"2.0","id":1,"method":"tools/list","params":{}})
tools = r.get("result", {}).get("tools", [])
print(f"{len(tools)} tools:")
for t in tools:
    print(" -", t.get("name"), "::", (t.get("description") or "")[:70])