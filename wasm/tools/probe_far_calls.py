"""Ground-truth far-call distribution from the live oracle (port 3778).

Compares the ORIGINAL's blitter-function call counts against the repro's
telemetry far-call histogram. Key question: in the original, are
CopyRowToDisplay (1CFC:0A06) / BlitScratchRowToDisplay (1CFC:0A3C) /
ContrastBlend (1CFC:0A6F) / CopyStridedRows (1CFC:176A) hot like
CompareAndCopyRow (1CFC:09A8), or near-zero like the repro?
"""
import json
import sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()

# 1) list_functions
r = o.call("list_functions")
print("list_functions keys/type:", type(r).__name__, (list(r.keys()) if isinstance(r, dict) else str(r)[:200]))
with open(r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\oracle_list_functions.json", "w") as f:
    json.dump(r, f, indent=1)

# Try to find call counts per function. Shape unknown; print a sample.
if isinstance(r, dict):
    for k, v in list(r.items())[:5]:
        print("  sample:", k, "->", str(v)[:200])
elif isinstance(r, list):
    print("  list len:", len(r))
    for item in r[:5]:
        print("  item:", str(item)[:200])