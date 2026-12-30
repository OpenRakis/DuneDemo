"""Probe the live oracle for CS:957F (the RLE background byte) and related state.

Usage: python probe_957f.py [port]
Uses ONE persistent connection (handshake must share the connection with tools/call).
"""
import http.client
import json
import sys

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778


class Mcp:
    def __init__(self, port):
        self.conn = http.client.HTTPConnection("127.0.0.1", port, timeout=30)
        self.conn.request("POST", "/mcp",
                          json.dumps({"jsonrpc": "2.0", "id": 0, "method": "initialize",
                                      "params": {"protocolVersion": "2025-03-26",
                                                 "clientInfo": {"name": "cli", "version": "1.0"}}}),
                          {"Content-Type": "application/json",
                           "Accept": "application/json, text/event-stream"})
        r = self.conn.getresponse()
        r.read()
        self.conn.request("POST", "/mcp",
                          json.dumps({"jsonrpc": "2.0", "method": "notifications/initialized"}),
                          {"Content-Type": "application/json",
                           "Accept": "application/json, text/event-stream"})
        r = self.conn.getresponse()
        r.read()
        self.next_id = 1

    def call(self, name, arguments=None):
        self.conn.request("POST", "/mcp",
                          json.dumps({"jsonrpc": "2.0", "id": self.next_id,
                                      "method": "tools/call",
                                      "params": {"name": name, "arguments": arguments or {}}}),
                          {"Content-Type": "application/json",
                           "Accept": "application/json, text/event-stream"})
        self.next_id += 1
        r = self.conn.getresponse()
        body = r.read().decode("utf-8", "replace")
        for line in body.splitlines():
            if line.startswith("data:"):
                payload = json.loads(line[5:].strip())
                if "error" in payload:
                    raise RuntimeError(payload["error"])
                return payload.get("result", {})
        raise RuntimeError("no data line: " + body[:400])


def main():
    m = Mcp(PORT)
    cpu = m.call("read_cpu_state").get("structuredContent", {})
    print("cpu:", json.dumps(cpu)[:600])
    cs = cpu.get("CS") or cpu.get("Cs")
    if isinstance(cs, str):
        cs = int(cs, 16)
    print("CS =", hex(cs) if cs else None)
    if cs:
        # CS:957F region — read via segment=CS offset=0x9570
        mem = m.call("read_memory", {"segment": cs, "offset": 0x9570, "length": 32})
        sc = mem.get("structuredContent", {})
        print("mem CS:9570:", json.dumps(sc)[:400])
        dis = m.call("read_disassembly", {"segment": cs, "offset": 0x9594, "instructionCount": 24})
        print("dis 9594:", json.dumps(dis.get("structuredContent", dis))[:1200])


if __name__ == "__main__":
    main()