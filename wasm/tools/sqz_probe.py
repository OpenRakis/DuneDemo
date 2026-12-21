#!/usr/bin/env python3
"""Probe the .SQZ container RLE payload by mechanically emulating the
decoder body (segment 017E:BBCE, file offset 0xBDCE..0xBE9C of DUNEDEM.EXE)
instruction-by-instruction over a flat memory model.

The body is position-independent: it reads the packed stream from DS:SI
(SI = incoming DI) and writes the unpacked data to ES:DI. We model
DS == ES == one flat bytearray, so segments collapse to offsets.

Usage:
  python sqz_probe.py            # probe every dunedemo\*.SQZ
  python sqz_probe.py FILE       # probe one file, dump output hex
"""
import sys
import os
import struct

EXE = os.path.join(os.path.dirname(__file__), "..", "..", "build", "unpacked.exe")
DEMO = os.path.join(os.path.dirname(__file__), "..", "..", "dunedemo")

BODY_FILE_START = 0xBDCE
BODY_FILE_END = 0xBE9C  # inclusive (ret)

# d-form ALU opcodes 00-03,08-0B,10-13,18-1B,20-23,28-2B,30-33,38-3B:
# digit=(op>>3)&7 -> 0=add 1=or 2=adc 3=sbb 4=and 5=sub 6=xor 7=cmp;
# op&1: 0=8-bit operand 1=16-bit; op&2: 0=dest is r/m, 1=dest is reg.
_ALU_DFORM = frozenset(g * 8 + d for g in range(8) for d in range(4))


