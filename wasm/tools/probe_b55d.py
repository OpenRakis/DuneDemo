"""Probe the live oracle for the B55D block-manager tranche.

Reads: CPU state, the block directory at CS:0xB435 (0x9C stride),
table-occupancy words [54AE]/[54B6], and disassembles 017E:B55D + B47A.
Usage: python wasm\tools\probe_b55d.py [out.txt]
"""
import sys
sys.path.insert(0, r"wasm\tools")
from mcp_oracle import Oracle, cpu_state, read_mem


def main() -> None:
    out = open(sys.argv[1], "w", encoding="utf-8") if len(sys.argv) > 1 else sys.stdout
    o = Oracle()

    st = cpu_state(o)
    out.write(f"cpu: {st}\n")

    # Table occupancy / cursor words in the engine globals window.
    for seg_off in (0x54AE, 0x54B6, 0x54AC, 0x5FD7, 0x5FD9):
        try:
            b = read_mem(o, 0x0D48, seg_off, 8)
            out.write(f"[{seg_off:04X}] = {b.hex(' ')}\n")
        except Exception as e:  # noqa: BLE001
            out.write(f"[{seg_off:04X}] ERR {e}\n")

    # Block directory at CS:0xB435 — 0x9C-stride entries; dump 8 entries.
    try:
        b = read_mem(o, 0x017E, 0xB435, 0x9C * 8)
        for i in range(8):
            e = b[i * 0x9C:(i + 1) * 0x9C]
            out.write(f"blk[{i}] = {e[:32].hex(' ')} ... {e[-16:].hex(' ')}\n")
    except Exception as e:  # noqa: BLE001
        out.write(f"blkdir ERR {e}\n")

    for name, off, n in (("B55D", 0xB55D, 0x120), ("B47A", 0xB47A, 0xE3),
                         ("BA32", 0xBA32, 0xC0), ("BB58", 0xBB58, 0x60)):
        try:
            r = o.call("read_disassembly",
                       {"segment": 0x017E, "offset": off, "instructionCount": n // 3})
            txt = r if isinstance(r, str) else str(r)
            out.write(f"\n=== 017E:{off:04X} disasm ===\n{txt}\n")
        except Exception as e:  # noqa: BLE001
            out.write(f"{name} disasm ERR {e}\n")

    out.flush()
    if out is not sys.stdout:
        out.close()
        print(f"wrote {sys.argv[1]}")


if __name__ == "__main__":
    main()