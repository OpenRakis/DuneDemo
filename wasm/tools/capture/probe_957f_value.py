"""Read the live values around the 957F write: CS:957F, DS:E97C staging, record table.

The emulator should be paused on Breakpoint 7 (MEMORY_WRITE CS:957F) — the write
instruction at 017E:2D93 has executed by the time we read.
"""
import sys
from probe_957f import Mcp

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778


def rd(m, seg, off, length):
    r = m.call("read_memory", {"segment": seg, "offset": off, "length": length})
    sc = r.get("structuredContent", {})
    return sc


def main():
    m = Mcp(PORT)
    st = m.call("pause_emulator")
    print("pause status:", st.get("structuredContent", st))
    cpu = m.call("read_cpu_state").get("structuredContent", {})
    cs = cpu.get("CS")
    ds = cpu.get("DS")
    print("CS=%s DS=%s IP=%s" % (cs, ds, cpu.get("IP")))
    css = int(cs, 16) if isinstance(cs, str) else cs
    dss = int(ds, 16) if isinstance(ds, str) else ds
    v = rd(m, css, 0x9570, 32)
    print("CS:9570:", v)
    v = rd(m, dss, 0xE97C, 64)
    print("DS:E97C:", v)
    v = rd(m, dss, 0x00B8, 0x58)
    print("DS:00B8 (record table):", v)
    v = rd(m, dss, 0x53E0, 16)
    print("DS:53E0:", v)


if __name__ == "__main__":
    main()