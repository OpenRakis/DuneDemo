// Faithful managed port of the 1CFC VGA blitter library's core routines.
//
// Ground truth: LIVE observation of the running target in Spice86 (started
// with --Debug, MCP HTTP :3777): instruction-level disassembly of the
// emulator's live CFG (session tool disasm_dump.py → disasm_1CFC.txt) plus
// breakpoint-captured entry register states (tracker.db). The static dump
// files are cross-reference only — where they disagreed with live code, live
// code won (e.g. WriteDacPixels' push/pop SI/DS + popf epilogue and its
// conversion-path accumulator). Every method below transcribes the live code
// operation-for-operation with the same 16-bit wrap and flag semantics; the
// target address is cited in each header comment.
//
// Register/flag conventions match the overrides: inputs and outputs are the
// real registers on Machine16 (R.AX…R.DI, CF/ZF/DF), memory is segment:offset.
namespace DuneRepro.Engine.Video;

using System;
using DuneRepro.Engine.Virtual8086;

public static partial class Blitter1Cfc
{
    // Global slots (memory-backed in the original; see CsGlobals.cs /
    // DsGlobals.cs in the dump). Accessed through the live segment registers,
    // exactly as the generated code does — callers must leave CS/DS pointing
    // where the original segment prefixes did.
    private static ushort Word0198(Machine16 m) => m.Rd16(m.CS, 0x0198); // screen-buffer base offset
    private static ushort Word0194(Machine16 m) => m.Rd16(m.DS, 0x0194); // VGA input status port no.
    private static byte Byte0196(Machine16 m) => m.Rd8(m.DS, 0x0196);    // vsync polling enable
    private static byte Byte0197(Machine16 m) => m.Rd8(m.DS, 0x0197);    // expected vsync bit
    private static byte Byte01B2(Machine16 m) => m.Rd8(m.CS, 0x01B2);    // 8->6-bit DAC conversion
    private static byte Byte01B3(Machine16 m) => m.Rd8(m.CS, 0x01B3);    // dirty flag

    /// <summary>1CFC:0B99 ScreenOffsetFromCoords — maps a coordinate in BX
    /// (clamped to 0xC7, bytes swapped) through the 5/4 transform
    /// DI = (BX&gt;&gt;2)+BX, adds DX and the screen-buffer base (Word0198).
    /// BX is returned unchanged (the swap is undone).</summary>
    public static ushort ScreenOffsetFromCoords(Machine16 m)
    {
        if (m.R.BX >= 0x00C8) m.R.BX = 0x00C7;
        (m.R.BH, m.R.BL) = (m.R.BL, m.R.BH);
        m.R.DI = (ushort)((m.R.BX >> 2) + m.R.BX);
        (m.R.BH, m.R.BL) = (m.R.BL, m.R.BH);
        m.R.DI = (ushort)(m.R.DI + m.R.DX);
        m.R.DI = m.Add16(m.R.DI, Word0198(m));
        return m.R.DI;
    }

    /// <summary>1CFC:097E WaitVgaStatusBit — spins reading In8(DX) &amp; 8
    /// until it equals the caller's expected bit (AL), with a timeout of 0x64
    /// increments of the SS:[BP] counter; returns CF (true = timed out).</summary>
    public static bool WaitVgaStatusBit(Machine16 m)
    {
        byte expected = m.R.AL; // AH = AL; the expected pattern (bit 3) lives in AH
        m.R.AH = expected;
        m.R.SI = 0;
        ushort initial = m.SsRd16(m.R.BP);
        while (true)
        {
            m.R.SI++;
            if (m.R.SI == 0) m.R.SI--; // inc wraps: the code detects 0 and decrements back
            byte al = (byte)(m.In8(m.R.DX) & 8);
            m.Sub8(al, expected);
            if (al != expected)
            {
                m.CarryFlag = true; // L_099D: timeout
                return true;
            }
            m.Sub16((ushort)(m.SsRd16(m.R.BP) - initial), 0x0064);
            if (!m.CarryFlag) return false; // counter advanced >= 0x64: done
        }
    }

    /// <summary>1CFC:09E7 ConvertPixelCountToRows — BX = BX/3; then
    /// CX-0x300 ≥ 0x300 → CX = 0x100, else CX = (CX-0x300)/3. DX preserved.</summary>
    public static ushort ConvertPixelCountToRows(Machine16 m)
    {
        m.Push16(m.R.DX);
        var (quotient, _) = Machine16.Div8(m.R.BX, 3);
        m.R.BX = quotient; // AH = 0; BX = AX
        ushort word2 = m.Sub16(m.R.CX, 0x0300);
        if (word2 >= 0x0300)
        {
            m.R.CX = 0x0100;
        }
        else
        {
            var (q2, _) = Machine16.Div8(word2, 3);
            m.R.CX = q2;
        }
        m.R.DX = m.Pop16();
        return m.R.CX;
    }

    /// <summary>1CFC:0A1E CopyScratchToDisplay — copies 0x180 words from
    /// DS:0x05B4 to ES:0x02B4 (DF-stepping); DS=ES=CS on entry effect.
    /// Outputs SI/DI cursors and CX=0.</summary>
    public static void CopyScratchToDisplay(Machine16 m)
    {
        m.Push16(m.CS);
        m.Push16(m.CS);
        m.DS = m.Pop16();
        m.ES = m.Pop16();
        ushort index = 0x05B4;
        ushort index2 = 0x02B4;
        for (ushort count = 0x0180; count != 0; count--)
        {
            m.Wr16(m.ES, index2, m.Rd16(m.DS, index));
            index += (ushort)(m.DirectionFlag ? -2 : 2);
            index2 += (ushort)(m.DirectionFlag ? -2 : 2);
        }
        m.R.SI = index;
        m.R.DI = index2;
        m.R.CX = 0;
    }

