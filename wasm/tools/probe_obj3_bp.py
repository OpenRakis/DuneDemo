"""Which seam-region code actually executes on the live oracle?

Adds CPU_EXECUTION_ADDRESS breakpoints at a spread of engine offsets, resumes,
and reports which addresses trap (read_cpu_state IP after the auto-pause).
Also captures a screenshot so the visual state is visible.

Usage: python -X utf8 wasm\tools\probe_obj3_bp.py [watch-seconds]
"""
import json
import sys
import time
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from mcp_oracle import Oracle  # noqa: E402

PORT = 8081
CS_ENGINE = 0x17E

# Engine-offset addresses of interest (linear = 0x17E0 + offset).
TARGETS = {
    0x8AA6: "8AA6 seam entry (Branch B)",
    0x8BB5: "8BB5 Block8BB5 entry",
    0x8BC8: "8BC8 the [bp+6] store (post-lds)",
    0x3F8B: "3F8B ScenePumpDispatch",
    0x411E: "411E RingInit",
    0x5247: "5247 walk",
    0x2B41: "2B41 tick dispatch",
    0x1254: "1254 thunk",
}


def main():
    watch_s = float(sys.argv[1]) if len(sys.argv) > 1 else 20.0
    o = Oracle(url=f"http://localhost:{PORT}/mcp")

    ids = []
    for off in sorted(TARGETS):
        r = o.call("add_breakpoint", {"address": CS_ENGINE * 16 + off,
                                       "type": "CPU_EXECUTION_ADDRESS",
                                       "condition": None})
        if isinstance(r, dict) and "Id" in r:
            ids.append(r["Id"])
        else:
            print(f"bp add failed @ {off:#06X}: {json.dumps(r)[:200]}")
    print(f"added {len(ids)} breakpoints")

    o.call("resume_emulator")
    hits = {}
    t0 = time.time()
    while time.time() - t0 < watch_s:
        time.sleep(0.5)
        st = o.call("pause_emulator")
        if isinstance(st, str) and "already" in st.lower():
            cpu = o.call("read_cpu_state")
            ip = cpu.get("IP", cpu.get("ip"))
            ip = int(ip, 16) if isinstance(ip, str) else int(ip)
            off = ip - CS_ENGINE * 16
            hits.setdefault(off, 0)
            hits[off] += 1
            o.call("resume_emulator")
    print(f"watched {time.time() - t0:.1f}s; distinct trap offsets: {len(hits)}")
    for off, n in sorted(hits.items()):
        print(f"  HIT CS:{off:04X} x{n}  ({TARGETS.get(off, '?')})")
    o.call("clear_breakpoints")
    o.call("resume_emulator")

    # Visual state
    try:
        shot = o.call("screenshot")
        if isinstance(shot, dict):
            print("screenshot keys:", list(shot.keys()))
            fp = shot.get("FilePath")
            if fp:
                print("screenshot file:", fp)
    except Exception as e:  # noqa: BLE001
        print("screenshot err:", e)
    print("done")


if __name__ == "__main__":
    main()