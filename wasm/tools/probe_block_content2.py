"""Dump live oracle block words at 0x8E02:offset 0x64 (the [5FD7] far pointer)."""
import sys
sys.path.insert(0, r"wasm\tools")
from mcp_oracle import Oracle, read_mem


def main() -> None:
    o = Oracle()
    pair = read_mem(o, 0x0D48, 0x5FD7, 4)
    off = pair[0] | (pair[1] << 8)
    seg = pair[2] | (pair[3] << 8)
    print(f"far pair: off {off:#06x} seg {seg:#06x}")
    b = read_mem(o, seg, off, 256)
    words = [b[i] | (b[i + 1] << 8) for i in range(0, len(b) - 1, 2)]
    print("words @ off: " + " ".join(f"{w:04X}" for w in words[:64]))
    # also scan for 0xFFFF terminator in the following 4KB
    b2 = read_mem(o, seg, off, 8192)
    for i in range(0, len(b2) - 1):
        if b2[i] == 0xFF and b2[i + 1] == 0xFF:
            print(f"first FFFF FFFF at off {off + i:#06x}")
            break


if __name__ == "__main__":
    main()