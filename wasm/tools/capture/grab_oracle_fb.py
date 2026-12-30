"""Grab oracle FB A0000 in 4096 chunks while paused; write logs/captures/oracle_fb.bin."""
import json, subprocess, sys, os

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import mcpcli

OUT = sys.argv[1] if len(sys.argv) > 1 else r"logs\captures\oracle_fb.bin"
PORT = sys.argv[2] if len(sys.argv) > 2 else "3779"
mcpcli.handshake(PORT)
post = mcpcli.post

post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
      "params": {"name": "pause_emulator", "arguments": {}}})
raw = bytearray()
for off in range(0, 64000, 4096):
    r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": "read_memory",
                         "arguments": {"segment": 0xA000, "offset": off, "length": 4096}}})
    sc = (r or {}).get("result", {}).get("structuredContent", {})
    hexs = sc.get("Data") if isinstance(sc, dict) else None
    if not hexs:
        print("chunk failed at", off, json.dumps(r)[:200]); sys.exit(1)
    raw.extend(bytes.fromhex(hexs))
    print("chunk", off, "ok", len(raw))
open(OUT, "wb").write(bytes(raw))
print("wrote", OUT, len(raw))
post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
      "params": {"name": "resume_emulator", "arguments": {}}})