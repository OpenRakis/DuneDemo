"""Is the oracle alive? Resume, wait, read IP twice; also list breakpoints."""
import sys
import time
from probe_957f import Mcp

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778


def main():
    m = Mcp(PORT)
    print("resume:", m.call("resume_emulator"))
    for i in range(3):
        time.sleep(3)
        cpu = m.call("read_cpu_state").get("structuredContent", {})
        print(f"t={3*(i+1)}s IP={cpu.get('IP')} CS={cpu.get('CS')} DS={cpu.get('DS')} cycles={cpu.get('Cycles')}")
    print("breakpoints:", m.call("list_breakpoints"))


if __name__ == "__main__":
    main()