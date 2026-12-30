"""Probe oracle runtime: CS:957F value, E97C staging table, 53E6/541F state."""
import json
import sys

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
from probe_957f import Mcp

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778


def main():
    m = Mcp(PORT)
    m.call("pause_emulator")
    cpu = m.call("read_cpu_state").get("structuredContent", {})
    cs = cpu["CS"]
    print("CS", hex(cs), "DS", hex(cpu["DS"]), "IP", hex(cpu["IP"]))
    # CS:957F runtime byte
    mem = m.call("read_memory", {"segment": cs, "offset": 0x957F, "length": 1})
    print("CS:957F =", mem.get("structuredContent", {}).get("Data"))
    # E97C staging table (DS segment) — 32 bytes = 16 words of pointers
    mem = m.call("read_memory", {"segment": cpu["DS"], "offset": 0xE97C, "length": 32})
    print("DS:E97C =", mem.get("structuredContent", {}).get("Data"))
    # 53E6 flag, 541F script stack ptr, 10BE, 11D2, 11D7, 0006
    for off in (0x53E6, 0x541F, 0x10BE, 0x11D2, 0x11D7, 0x0006, 0x3E0C):
        mem = m.call("read_memory", {"segment": cpu["DS"], "offset": off, "length": 2})
        print(f"DS:{off:04X} =", mem.get("structuredContent", {}).get("Data"))
    m.call("resume_emulator")


if __name__ == "__main__":
    main()