class Cpu:
    """Minimal 8086 subset emulator covering the decoder body.

    Code is fetched from the EXE body bytes (position-independent); data
    operations use a flat 64K model (DS == ES == one 64 KiB segment).
    """

    def __init__(self, code: bytes, mem: bytearray):
        self.code = code
        self.mem = mem
        self.ax = self.bx = self.cx = self.dx = 0
        self.si = self.di = self.bp = 0
        self.sp = 0
        self.ds = self.es = self.ss = self.cs = 0
        self.cf = self.zf = self.sf = self.of = 0
        self.df = 0
        self.ip = 0
        self.halted = False
        self.steps = 0
        self.trace = None  # optional callback(cpu, ip, op) for divergence hunting
        self._stack = []

    # --- flag helpers -------------------------------------------------
    def set_zsf16(self, val: int):
        val &= 0xFFFF
        self.zf = 1 if val == 0 else 0
        self.sf = 1 if val & 0x8000 else 0

    def set_zsf8(self, val: int):
        val &= 0xFF
        self.zf = 1 if val == 0 else 0
        self.sf = 1 if val & 0x80 else 0

    # --- memory -------------------------------------------------------
    def rd8(self, off: int) -> int:
        return self.mem[off & 0xFFFF]

    def rd16(self, off: int) -> int:
        off &= 0xFFFF
        return self.mem[off] | (self.mem[(off + 1) & 0xFFFF] << 8)

    def wr8(self, off: int, val: int):
        self.mem[off & 0xFFFF] = val & 0xFF

    def wr16(self, off: int, val: int):
        off &= 0xFFFF
        self.mem[off] = val & 0xFF
        self.mem[(off + 1) & 0xFFFF] = (val >> 8) & 0xFF

    # --- run ----------------------------------------------------------
    def run(self, max_steps: int = 200_000_000):
        mem = self.mem
        code = self.code
        while not self.halted:
            self.steps += 1
            if self.steps > max_steps:
                raise RuntimeError("step limit exceeded")
            op = code[self.ip]
            ip = self.ip
            self.ip = (self.ip + 1) & 0xFFFF
            if self.trace is not None:
                self.trace(self, ip, op)

            # --- simple register immediates / one-byte opcodes ---
            if op == 0x51:  # push cx
                self._push(self.cx)
            elif op == 0x57:  # push di
                self._push(self.di)
            elif op == 0x1E:  # push ds
                self._push(0)  # DS unused in flat model
            elif op == 0x06:  # push es
                self._push(0)
            elif op == 0x1F:  # pop ds
                self._pop()
            elif op == 0x5F:  # pop di
                self.di = self._pop()
            elif op == 0x59:  # pop cx
                self.cx = self._pop()
            elif op == 0xC3:  # ret
                self.halted = True
            elif op == 0xAC:  # lodsb
                self.ax = (self.ax & 0xFF00) | mem[self.si & 0xFFFF]
                self.si = (self.si + 1) & 0xFFFF
            elif op == 0xAD:  # lodsw
                self.ax = self.rd16(self.si)
                self.si = (self.si + 2) & 0xFFFF
            elif op == 0xA4:  # movsb
                self._movs(1)
            elif op == 0xA5:  # movsw
                self._movs(2)
            elif op == 0xF3:  # rep prefix
                self._rep()
            elif op in _ALU_DFORM:  # 00-3B d-form ALU r/m,r
                self._modrm_arith(op)
            elif op == 0x8C:  # mov r/m16, sreg
                self._modrm_sreg_from_seg(op)
            elif op == 0x8E:  # mov sreg, r/m16
                self._modrm_sreg_to_seg(op)
            elif 0xB0 <= op <= 0xB7:  # mov r8, imm8
                imm = self.code[self.ip]
                self.ip += 1
                self._set_reg8(op & 7, imm)
            elif 0xB8 <= op <= 0xBF:  # mov r16, imm16
                imm = struct.unpack_from("<H", code, self.ip)[0]
                self.ip += 2
                self._set_reg(op & 7, imm)
            elif op == 0xF9:  # stc
                self.cf = 1
            elif op == 0xFD:  # std
                self.df = 1
            elif op == 0xFC:  # cld
                self.df = 0
            elif op == 0x41:  # inc cx
                self.cx = self._incdec(self.cx + 1, 16, False)
            elif op == 0x45:  # inc bp
                self.bp = self._incdec(self.bp + 1, 16, False)
            elif op == 0x46:  # inc si
                self.si = self._incdec(self.si + 1, 16, False)
            elif op == 0x4E:  # dec si
                self.si = self._incdec(self.si - 1, 16, False)
            elif op == 0x4F:  # dec di
                self.di = self._incdec(self.di - 1, 16, False)
            elif op == 0x96:  # xchg si,ax
                self.si, self.ax = self.ax, self.si
            elif op == 0x97:  # xchg di,ax
                self.di, self.ax = self.ax, self.di
            elif op == 0xE2:  # loop rel8
                rel = struct.unpack_from("<b", code, self.ip)[0]
                self.ip = (self.ip + 1) & 0xFFFF
                self.cx = (self.cx - 1) & 0xFFFF
                if self.cx != 0:
                    self.ip = (self.ip + rel) & 0xFFFF
            elif 0x70 <= op <= 0x7F:  # jcc rel8
                rel = struct.unpack_from("<b", code, self.ip)[0]
                self.ip = (self.ip + 1) & 0xFFFF
                if self._jcc(op & 0x0F):
                    self.ip = (self.ip + rel) & 0xFFFF
            elif op == 0xEB:  # jmp short rel8
                rel = struct.unpack_from("<b", code, self.ip)[0]
                self.ip = (self.ip + 1 + rel) & 0xFFFF
            elif op == 0xE9:  # jmp rel16
                rel = struct.unpack_from("<h", code, self.ip)[0]
                self.ip = (self.ip + 2 + rel) & 0xFFFF
            elif op == 0x90:  # nop / xchg ax,ax
                pass
            # --- arithmetic / mov with modrm ---
            elif op in (0x8B, 0x89, 0x8A):
                self._modrm_arith(op)
            elif op == 0x83:  # arith r/m16, imm8
                self._modrm_arith_imm(op)
            elif op == 0x80:  # arith r/m8, imm8
                self._modrm_arith_imm8(op)
            elif op == 0xD1:  # shift r/m16, 1
                self._modrm_shift1(op)
            elif op == 0xC1:  # shift r/m16, imm8
                self._modrm_shift_imm(op)
            else:
                raise RuntimeError(f"unhandled opcode {op:02X} at code offset {ip:04X}")

    # --- push/pop -----------------------------------------------------
    def _push(self, val: int):
        # flat stack model: we don't need real stack memory, just a list
        self._stack.append(val & 0xFFFF)

    def _pop(self) -> int:
        return self._stack.pop()

    _stack = None

    def reset_stack(self):
        self._stack = []

    # --- string ops ---------------------------------------------------
    def _movs(self, width: int):
        if width == 1:
            b = self.mem[self.si]
            self.mem[self.di] = b
            step = 1
        else:
            w = self.rd16(self.si)
            self.wr16(self.di, w)
            step = 2
        if self.df:
            self.si = (self.si - step) & 0xFFFF
            self.di = (self.di - step) & 0xFFFF
        else:
            self.si = (self.si + step) & 0xFFFF
            self.di = (self.di + step) & 0xFFFF

    def _rep(self):
        # prefix byte F3 applies to the next string op; CX-counted
        op = self.code[self.ip]
        self.ip += 1
        if op == 0xA4:  # rep movsb
            while self.cx != 0:
                self._movs(1)
                self.cx = (self.cx - 1) & 0xFFFF
        elif op == 0xA5:  # rep movsw
            while self.cx != 0:
                self._movs(2)
                self.cx = (self.cx - 1) & 0xFFFF
        else:
            raise RuntimeError(f"rep with unexpected op {op:02X}")

    # --- flags for jcc --------------------------------------------------
    def _jcc(self, cc: int) -> bool:
        if cc == 0x4:  # je / jz
            return self.zf == 1
        if cc == 0x5:  # jne / jnz
            return self.zf == 0
        if cc == 0x2:  # jb / jnae (CF=1)
            return self.cf == 1
        if cc == 0x3:  # jae / jnb (CF=0)
            return self.cf == 0
        if cc == 0x7:  # js
            return self.sf == 1
        if cc == 0x0:  # jo
            return self.of == 1
        raise RuntimeError(f"unhandled jcc cc={cc:X}")

    # --- 8086 arithmetic helpers ----------------------------------------
    def _alu16(self, a: int, b: int, is_add: bool, is_cmp: bool, is_sub: bool):
        a &= 0xFFFF
        b &= 0xFFFF
        if is_add:
            res = a + b
            self.cf = 1 if res > 0xFFFF else 0
            res &= 0xFFFF
            # OF for signed overflow: ~ (a>>15 ^ b>>15) & (res>>15 ^ ...)
            self.of = 1 if (((a >> 15) & 1) == ((b >> 15) & 1)) and (((res >> 15) & 1) != ((a >> 15) & 1)) else 0
        elif is_sub or is_cmp:
            res = a - b
            self.cf = 1 if res < 0 else 0
            res &= 0xFFFF
            self.of = 1 if (((a >> 15) & 1) != ((b >> 15) & 1)) and (((res >> 15) & 1) != ((a >> 15) & 1)) else 0
        self.set_zsf16(res)
        return res

    def _alu8(self, a: int, b: int, is_add: bool, is_cmp: bool, is_sub: bool):
        a &= 0xFF
        b &= 0xFF
        if is_add:
            res = a + b
            self.cf = 1 if res > 0xFF else 0
            res &= 0xFF
            self.of = 1 if (((a >> 7) & 1) == ((b >> 7) & 1)) and (((res >> 7) & 1) != ((a >> 7) & 1)) else 0
        else:
            res = a - b
            self.cf = 1 if res < 0 else 0
            res &= 0xFF
            self.of = 1 if (((a >> 7) & 1) != ((b >> 7) & 1)) and (((res >> 7) & 1) != ((a >> 7) & 1)) else 0
        self.set_zsf8(res)
        return res

    def _incdec(self, res: int, bits: int, is_dec: bool):
        # inc/dec affect OF/SF/ZF but not CF (80186+)
        res &= 0xFFFF if bits == 16 else 0xFF
        mask = 0x8000 if bits == 16 else 0x80
        self.zf = 1 if res == 0 else 0
        self.sf = 1 if res & mask else 0
        return res

    # --- modrm dispatch -------------------------------------------------
    def _modrm_reg_rm(self, op: int):
        modrm = self.code[self.ip]
        self.ip += 1
        mod = modrm >> 6
        reg = (modrm >> 3) & 7
        rm = modrm & 7
        if mod == 3:
            val = self._get_reg(reg, 16)
            return reg, rm, val, True
        # memory operand (mod != 3): [bx+si], [bx+di], [bp+di], [bp+si], [si], [di], direct
        base_tables = {
            0: lambda: self.rd16((self.bx + self.si) & 0xFFFF),
            1: lambda: self.rd16((self.bx + self.di) & 0xFFFF),
            2: lambda: self.rd16((self.bp + self.di) & 0xFFFF),
            3: lambda: self.rd16((self.bp + self.si) & 0xFFFF),
            4: lambda: self.rd16(self.si),
            5: lambda: self.rd16(self.di),
            6: lambda: self.rd16(struct.unpack_from("<H", self.mem, self.ip)[0]),  # disp16 placeholder
            7: lambda: self.rd16(struct.unpack_from("<H", self.mem, self.ip)[0]),
        }
        val = base_tables[rm]()
        return reg, rm, val, False

    def _get_reg(self, reg: int, bits: int) -> int:
        # 8086 modrm reg field order: 0=AX 1=CX 2=DX 3=BX 4=SP 5=BP 6=SI 7=DI
        vals = [self.ax, self.cx, self.dx, self.bx,
                self.sp, self.bp, self.si, self.di]
        return vals[reg]

    def _set_reg(self, reg: int, val: int):
        val &= 0xFFFF
        if reg == 0:
            self.ax = val
        elif reg == 1:
            self.cx = val
        elif reg == 2:
            self.dx = val
        elif reg == 3:
            self.bx = val
        elif reg == 4:
            self.sp = val
        elif reg == 5:
            self.bp = val
        elif reg == 6:
            self.si = val
        elif reg == 7:
            self.di = val
        else:
            raise RuntimeError(f"unexpected reg {reg}")

    def _modrm_arith(self, op: int):
        # 8B mov r16,r/m16 | 89 mov r/m16,r16 | 8A mov r8,r/m8
        # d-form ALU: digit=(op>>3)&7 -> 0=add 1=or 2=adc 3=sbb 4=and 5=sub
        # 6=xor 7=cmp; op&1: 0=8-bit 1=16-bit; op&2: 0=dest r/m, 1=dest reg.
        modrm = self.code[self.ip]
        self.ip += 1
        mod = modrm >> 6
        reg = (modrm >> 3) & 7
        rm = modrm & 7
        if op == 0x8B:  # mov r16, r/m16
            val = self._rm_val(mod, rm)
            self._set_reg(reg, val)
            return
        if op == 0x89:  # mov r/m16, r16
            val = self._get_reg(reg, 16)
            self._set_rm(mod, rm, val)
            return
        if op == 0x8A:  # mov r8, r/m8
            val = self._rm_val8(mod, rm)
            self._set_reg8(reg, val)
            return
        digit = (op >> 3) & 7
        is8 = (op & 1) == 0
        dest_is_reg = (op & 2) != 0
        if is8:
            if dest_is_reg:
                a = self._get_reg8(reg)
                b = self._rm_val8(mod, rm)
            else:
                a = self._rm_val8(mod, rm)
                b = self._get_reg8(reg)
            res = self._alu8_digit(a, b, digit)
            if digit != 7:
                if dest_is_reg:
                    self._set_reg8(reg, res)
                else:
                    self._set_rm8(mod, rm, res)
        else:
            if dest_is_reg:
                a = self._get_reg(reg, 16)
                b = self._rm_val(mod, rm)
            else:
                a = self._rm_val(mod, rm)
                b = self._get_reg(reg, 16)
            res = self._alu16_digit(a, b, digit)
            if digit != 7:
                if dest_is_reg:
                    self._set_reg(reg, res)
                else:
                    self._set_rm(mod, rm, res)

    def _alu16_digit(self, a: int, b: int, digit: int) -> int:
        a &= 0xFFFF
        b &= 0xFFFF
        if digit in (0, 2):  # add / adc
            t = a + b + (self.cf if digit == 2 else 0)
            res = t & 0xFFFF
            self.cf = 1 if t > 0xFFFF else 0
            self.of = 1 if (((a >> 15) & 1) == ((b >> 15) & 1)) and \
                (((res >> 15) & 1) != ((a >> 15) & 1)) else 0
        elif digit in (3, 5, 7):  # sbb / sub / cmp
            t = a - b - (self.cf if digit == 3 else 0)
            res = t & 0xFFFF
            self.cf = 1 if t < 0 else 0
            self.of = 1 if (((a >> 15) & 1) != ((b >> 15) & 1)) and \
                (((res >> 15) & 1) != ((a >> 15) & 1)) else 0
        elif digit in (1, 4, 6):  # or / and / xor
            res = (a | b) & 0xFFFF if digit == 1 else \
                (a & b) & 0xFFFF if digit == 4 else (a ^ b) & 0xFFFF
            self.cf = 0
            self.of = 0
        else:
            raise RuntimeError(f"d-form digit {digit}")
        self.set_zsf16(res)
        return res if digit != 7 else a  # cmp doesn't write back

    def _alu8_digit(self, a: int, b: int, digit: int) -> int:
        a &= 0xFF
        b &= 0xFF
        if digit in (0, 2):  # add / adc
            t = a + b + (self.cf if digit == 2 else 0)
            res = t & 0xFF
            self.cf = 1 if t > 0xFF else 0
            self.of = 1 if (((a >> 7) & 1) == ((b >> 7) & 1)) and \
                (((res >> 7) & 1) != ((a >> 7) & 1)) else 0
        elif digit in (3, 5, 7):  # sbb / sub / cmp
            t = a - b - (self.cf if digit == 3 else 0)
            res = t & 0xFF
            self.cf = 1 if t < 0 else 0
            self.of = 1 if (((a >> 7) & 1) != ((b >> 7) & 1)) and \
                (((res >> 7) & 1) != ((a >> 7) & 1)) else 0
        elif digit in (1, 4, 6):  # or / and / xor
            res = (a | b) & 0xFF if digit == 1 else \
                (a & b) & 0xFF if digit == 4 else (a ^ b) & 0xFF
            self.cf = 0
            self.of = 0
        else:
            raise RuntimeError(f"d-form digit {digit}")
        self.set_zsf8(res)
        return res if digit != 7 else a  # cmp doesn't write back

    def _get_seg(self, idx: int) -> int:
        # modrm segment-register index: 0=ES 1=CS 2=SS 3=DS
        return (self.es, self.cs, self.ss, self.ds)[idx]

    def _set_seg(self, idx: int, val: int):
        val &= 0xFFFF
        if idx == 0:
            self.es = val
        elif idx == 1:
            self.cs = val
        elif idx == 2:
            self.ss = val
        elif idx == 3:
            self.ds = val
        else:
            raise RuntimeError(f"unexpected seg idx {idx}")

    def _modrm_sreg_from_seg(self, op: int):
        # 8C /r (mod=3): mov r16, sreg — REG field = source segment index,
        # RM field = dest GP reg. Body uses 8C DB (mov bx,ds), 8C C2 (mov dx,es).
        modrm = self.code[self.ip]
        self.ip += 1
        if modrm >> 6 != 3:
            raise RuntimeError("8C with mod!=3 not expected in body")
        self._set_reg(modrm & 7, self._get_seg((modrm >> 3) & 7))

    def _modrm_sreg_to_seg(self, op: int):
        # 8E /r (mod=3): mov sreg, r16 — REG field = dest segment index,
        # RM field = source GP reg. Body uses 8E DA (mov ds,dx), 8E DB (mov ds,bx).
        modrm = self.code[self.ip]
        self.ip += 1
        if modrm >> 6 != 3:
            raise RuntimeError("8E with mod!=3 not expected in body")
        self._set_seg((modrm >> 3) & 7, self._get_reg(modrm & 7, 16))

    def _modrm_arith_imm(self, op: int):
        # 83 /digit imm8 : group op on r/m16
        modrm = self.code[self.ip]
        self.ip += 1
        imm = struct.unpack_from("<b", self.code, self.ip)[0]
        self.ip += 1
        digit = (modrm >> 3) & 7
        mod = modrm >> 6
        rm = modrm & 7
        a = self._rm_val(mod, rm)
        b = imm & 0xFFFF
        if digit == 0:  # add
            res = self._alu16(a, b, True, False, False)
        elif digit == 5:  # sub
            res = self._alu16(a, b, False, False, True)
        elif digit == 7:  # cmp
            res = self._alu16(a, b, False, True, False)
        else:
            raise RuntimeError(f"83 /{digit}")
        if digit != 7:
            self._set_rm(mod, rm, res)

    def _modrm_arith_imm8(self, op: int):
        # 80 /digit imm8 on r/m8
        modrm = self.code[self.ip]
        self.ip += 1
        imm = self.code[self.ip]
        self.ip += 1
        digit = (modrm >> 3) & 7
        mod = modrm >> 6
        rm = modrm & 7
        a = self._rm_val8(mod, rm)
        b = imm
        if digit == 7:  # cmp
            self._alu8(a, b, False, True, False)
        elif digit == 1:  # or
            res = (a | b) & 0xFF
            self.set_zsf8(res)
            self._set_rm8(mod, rm, res)
        elif digit == 4:  # and
            res = (a & b) & 0xFF
            self.set_zsf8(res)
            self._set_rm8(mod, rm, res)
        else:
            raise RuntimeError(f"80 /{digit}")

    def _modrm_shift1(self, op: int):
        # D1 /digit : shift r/m16 by 1 (implicit)
        modrm = self.code[self.ip]
        self.ip += 1
        digit = (modrm >> 3) & 7
        mod = modrm >> 6
        rm = modrm & 7
        a = self._rm_val(mod, rm)
        if digit == 5:  # shr
            cf_out = a & 1
            res = a >> 1
            self.cf = cf_out
            self.set_zsf16(res)
            self._set_rm(mod, rm, res)
        elif digit == 3:  # rcr
            cf_in = self.cf
            res = (a >> 1) | (cf_in << 15)
            self.cf = a & 1
            self._set_rm(mod, rm, res)
        elif digit == 2:  # rcl
            cf_in = self.cf
            res = ((a << 1) | cf_in) & 0xFFFF
            self.cf = 1 if a & 0x8000 else 0
            self._set_rm(mod, rm, res)
        elif digit == 4:  # shl
            cf_out = (a >> 15) & 1
            res = (a << 1) & 0xFFFF
            self.cf = cf_out
            self.set_zsf16(res)
            self._set_rm(mod, rm, res)
        else:
            raise RuntimeError(f"D1 /{digit}")

    def _modrm_shift_imm(self, op: int):
        # C1 /digit imm8
        modrm = self.code[self.ip]
        self.ip += 1
        imm = self.code[self.ip]
        self.ip += 1
        digit = (modrm >> 3) & 7
        mod = modrm >> 6
        rm = modrm & 7
        a = self._rm_val(mod, rm)
        if digit == 5:  # shr
            cnt = imm & 0xFF
            cf_out = (a >> cnt) & 1 if cnt else self.cf
            res = a >> cnt
            self.cf = cf_out
            self.set_zsf16(res)
            self._set_rm(mod, rm, res)
        else:
            raise RuntimeError(f"C1 /{digit}")

    # --- operand access ---------------------------------------------------
    def _rm_val(self, mod: int, rm: int) -> int:
        if mod == 3:
            return self._get_reg(rm, 16)
        return self._mem16_rm(mod, rm)

    def _mem16_rm(self, mod: int, rm: int) -> int:
        if rm == 6:  # disp16 (mod=00) or bp+disp16 (mod=01)
            disp = struct.unpack_from("<H", self.code, self.ip)[0]
            self.ip += 2
            return self.rd16(disp & 0xFFFF) if mod == 0 else self.rd16((self.bp + disp) & 0xFFFF)
        table = {
            0: (self.bx + self.si) & 0xFFFF,
            1: (self.bx + self.di) & 0xFFFF,
            2: (self.bp + self.di) & 0xFFFF,
            3: (self.bp + self.si) & 0xFFFF,
            4: self.si,
            5: self.di,
        }
        return self.rd16(table[rm] & 0xFFFF)

    def _set_rm(self, mod: int, rm: int, val: int):
        if mod == 3:
            self._set_reg(rm, val)
        else:
            self._set_mem16_rm(mod, rm, val)

    def _set_mem16_rm(self, mod: int, rm: int, val: int):
        if rm == 6:
            disp = struct.unpack_from("<H", self.code, self.ip)[0]
            self.ip += 2
            off = disp & 0xFFFF if mod == 0 else (self.bp + disp) & 0xFFFF
            self.wr16(off, val)
            return
        table = {
            0: (self.bx + self.si) & 0xFFFF,
            1: (self.bx + self.di) & 0xFFFF,
            2: (self.bp + self.di) & 0xFFFF,
            3: (self.bp + self.si) & 0xFFFF,
            4: self.si,
            5: self.di,
        }
        self.wr16(table[rm] & 0xFFFF, val)

    def _rm_val8(self, mod: int, rm: int) -> int:
        if mod == 3:
            return self._get_reg8(rm)
        return self._mem8_rm(mod, rm)

    def _mem8_rm(self, mod: int, rm: int) -> int:
        # For 8-bit ops with mod!=3, addresses use the same base regs;
        # the body only uses mod=3 for 8-bit ops (al/cl/ah).
        if mod == 3:
            return self._get_reg8(rm)
        raise RuntimeError("8-bit memory operand not expected in body")

    def _get_reg8(self, reg: int) -> int:
        # reg field for 8-bit ops: 0=al,1=cl,2=dl,3=bl,4=ah,5=ch,6=dh,7=bh
        if reg == 0:
            return self.ax & 0xFF
        if reg == 1:
            return self.cx & 0xFF
        if reg == 2:
            return self.dx & 0xFF
        if reg == 3:
            return self.bx & 0xFF
        if reg == 4:
            return (self.ax >> 8) & 0xFF
        if reg == 5:
            return (self.cx >> 8) & 0xFF
        if reg == 6:
            return (self.dx >> 8) & 0xFF
        if reg == 7:
            return (self.bx >> 8) & 0xFF
        raise RuntimeError(f"unexpected reg8 {reg}")

    def _set_reg8(self, reg: int, val: int):
        val &= 0xFF
        if reg == 0:
            self.ax = (self.ax & 0xFF00) | val
        elif reg == 1:
            self.cx = (self.cx & 0xFF00) | val
        elif reg == 2:
            self.dx = (self.dx & 0xFF00) | val
        elif reg == 3:
            self.bx = (self.bx & 0xFF00) | val
        elif reg == 4:
            self.ax = (self.ax & 0x00FF) | (val << 8)
        elif reg == 5:
            self.cx = (self.cx & 0x00FF) | (val << 8)
        elif reg == 6:
            self.dx = (self.dx & 0x00FF) | (val << 8)
        elif reg == 7:
            self.bx = (self.bx & 0x00FF) | (val << 8)
        else:
            raise RuntimeError(f"unexpected reg8 {reg}")

    def _set_rm8(self, mod: int, rm: int, val: int):
        if mod == 3:
            self._set_reg8(rm, val)
        else:
            raise RuntimeError("8-bit memory write not expected")