    /// <summary>1CFC:0AE8 WriteDacPixels — live-verified via MCP (--Debug).
    /// Prologue: push SI; push DS; push ES; pop DS → DS = ES(entry), ES
    /// unchanged; SI = DX. Optional status-port polling (Byte0196 enables;
    /// spins In8(Word0194) &amp; 8 until == Byte0197); cli; Out8(0x3C8, BL)
    /// selects the DAC write index. Byte01B2 == 0: rep outsb streams CX*3
    /// bytes from DS:[SI] to 0x3C9. Byte01B2 != 0: per-pixel 32-bit
    /// fixed-point conversion — BP:BX = (R&amp;0x3F)*0x2666 + (G&amp;0x3F)*0x4B85
    /// + (B&amp;0x3F)*0x0E14, then shl BP,1 / rcl BX,1, add BP,0x8000,
    /// adc BL,0 — and the LOW BYTE OF BX is written to 0x3C9 three times
    /// (grayscale). Epilogue: popf; pop DS; pop SI; ret near — SI, DS and
    /// all flags (incl. IF) are restored for the caller; DX is left = 0x3C9.
    /// </summary>
    public static void WriteDacPixels(Machine16 m)
    {
        m.Push16(m.R.SI);              // 0AE8 push SI
        m.Push16(m.DS);                // 0AE9 push DS
        m.DS = m.ES;                   // 0AEA/0AEB push ES; pop DS → DS = ES(entry)
        m.R.SI = m.R.DX;               // 0AEC mov SI,DX

        ushort savedFlags = m.FlagRegister16; // 0AEE pushf
        if (Byte0196(m) != 0)           // 0AEF cmp byte DS:[0196],0
        {
            ushort port = Word0194(m);  // 0AF6 mov DX,[0194]
            while (true)                 // 0AFA in AL,DX / and AL,8 / cmp AL,[0197] / jne
            {
                byte al = (byte)(m.In8(port) & 8);
                if (al == Byte0197(m)) break;
            }
        }
        m.InterruptFlag = false;         // 0B03 cli
        m.R.DX = 0x03C8;                 // 0B04 mov DX,03C8
        m.Out8(m.R.DX, m.R.BL);          // 0B07/0B09 mov AL,BL; out DX,AL (DAC write index)
        m.R.DX = m.Inc16(m.R.DX);        // 0B12 inc DX → 03C9

        if (Byte01B2(m) == 0)            // 0B13 cmp byte CS:[01B2],0
        {
            ushort count = (ushort)(m.R.CX * 3); // 0B1B-0B21 mov AX,CX; add CX,CX; add CX,AX
            while (count != 0)             // 0B21 rep outsb
            {
                m.Out8(m.R.DX, m.Rd8(m.DS, m.R.SI));
                m.R.SI += (ushort)(m.DirectionFlag ? -1 : 1);
                count--;
            }
        }
        else
        {
            do                             // 0B27 … 0B60 `loop 0B27` (DX push/pop per
            {                                // iteration is observationally invisible)
                byte r = (byte)(m.Rd8(m.DS, m.R.SI) & 0x3F); // 0B28 lods; and AX,003F
                m.R.SI += (ushort)(m.DirectionFlag ? -1 : 1);
                var (loR, hiR) = Machine16.Mul16(r, 0x2666);    // 0B2C mov DX,2666; mul
                m.R.BP = loR;                // 0B31 mov BP,AX
                m.R.BX = hiR;                 // 0B33 mov BX,DX

                byte g = (byte)(m.Rd8(m.DS, m.R.SI) & 0x3F); // 0B35 lods; and AX,003F
                m.R.SI += (ushort)(m.DirectionFlag ? -1 : 1);
                var (loG, hiG) = Machine16.Mul16(g, 0x4B85);    // 0B39 mov DX,4B85; mul
                m.R.BP = m.Add16(m.R.BP, loG); // 0B3E add BP,AX (sets CF)
                m.R.BX = m.Adc16(m.R.BX, hiG); // 0B40 adc BX,DX

                byte b = (byte)(m.Rd8(m.DS, m.R.SI) & 0x3F); // 0B42 lods; and AX,003F
                m.R.SI += (ushort)(m.DirectionFlag ? -1 : 1);
                var (loB, hiB) = Machine16.Mul16(b, 0x0E14);    // 0B46 mov DX,0E14; mul
                m.R.BP = m.Add16(m.R.BP, loB); // 0B4B add BP,AX (sets CF)
                m.R.BX = m.Adc16(m.R.BX, hiB); // 0B4D adc BX,DX

                m.R.BP = m.Shl16(m.R.BP, 1);  // 0B4F shl BP,1 (CF = old bit 15)
                bool cin = m.CarryFlag;        // 0B51 rcl BX,1 — rotate left through CF
                m.CarryFlag = (m.R.BX & 0x8000) != 0;
                m.R.BX = (ushort)((m.R.BX << 1) | (cin ? 1 : 0));

                m.R.BP = m.Add16(m.R.BP, 0x8000); // 0B53 add BP,8000 (sets CF)
                m.R.BL = m.Adc8(m.R.BL, 0);       // 0B57 adc BL,0 → BL += CF
                byte al = m.R.BL;                   // 0B5A mov AL,BL
                m.Out8(m.R.DX, al);                 // 0B5D out DX,AL
                m.Out8(m.R.DX, al);                 // 0B5E out DX,AL
                m.Out8(m.R.DX, al);                 // 0B5F out DX,AL (same byte ×3)
                m.R.CX--;                            // 0B60 loop 0B27
            } while (m.R.CX != 0);
        }

        m.FlagRegister16 = savedFlags;   // popf — restores IF and every flag
        m.DS = m.Pop16();               // pop DS
        m.R.SI = m.Pop16();             // pop SI
        // ret near — the caller (e.g. 0A98/0A69/0A3C) continues at its call site.
    }

