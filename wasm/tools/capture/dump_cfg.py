"""Dump the oracle CFG graph to a file and analyze where the RLE dispatcher really is."""
import sys, json, collections
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

port = sys.argv[1] if len(sys.argv) > 1 else "3778"
outfile = sys.argv[2] if len(sys.argv) > 2 else r"C:\Users\noalm\source\repos\DuneDemo\logs\captures\vis4428e\oracle_cfg.json"
o = Oracle(f"http://localhost:{port}/mcp")
r = o.call("read_cfg_cpu_graph")
# shape?
if isinstance(r, dict):
    print("keys:", list(r.keys()))
    s = json.dumps(r)
else:
    s = str(r)
print("len:", len(s))
open(outfile, "w").write(s)
print("saved", outfile)