"""List oracle MCP tools to find the right names."""
import json
import sys
import http.client
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")

conn = http.client.HTTPConnection("localhost", 3778, timeout=60)
conn.request("POST", "/mcp", body=json.dumps({
    "jsonrpc": "2.0", "id": 1, "method": "tools/list", "params": {}}).encode(),
    headers={"Content-Type": "application/json",
             "Accept": "application/json, text/event-stream",
             "Connection": "keep-alive"})
resp = conn.getresponse()
text = resp.read().decode()
for line in text.splitlines():
    if line.startswith("data:"):
        text = line[5:].strip()
        break
r = json.loads(text)
tools = r.get("result", {}).get("tools", [])
print(f"{len(tools)} tools:")
for t in tools:
    print(" -", t["name"])