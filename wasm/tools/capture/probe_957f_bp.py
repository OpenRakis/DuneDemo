"""Does the target write CS:957F during normal run? Write-BP on linear 0xAD5F.

Poll: sleep, then pause_emulator once. 'Already paused' = stopped on its own
(breakpoint hit); 'Paused' = our poll paused it, so resume and keep waiting.
"""
import sys
import time

sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
from probe_957f import Mcp

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
LINEAR = 0x17E * 16 + 0x957F  # 0xAD5F


def main():
    m = Mcp(PORT)
    m.call("resume_emulator")
    bp = m.call("add_breakpoint", {"address": LINEAR, "type": "MEMORY_WRITE", "condition": None})
    print("bp:", bp.get("structuredContent", bp))
    for i in range(30):
        time.sleep(2)
        st = m.call("pause_emulator")
        txt = str(st.get("structuredContent", st))
        if "Already paused" in txt:
            cpu = m.call("read_cpu_state").get("structuredContent", {})
            print("HIT after ~%ds: IP=%#x AX=%#x CX=%#x DX=%#x BX=%#x cycles=%s"
                  % (2 * (i + 1), cpu["IP"], cpu["EAX"], cpu["ECX"], cpu["EDX"], cpu["EBX"], cpu["Cycles"]))
            return
        m.call("resume_emulator")  # our poll paused it; keep waiting
    print("no hit in 60s — RunScript's 957F write does NOT fire during normal run")


if __name__ == "__main__":
    main()