    /// <summary>1CFC:0A98 ScanRunsAndOutputDac — live-verified via MCP
    /// (--Debug). If the dirty flag Byte01B3 (CS:01B3) is zero the function
    /// is a bare `ret far` (its CMP flags are the return state). Otherwise:
    /// clear the flag, pusha, ES=CS, then ONE pass over the 256-byte dirty
    /// map at ES:01B4: repe scasb (AL=0) finds the first non-zero (run start
    /// j); repne scasb finds the run end; CX = run length; DX = 0x5B4+3j
    /// (palette-scratch source); BX = j (DAC write index); WriteDacPixels
    /// streams the run; scanning resumes where the run ended (DI/CX carry
    /// across iterations — 0AAA/0AAD initialize them only once). Finally
    /// clears 0x80 words at 01B4, pop ES, popa, ret far.</summary>
    public static void ScanRunsAndOutputDac(Machine16 m)
    {
        // 0A98 cmp byte CS:[01B3],0 / 0A9E je 0AE7 — the early-ret path
        // returns with the CMP-equal flags (result 0: ZF=1, SF=0, PF=1).
        if (Byte01B3(m) == 0)
        {
            m.ZeroFlag = true; m.SignFlag = false; m.ParityFlag = true;
            m.CarryFlag = false; m.OverflowFlag = false; m.AuxiliaryFlag = false;
            return;
        }
        m.Wr8(m.CS, 0x01B3, 0);      // 0AA0 mov byte CS:[01B3],0
        m.PushA();                    // 0AA6 pusha
        m.Push16(m.ES);                // 0AA7 push ES
        m.ES = m.CS;                   // 0AA8/0AA9 push CS; pop ES → ES = CS

        m.R.DI = 0x01B4;              // 0AAA mov DI,01B4
        ushort cx = 0x0100;            // 0AAD mov CX,0100
        do
        {
            // 0AB0 xor AL,AL — AL=0 for the scasb scans; the machine's AL/AH
            // are irrelevant (pusha/popa restore AX for the caller).
            m.ZeroFlag = true;
            // 0AB2 repe scasb: skip zeros; stop on first non-zero or CX=0.
            while (cx != 0)
            {
                m.ZeroFlag = (m.Rd8(m.ES, m.R.DI) == 0);
                m.R.DI += (ushort)(m.DirectionFlag ? -1 : 1);
                cx--;
                if (!m.ZeroFlag) break;
            }
            if (m.ZeroFlag) break;     // 0AB4 je 0ADB — whole map clean
            m.R.DI = m.Dec16(m.R.DI); // 0AB6 dec DI → first non-zero byte
            cx = m.Inc16(cx);          // 0AB7 inc CX → 0x100-j…
            ushort word1 = cx;          // 0AB8 mov BX,CX (BX = 0x100-j)
            m.R.BX = word1;
            // 0ABA repne scasb: skip the non-zero run; stop on first zero or CX=0.
            while (cx != 0)
            {
                m.ZeroFlag = (m.Rd8(m.ES, m.R.DI) == 0);
                m.R.DI += (ushort)(m.DirectionFlag ? -1 : 1);
                cx--;
                if (m.ZeroFlag) break;
            }
            m.Push16(cx);               // 0ABC push CX (pre-inc value → loop condition)
            if (m.ZeroFlag) cx = m.Inc16(cx); // 0ABF inc CX (ZF=1 fall-through only)
            cx = m.Sub16(cx, word1);   // 0AC0 sub CX,BX
            cx = m.Sub16(0, cx);        // 0AC2 neg CX → run length
            m.R.DX = m.Sub16(0x0100, word1); // 0AC4/0AC7 mov DX,0100; sub DX,BX → j
            m.R.BX = m.R.DX;            // 0AC9 mov BX,DX → BL = j (DAC write index)
            m.R.DX = m.Add16(m.R.DX, m.R.DX); // 0ACB add DX,DX
            m.R.DX = m.Add16(m.R.DX, m.R.BX); // 0ACD add DX,BX
            m.R.DX = m.Add16(m.R.DX, 0x05B4); // 0ACF add DX,05B4 → source offset
            WriteDacPixels(m);           // 0AD3 call 0AE8
            cx = m.Pop16();              // 0AD6 pop CX
            m.Or16(cx, cx);              // 0AD7 or CX,CX
        } while (cx != 0);               // 0AD9 jne 0AB0

        // 0ADB-0AE3: clear the 0x80-word dirty map at ES:01B4.
        m.R.DI = 0x01B4;
        ushort count = 0x0080;
        m.R.AX = m.Xor16(m.R.AX, m.R.AX); // 0AE1 xor AX,AX (return flags: ZF=1…)
        while (count != 0)
        {
            m.Wr16(m.ES, m.R.DI, 0);   // 0AE3 rep stosw
            m.R.DI += (ushort)(m.DirectionFlag ? -2 : 2);
            count--;
        }
        m.ES = m.Pop16();               // 0AE5 pop ES
        m.PopA();                        // 0AE6 popa
        // 0AE7 ret far — the early-ret path shares this epilogue.
    }

