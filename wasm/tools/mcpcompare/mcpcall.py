"""Minimal MCP-over-HTTP client for the Spice86 oracle (port 3777).

Usage:
  python mcpcall.py list                      -> tool names
  python mcpcall.py call <tool> <json-args>  -> structuredContent / content
"""
import http.client
import json
import os
import sys

HOST = "localhost"
# MCP port varies by launcher (3777 older clients, 3778 restart_oracle_py.py);
# override with MCP_PORT instead of editing this file.
PORT = int(os.environ.get("MCP_PORT", "3777"))


def post(body: str) -> str:
    conn = http.client.HTTPConnection(HOST, PORT, timeout=120)
    headers = {
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream",
    }
    conn.request("POST", "/mcp", body=body, headers=headers)
    resp = conn.getresponse()
    text = resp.read().decode("utf-8", errors="replace")
    conn.close()
    if resp.status != 200:
        raise SystemExit(f"HTTP {resp.status}: {text[:400]}")
    # strip SSE framing if present
    for line in text.splitlines():
        if line.startswith("data:"):
            text = line[len("data:"):].strip()
            break
    return text


def main():
    mode = sys.argv[1] if len(sys.argv) > 1 else "list"
    if mode == "list":
        out = json.loads(post('{"jsonrpc":"2.0","id":1,"method":"tools/list"}'))
        names = sorted(t["name"] for t in out["result"]["tools"])
        print(f"{len(names)} tools:")
        for n in names:
            print(" ", n)
    elif mode == "call":
        tool = sys.argv[2]
        args = json.loads(sys.argv[3]) if len(sys.argv) > 3 else {}
        body = json.dumps({
            "jsonrpc": "2.0", "id": 1, "method": "tools/call",
            "params": {"name": tool, "arguments": args},
        })
        out = json.loads(post(body))
        if "error" in out:
            print("ERROR:", json.dumps(out["error"], indent=2))
            return
        res = out["result"]
        sc = res.get("structuredContent")
        if sc is not None:
            print(json.dumps(sc, indent=2)[:8000])
        else:
            print(json.dumps(res, indent=2)[:8000])
    else:
        raise SystemExit(f"unknown mode {mode}")


if __name__ == "__main__":
    main()