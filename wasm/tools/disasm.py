"""Compact disassembly dump via the live oracle MCP (port 3778)."""
import json
import subprocess
import sys

def call(tool, args):
    p = subprocess.run([sys.executable, r"wasm\tools\mcp_call.py", tool, json.dumps(args)],
                       capture_output=True, text=True)
    return p.stdout + p.stderr

def dump(segment, offset, count):
    out = call("read_disassembly", {"segment": segment, "offset": offset, "instructionCount": count})
    off = 0
    for line in out.splitlines():
        line = line.strip()
        if line.startswith('"Offset"'):
            off = int(line.split(":")[1].strip().rstrip(","), 16) if False else int(line.split(":")[1].strip().rstrip(","))
        elif line.startswith('"Assembly"'):
            print(f"{off:04X}  {line.split(':', 1)[1].strip().rstrip(',')}")

if __name__ == "__main__":
    seg = int(sys.argv[1], 16)
    off = int(sys.argv[2], 16)
    cnt = int(sys.argv[3])
    dump(seg, off, cnt)