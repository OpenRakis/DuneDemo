// Faithful managed port of the Cryo .SQZ RLE decoder body.
//
// Original 8086 code: segment 017E, offsets BBCE..BE9C (file offset
// 0xBDCE..0xBE9C of DUNEDEM.EXE, 66,404 bytes). Ground-truth disassembly:
// asm-re\11_tile.asm lines 2712-2930 (comment column = file offset).
//
// The body is position-independent. It reads the packed stream from DS:SI
// (SI = incoming DI) and writes the unpacked data upward from ES:DI
// (DI = incoming DI). DS == ES is collapsed to one flat 64 KiB model, so
// segments reduce to offsets. The 8086 stack is modelled as a plain list:
// the body only uses it to save/restore CX/DI, and its `add sp,2` is
// decorative for the produced bytes (mirrors wasm\tools\sqz_probe.py).
//
// Container layout (verified across all 32 dunedemo\*.SQZ):
//   [0..1] word0 LE  = decompressed size (== returned CX on success)
//   [2]    0x00 marker
//   [3..4] word1 LE  = compressed size == file length
//   [5]    checksum: sum(bytes[0..5]) mod 256 == 0xAB
//   [6..)  RLE payload
//
// Control flow below mirrors the 8086 listing; goto labels carry the
// segment offset of each block so a divergence can be traced to the source.
using System;
using System.Collections.Generic;
using System.IO;

namespace DuneRepro.Engine.Resources;

public static class SqzDecoder
{
    /// <summary>Optional divergence tracer: invoked with a state snapshot at
    /// each 8086 block boundary. Null = no tracing (production path).</summary>
    public static Action<string>? Trace;