    /// <summary>1CFC:2E84 PopCxEpilogue — shared tail of the ExpandByN
    /// family: AX = SS:[BP] - BX (no flags), then AX -= 0x24 (flags);
    /// CX = pop.</summary>
    public static void PopCxEpilogue(Machine16 m)
    {
        m.R.AX = (ushort)(m.SsRd16(m.R.BP) - m.R.BX);
        m.R.AX = m.Sub16(m.R.AX, 0x0024);
        m.R.CX = m.Pop16();
    }

    /// <summary>1CFC:2EC6 ExpandBy2 — table-driven 2x magnifier: CX bytes of
    /// source (DS:SI) become 2x2 blocks in the ES display buffer based at
    /// Word0198; each source byte is written as a duplicated word at DI and
    /// DI+0x140.</summary>
    public static void ExpandBy2(Machine16 m)
    {
        m.Push16(m.R.CX);
        m.R.DI = Word0198(m);
        m.R.SI = m.Add16(m.R.SI, m.R.DI);
        m.R.CX = (ushort)(m.R.CX >> 1);
        do
        {
            m.Push16(m.R.CX);
            m.Push16(m.R.SI);
            m.Push16(m.R.DI);
            ushort cx = 0x00A0; // 160 source bytes = one 320-wide half-row
            do
            {
                byte al = m.Rd8(m.DS, m.R.SI);
                m.R.SI += (ushort)(m.DirectionFlag ? -1 : 1);
                m.R.SI = m.Add16(m.R.SI, 1);
                m.R.AH = al; // AX = al:*101h pattern as duplicated word
                m.Wr16(m.ES, (ushort)(m.R.DI + 0x0140), m.R.AX);
                m.Wr16(m.ES, m.R.DI, m.R.AX);
                m.R.DI += (ushort)(m.DirectionFlag ? -2 : 2);
                cx--;
            } while (cx != 0);
            m.R.DI = m.Pop16();
            m.R.SI = m.Pop16();
            m.R.CX = m.Pop16();
            m.R.SI += 0x0280;
            m.R.DI = m.Add16(m.R.DI, 0x0280);
            m.R.CX--;
        } while (m.R.CX != 0);
        PopCxEpilogue(m);
    }

    /// <summary>1CFC:2E8E ExpandBy4 — 4x magnifier: each source byte becomes
    /// four duplicated words down 4 rows (0x13C stride), CX&gt;&gt;2 groups
    /// advancing 0x500.</summary>
    public static void ExpandBy4(Machine16 m)
    {
        m.Push16(m.R.CX);
        m.R.CX = (ushort)(m.R.CX >> 2);
        m.R.DI = Word0198(m);
        m.R.SI = m.Add16(m.R.SI, m.R.DI);
        do
        {
            m.Push16(m.R.CX);
            m.Push16(m.R.SI);
            m.Push16(m.R.DI);
            ushort cx = 0x0050; // 80 source bytes
            do
            {
                byte al = m.Rd8(m.DS, m.R.SI);
                m.R.SI += (ushort)(m.DirectionFlag ? -1 : 1);
                m.R.SI = m.Add16(m.R.SI, 3);
                m.R.AH = al;
                ushort dx = 4;
                do
                {
                    m.Wr16(m.ES, m.R.DI, m.R.AX);
                    ushort index = (ushort)(m.R.DI + (m.DirectionFlag ? -2 : 2));
                    m.Wr16(m.ES, index, m.R.AX);
                    m.R.DI = (ushort)(index + (m.DirectionFlag ? -2 : 2));
                    m.R.DI = m.Add16(m.R.DI, 0x013C);
                    dx--;
                } while (dx != 0);
                m.R.DI = m.Sub16(m.R.DI, 0x04FC);
                cx--;
            } while (cx != 0);
            m.R.DI = m.Pop16();
            m.R.SI = m.Pop16();
            m.R.CX = m.Pop16();
            m.R.SI += 0x0500;
            m.R.DI = m.Add16(m.R.DI, 0x0500);
            m.R.CX--;
        } while (m.R.CX != 0);
        PopCxEpilogue(m);
    }

    /// <summary>1CFC:2E44 ExpandBy8 — 8x magnifier: each source byte becomes
    /// a dword pattern written 8 times down 8 rows (0x138 stride), CX&gt;&gt;3
    /// groups advancing 0xA00.</summary>
    public static void ExpandBy8(Machine16 m)
    {
        m.Push16(m.R.CX);
        m.R.DI = Word0198(m);
        m.R.SI = m.Add16(m.R.SI, m.R.DI);
        m.R.CX = (ushort)(m.R.CX >> 3);
        do
        {
            m.Push16(m.R.CX);
            m.Push16(m.R.SI);
            m.Push16(m.R.DI);
            ushort cx = 0x0028; // 40 source bytes
            do
            {
                byte al = m.Rd8(m.DS, m.R.SI);
                m.R.SI += (ushort)(m.DirectionFlag ? -1 : 1);
                m.R.SI = m.Add16(m.R.SI, 7);
                m.R.AH = al;
                ushort word1 = m.R.AX;
                uint eax = (uint)((word1 << 16) | word1); // shl 16 then restore low
                ushort dx = 8;
                do
                {
                    m.Wr32(m.ES, m.R.DI, eax);
                    ushort index = (ushort)(m.R.DI + (m.DirectionFlag ? -4 : 4));
                    m.Wr32(m.ES, index, eax);
                    m.R.DI = (ushort)(index + (m.DirectionFlag ? -4 : 4));
                    m.R.DI = m.Add16(m.R.DI, 0x0138);
                    dx--;
                } while (dx != 0);
                m.R.DI = m.Sub16(m.R.DI, 0x09F8);
                cx--;
            } while (cx != 0);
            m.R.DI = m.Pop16();
            m.R.SI = m.Pop16();
            m.R.CX = m.Pop16();
            m.R.DI += 0x0A00;
            m.R.SI = m.Add16(m.R.SI, 0x0A00);
            m.R.CX--;
        } while (m.R.CX != 0);
        PopCxEpilogue(m);
    }

