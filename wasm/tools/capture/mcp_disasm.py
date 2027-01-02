"""Read live emulator memory via MCP and disassemble with capstone (16-bit x86).

usage:
  python -X utf8 mcp_disasm.py disasm <seg:off> <count>   # disasm N instructions at live addr
  python -X utf8 mcp_disasm.py dump <seg:off> <len>       # raw hex dump
  python -X utf8 mcp_disasm.py read <seg> <off> <len>     # raw bytes (hex)
Port: env ORACLE_PORT or default 3778.
"""
import http.client, json, os, sys
import capstone

PORT = int(os.environ.get("ORACLE_PORT", "3778"))
_c = http.client.HTTPConnection("localhost", PORT, timeout=120)
HDRS = {"Content-Type": "application/json",
        "Accept": "application/json, text/event-stream"}
_inited = False


def post(body):
    global _c, _inited
    if not _inited:
        _inited = True  # prevent recursion
        post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
              "params": {"protocolVersion": "2025-03-26",
                         "clientInfo": {"name": "mcp_disasm", "version": "1"}}})
        post({"jsonrpc": "2.0", "id": 0, "method": "notifications/initialized"})
    for attempt in range(6):
        try:
            _c.request("POST", "/mcp", json.dumps(body), HDRS)
            r = _c.getresponse()
            text = r.read().decode("utf-8", "replace")
            if "data:" in text:
                text = "\n".join(l[5:].lstrip() for l in text.splitlines()
                                 if l.startswith("data:"))
            return json.loads(text) if text.strip() else None
        except (OSError, http.client.HTTPException):
            try:
                _c.close()
            except Exception:
                pass
            _c = http.client.HTTPConnection("localhost", PORT, timeout=120)
    raise RuntimeError("MCP connection failed after retries")


def read_memory(seg, off, length):
    """Read live emulator memory; returns bytes."""
    r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": "read_memory",
                         "arguments": {"segment": seg, "offset": off,
                                       "length": min(length, 4096)}}})
    if r is None:
        raise RuntimeError("no response")
    sc = r.get("result", {}).get("structuredContent") or {}
    for k in ("Data", "data", "Bytes", "bytes", "Value", "value"):
        v = sc.get(k)
        if isinstance(v, str):
            return bytes.fromhex(v)
        if isinstance(v, (bytes, bytearray)):
            return bytes(v)
        if isinstance(v, list):
            return bytes(v)
    # content fallback
    content = r.get("result", {}).get("content")
    if content:
        txt = content[0].get("text", "")
        try:
            return bytes.fromhex(txt.strip())
        except ValueError:
            pass
    raise RuntimeError(f"read_memory unrecognized response: {json.dumps(r)[:300]}")


def main():
    if len(sys.argv) < 4:
        print(__doc__)
        return
    cmd = sys.argv[1]
    if cmd == "read":
        seg, off, ln = int(sys.argv[2], 16), int(sys.argv[3], 16), int(sys.argv[4])
        data = read_memory(seg, off, ln)
        print(data.hex())
        return
    if cmd == "dump":
        seg, off, ln = int(sys.argv[2].split(":")[0], 16), int(sys.argv[2].split(":")[1], 16), int(sys.argv[3])
        data = read_memory(seg, off, ln)
        for i in range(0, len(data), 16):
            chunk = data[i:i + 16]
            hexs = " ".join(f"{b:02X}" for b in chunk)
            print(f"{seg:04X}:{off + i:04X}  {hexs}")
        return
    if cmd == "disasm":
        seg, off, n = int(sys.argv[2].split(":")[0], 16), int(sys.argv[2].split(":")[1], 16), int(sys.argv[3])
        # read generous bytes (2 bytes/instr typical for 16-bit; allow up to 4096)
        data = read_memory(seg, off, min(n * 4, 4096))
        md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_16)
        md.detail = True
        base = seg * 16 + off
        count = 0
        for ins in md.disasm(data, base):
            print(f"{seg:04X}:{ins.address - base + off:04X}  {ins.mnemonic} {ins.op_str}")
            count += 1
            if count >= n:
                break
        return
    print(__doc__)


if __name__ == "__main__":
    main()