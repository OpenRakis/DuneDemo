"""Minimal Spice86 MCP client: one keep-alive connection per call.

Usage: python mcp_call.py <tool_name> '<json args>'
Port override: set DUNE_MCP_PORT (default 3778).
"""
import http.client
import json
import os
import sys

HOST, PORT = "localhost", int(os.environ.get("DUNE_MCP_PORT", "3778"))


def send(conn, body, expect_response=True):
    conn.request("POST", "/mcp", body=json.dumps(body), headers={
        "Content-Type": "application/json",
        "Accept": "application/json, text/event-stream",
    })
    resp = conn.getresponse()
    text = resp.read().decode("utf-8", "replace")
    if not expect_response:
        return None
    obj = None
    for line in text.splitlines():
        if line.startswith("data:"):
            obj = json.loads(line[5:].strip())
            break
    if obj is None and text.strip():
        obj = json.loads(text)
    return obj


name = sys.argv[1]
if len(sys.argv) > 2 and sys.argv[2].startswith("@"):
    args = json.load(open(sys.argv[2][1:], encoding="utf-8"))
else:
    args = json.loads(sys.argv[2]) if len(sys.argv) > 2 else {}
conn = http.client.HTTPConnection(HOST, PORT, timeout=120)
send(conn, {"jsonrpc": "2.0", "id": 0, "method": "initialize",
            "params": {"protocolVersion": "2025-03-26",
                       "clientInfo": {"name": "cli", "version": "1.0"}}})
send(conn, {"jsonrpc": "2.0", "method": "notifications/initialized"},
     expect_response=False)
r = send(conn, {"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                "params": {"name": name, "arguments": args}})
conn.close()
if r is None:
    print("no response")
elif "error" in r:
    print("MCP error:", json.dumps(r["error"]))
else:
    sc = r.get("result", {}).get("structuredContent")
    print(json.dumps(sc if sc is not None else r.get("result"),
                     indent=1)[:int(os.environ.get("DUNE_MCP_MAX", "8000"))])