    /// <summary>Table-driven expand dispatch (1CFC:2DBE 2x / 2DF6 4x /
    /// 2E2E 8x): walks a CS-resident table of source offsets (start offsets
    /// 0x2DB4 / 0x2DD4 / 0x2E0C) until a negative word terminates the scan,
    /// calling ExpandBy2/4/8 per entry. The CFG dump labels the negative-word
    /// edge as "restart from table start", which would loop forever; the real
    /// code plainly terminates there. Confirm in the Phase 6 harness.</summary>
    private static void TableBlitExpand(Machine16 m, ushort tableOffset, Action<Machine16> expand)
    {
        m.R.BX = m.SsRd16(m.R.BP);
        m.R.SI = tableOffset;
        while (true)
        {
            ushort ax = m.Rd16(m.CS, m.R.SI);
            m.R.SI += (ushort)(m.DirectionFlag ? -2 : 2);
            if ((short)ax < 0) return; // table terminator
            m.Push16(m.R.SI);
            m.R.SI = ax;
            expand(m);
            m.R.SI = m.Pop16();
            if (!m.CarryFlag) return; // ExpandByN epilogue cleared CF: done
        }
    }

    public static void TableBlitExpand2x(Machine16 m) => TableBlitExpand(m, 0x2DB4, ExpandBy2);
    public static void TableBlitExpand4x(Machine16 m) => TableBlitExpand(m, 0x2DD4, ExpandBy4);
    public static void TableBlitExpand8x(Machine16 m) => TableBlitExpand(m, 0x2E0C, ExpandBy8);

    // =====================================================================
    // Batch 1 — transcribed from the LIVE Spice86 cfgcpu disassembly
    // (disasm_1CFC.txt). Every function cites its 1CFC:OOOO source address.
    // =====================================================================

    /// <summary>1CFC:092C (veneer slot 0100) — `mov AX,0x13; int 10h; ret far`.
    /// Selects video mode 13h (320x200, 256 colour) through the guest INT 10h
    /// handler (supplied by the emulator/engine, not by this segment).</summary>
    public static void SetVideoMode13h(Machine16 m)
    {
        m.R.AX = 0x0013;   // 092C B81300  mov AX,0x13
        m.Int(0x10);        // 092F CD10    int 0x10
    }                       // 0931 CB      ret far

    /// <summary>1CFC:099F (veneer slot 0103) — register-constant query used by
    /// the engine to learn the VGA frame buffer segment: AX=0xA000, CX=0xFA00,
    /// BP=0. `ret far`.</summary>
    public static void QueryVideoConstants(Machine16 m)
    {
        m.R.AX = 0xA000;   // 099F B800A0  mov AX,0xA000
        m.R.CX = 0xFA00;   // 09A2 B900FA  mov CX,0xFA00
        m.R.BP = 0;         // 09A5 33ED    xor BP,BP
    }                       // 09A7 CB      ret far

    /// <summary>1CFC:09A8 (veneer slot 0106) CompareAndCopyRow — compares CX
    /// source bytes (DS=ES_entry:[DX]) against the scratch row CS:[05B4+BX]. On
    /// any mismatch it copies source→scratch (rep movsb), sets the dirty flag
    /// CS:[01B3]=1 and marks the dirty map at CS:[01B4+BX/3]. Runs with
    /// DS=ES_entry, ES=CS; fully stack-neutral (caller GPRs/segments restored).</summary>
    public static void CompareAndCopyRow(Machine16 m)
    {
        m.Push16(m.R.AX); m.Push16(m.R.BX); m.Push16(m.R.CX);   // 09A8-09AA
        m.Push16(m.R.SI); m.Push16(m.R.DI);                      // 09AB-09AC
        m.Push16(m.DS); m.Push16(m.ES);                           // 09AD-09AE
        m.Push16(m.ES); m.DS = m.Pop16();                     // 09AF/09B0 DS=ES(entry)
        m.Push16(m.CS); m.ES = m.Pop16();                     // 09B1/09B2 ES=CS
        m.R.DI = (ushort)(0x05B4 + m.R.BX);                    // 09B3/09B6 scratch row
        m.R.AX = m.R.CX;                                            // 09B8 count
        m.R.SI = m.R.DX;                                              // 09BA source
        m.RepCmpsb();                                                               // 09BC DS:[SI] vs ES:[DI]
        if (!m.ZeroFlag)   // 09BE je 09DF — rows equal: skip the copy
        {
            m.Wr8(m.CS, 0x01B3, 1);               // 09C0 dirty flag
            m.R.DI = (ushort)(0x05B4 + m.R.BX); // 09C6/09C9
            m.R.SI = m.R.DX;                                       // 09CB
            m.R.CX = m.R.AX;                                          // 09CD
            m.Push16(m.R.CX);                                           // 09CF
            m.RepMovsb();                                                         // 09D0 source->scratch
            m.R.CX = m.Pop16();                                                // 09D2
            ConvertPixelCountToRows(m);                                          // 09D3 call 09E7
            m.R.DI = (ushort)(0x01B4 + m.R.BX); // 09D6/09D9 (BX now = count/3)
            m.R.AL = 1;                                                                  // 09DB
            m.RepStosb();                                                                          // 09DD dirty map
        }
        m.ES = m.Pop16();   // 09DF pop ES
        m.DS = m.Pop16();   // 09E0 pop DS
        m.R.DI = m.Pop16(); m.R.SI = m.Pop16(); m.R.CX = m.Pop16();   // 09E1-09E3
        m.R.BX = m.Pop16(); m.R.AX = m.Pop16();                          // pop BX, pop AX
    }

