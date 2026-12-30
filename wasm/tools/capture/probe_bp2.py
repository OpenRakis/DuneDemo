"""Decisive breakpoint-mechanism test on the live oracle.

Sets CPU_EXECUTION_ADDRESS breakpoints on:
  - 017E:B300 (TimerIrqHandler, linear 0x1CAE0) — guaranteed hot (PIT IRQ)
  - 017E:2D51 (RunScript entry,  linear 0x1AB31) — the suspect
Resumes, polls pause_emulator for a window, and classifies each pause by IP.
Usage: python probe_bp2.py [port] [seconds]
"""
import sys
import time
from probe_957f import Mcp

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
WINDOW = int(sys.argv[2]) if len(sys.argv) > 2 else 90

IRQ_LIN = 0x17E0 + 0xB300   # 0x1CAE0
RUNSCRIPT_LIN = 0x17E0 + 0x2D51  # 0x1AB31


def main():
    m = Mcp(PORT)
    print("resume:", m.call("resume_emulator"))
    bpa = m.call("add_breakpoint", {"address": IRQ_LIN, "type": "CPU_EXECUTION_ADDRESS"})
    bpb = m.call("add_breakpoint", {"address": RUNSCRIPT_LIN, "type": "CPU_EXECUTION_ADDRESS"})
    ida = bpa.get("structuredContent", {}).get("Id") or bpa.get("Id")
    idb = bpb.get("structuredContent", {}).get("Id") or bpb.get("Id")
    print("bp irq:", ida, "bp runscript:", idb)

    counts = {"irq": 0, "runscript": 0, "other": 0}
    others = []
    t0 = time.time()
    while time.time() - t0 < WINDOW:
        time.sleep(2)
        st = m.call("pause_emulator")
        # pause_emulator returns "Already paused" when paused (breakpoint hit),
        # "Paused" when it paused a running emulator.
        txt = str(st.get("structuredContent", st)) if isinstance(st, dict) else str(st)
        if "Already paused" in txt:
            cpu = m.call("read_cpu_state").get("structuredContent", {})
            ip = cpu.get("IP") or cpu.get("Ip")
            if isinstance(ip, str):
                ip = int(ip, 16)
            if ip is None:
                counts["other"] += 1
                others.append(str(cpu)[:200])
            elif 0xB2F0 <= ip <= 0xB310:
                counts["irq"] += 1
            elif 0x2D40 <= ip <= 0x2D60:
                counts["runscript"] += 1
            else:
                counts["other"] += 1
                others.append(hex(ip) if ip else "?")
        m.call("resume_emulator")  # our poll paused it (or released the pause); keep waiting
    print("elapsed:", round(time.time() - t0, 1), "s")
    print("counts:", counts)
    if others:
        from collections import Counter
        print("other ips:", Counter(others).most_common(10))


if __name__ == "__main__":
    main()