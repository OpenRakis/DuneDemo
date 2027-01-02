"""dump_live_disasm.py — dump live oracle disassembly for a range to a text file.

Usage: python -X utf8 dump_live_disasm.py <port> <segment> <startOff> <endOffExclusive> <outFile> [countPerCall=150]

Writes lines: "SSSS:OOOO  (hexbytes)  assembly" — the ground-truth listing used to
audit WASM ports against the live original.
"""
import json, sys, urllib.request

HDRS = {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"}
MCP = None


def post(body, timeout=120):
    req = urllib.request.Request(MCP, data=json.dumps(body).encode(), headers=HDRS)
    try:
        with urllib.request.urlopen(req, timeout=timeout) as r:
            text = r.read().decode("utf-8", "replace")
    except urllib.error.HTTPError as e:
        text = e.read().decode("utf-8", "replace") if e.fp else ""
        sys.stderr.write("HTTP %s: %s\n" % (e.code, text[:200]))
        return None
    if "data:" in text:
        text = "\n".join(l[5:].lstrip() for l in text.splitlines() if l.startswith("data:"))
    try:
        return json.loads(text) if text.strip() else None
    except json.JSONDecodeError:
        return None


def main():
    global MCP
    port = sys.argv[1]
    seg = int(sys.argv[2], 0)
    start = int(sys.argv[3], 0)
    end = int(sys.argv[4], 0)
    out = sys.argv[5]
    per = int(sys.argv[6]) if len(sys.argv) > 6 else 150
    MCP = "http://localhost:%s/mcp" % port
    post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
          "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "dump", "version": "1.0"}}})
    post({"jsonrpc": "2.0", "method": "notifications/initialized"})

    lines = []
    off = start
    while off < end:
        n = min(per, (end - off + 15) // 4)  # rough instruction-count guess
        r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                  "params": {"name": "read_disassembly",
                             "arguments": {"segment": seg, "offset": off, "instructionCount": n}}})
        if r is None or "error" in (r or {}):
            sys.stderr.write("call failed at off=%04X: %s\n" % (off, json.dumps(r)[:200] if r else "none"))
            break
        sc = r.get("result", {}).get("structuredContent")
        if not sc:
            sys.stderr.write("no structuredContent at off=%04X\n" % off)
            break
        items = sc if isinstance(sc, list) else sc.get("Instructions", sc.get("items", []))
        if isinstance(sc, dict) and not items:
            sys.stderr.write("unexpected shape: %s\n" % json.dumps(sc)[:200])
            break
        if not items:
            break
        last_off = off
        for it in items:
            o = it["Address"]["Offset"] if isinstance(it.get("Address"), dict) else it["Offset"]
            lines.append("%04X:%04X  (%s)  %s" % (seg, o, it["Bytes"], it["Assembly"]))
            last_off = o
        if len(items) < 2:
            break
        off = last_off + len(bytes.fromhex(items[-1]["Bytes"]))
        # advance past the last instruction using its byte length
        off = last_off + max(1, len(bytes.fromhex(items[-1]["Bytes"])))
    with open(out, "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")
    print("wrote %d lines covering %04X..%04X -> %s" % (len(lines), start, off, out))


if __name__ == "__main__":
    main()