    /// <summary>1CFC:0A06 (veneer slot 0172) CopyRowToDisplay — copies CX bytes
    /// from DS=ES_entry:[DX] into ES=CS:[02B4+BX] (the display buffer). Runs with
    /// DS=ES_entry, ES=CS; stack-neutral.</summary>
    public static void CopyRowToDisplay(Machine16 m)
    {
        m.Push16(m.R.CX); m.Push16(m.R.SI); m.Push16(m.R.DI);   // 0A06-0A08
        m.Push16(m.DS); m.Push16(m.ES);                           // 0A09-0A0A
        m.Push16(m.ES); m.DS = m.Pop16();                     // 0A0B/0A0C DS=ES(entry)
        m.Push16(m.CS); m.ES = m.Pop16();                     // 0A0D/0A0E ES=CS
        m.R.DI = (ushort)(0x02B4 + m.R.BX);                    // 0A0F/0A12 display row
        m.R.SI = m.R.DX;                                              // 0A14 source
        m.RepMovsb();                                                               // 0A16 source->display
        m.ES = m.Pop16(); m.DS = m.Pop16();   // 0A18/0A19 pop ES, pop DS
        m.R.DI = m.Pop16(); m.R.SI = m.Pop16(); m.R.CX = m.Pop16();   // 0A1A-0A1C
    }

    /// <summary>1CFC:0A2E CopyScratchToDisplayFar — far wrapper around 0A1E:
    /// saves the caller's CX/SI/DI/DS/ES, runs CopyScratchToDisplay (DS=ES=CS,
    /// 05B4→02B4, 0x180 words), restores. Stack-neutral.</summary>
    public static void CopyScratchToDisplayFar(Machine16 m)
    {
        m.Push16(m.R.CX); m.Push16(m.R.SI); m.Push16(m.R.DI);   // 0A2E-0A30
        m.Push16(m.DS); m.Push16(m.ES);                           // 0A31-0A32
        CopyScratchToDisplay(m);                                     // 0A33 call 0A1E
        m.ES = m.Pop16(); m.DS = m.Pop16();   // 0A36/0A37 pop ES, pop DS
        m.R.DI = m.Pop16(); m.R.SI = m.Pop16(); m.R.CX = m.Pop16();   // 0A38-0A3A
    }

    /// <summary>1CFC:0A3C (veneer slot 0178) BlitScratchRowToDisplay — copies CX
    /// bytes from the scratch row CS:[05B4+BX] down into the display CS:[02B4+BX],
    /// clears the scratch source, then marks the dirty map (CS:[01B3]=1 plus the
    /// per-row bytes at CS:[01B4+BX/3]). DS=ES=CS internally; caller GPRs restored
    /// via pusha/popa (which do not touch flags — faithful to the 8086).</summary>
    public static void BlitScratchRowToDisplay(Machine16 m)
    {
        m.PushA();                             // 0A3C pusha
        m.Push16(m.ES); m.Push16(m.DS);          // 0A3D/0A3E
        m.Push16(m.CS); m.DS = m.Pop16();        // 0A3F/0A40 DS=CS
        m.Push16(m.CS); m.ES = m.Pop16();        // 0A41/0A42 ES=CS
        m.R.SI = (ushort)(0x05B4 + m.R.BX);      // 0A43/0A46 scratch source
        m.R.DI = (ushort)(m.R.SI - 768);          // 0A48 lea DI,SI-768 (=02B4+BX)
        m.R.DX = m.R.SI;                                 // 0A4C
        m.Push16(m.R.CX);                                       // 0A4E
        m.RepMovsb();                                                  // 0A4F scratch->display
        m.R.CX = m.Pop16();                                              // 0A51
        m.R.DI = m.R.DX;                                                           // 0A52 (=05B4+BX)
        m.Xor16(m.R.AX, m.R.AX);                                       // 0A54 xor AX,AX
        m.Push16(m.R.CX);                                                             // 0A56
        m.RepStosb();  // 0A57 clear scratch source
        m.R.CX = m.Pop16();                                                                                       // 0A59
        ConvertPixelCountToRows(m);                                                                                        // 0A5A call 09E7
        m.R.DI = 0x01B3;                                                                                          // 0A5D
        m.R.AL = 1;                                                                                                  // 0A60
        m.Stosb();  // 0A62 dirty flag CS:[01B3]
        m.R.DI = m.Add16(m.R.DI, m.R.BX);                 // 0A63 add DI,BX (BX = count/3)
        m.RepStosb();                                                    // 0A65 dirty map
        // 0A67 jmp 0A95 -> shared epilogue (pop DS; jmp 0AE5: pop ES; popa; ret far)
        m.DS = m.Pop16();   // 0A95 pop DS
        m.ES = m.Pop16();   // 0AE5 pop ES
        m.PopA();            // 0AE6 popa
    }

