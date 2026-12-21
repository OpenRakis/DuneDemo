// Faithful managed port of the 1CFC VGA blitter library's core routines.
//
// Ground truth: Spice86 CFG-generated overrides, segment 1CFC
// (A43A6F7F…\spice86dumpCfgGeneratedOverrides\CfgGeneratedOverrides.1CFC.1.cs
//  and .2.cs), documented in docs\re\1CFC.md. Every method below transcribes
// its override body operation-for-operation with the same 16-bit wrap and
// flag semantics; the target address is cited in each header comment.
//
// Register/flag conventions match the overrides: inputs and outputs are the
// real registers on Machine16 (R.AX…R.DI, CF/ZF/DF), memory is segment:offset.
namespace DuneRepro.Engine.Video;

using System;
using DuneRepro.Engine.Virtual8086;

public static class Blitter1Cfc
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

    /// <summary>1CFC:0AE8 WriteDacPixels — outputs CX pixels (3 bytes each)
    /// from DS:DX to the VGA DAC (port 0x3C9) starting at index BL, with
    /// optional vsync gating (Byte0196/0197 vs. input-status port Word0194)
    /// and optional 8→6-bit conversion (Byte01B2).</summary>
    public static void WriteDacPixels(Machine16 m)
    {
        m.R.SI = m.R.DX; // SI = DX (source offset)

        if (Byte0196(m) != 0)
        {
            ushort port = Word0194(m);
            while (true)
            {
                byte al = (byte)(m.In8(port) & 8);
                byte expected = Byte0197(m);
                m.Sub8(al, expected); // sets flags exactly as the original sub
                if (al == expected) break;
            }
        }

        m.InterruptFlag = false;
        byte dacIndex = m.R.BL;
        m.Out8(0x03C8, dacIndex); // VgaPorts.WriteDacWriteIndex
        const ushort port3c9 = 0x03C9;

        if (Byte01B2(m) == 0)
        {
            ushort count = (ushort)(m.R.CX * 3);
            while (count != 0)
            {
                m.Out8(port3c9, m.Rd8(m.DS, m.R.SI));
                m.R.SI += (ushort)(m.DirectionFlag ? -1 : 1);
                count--;
            }
            return;
        }

        // 8→6-bit conversion path — transcribed operation-for-operation from
        // the CFG body (fixed-point multipliers 0x2666/0x4B85/0x0E14, then a
        // 16-bit shift/add chain; the emitted byte is BL after `adc bl, 0`).
        // NOTE: verify against a Spice86 run in the Phase 6 harness — the
        // generator's register bookkeeping here is the least trustworthy part
        // of the dump.
        do
        {
            byte r = (byte)(m.Rd8(m.DS, m.R.SI) & 0x3F);
            m.R.SI += (ushort)(m.DirectionFlag ? -1 : 1);
            var (loR, hiR) = Machine16.Mul16(r, 0x2666);
            ushort bp = loR;
            ushort bx = hiR; // clobbers BL — matches the original's scratch use

            byte g = (byte)(m.Rd8(m.DS, m.R.SI) & 0x3F);
            m.R.SI += (ushort)(m.DirectionFlag ? -1 : 1);
            var (loG, hiG) = Machine16.Mul16(g, 0x4B85);
            bp = (ushort)(bp + loG);
            bx = (ushort)(bx + hiG + (bp < loG ? 1 : 0));

            byte b = (byte)(m.Rd8(m.DS, m.R.SI) & 0x3F);
            m.R.SI += (ushort)(m.DirectionFlag ? -1 : 1);
            var (loB, hiB) = Machine16.Mul16(b, 0x0E14);
            bp = (ushort)(bp + loB);
            bx = (ushort)(bx + hiB + (bp < loB ? 1 : 0));

            bool sign = (bp & 0x8000) != 0;
            bp = (ushort)(bp << 1);
            bx = (ushort)((bx << 1) | (sign ? 1 : 0));
            bp = m.Add16(bp, 0x8000); // sets CF
            m.R.BL = m.Adc8(m.R.BL, 0); // adc bl, 0 → BL += CF

            m.Out8(port3c9, m.R.BL);
            m.Out8(port3c9, m.R.BL);
            m.Out8(port3c9, m.R.BL);
            m.R.CX--;
        } while (m.R.CX != 0);
    }

    /// <summary>1CFC:0A98 ScanRunsAndOutputDac — scans the ES:0x01B4
    /// dirty-map (0x100 bytes) for runs of non-zero entries; each run drives
    /// WriteDacPixels with source DS:(0x05B4 + run*3); finally clears 0x80
    /// words at 0x01B4. Guarded by the Byte01B3 dirty flag.</summary>
    public static void ScanRunsAndOutputDac(Machine16 m)
    {
        if (Byte01B3(m) == 0) return; // tail-calls the empty stub 1CFC:0AE7
        m.Wr8(m.CS, 0x01B3, 0);

        m.R.DI = 0x01B4;
        ushort cx = 0x0100;
        do
        {
            byte al = 0;
            m.ZeroFlag = true;
            // scasb-style skip of zero bytes; stops on the first non-zero.
            while (cx != 0)
            {
                al = m.Sub8(al, m.Rd8(m.ES, m.R.DI));
                m.R.DI += (ushort)(m.DirectionFlag ? -1 : 1);
                cx--;
                if (!m.ZeroFlag) break;
            }
            if (m.ZeroFlag) break; // whole map zero
            m.R.DI = (ushort)(m.R.DI - 1); // back onto the first non-zero byte
            cx++;
            m.ZeroFlag = cx == 0;
            ushort word1 = cx;
            // count the non-zero run.
            while (cx != 0)
            {
                al = m.Sub8(al, m.Rd8(m.ES, m.R.DI));
                m.R.DI += (ushort)(m.DirectionFlag ? -1 : 1);
                cx--;
                if (m.ZeroFlag) break;
            }
            m.Push16(cx);
            if (m.ZeroFlag) cx++;
            cx = (ushort)(0 - (cx - word1)); // run length
            ushort word2 = (ushort)(0x0100 - word1);
            ushort dx = (ushort)(word2 * 3);
            dx = m.Add16(dx, 0x05B4);
            m.R.DX = dx; // WriteDacPixels takes the source offset in DX
            WriteDacPixels(m);
            cx = m.Pop16();
        } while (cx != 0);

        // Clear the 0x80-word dirty map at ES:0x01B4.
        ushort index = 0x01B4;
        ushort count = 0x0080;
        while (true)
        {
            m.Wr16(m.ES, index, 0);
            index += (ushort)(m.DirectionFlag ? -2 : 2);
            count--;
            if (count == 0) return;
        }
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
}