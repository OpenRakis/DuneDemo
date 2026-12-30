"""Dump the oracle CFG graph to a file and analyze where the RLE dispatcher really is."""
import sys, json, collections
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()
r = o.call("read_cfg_cpu_graph")
# shape?
if isinstance(r, dict):
    print("keys:", list(r.keys()))
    s = json.dumps(r)
else:
    s = str(r)
print("len:", len(s))
open(r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\vis4428e\oracle_cfg.json", "w").write(s)
print("saved")