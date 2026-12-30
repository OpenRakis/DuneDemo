"""Query the oracle's CFG function call counts (the original demo's hot paths)."""
import sys, json
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()
r = o.call("list_functions")
# r shape unknown; dump structure
if isinstance(r, dict):
    print("keys:", list(r.keys()))
    # find the list of functions
    for k, v in r.items():
        if isinstance(v, list):
            print(f"list '{k}' len={len(v)}")
            if v:
                print("sample[0]:", json.dumps(v[0])[:300])
elif isinstance(r, list):
    print("top-level list len", len(r))
    if r:
        print("sample[0]:", json.dumps(r[0])[:300])