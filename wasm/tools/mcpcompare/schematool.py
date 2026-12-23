"""Print the input schema of MCP tools by name."""
import json
import sys
import mcpcall

names = sys.argv[1:] or ["search_memory"]
out = json.loads(mcpcall.post('{"jsonrpc":"2.0","id":1,"method":"tools/list"}'))
for t in out["result"]["tools"]:
    if t["name"] in names:
        print(t["name"], "->", json.dumps(t.get("inputSchema", {}), indent=1))