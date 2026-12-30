"""Probe the live oracle for the RunScript tranche:
  - 1CFC:39AE body (far 4494 target) + 1CFC:016C veneer
  - DS:E97C stream table vs the EXE image bytes (did SumPairs run on E97C?)
  - DS:141C class memo, DS:53BA/53BE, DS:0026, DS:10BE

Usage: python probe_scriptstream.py [port]
"""
import http.client
import json
import sys

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
EXE = r"C:\Users\noalm\source\repos\DuneDemo\build\unpacked.exe"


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


def words(data):
    return [data[i] | (data[i + 1] << 8) for i in range(0, len(data) - 1, 2)]


def main():
    m = Mcp(PORT)
    cpu = m.call("read_cpu_state").get("structuredContent", {})
    print("cpu:", json.dumps(cpu)[:400])

    def seg(name):
        v = cpu.get(name) or cpu.get(name.upper()) or cpu.get(name.lower())
        if isinstance(v, str):
            return int(v, 16)
        return v

    ds = seg("DS")
    print("DS =", hex(ds) if ds is not None else None)

    # --- 1CFC:39AE body ---
    dis = m.call("read_disassembly", {"segment": 0x1CFC, "offset": 0x39AE,
                                       "instructionCount": 90})
    sc = dis.get("structuredContent", dis)
    print("\n=== 1CFC:39AE ===")
    print(json.dumps(sc)[:6000])

    # --- veneer 1CFC:016C ---
    dis = m.call("read_disassembly", {"segment": 0x1CFC, "offset": 0x16C,
                                       "instructionCount": 3})
    print("\n=== 1CFC:016C veneer ===")
    print(json.dumps(dis.get("structuredContent", dis))[:600])

    if ds is None:
        return

    def mem(off, length):
        r = m.call("read_memory", {"segment": ds, "offset": off, "length": length})
        s = r.get("structuredContent", r)
        for k in ("Data", "data", "bytes", "hex"):
            if isinstance(s, dict) and k in s:
                v = s[k]
                if isinstance(v, str):
                    try:
                        return bytes.fromhex(v)
                    except ValueError:
                        return v.encode()
                return bytes(v)
        print("  mem result keys:", list(s.keys()) if isinstance(s, dict) else type(s))
        return b""

    e97c = mem(0xE97C, 32)
    print("\nDS:E97C live 16 words:", [hex(w) for w in words(e97c)])

    with open(EXE, "rb") as f:
        f.seek(0xEB7C)  # file offset = E97C + 0x200
        img = f.read(32)
    print("EXE image  16 words:", [hex(w) for w in words(img)])
    print("E97C == image:", e97c == img)

    for name, off, ln in (("141C", 0x141C, 1), ("53BA", 0x53BA, 1), ("53BE", 0x53BE, 2),
                          ("0026", 0x26, 1), ("10BE", 0x10BE, 2), ("539D", 0x539D, 2),
                          ("539F", 0x539F, 2), ("53B1", 0x53B1, 1), ("53B2", 0x53B2, 1),
                          ("53E6", 0x53E6, 1), ("53E8", 0x53E8, 1), ("3E0C", 0x3E0C, 2),
                          ("000E", 0xE, 2), ("0010", 0x10, 2), ("0094", 0x94, 1)):
        b = mem(off, ln)
        print(f"DS:{name} =", b.hex() if b else "?")


if __name__ == "__main__":
    main()