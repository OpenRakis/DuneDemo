"""Probe first instructions of candidate native entries via oracle MCP."""
import sys

sys.path.insert(0, r"wasm\tools\capture")
import mcpcli  # noqa: E402

TARGETS = [
    ("4424_16DE", 0x16DE), ("442C_1662", 0x1662), ("443C_1817", 0x1817),
    ("4418_0DC9", 0x0DC9), ("4490_0D21", 0x0D21), ("4470_21A1", 0x21A1),
    ("447C_31DA", 0x31DA), ("441C_11DE", 0x11DE), ("4428_1660", 0x1660),
    ("4430_1807", 0x1807), ("440C_09A8", 0x09A8), ("4484_0AA4", 0x0AA4),
]


def main():
    port = 3778
    for name, off in TARGETS:
        r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                          "params": {"name": "read_disassembly",
                                     "arguments": {"segment": 0x1CFC, "offset": off,
                                                   "instructionCount": 8}}}, port=port)
        sc = r["result"]["structuredContent"]
        ins = sc["Instructions"] if isinstance(sc, dict) else []
        parts = []
        for i in ins:
            addr = i["Address"]
            o = addr["Offset"] if isinstance(addr, dict) else 0
            parts.append(f"{o:04X}:{i['Assembly']}")
        print(name, "=>", " | ".join(parts)[:240])
    mcpcli.post({"jsonrpc": "2.0", "id": 2, "method": "tools/call",
                 "params": {"name": "resume_emulator", "arguments": {}}}, port=port)


if __name__ == "__main__":
    main()