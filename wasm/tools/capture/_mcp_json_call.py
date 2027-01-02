# Minimal MCP tool-call wrapper: builds JSON args in-process to dodge
# PowerShell -> python.exe argv quote stripping.
# Usage: python _mcp_json_call.py <port> <tool> [key=value ...]
import sys, json, importlib.util, os

here = os.path.dirname(os.path.abspath(__file__))
spec = importlib.util.spec_from_file_location("mcpcli_mod", os.path.join(here, "mcpcli.py"))
mcpcli = importlib.util.module_from_spec(spec)
spec.loader.exec_module(mcpcli)  # __name__ != "__main__", so no CLI parsing runs

port = int(sys.argv[1])
tool = sys.argv[2]
args = {}
for kv in sys.argv[3:]:
    k, _, v = kv.partition("=")
    try:
        args[k] = json.loads(v)
    except Exception:
        args[k] = v

mcpcli.handshake(port)
r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                  "params": {"name": tool, "arguments": args}}, port=port)
if r is None:
    sys.exit(1)
if "error" in r:
    print("ERROR", json.dumps(r["error"])[:400]); sys.exit(1)
sc = r.get("result", {}).get("structuredContent")
print(json.dumps(sc)[:2000000] if sc is not None else json.dumps(r)[:2000])