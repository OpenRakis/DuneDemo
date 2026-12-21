"""Dump the 8086 instruction trace of the real .SQZ decoder body (Python ref).

Usage: python trace_py.py NAME [maxlines]
Writes trace_py_NAME.txt with one line per executed instruction:
    segoff op si di cx bp ax cf zf df
`segoff` is the segment offset of the opcode (body base = 0xBBCE).
"""
import sys
import os
import sqz_probe

BODY_BASE_SEG = 0xBBCE  # segment offset of code[0] (file 0xBDCE)


def main():
    name = sys.argv[1] if len(sys.argv) > 1 else "DUNEPCS"
    exe = open(sqz_probe.EXE, "rb").read()
    body = exe[sqz_probe.BODY_FILE_START:sqz_probe.BODY_FILE_END + 1]
    path = os.path.join(sqz_probe.DEMO, name + ".SQZ")
    data = open(path, "rb").read()

    cpu = sqz_probe.Cpu(body, bytearray(0x10000))
    cpu.mem[0:len(data)] = data  # decode_sqz loads the packed stream at offset 0
    cpu.di = 0
    cpu.cx = len(data)
    cpu.si = 0

    lines = []

    def tr(c, ip, op):
        # ip captured in run() is the opcode's code offset (pre-increment).
        seg = BODY_BASE_SEG + ip
        lines.append(
            f"{seg:04X} {op:02X} si={c.si:04X} di={c.di:04X} cx={c.cx:04X} "
            f"bp={c.bp:04X} ax={c.ax:04X} cf={c.cf} zf={c.zf} df={c.df}"
        )

    cpu.trace = tr
    cpu.run()

    out = os.path.join(os.path.dirname(os.path.abspath(__file__)), f"trace_py_{name}.txt")
    with open(out, "w") as f:
        f.write("\n".join(lines))
    print(f"{name}: {len(lines)} instructions -> {out}")
    print(f"word0={data[0] | (data[1] << 8)} filesize={len(data)}")


if __name__ == "__main__":
    main()