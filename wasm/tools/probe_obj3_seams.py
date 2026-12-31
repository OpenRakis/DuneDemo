"""Objective #3 oracle probe: (1) self-modifying-code check — runtime bytes at
every seam entry vs the static file; (2) live W[60C7]/W[60C9] (the far pointer
Block8BB5's `lds si,[60c7]` loads DS from); (3) DS register at the 8BC8
`mov [bp+6],dx` store (engine window vs switched view); (4) live B[51F2].

Usage: python -X utf8 wasm\tools\probe_obj3_seams.py [watch-seconds]
Reuses the Oracle MCP client from wasm\tools\mcp_oracle.py (port 8081).
"""
import json
import sys
import time
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from mcp_oracle import Oracle  # noqa: E402

PORT = 8081
EXE = Path(__file__).resolve().parents[2] / "build" / "DUNEDEM.EXE"

# Every seam entry / ported target whose bytes the ports are based on.
TARGETS = [
    0x503F, 0x505B, 0x5085, 0x508B, 0x5092, 0x509A, 0x2C75, 0x2CAB,
    0x2B41, 0x2B48, 0x8AA6, 0x8A19, 0x8A66, 0x8BB5, 0x5625, 0x5632,
    0x21D0, 0x4A79, 0x449E, 0x1254, 0x3263, 0x290C, 0x323A, 0x3269,
    0x43F7, 0x8904, 0x895D, 0x48AB, 0x3369, 0x3392, 0x5247, 0x52A2,
    0x52AF, 0x48BA, 0x48CD, 0x48E2,
]


def as_int(v):
    return int(v, 16) if isinstance(v, str) else int(v)


def main():
    watch_s = float(sys.argv[1]) if len(sys.argv) > 1 else 20.0
    o = Oracle(url=f"http://localhost:{PORT}/mcp")
    data = EXE.read_bytes()

    st = o.call("read_cpu_state")
    print("CPU:", json.dumps(st))
    # Engine bases are FIXED ground truth (CS=0x17E, DS=SS=0xD48). The live
    # state can be sampled mid-far-call inside the blitter segment (0x1CFC),
    # so never use it as the base for engine-offset reads.
    cs, ds = 0x17E, 0xD48
    print(f"engine bases: CS={cs:#06X} DS={ds:#06X} (live: "
          f"CS={as_int(st.get('CS', st.get('cs', 0))):#06X} "
          f"DS={as_int(st.get('DS', st.get('ds', 0))):#06X} "
          f"SS={as_int(st.get('SS', st.get('ss', 0))):#06X})")

    def read_hex(seg, off, length):
        r = o.call("read_memory", {"segment": seg, "offset": off, "length": length})
        if isinstance(r, dict):
            return bytes.fromhex(r["Data"])
        if isinstance(r, str):
            return bytes.fromhex(r)
        return bytes(r)

    # 1) Self-modifying-code check at every seam entry (16 bytes each).
    diffs = 0
    for t in TARGETS:
        rb = read_hex(cs, t, 16)
        sb = data[t + 0x200: t + 0x200 + 16]
        if rb != sb:
            diffs += 1
            print(f"SMC DIFF at CS:{t:04X}: runtime={rb.hex(' ')} static={sb.hex(' ')}")
    print(f"self-mod check: {len(TARGETS)} targets, {diffs} diffs")

    # 2) Live far pointer W[60C7]/W[60C9] as seen through the engine window.
    for off, name in ((0x60C7, "W[60C7] block-src offset"),
                      (0x60C9, "W[60C9] block-src segment"),
                      (0x5FF0, "W[5FF0] ES slot"),
                      (0x60BB, "W[60BB]"), (0x60BD, "W[60BD]"),
                      (0x60BF, "W[60BF]"), (0x60C1, "W[60C1]")):
        b = read_hex(ds, off, 2)
        print(f"{name}: {int.from_bytes(b, 'little'):04X}")
    b = read_hex(ds, 0x51F2, 1)
    print(f"B[51F2]: {b[0]:02X}")

    # 3) DS at the 8BC8 `mov [bp+6],dx` store (inside Block8BB5, post-lds).
    bp_linear = cs * 16 + 0x8BC8
    r = o.call("add_breakpoint", {"address": bp_linear,
                                   "type": "CPU_EXECUTION_ADDRESS",
                                   "condition": None})
    print("exec bp @8BC8 ->", json.dumps(r))
    o.call("resume_emulator")
    t0 = time.time()
    hit = False
    while time.time() - t0 < watch_s:
        time.sleep(1.0)
        st2 = o.call("pause_emulator")
        if isinstance(st2, str) and "already" in st2.lower():
            st3 = o.call("read_cpu_state")
            ds_bp = as_int(st3.get("DS", st3.get("ds", 0)))
            ss_bp = as_int(st3.get("SS", st3.get("ss", 0)))
            ip = st3.get("IP", st3.get("ip"))
            print(f"BP HIT @8BC8 after {time.time() - t0:.1f}s: "
                  f"DS={ds_bp:#06X} SS={ss_bp:#06X} IP={ip}")
            hit = True
            break
    if not hit:
        print("no 8BC8 hit within watch window")
    o.call("clear_breakpoints")
    o.call("resume_emulator")
    print("done")


if __name__ == "__main__":
    main()