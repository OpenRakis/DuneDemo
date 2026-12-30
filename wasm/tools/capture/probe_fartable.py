"""Read the live oracle's SS far table (DS:4450/4494) and disassemble the
1CFC:016C / 1CFC:0139 veneer targets. Usage: python probe_fartable.py [port]"""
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


def hexbytes(sc):
    for k in ("hex", "bytes", "data", "content", "text"):
        if isinstance(sc, dict) and k in sc:
            return sc[k]
    return sc


def main():
    m = Mcp(PORT)
    cpu = m.call("read_cpu_state").get("structuredContent", {})
    print("cpu:", json.dumps(cpu)[:800])

    # The far table lives DS-relative; find DS from cpu state (keys vary).
    ds = None
    for k, v in cpu.items():
        if k.lower() in ("ds", "dsreg", "d"):
            ds = int(v, 16) if isinstance(v, str) else v
    print("DS =", hex(ds) if ds is not None else None)

    if ds is not None:
        for off in (0x4450, 0x4494):
            mem = m.call("read_memory", {"segment": ds, "offset": off, "length": 8})
            sc = mem.get("structuredContent", {})
            print(f"DS:{off:04X} =", json.dumps(sc)[:200])

    # Disassemble the two veneer targets in the 1CFC segment.
    for off, n in ((0x139, 12), (0x16C, 24)):
        dis = m.call("read_disassembly",
                     {"segment": 0x1CFC, "offset": off, "instructionCount": n})
        sc = dis.get("structuredContent", dis)
        print(f"--- 1CFC:{off:04X} ---")
        print(json.dumps(sc)[:2000])


if __name__ == "__main__":
    main()