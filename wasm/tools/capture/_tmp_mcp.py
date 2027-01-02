"""TEMP thin driver over mcpcli for oracle BP work (port 3778). Cleanup before commit."""
import json, sys, time
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli

PORT = 3778

def call(tool, args=None):
    return mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                        "params": {"name": tool, "arguments": args or {}}}, port=PORT)

if __name__ == "__main__":
    tool = sys.argv[1]
    args = json.loads(sys.argv[2]) if len(sys.argv) > 2 else {}
    out = call(tool, args)
    print(json.dumps(out, indent=1)[:6000])