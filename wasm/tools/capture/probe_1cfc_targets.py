"""Disassemble live 1CFC targets: 0x16EE (far 4450), 0x39AE (far 4494),
0x1640 (claimed SetupScaledRasterAndDraw), 0x39D9 (far 4498)."""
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
        self.conn.getresponse().read()
        self.conn.request("POST", "/mcp",
                          json.dumps({"jsonrpc": "2.0", "method": "notifications/initialized"}),
                          {"Content-Type": "application/json",
                           "Accept": "application/json, text/event-stream"})
        self.conn.getresponse().read()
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


def show(m, off, count):
    dis = m.call("read_disassembly",
                 {"segment": 0x1CFC, "offset": off, "instructionCount": count})
    sc = dis.get("structuredContent", dis)
    print(f"===== 1CFC:{off:04X} =====")
    for ins in sc.get("Instructions", []):
        a = ins["Address"]
        print(f"{a['Offset']:04X}  {ins['Bytes']:<16} {ins['Assembly']}")


def main():
    m = Mcp(PORT)
    show(m, 0x16EE, 40)
    show(m, 0x39AE, 40)
    show(m, 0x1640, 40)


if __name__ == "__main__":
    main()