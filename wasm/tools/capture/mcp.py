"""Minimal Spice86 MCP-over-HTTP client (python, per repo convention).

Usage:
  python mcp.py <port> <tool> [json-args]        # handshake + single tools/call
  python mcp.py <port> call-file                 # not used; see call()
"""
import http.client
import json
import sys


class Mcp:
    def __init__(self, port, timeout=20):
        self.port = port
        self.timeout = timeout
        self.conn = None
        self._connect()
        # Some builds 500 on initialize but still serve tools/call statelessly;
        # tolerate the failure instead of refusing to talk.
        try:
            r = self._post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
                             "params": {"protocolVersion": "2025-03-26",
                                        "clientInfo": {"name": "cli", "version": "1.0"}}})
            self._post({"jsonrpc": "2.0", "method": "notifications/initialized"})
        except Exception:
            pass

    def _connect(self):
        self.conn = http.client.HTTPConnection("localhost", self.port, timeout=self.timeout)

    def _post(self, body):
        payload = json.dumps(body)
        self.conn.request("POST", "/mcp", body=payload,
                          headers={"Content-Type": "application/json",
                                   "Accept": "application/json, text/event-stream"})
        resp = self.conn.getresponse()
        text = resp.read().decode("utf8", "replace")
        if text.startswith("event:") or "\ndata: " in text or text.startswith("data:"):
            text = text[text.index("data:") + 5:].strip()
        if resp.status >= 400:
            return {"error": {"code": resp.status, "message": text[:400]}}
        if not text:
            return {"result": {}}
        return json.loads(text)

    def call(self, name, args=None):
        r = self._post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                        "params": {"name": name, "arguments": args or {}}})
        if "error" in r:
            return {"ERR": r["error"]}
        res = r.get("result", {})
        sc = res.get("structuredContent")
        return sc if sc is not None else res


if __name__ == "__main__":
    port = int(sys.argv[1])
    m = Mcp(port)
    name = sys.argv[2]
    args = json.loads(sys.argv[3]) if len(sys.argv) > 3 else {}
    out = m.call(name, args)
    print(json.dumps(out)[:8000])