def decode_sqz(data: bytes, code: bytes, di_in: int = 0, cx_in: int = 0) -> bytearray:
    """Run the decoder body over `data` (the packed stream at offset di_in).

    Returns the flat 64K memory buffer after the body halts; the unpacked
    data lives at [di_in, di_in+word0).
    """
    word0 = data[0] | (data[1] << 8)
    buf = bytearray(0x10000)
    buf[di_in:di_in + len(data)] = data
    cpu = Cpu(code, buf)
    cpu.di = di_in
    cpu.cx = cx_in if cx_in else len(data)
    cpu.si = di_in
    cpu.run()
    return buf


def main():
    exe_path = os.path.normpath(EXE)
    with open(exe_path, "rb") as f:
        exe = f.read()
    body = exe[BODY_FILE_START:BODY_FILE_END + 1]
    print(f"body: {len(body)} bytes (file {BODY_FILE_START:04X}..{BODY_FILE_END:04X})")

    if len(sys.argv) > 1:
        files = [sys.argv[1]]
    else:
        files = sorted(
            os.path.join(DEMO, n) for n in os.listdir(DEMO) if n.upper().endswith(".SQZ")
        )

    ok = fail = 0
    for path in files:
        with open(path, "rb") as f:
            data = f.read()
        name = os.path.basename(path)
        word0 = data[0] | (data[1] << 8)
        word1 = data[3] | (data[4] << 8)
        hdr_sum = sum(data[0:6]) & 0xFF
        try:
            buf = decode_sqz(data, body)
            # unpacked region: [0, word0) — phase 2 writes output upward from
            # DI = BP = base (file offset 0 here); bytes past word0 are phase-1
            # shifted-copy residue.
            out = buf[0:word0]
            nonzero = sum(1 for b in out if b)
            status = "OK " if (word1 == len(data) and hdr_sum == 0xAB and len(out) == word0) else "BAD"
            if status == "OK ":
                ok += 1
            else:
                fail += 1
            print(f"{status} {name:14} comp={len(data):6} dec={word0:6} w1={word1:6} sum={hdr_sum:02X} "
                  f"out_nonzero={nonzero}/{len(out)} first16={out[:16].hex()}")
        except Exception as e:
            fail += 1
            print(f"ERR {name:14} {e}")
    print(f"\n{ok} ok, {fail} fail")


if __name__ == "__main__":
    main()