"""Live-oracle MCP client (Spice86, port 3778) — python per standing rules.

Handshake rules (spice86-mcp-debug skill): initialize + notifications/initialized
on the SAME connection before any tools/call; Accept must list both
application/json and text/event-stream; payload under result.structuredContent.
"""
import http.client
import json
import sys
from urllib.parse import urlparse

URL = "http://localhost:3778/mcp"


class Oracle:
    def __init__(self, url=URL):
        u = urlparse(url)
        self.host, self.port, self.path = u.hostname, u.port, u.path
        self._id = 0
        self._conn = http.client.HTTPConnection(self.host, self.port, timeout=120)
        self.handshake()

    def _post(self, body: dict) -> dict:
        data = json.dumps(body).encode()
        self._conn.request(
            "POST", self.path, body=data,
            headers={
                "Content-Type": "application/json",
                "Accept": "application/json, text/event-stream",
                "Connection": "keep-alive",
            },
        )
        resp = self._conn.getresponse()
        text = resp.read().decode()
        if resp.status >= 400:
            raise RuntimeError(f"HTTP {resp.status}: {text[:300]}")
        # SSE: strip 'data:' lines
        for line in text.splitlines():
            if line.startswith("data:"):
                return json.loads(line[5:].strip())
        return json.loads(text) if text.strip() else {}

    def handshake(self):
        # This server's initialize throws HTTP 500 but tools/call is stateless
        # and works without it (verified 2026-12-28, port 3778).
        try:
            self._id += 1
            self._post({
                "jsonrpc": "2.0", "id": 0, "method": "initialize",
                "params": {"protocolVersion": "2025-03-26",
                           "clientInfo": {"name": "cli", "version": "1.0"}},
            })
            self._post({"jsonrpc": "2.0", "method": "notifications/initialized"})
        except RuntimeError:
            pass

    def call(self, name: str, args: dict | None = None):
        self._id += 1
        r = self._post({
            "jsonrpc": "2.0", "id": self._id, "method": "tools/call",
            "params": {"name": name, "arguments": args or {}},
        })
        if "error" in r:
            raise RuntimeError(f"MCP error: {json.dumps(r['error'])}")
        res = r.get("result", {})
        return res.get("structuredContent", res)


def cpu_state(o: Oracle) -> dict:
    return o.call("read_cpu_state")


def read_mem(o: Oracle, seg: int, off: int, length: int) -> bytes:
    r = o.call("read_memory", {"segment": seg, "offset": off, "length": length})
    if isinstance(r, dict):
        for k in ("Data", "data", "bytes", "hex", "content"):
            if k in r:
                v = r[k]
                if isinstance(v, str):
                    # hex string or base64?
                    try:
                        return bytes.fromhex(v)
                    except ValueError:
                        import base64
                        return base64.b64decode(v)
                return bytes(v)
        # unknown shape: dump keys
        raise RuntimeError(f"read_memory shape: {list(r.keys())} -> {str(r)[:200]}")
    return bytes(r)


if __name__ == "__main__":
    o = Oracle()
    st = cpu_state(o)
    print("CPU:", json.dumps(st))
    # Engine DS words of interest: find DS from CPU state.
    ds = st.get("DS", st.get("ds"))
    if isinstance(ds, str):
        ds = int(ds, 16)
    print(f"DS=0x{ds:04X}")
    for off, name in ((0x54AC, "54AC cursor"), (0x54AE, "54AE top"),
                      (0x54B0, "54B0 limit"), (0x54B6, "54B6 gate"),
                      (0x5FD7, "5FD7"), (0x5FD9, "5FD9"), (0x5FDB, "5FDB"),
                      (0x5FEC, "5FEC"), (0x5FEE, "5FEE"), (0x5FF0, "5FF0")):
        try:
            b = read_mem(o, ds, off, 8)
            words = [int.from_bytes(b[i:i+2], "little") for i in range(0, len(b)-1, 2)]
            print(f"DS:{off:04X} ({name}): " + " ".join(f"{w:04X}" for w in words))
        except Exception as e:
            print(f"DS:{off:04X} ERR {e}")
    # set-element table at 5E63, stride 4, 61 entries
    try:
        b = read_mem(o, ds, 0x5E63, 4 * 61)
        ents = [(int.from_bytes(b[i*4:i*4+2], "little"), int.from_bytes(b[i*4+2:i*4+4], "little"))
                for i in range(61)]
        nz = [(i, e) for i, e in enumerate(ents) if e != (0, 0)]
        print(f"table@5E63: {len(nz)} nonzero entries; first 12: " +
              " ".join(f"[{i}]={o:04X}/{s:04X}" for i, (o, s) in enumerate(ents[:12])))
    except Exception as e:
        print("table ERR", e)