    /// <summary>1CFC:0A69 (veneer slot 0175) ContrastBlend — for CX pixels,
    /// blends the display row CS:[02B4+BX+i] against the scratch row
    /// CS:[05B4+BX+i]: new = scratch + (display - scratch)/DL, where DL = entry
    /// AL (guarded to 1 when AL==0, the divisor guard at 0A70-0A76). The signed
    /// 16/8 divide uses cbw+idiv DL. Then converts the count (09E7) and streams
    /// the result via WriteDacPixels (0AE8). DS=ES=CS internally; caller GPRs
    /// restored via pusha/popa.</summary>
    public static void ContrastBlend(Machine16 m)
    {
        m.PushA();                             // 0A69 pusha
        m.Push16(m.ES); m.Push16(m.DS);          // 0A6A/0A6B
        m.Push16(m.CS); m.DS = m.Pop16();        // 0A6C/0A6D DS=CS
        m.Push16(m.CS); m.ES = m.Pop16();        // 0A6E/0A6F ES=CS
        m.R.DL = m.R.AL;                            // 0A70 mov DL,AL
        m.Or8(m.R.DL, m.R.DL);                      // 0A72 or DL,DL  (ZF=1 <=> DL==0)
        if (m.ZeroFlag) m.R.DX = m.Inc16(m.R.DX);   // 0A74 jne / 0A76 inc DX (DL==0 -> divisor 1)
        m.R.DI = (ushort)(0x05B4 + m.R.BX);         // 0A77/0A7A scratch (read+write)
        m.R.SI = (ushort)(m.R.DI - 768);             // 0A7C lea SI,DI-768 (=02B4+BX display source)
        m.Push16(m.R.DI);                                    // 0A80
        m.Push16(m.R.CX);                                             // 0A81
        while (true)   // 0A82 loop
        {
            m.R.AL = m.Lodsb();                                     // 0A82 lods AL,DS:[SI]
            m.R.AL = m.Sub8(m.R.AL, m.Rd8(m.DS, m.R.DI));   // 0A83 sub AL,DS:[DI]
            short ax = (short)(sbyte)m.R.AL;             // 0A85 cbw (sign-extend AL into AX)
            var (q, _) = Machine16.Idiv8((ushort)ax, m.R.DL);   // 0A86 idiv DL (signed 16/8)
            m.R.AL = m.Add8(q, m.Rd8(m.DS, m.R.DI));   // 0A88 add AL,DS:[DI]
            m.Stosb();                                                     // 0A8A stos ES:[DI],AL
            m.R.CX = m.Dec16(m.R.CX);                     // 0A8B loop (CX--, jump if != 0)
            if (m.R.CX == 0) break;
        }
        m.R.CX = m.Pop16();                      // 0A8D pop CX
        ConvertPixelCountToRows(m);                       // 0A8E call 09E7
        m.R.DX = m.Pop16();                                   // 0A91 pop DX (= 05B4+BX source for the DAC)
        WriteDacPixels(m);                                             // 0A92 call 0AE8
        // 0A95 shared epilogue (pop DS; jmp 0AE5: pop ES; popa; ret far)
        m.DS = m.Pop16();   // 0A95 pop DS
        m.ES = m.Pop16();   // 0AE5 pop ES
        m.PopA();            // 0AE6 popa
    }

    /// <summary>1CFC:0B8F (veneer slot 0163) SetRowScale — AX = AX * 0x140
    /// (320); caches the low word of the product in CS:[0198], the screen-buffer
    /// base offset consumed by ScreenOffsetFromCoords (0B99). `mul DX` leaves the
    /// high word in DX (a side effect the caller does not rely on) and sets
    /// CF=OF=(high!=0). `ret far`.</summary>
    public static void SetRowScale(Machine16 m)
    {
        m.R.DX = 0x0140;                                 // 0B8F BA4001  mov DX,0x140
        var (lo, hi) = Machine16.Mul16(m.R.AX, m.R.DX);   // 0B92 F7E2     mul DX -> DX:AX
        m.R.AX = lo;                                          // low word
        m.R.DX = hi;                                             // MUL leaves the high word in DX
        m.CarryFlag = m.OverflowFlag = (hi != 0);   // MUL flags: CF=OF=(upper!=0)
        m.Wr16(m.CS, 0x0198, m.R.AX);               // 0B94 2EA39801  mov CS:[0198],AX
    }                                                         // 0B98 CB      ret far

    /// <summary>1CFC:0BB5 (veneer slot 013F) PlotPixel — computes the screen
    /// offset for the coordinate in BX (via ScreenOffsetFromCoords 0B99, which
    /// also consumes DX), restores BX, then stores AL to ES:[DI] (the frame
    /// buffer — the caller sets ES=0xA000). `ret far`; stosb leaves flags alone.</summary>
    public static void PlotPixel(Machine16 m)
    {
        m.Push16(m.R.BX);          // 0BB5 push BX
        ScreenOffsetFromCoords(m); // 0BB6 call 0B99 -> DI
        m.R.BX = m.Pop16();        // 0BB9 pop BX
        m.Stosb();                 // 0BBA stos ES:[DI],AL
    }                              // 0BBB ret far

