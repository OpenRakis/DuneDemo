#!/usr/bin/env python3
"""Compare the managed SqzDecoder output (wasm\\tools\\sqzcheck\\cs_out\\*.bin)
against the independent Python emulator (sqz_probe.decode_sqz) byte-for-byte.

Run the C# harness first (it populates cs_out), then this script. Exit 0 iff
every file matches exactly.
"""
import os
import sys

import sqz_probe

REPO = os.path.normpath(os.path.join(os.path.dirname(__file__), "..", ".."))
DEMO = sqz_probe.DEMO
CS_OUT = os.path.join(os.path.dirname(__file__), "sqzcheck", "bin", "Release", "net11.0", "cs_out")


def main():
    if not os.path.isdir(CS_OUT):
        print(f"cs_out not found: {CS_OUT}\nRun: dotnet run --project wasm\\tools\\sqzcheck -c Release")
        return 2

    # Load the decoder body once (same bytes the C# port transliterates).
    with open(sqz_probe.EXE, "rb") as f:
        exe = f.read()
    body = exe[sqz_probe.BODY_FILE_START:sqz_probe.BODY_FILE_END + 1]

    files = sorted(n for n in os.listdir(DEMO) if n.upper().endswith(".SQZ"))
    ok = fail = missing = 0
    for name in files:
        stem = os.path.splitext(name)[0]
        cs_path = os.path.join(CS_OUT, stem + ".bin")
        if not os.path.exists(cs_path):
            print(f"MISS {name,-12} (no C# output)")
            missing += 1
            continue
        with open(os.path.join(DEMO, name), "rb") as f:
            data = f.read()
        py_out = bytes(sqz_probe.decode_sqz(data, body)[0:data[0] | (data[1] << 8)])
        with open(cs_path, "rb") as f:
            cs_out = f.read()
        if py_out == cs_out:
            ok += 1
            print(f"MATCH {name,-12} len={len(cs_out)}")
        else:
            fail += 1
            # Locate first differing offset for diagnosis.
            n = min(len(py_out), len(cs_out))
            diff = next((i for i in range(n) if py_out[i] != cs_out[i]), n)
            print(f"DIFF  {name,-12} py={len(py_out)} cs={len(cs_out)} first_diff@{diff}")

    print(f"\n{ok} match, {fail} differ, {missing} missing")
    return 0 if (fail == 0 and missing == 0) else 1


if __name__ == "__main__":
    sys.exit(main())