    /// <summary>
    /// Decompress a packed .SQZ stream. Returns the unpacked bytes
    /// (length == word0 == the value the original decoder leaves in CX).
    /// Throws on a bad header checksum (the body's stc failure path).
    /// </summary>
    public static byte[] Decode(byte[] packed)
    {
        if (packed.Length < 6)
            throw new ArgumentException("packed .SQZ stream too short", nameof(packed));

        // Flat 64 KiB memory model; the packed stream sits at offset 0.
        var mem = new byte[0x10000];
        Array.Copy(packed, 0, mem, 0, packed.Length);

        // --- 8086 register file (017E:BBCE entry state) -------------------
        // Incoming: DI = base (output/ source base), CX = filesize, SI = base.
        ushort ax = 0, cx = (ushort)packed.Length, dx = 0, bx = 0;
        ushort bp = 0, si = 0, di = 0;
        int sp = 0;                 // decorative (add sp,2 never feeds output)
        int cf = 0, zf = 0, df = 0;
        var stack = new List<ushort>();
        void Tr(string label) => Trace?.Invoke(
            $"{label} si={si:X4} di={di:X4} cx={cx:X4} bp={bp:X4} ax={ax:X4} cf={cf} zf={zf} df={df}");

        // --- flag-setting helpers (8086 semantics) ------------------------
        // Only CF and ZF steer branches in this body; they are computed
        // exactly as the 8086 would for the operations used.
        ushort Add16(ushort a, ushort b)
        {
            int r = a + b; cf = (r >> 16) & 1; r &= 0xFFFF;
            zf = r == 0 ? 1 : 0; return (ushort)r;
        }
        ushort Sub16(ushort a, ushort b)
        {
            int r = a - b; cf = r < 0 ? 1 : 0; r &= 0xFFFF;
            zf = r == 0 ? 1 : 0; return (ushort)r;
        }
        // 8-bit ops are inlined at their use sites (see BE82/BE8E below).
        // Logical ops clear CF/OF and set ZF from the result.
        byte Or8(byte a, byte b) { int r = a | b; cf = 0; zf = r == 0 ? 1 : 0; return (byte)r; }
        // CMP r/m, imm: ZF = (a==b), CF = unsigned borrow.
        void Cmp8(byte a, byte imm) { zf = a == imm ? 1 : 0; cf = a < imm ? 1 : 0; }
        // SHR by 1: CF = bit shifted out, ZF = (result==0).
        ushort Shr1(ushort v) { cf = v & 1; ushort r = (ushort)(v >> 1); zf = r == 0 ? 1 : 0; return r; }
        // RCR by 1 through CF: result = (v>>1)|(oldCF<<15), newCF = v&1.
        // 8086 rotates affect only CF/OF — ZF is left untouched.
        ushort Rcr1(ushort v) { int ncf = v & 1; ushort r = (ushort)((v >> 1) | (cf << 15)); cf = ncf; return r; }
        // RCL by 1 through CF: result = ((v<<1)|oldCF)&0xFFFF, newCF = v>>15.
        // 8086 rotates affect only CF/OF — ZF is left untouched.
        ushort Rcl1(ushort v) { int ncf = (v >> 15) & 1; ushort r = (ushort)(((v << 1) | cf) & 0xFFFF); cf = ncf; return r; }

        // --- string / stack primitives ----------------------------------
        void Lodsb() { ax = (ushort)((ax & 0xFF00) | mem[si]); si = (ushort)((si + 1) & 0xFFFF); }
        void Lodsw() { ax = (ushort)(mem[si] | (mem[(si + 1) & 0xFFFF] << 8)); si = (ushort)((si + 2) & 0xFFFF); }
        void Push(ushort v) => stack.Add(v);
        ushort Pop() { ushort v = stack[^1]; stack.RemoveAt(stack.Count - 1); return v; }
        // movsb / rep movsb with DF direction; flat model (DS==ES).
        void Movsb()
        {
            byte b = mem[si]; mem[di] = b;
            if (df == 0) { si = (ushort)((si + 1) & 0xFFFF); di = (ushort)((di + 1) & 0xFFFF); }
            else { si = (ushort)((si - 1) & 0xFFFF); di = (ushort)((di - 1) & 0xFFFF); }
        }
        void RepMovsb() { while (cx != 0) { Movsb(); cx--; } }
        void RepMovsw()
        {
            while (cx != 0)
            {
                ushort w = (ushort)(mem[si] | (mem[(si + 1) & 0xFFFF] << 8));
                mem[di] = (byte)(w & 0xFF); mem[(di + 1) & 0xFFFF] = (byte)(w >> 8);
                if (df == 0) { si = (ushort)((si + 2) & 0xFFFF); di = (ushort)((di + 2) & 0xFFFF); }
                else { si = (ushort)((si - 2) & 0xFFFF); di = (ushort)((di - 2) & 0xFFFF); }
                cx--;
            }
        }

        // ================================================================
        // 017E:BBCE  push cx
        // 017E:BDCF  push di
        // 017E:BDD0  push ds        (segment push: no-op in flat model)
        // 017E:BDD1  push es        (segment push: no-op in flat model)
        // 017E:BDD2  pop ds         (DS = ES; no-op in flat model)
        Push(cx); Push(di); Push(0); Push(0); Pop();
        // 017E:BDD3  mov dx, di
        dx = di;
        // 017E:BDD5  add dx, cx      (DX result is dead; flags overwritten)
        dx = (ushort)(dx + cx);
        // 017E:BDD7  mov cx, 6
        cx = 6;
        // 017E:BDDA  mov si, di
        si = di;
        // 017E:BDDC  xor ax, ax
        ax = 0; zf = 1;
        // --- checksum loop 017E:BDDE..BDE1 (lodsb / add ah,al / loop) ---
        // AH accumulates the low byte of the sum of header bytes [base..base+5].
        {
            ushort sum8 = 0; // AH
            do
            {
                Lodsb();                       // AL = mem[SI++]
                sum8 = (ushort)((sum8 + (ax & 0xFF)) & 0xFF); // add AH, AL (8-bit)
                cf = 0; // placeholder; real flags set below by Cmp8
                cx--;                            // loop: decrement CX
            } while (cx != 0);
            ax = (ushort)((ax & 0x00FF) | (sum8 << 8));
            // 017E:BDE3  cmp ah, 0xAB
            Cmp8((byte)(ax >> 8), 0xAB);
            // 017E:BDE6  jne short 0xBDF2  (checksum fail)
            if (zf == 0) goto BDF2;
        }

        // 017E:BDE8  mov si, di      (reset SI = base)
        si = di;
        // 017E:BDEA  lodsw           (AX = word0 = decompressed size)
        Lodsw();
        // 017E:BDEB  mov di, ax      (DI = word0; phase-1 dest base)
        di = ax;
        // 017E:BDED  lodsb           (AL = marker byte[2])
        Lodsb();
        // 017E:BDEE  or al, al
        Or8((byte)(ax & 0xFF), 0);
        // 017E:BDF0  je short 0xBE01  (marker == 0 -> continue)
        if (zf != 0) goto BE01;

        // --- checksum-failure exit 017E:BDF2..BDF6 (stc; pop ds; pop di; pop cx; ret)
        BDF2:
        cf = 1;                 // stc
        Pop();                  // pop ds (discard)
        di = Pop();             // pop di
        cx = Pop();             // pop cx  (restores incoming filesize)
        // The original returns CX = filesize here; surface it as a failure.
        throw new InvalidDataException(
            $"bad .SQZ header checksum (decoder returned CX={cx}, expected {packed.Length})");

        // 017E:BE01  lodsw           (CX = word1 = filesize)
        BE01:
        Tr("BE01");
        Lodsw();
        // 017E:BE02  mov cx, ax
        cx = ax;
        // 017E:BE04  sub si, 5        (SI = base)
        si = Sub16(si, 5);
        // 017E:BE07  mov bp, si      (BP = base = output base)
        bp = si;
        // 017E:BE09  add di, si      (DI = word0 + base)
        di = Add16(di, si);
        // 017E:BE0B  add di, 0x10    (DI = word0 + base + 16)
        di = Add16(di, 0x10);
        // 017E:BE0E  add si, cx      (SI = base + filesize)
        si = Add16(si, cx);
        // 017E:BE10  dec si          (SI = last payload byte)
        si--; zf = si == 0 ? 1 : 0;
        // 017E:BE11  dec di          (DI = phase-1 dest end)
        di--; zf = di == 0 ? 1 : 0;
        // 017E:BE12  sub cx, 6       (CX = payload byte count)
        cx = Sub16(cx, 6);
        // 017E:BE15  std             (DF = 1, copy downward)
        df = 1;
        // 017E:BE16  shr cx, 1       (CF = parity of payload count)
        cx = Shr1(cx);
        // 017E:BE18  jae short 0xBE1B (CF==0 -> even count, skip odd byte)
        if (cf == 0) goto BE1B;
        // 017E:BE1A  movsb           (odd leading byte, downward)
        Movsb();
        // 017E:BE1B  dec si
        BE1B:
        si--; zf = si == 0 ? 1 : 0;
        // 017E:BE1C  dec di
        di--; zf = di == 0 ? 1 : 0;
        // 017E:BE1D  rep movsw       (phase-1: shift payload down by word0+14-filesize)
        RepMovsw();
        // 017E:BE1F  cld             (DF = 0)
        df = 0;
        Tr("BE1F");
        // 017E:BE20  mov si, di      (SI = end of shifted payload)
        si = di;
        // 017E:BE22  add si, 2       (skip first word of shifted stream)
        si = Add16(si, 2);
        // 017E:BE25  mov di, bp      (DI = base = phase-2 output base)
        di = bp;
        // 017E:BE27  xor bp, bp      (BP = 0 bit buffer)
        bp = 0; zf = 1;

        // --- phase-2 bit-control loop 017E:BE29 --------------------------
        BE29:
        Tr("BE29");
        // 017E:BE29  shr bp, 1       (consume a control bit; CF=bit, ZF=bp==0)
        bp = Shr1(bp);
        // 017E:BE2B  je short 0xBE32  (bit buffer empty -> refill)
        if (zf != 0) goto BE32;
        // 017E:BE2D  jae short 0xBE3A  (CF==0, control bit 0 -> run)
        if (cf == 0) goto BE3A;
        // 017E:BE2F  movsb           (control bit 1 -> literal byte)
        BE2F_LBL:
        Tr("BE2F");
        Movsb();
        // 017E:BE30  jmp short 0xBE29
        goto BE29;

        // --- control-word refill 017E:BE32 -------------------------------
        BE32:
        Tr("BE32");
        Lodsw();                // 017E:BE32  lodsw (AX = control word)
        bp = ax;               // 017E:BE33  mov bp, ax
        cf = 1;                // 017E:BE35  stc
        bp = Rcr1(bp);         // 017E:BE36  rcr bp,1 (inject 1 at MSB, LSB->CF)
        // 017E:BE38  jb short 0xBE2F  (CF==1, bit 1 -> literal)
        if (cf != 0) goto BE2F_LBL;
        // CF==0 -> fall through into run-length accumulation (0xBE3A)

        // --- run-length accumulation 017E:BE3A ---------------------------
        BE3A:
        Tr("BE3A");
        cx = 0; zf = 1;        // 017E:BE3A  xor cx, cx (run length = 0)
        // The block below reads control bits into CX via RCL, refilling BP
        // from the stream when exhausted. It mirrors 017E:BE3C..BE5E.
        bp = Shr1(bp);          // 017E:BE3C  shr bp,1
        // 017E:BE3E  jne short 0xBE46  (BP != 0 -> no refill)
        if (zf == 0) goto BE46_LBL;
        Lodsw(); bp = ax; cf = 1; bp = Rcr1(bp); // 017E:BE40..BE44 refill
        BE46_LBL:
        Tr("BE46");
        // 017E:BE46  jb short 0xBE76  (CF==1 -> alternate run form)
        if (cf != 0) goto BE76;
        // --- CF==0 path: accumulate run-length bits ---
        bp = Shr1(bp);          // 017E:BE48  shr bp,1
        // 017E:BE4A  jne short 0xBE52
        if (zf == 0) goto BE52_LBL;
        Lodsw(); bp = ax; cf = 1; bp = Rcr1(bp); // 017E:BE4C..BE50 refill
        BE52_LBL:
        Tr("BE52");
        cx = Rcl1(cx);          // 017E:BE52  rcl cx,1 (CX = CX<<1 | CF)
        bp = Shr1(bp);          // 017E:BE54  shr bp,1
        // 017E:BE56  jne short 0xBE5E
        if (zf == 0) goto BE5E_LBL;
        Lodsw(); bp = ax; cf = 1; bp = Rcr1(bp); // 017E:BE58..BE5C refill
        BE5E_LBL:
        Tr("BE5E");
        cx = Rcl1(cx);          // 017E:BE5E  rcl cx,1 (accumulate another bit)
        // 017E:BE60  lodsb          (AL = run/ref offset byte)
        Lodsb();
        // 017E:BE61  mov ah, 0xFF
        ax = (ushort)((ax & 0x00FF) | 0xFF00);
        // 017E:BE63  add ax, di     (ref = DI + AL - 256, a backward ref 1..256)
        ax = Add16(ax, di);
        // 017E:BE65  xchg si, ax    (SI = ref source, AX = read pointer)
        (si, ax) = (ax, si);
        // 017E:BE66..BE6A  segment swap (no-ops in the flat model)
        // 017E:BE6C  inc cx
        cx++; zf = cx == 0 ? 1 : 0;
        // 017E:BE6D  inc cx
        cx++; zf = cx == 0 ? 1 : 0;
        // 017E:BE6E  rep movsb      (self-relative growing copy of the run)
        RepMovsb();
        // 017E:BE70  mov ds, bx     (restore; no-op flat)
        // 017E:BE72  mov si, ax     (restore read pointer)
        si = ax;
        // 017E:BE74  jmp short 0xBE29
        goto BE29;

        // --- alternate run form / terminator 017E:BE76 -------------------
        // CL is the low byte of CX (8086 register aliasing). CX enters this
        // path as 0 (set at 017E:BE3A); `mov cl,al` therefore loads CX=AL,
        // and `and cl,7` makes CX = AL&7, which becomes the rep-movsb run
        // length after the two `inc cx` at 017E:BE6C/BE6D.
        BE76:
        Tr("BE76");
        Lodsw();                          // 017E:BE76  lodsw (control word -> AX)
        cx = (ushort)((cx & 0xFF00) | (ax & 0x00FF)); // 017E:BE77 mov cl, al
        ax = (ushort)(ax >> 1);             // 017E:BE79  shr ax,1
        ax = (ushort)(ax >> 1);             // 017E:BE7B  shr ax,1
        ax = (ushort)(ax >> 1);             // 017E:BE7D  shr ax,1
        // 017E:BE7F  or ah, 0xE0
        ax = (ushort)((ax & 0x00FF) | (((ax >> 8) | 0xE0) << 8));
        // 017E:BE82  and cl, 7  (ZF = (CL==0))
        cx = (ushort)((cx & 0xFF00) | ((cx & 0x00FF) & 7));
        zf = (cx & 0x00FF) == 0 ? 1 : 0;
        // 017E:BE85  jne short 0xBE63  (jump if ZF==0, i.e. cl != 0)
        if (zf == 0) goto BE63_LBL;
        // 017E:BE87  mov bx, ax
        bx = ax;
        // 017E:BE89  lodsb
        Lodsb();
        // 017E:BE8A  mov cl, al
        cx = (ushort)((cx & 0xFF00) | (ax & 0x00FF));
        // 017E:BE8C  mov ax, bx
        ax = bx;
        // 017E:BE8E  or cl, cl  (ZF = (CL==0); logical clears CF)
        zf = (cx & 0x00FF) == 0 ? 1 : 0; cf = 0;
        // 017E:BE90  jne short 0xBE63  (jump if ZF==0, i.e. cl != 0)
        if (zf == 0) goto BE63_LBL;
        // --- decoder terminator 017E:BE92..BE9C (stc; mov cx,di; pop ds; pop di; add sp,2; sub cx,di; ret)
        cf = 1;                 // 017E:BE92  stc
        cx = di;               // 017E:BE93  mov cx, di
        Pop();                  // 017E:BE95  pop ds (discard)
        di = Pop();             // 017E:BE96  pop di (restores incoming base)
        sp += 2;                // 017E:BE97  add sp, 2 (decorative)
        cx = Sub16(cx, di);     // 017E:BE9A  sub cx, di  => CX = bytes written
        // ret: return the produced bytes. CX now equals word0 on success.
        ushort written = cx;
        ushort word0 = (ushort)(packed[0] | (packed[1] << 8));
        if (written != word0)
            throw new InvalidDataException(
                $"decoder wrote {written} bytes, header word0 says {word0}");
        var output = new byte[written];
        Array.Copy(mem, di_in_base, output, 0, written);
        return output;

        // Re-entry point for the run copy from the BE76/BE90 paths. The
        // reference computation (017E:BE63) is reached with AX = 0xFF00|AL.
        BE63_LBL:
        Tr("BE63");
        ax = Add16(ax, di);     // 017E:BE63  add ax, di
        (si, ax) = (ax, si);   // 017E:BE65  xchg si, ax
        cx++; cx++;             // 017E:BE6C..BE6D  inc cx; inc cx
        RepMovsb();             // 017E:BE6E  rep movsb
        si = ax;                // 017E:BE72  mov si, ax
        goto BE29;              // 017E:BE74  jmp short 0xBE29
    }

    // Base offset the body was entered with (always 0 for the asset loader,
    // which places the packed stream at the start of the flat buffer).
    private const int di_in_base = 0;
}