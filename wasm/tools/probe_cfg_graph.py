"""Dump the oracle CFG graph and analyze 1CFC blitter function call counts."""
import json
import sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()
r = o.call("read_cfg_cpu_graph")
if isinstance(r, dict) and r.get("isError"):
    print("ERROR:", json.dumps(r)[:500])
    sys.exit(1)
with open(r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\oracle_cfg_graph.json", "w") as f:
    json.dump(r, f)
print("dumped, type:", type(r).__name__)
if isinstance(r, dict):
    print("keys:", list(r.keys())[:20])
    for k, v in list(r.items())[:10]:
        print(f"  {k}: {str(v)[:150]}")
elif isinstance(r, list):
    print("len:", len(r))
    print("first:", str(r[0])[:300] if r else "empty")
elif isinstance(r, str):
    print("str len:", len(r), r[:300])