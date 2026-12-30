#!/usr/bin/env python3
"""Find which memory offsets the BBCE decoder body READS without the body ever
having WRITTEN them (i.e. reads of untouched memory: zeros in the SqzDecoder /
sqz_probe flat model, stale heap data at runtime).

Usage: python cold_read_probe.py [FILE.SQZ ...]   (default: all dunedemo *.SQZ)
"""
import os
import sys

import sqz_probe


def analyze(name: str, data: bytes, body: bytes):
    word0 = data[0] | (data[1] << 8)
    word1 = data[3] | (data[4] << 8)
    n = len(data)

    cold = {}          # off -> count of cold reads
    written = bytearray(0x10000)

    buf = bytearray(0x10000)
    buf[0:n] = data
    cpu = sqz_probe.Cpu(body, buf)
    cpu.di = 0
    cpu.cx = n
    cpu.si = 0

    # monkey-patch memory accessors on this instance
    orig_rd8, orig_rd16 = cpu.rd8, cpu.rd16
    orig_wr8, orig_wr16 = cpu.wr8, cpu.wr16

    def rd8(off):
        o = off & 0xFFFF
        if not written[o]:
            cold[o] = cold.get(o, 0) + 1
        return orig_rd8(off)

    def rd16(off):
        o = off & 0xFFFF
        if not written[o] or not written[(o + 1) & 0xFFFF]:
            cold[o] = cold.get(o, 0) + 1
        return orig_rd16(off)

    def wr8(off, val):
        written[off & 0xFFFF] = 1
        orig_wr8(off, val)

    def wr16(off, val):
        written[off & 0xFFFF] = 1
        written[(off + 1) & 0xFFFF] = 1
        orig_wr16(off, val)

    cpu.rd8, cpu.rd16 = rd8, rd16
    cpu.wr8, cpu.wr16 = wr8, wr16

    cpu.run()

    outside = sorted(o for o in cold if o >= n or o >= word0)
    in_input_cold = sorted(o for o in cold if o < n)
    # categorize reads of unwritten bytes: input bytes ARE pre-written by the
    # loader, so treat [0, n) as warm baseline.
    truly_cold = sorted(o for o in cold if o >= n)
    print(f"{name:14} len={n:6} W0={word0:6} coldReadOffsets(total)={len(cold)} "
          f"trulyCold(>=len)={len(truly_cold)}")
    if truly_cold:
        lo, hi = truly_cold[0], truly_cold[-1]
        print(f"   truly cold range: [0x{lo:X}, 0x{hi:X}] count={sum(cold[o] for o in truly_cold)}")
        # show clusters
        clusters = []
        start = prev = truly_cold[0]
        for o in truly_cold[1:]:
            if o - prev > 64:
                clusters.append((start, prev))
                start = o
            prev = o
        clusters.append((start, prev))
        for a, b in clusters[:20]:
            print(f"   cluster 0x{a:X}..0x{b:X} ({b-a+1} bytes, reads={sum(cold[o] for o in truly_cold if a<=o<=b)})")
    return truly_cold


def main():
    exe_path = os.path.normpath(sqz_probe.EXE)
    with open(exe_path, "rb") as f:
        exe = f.read()
    body = exe[sqz_probe.BODY_FILE_START:sqz_probe.BODY_FILE_END + 1]

    files = sys.argv[1:]
    if not files:
        files = [os.path.join(sqz_probe.DEMO, n)
                 for n in sorted(os.listdir(sqz_probe.DEMO)) if n.upper().endswith(".SQZ")]
    for path in files:
        with open(path, "rb") as f:
            data = f.read()
        analyze(os.path.basename(path), data, body)


if __name__ == "__main__":
    main()