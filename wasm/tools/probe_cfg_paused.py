"""Pause oracle, then retry CFG tools (maybe they need paused state)."""
import json
import sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()
print("pause:", json.dumps(o.call("pause_emulator")))
print("pause again:", json.dumps(o.call("pause_emulator")))

for name in ("list_functions", "read_cfg_cpu_graph"):
    try:
        r = o.call(name)
        s = json.dumps(r)
        print(f"{name}: len={len(s)} head={s[:150]}")
        if not (isinstance(r, dict) and r.get("isError")):
            with open(rf"C:\Users\noalm\source\repos\DuneDemo\logs\captures\oracle_{name}.json", "w") as f:
                f.write(s)
            print(f"  SAVED oracle_{name}.json")
    except Exception as e:
        print(f"{name}: EXC {e}")

print("resume:", json.dumps(o.call("resume_emulator")))