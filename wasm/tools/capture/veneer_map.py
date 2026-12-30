"""Decode the target's 1CFC veneer table (1CFC:0100..017B) into slot->native map.

usage: python veneer_map.py [--port 3778]
"""
import sys

sys.path.insert(0, r"wasm\tools\capture")
import mcpcli  # noqa: E402

MODEL = {
    0x440C: "CompareAndCopyRow",
    0x449C: "CopyRowToDisplay",
    0x4418: "RleDispatch0D99",
    0x4424: "ScratchClear",
    0x4454: "EmptyStub",
    0x442C: "FillPatternBuffer",
    0x443C: "CopyStridedRows",
    0x4490: "Rle0CF7",
    0x4484: "ScanRunsAndOutputDac",
    0x44A0: "ContrastBlend",
    0x44A4: "BlitScratchRowToDisplay",
}


def main():
    port = 3778
    if "--port" in sys.argv:
        port = int(sys.argv[sys.argv.index("--port") + 1])
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                      "params": {"name": "read_memory",
                                 "arguments": {"segment": 0x1CFC, "offset": 0x100,
                                               "length": 128}}}, port=port)
    mcpcli.post({"jsonrpc": "2.0", "id": 2, "method": "tools/call",
                 "params": {"name": "resume_emulator", "arguments": {}}}, port=port)
    b = bytes.fromhex(r["result"]["structuredContent"]["Data"])
    for off in range(0, 124, 3):
        e = b[off:off + 3]
        if e[0] == 0xE9:
            tgt = (0x100 + off + 3) + (e[1] | e[2] << 8)
            t = hex(tgt)
        elif e == bytes([0xCB, 0xCB, 0xCB]):
            tgt = None
            t = "EMPTY"
        else:
            tgt = None
            t = "??" + e.hex()
        slot = 0x4404 + (off // 3) * 4
        print(f"slot {slot:04X} veneer {0x100 + off:04X} -> native {t:8} model={MODEL.get(slot, '-')}")


if __name__ == "__main__":
    main()