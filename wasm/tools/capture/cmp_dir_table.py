"""Fidelity gate: ResourceDirectoryData.cs must be a verbatim copy of the target.

The repro's resource directory blob is generated from dunedemo\DUNEDEM.EXE by
wasm\tools\gen_resource_directory.py using the mapping file = DS + 0xBEA0
(DS 0x3E80.. -> file 0xFD20..EOF). This check re-derives the expected bytes
from the EXE and compares them against the checked-in C# array, so any manual
edit or drift in the generated file is caught. Exit 0 = exact match.
"""
import re
import sys
import pathlib

REPO = pathlib.Path(__file__).resolve().parents[3]
EXE = REPO / "dunedemo" / "DUNEDEM.EXE"
CS = REPO / "wasm" / "DuneRepro" / "DuneRepro" / "Engine" / "Runtime" / "ResourceDirectoryData.cs"

DS_BASE = 0x3E80
DS_FILE_DELTA = 0xBEA0  # file offset = DS offset + DS_FILE_DELTA


def main() -> int:
    exe = EXE.read_bytes()
    src = CS.read_text(encoding="utf-8")
    m = re.search(r"Bytes\s*=\s*\{(.*?)\};", src, re.S)
    if not m:
        print("FAIL: no Bytes = { ... }; array found in", CS)
        return 1
    # Strip // comment lines before scanning hex bytes (comments can contain 0xNN).
    body = "\n".join(
        line for line in m.group(1).splitlines() if not line.lstrip().startswith("//")
    )
    vals = [int(x, 16) for x in re.findall(r"0x([0-9A-Fa-f]{2})", body)]
    got = bytes(vals)
    expected = exe[DS_BASE + DS_FILE_DELTA:]
    if got == expected:
        print(f"OK: ResourceDirectoryData blob matches EXE[{DS_BASE + DS_FILE_DELTA:#X}:EOF] "
              f"({len(got)} bytes)")
        return 0
    print(f"FAIL: blob length {len(got)} vs EXE region {len(expected)}")
    n = min(len(got), len(expected))
    diffs = [i for i in range(n) if got[i] != expected[i]]
    print(f"  {len(diffs)} differing bytes in the overlapping region")
    for i in diffs[:16]:
        print(f"  DS {DS_BASE + i:#06X} (file {DS_BASE + i + DS_FILE_DELTA:#07X}): "
              f"cs={got[i]:02X} exe={expected[i]:02X}")
    return 1


if __name__ == "__main__":
    sys.exit(main())