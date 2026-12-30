"""Check oracle health + pause status, retry CFG tools."""
import json
import sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()

for name in ("pause_emulator", "resume_emulator", "read_cpu_state"):
    try:
        r = o.call(name)
        s = json.dumps(r)
        print(f"{name}: {s[:300]}")
    except Exception as e:
        print(f"{name}: EXC {e}")

# retry the CFG tools with small timeout tolerance
for name in ("list_functions", "read_cfg_cpu_graph"):
    try:
        r = o.call(name)
        s = json.dumps(r)
        print(f"{name}: len={len(s)} head={s[:200]}")
        if not (isinstance(r, dict) and r.get("isError")):
            with open(rf"C:\Users\noalm\source\repos\DuneDemo\logs\captures\oracle_{name}.json", "w") as f:
                f.write(s)
            print(f"  saved oracle_{name}.json")
    except Exception as e:
        print(f"{name}: EXC {e}")