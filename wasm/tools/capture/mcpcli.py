"""Minimal reusable MCP client for the oracle. usage:
  python mcpcli.py <port> <tool> [jsonArgs]   -> prints structuredContent JSON
  python mcpcli.py <port> raw '<json-rpc body>'
"""
import json, sys, urllib.request, urllib.error

HDRS = {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"}


def post(body, timeout=120, port=None):
    global MCP
    if port is not None:
        MCP = f"http://localhost:{port}/mcp"
    req = urllib.request.Request(MCP, data=json.dumps(body).encode(), headers=HDRS)
    try:
        with urllib.request.urlopen(req, timeout=timeout) as r:
            text = r.read().decode("utf-8", "replace")
    except urllib.error.HTTPError as e:
        text = e.read().decode("utf-8", "replace") if e.fp else ""
        sys.stderr.write(f"HTTP {e.code}: {text[:300]}\n")
        return None
    if "data:" in text:
        text = "\n".join(l[5:].lstrip() for l in text.splitlines() if l.startswith("data:"))
    try:
        return json.loads(text) if text.strip() else None
    except json.JSONDecodeError:
        return None


def handshake(port):
    post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
          "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}}, port=port)
    post({"jsonrpc": "2.0", "method": "notifications/initialized"}, port=port)


if __name__ == "__main__":
    port = sys.argv[1]
    MCP = f"http://localhost:{port}/mcp"
    handshake(port)
    if sys.argv[2] == "raw":
        print(json.dumps(post(json.loads(sys.argv[3])))[:5000])
    else:
        args = json.loads(sys.argv[3]) if len(sys.argv) > 3 else {}
        r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                  "params": {"name": sys.argv[2], "arguments": args}})
        if r is None:
            sys.exit(1)
        if "error" in r:
            print("ERROR", json.dumps(r["error"])[:400]); sys.exit(1)
        sc = r.get("result", {}).get("structuredContent")
        print(json.dumps(sc)[:200] if sc is None else json.dumps(sc)[:2000000])