    /// <summary>1CFC:0932 (veneer slot 0154) — full video-mode-13h init:
    /// programs the mode via INT 10h (AX=0x13), records the caller's AL in the
    /// 8-&gt;6-bit DAC select byte CS:[01B2], flushes pending dirty rows
    /// (call 0A98 = ScanRunsAndOutputDac), enables interrupts (sti), derives the
    /// VGA input-status port from the BIOS data area (ES=0x0040; DX=ES:[0063];
    /// DL+=6 -&gt; CS:[0194], i.e. 0x3DA on real DOS) and synchronises to the
    /// vertical-retrace line by waiting for its status bit to toggle, updating
    /// CS:[0196]/[0197].
    ///
    /// Faithfulness notes:
    /// • The 093E `push CS` + 093F `call near 0A98` + 0A98 `ret far` sequence is
    ///   SP-neutral and CS-invariant as a whole (the far-ret consumes the pushed
    ///   CS and the call's IP). ScanRunsAndOutputDac is itself stack-balanced, so
    ///   a plain managed call reproduces it; the `push CS` is intentionally NOT
    ///   modeled (it would otherwise leave a stray word on the stack).
    /// • `pushf`/`popf` (093D/097C) bracket the body, so the caller's flags
    ///   (including IF) survive the call; the `sti` at 0942 is therefore transient.
    /// • `add DL,6` (094D) leaves flags that are dead — `and AL,8` (0956)
    ///   overwrites them before any branch reads them — so they are not modeled.
    /// • `not CS:[0196]` (0970) does not touch flags on the 8086, so the flags
    ///   set by `cmp SI,DI` (096E, modeled by Sub16) survive to the `jae` (0975).
    /// • Every CS:[019x]/[01B2] access carries the original's 0x2E (CS override)
    ///   prefix, so it goes through m.CS. The read-side accessors
    ///   (Word0194/Byte0196/Byte0197) use m.DS — the original's reader and
    ///   writer segment prefixes genuinely differ; that is preserved here.
    ///
    /// HOST DEPENDENCY: the host must seed the BDA word at physical 0x463
    /// (ES:0063) with 0x3D4 and back port CS:[0194] (derived here as 0x3DA) with
    /// a status register whose bit 3 actually toggles, or WaitVgaStatusBit spins
    /// until its 0x64 timeout — exactly as it would on real hardware with a dead
    /// retrace line.</summary>
    public static void InitVideoMode13h(Machine16 m)
    {
        m.Push16(m.R.AX);                          // 0932 50          push AX
        m.R.AX = 0x0013;                                 // 0933 B81300      mov AX,0x13 (mode 13h)
        m.Int(0x10);                                              // 0936 CD10          int 0x10 (set video mode)
        m.R.AX = m.Pop16();                         // 0938 58          pop AX (restore caller's AX)
        m.Wr8(m.CS, 0x01B2, m.R.AL);     // 0939 2EA2B201      mov CS:[01B2],AL (DAC 8->6 select)
        m.Push16(m.FlagRegister16);                      // 093D 9C          pushf
        // 093E push CS + 093F call near 0A98 + 0A98 `ret far`: an SP-neutral,
        // CS-invariant pair (see summary) -> plain call; push CS not modeled.
        ScanRunsAndOutputDac(m);                            // 093F E85601      call 0A98 (flush dirty rows)
        m.InterruptFlag = true;                                        // 0942 FB          sti
        m.R.AX = 0x0040;                                 // 0943 B84000      mov AX,0x40
        m.ES = m.R.AX;                                               // 0946 8EC0          mov ES,AX (ES=0x40: BDA)
        m.R.DX = m.Rd16(m.ES, 0x0063);     // 0948 268B166300    mov DX,ES:[0063] (BDA video port base)
        m.R.DL = (byte)(m.R.DL + 6);                        // 094D 80C206      add DL,6 (flags dead, see summary)
        m.Wr16(m.CS, 0x0194, m.R.DX); // 0950 2E89169401    mov CS:[0194],DX (VGA input status port)
        // Retrace sync: sample the status bit, then WaitVgaStatusBit (097E)
        // returns CF — true when the bit toggled (stc path), false on its 0x64
        // timeout. Each `jae` (CF=0) bails to the epilogue.
        m.R.AL = m.In8(m.R.DX);                               // 0955 EC          in AL,DX
        m.R.AL = (byte)(m.R.AL & 8);                              // 0956 2408        and AL,8 (isolate bit 3)
        WaitVgaStatusBit(m);                                             // 0958 E82300      call 097E
        if (!m.CarryFlag) goto retraceDone;                // 095B 731F        jae 097C
        WaitVgaStatusBit(m);                                             // 095D E81E00      call 097E
        if (!m.CarryFlag) goto retraceDone;                // 0960 731A        jae 097C
        m.R.DI = m.R.SI;                                               // 0962 8BFE        mov DI,SI
        m.Wr8(m.CS, 0x0197, m.R.AH);        // 0964 2E88269701    mov CS:[0197],AH (expected vsync bit)
        WaitVgaStatusBit(m);                                             // 0969 E81200      call 097E
        if (!m.CarryFlag) goto retraceDone;                // 096C 730E        jae 097C
        m.Sub16(m.R.SI, m.R.DI);                                   // 096E 3BF7        cmp SI,DI (sets flags)
        m.Wr8(m.CS, 0x0196, (byte)~m.Rd8(m.CS, 0x0196)); // 0970 2EF6169601 not CS:[0196] (flags untouched)
        if (!m.CarryFlag) goto retraceDone;                // 0975 7305        jae 097C
        m.Wr8(m.CS, 0x0197, m.R.AH);        // 0977 2E88269701    mov CS:[0197],AH
    retraceDone:
        m.FlagRegister16 = m.Pop16();                 // 097C 9D          popf (restore caller flags)
    }                                                          // 097D CB          ret far
}
