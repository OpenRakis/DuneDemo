"""Read the live oracle's current set block (word pair [5FD7]/[5FD9]) content."""
import sys
sys.path.insert(0, r"wasm\tools")
from mcp_oracle import Oracle, read_mem


def main() -> None:
    o = Oracle()
    ds = 0x0D48  # engine window DS
    pair = read_mem(o, ds, 0x5FD7, 8)
    off = pair[0] | (pair[1] << 8)
    seg = pair[2] | (pair[3] << 8)
    print(f"[5FD7]=off {off:#06x}  [5FD9]=seg {seg:#06x}")
    for s in (seg, 0x994D, 0x9C57):
        try:
            b = read_mem(o, s, 0, 128)
            words = [b[i] | (b[i + 1] << 8) for i in range(0, len(b) - 1, 2)]
            print(f"seg {s:#06x}: " + " ".join(f"{w:04X}" for w in words[:32]))
        except Exception as e:  # noqa: BLE001
            print(f"seg {s:#06x}: ERR {e}")


if __name__ == "__main__":
    main()