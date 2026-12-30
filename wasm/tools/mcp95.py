"""MCP helper for port-3778 oracle: handshake, tools/call, SSE parse. Usage:
  python mcp95.py <tool> [json-args]   e.g. python mcp95.py read_cpu_state
  python mcp95.py add_breakpoint '{"address":96696,"type":"CPU_EXECUTION_ADDRESS"}'
"""
import json
import sys
import urllib.request

URL = "http://localhost:3778/mcp"


def post(body: str) -> str:
    req = urllib.request.Request(
        URL,
        data=body.encode(),
        headers={
            "Content-Type": "application/json",
            "Accept": "application/json, text/event-stream",
        },
    )
    with urllib.request.urlopen(req, timeout=120) as r:
        return r.read().decode(errors="replace")


def parse(text: str):
    for line in text.splitlines():
        if line.startswith("data:"):
            return json.loads(line[5:].strip())
    return json.loads(text)


def call(name: str, args: dict | None = None):
    handshake = [
        json.dumps({"jsonrpc": "2.0", "id": 0, "method": "initialize",
                    "params": {"protocolVersion": "2025-03-26",
                               "clientInfo": {"name": "cli", "version": "1.0"}}}),
        json.dumps({"jsonrpc": "2.0", "method": "notifications/initialized"}),
    ]
    for h in handshake:
        post(h)
    body = json.dumps({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                       "params": {"name": name, "arguments": args or {}}})
    r = parse(post(body))
    if "error" in r:
        raise SystemExit("MCP error: " + json.dumps(r["error"]))
    res = r.get("result", {})
    sc = res.get("structuredContent")
    if sc is not None:
        return sc
    return res


if __name__ == "__main__":
    tool = sys.argv[1]
    args = json.loads(sys.argv[2]) if len(sys.argv) > 2 else None
    out = call(tool, args)
    print(json.dumps(out, indent=1)[:8000] if not isinstance(out, str) else out[:8000])