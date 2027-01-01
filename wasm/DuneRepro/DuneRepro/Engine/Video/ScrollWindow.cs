using System;
using DuneRepro.Engine.Runtime;

namespace DuneRepro.Engine.Video;

/// <summary>
/// Faithful managed ports of the two 1CFC scrollbox routines the 017E engine
/// reaches through the far slots 0x4410 (-> 1CFC:0109 -> 1CFC:156F,
/// scroll-window clamp) and 0x4414 (-> 1CFC:010C -> 1CFC:1627, strided FB
/// row blit). Both were decoded instruction-for-instruction from the live
/// oracle (logs\captures\disasm_156F_e.txt) and the byte-exact asm-re tiles;
/// the live listing wins on any disagreement.
///
/// 16-bit discipline: every register is modelled as a ushort with explicit
/// wrap. The 8086 computes EA = (reg + disp) mod 0x10000 inside the segment,
/// so descriptor reads pass the wrapped 16-bit EA to <see cref="DsPage.W"/>
/// and video-page accesses index <see cref="VgaScreen.Segment"/> with the
/// wrapped offset — BX/DI/SI wrap at 0x10000 exactly like the target's
/// registers do (a long enough staging burst really does wrap BX back onto
/// video offset 0). DF is 0 at rest on every call path into these routines
/// (no std brackets them), so stos/rep movsb advance forward.
/// </summary>
public static class ScrollWindow
{
    /// <summary>
    /// 1CFC:156F — scroll-window clamp + per-row masked word copy (far slot
    /// 0x4410). Entry contract (017E:A738 GuardedDispatchA738): DX =
    /// Ds.W(0x5FFF), BX = Ds.W(0x6001), SI = descriptor pointer
    /// Ds.W(0x3C12); DS = the engine window (0x0D48), CS = 1CFC globals.
    ///
    /// The routine clamps DX/BX against the descriptor's first two words,
    /// computes the screen offset via 1CFC:0BB3, publishes the geometry into
    /// the CS globals ([0181] dest FB offset, [0183] bytes/row, [0185] rows,
    /// [0187] words/row, [0189] row counter), stages the raw window content
    /// into the video tail (FA00+) with a per-row bit-mask gate, and leaves
    /// ES = 0xA000 on return — the 158E `mov ES,AX` is never undone, and
    /// GuardedDispatchA738 restores the GPRs but not the segments. The GPR
    /// side effects (DX/BX/CX/SI/DI/BP at the ret far) are unobservable:
    /// the only caller restores all of them.
    /// </summary>
    /// <param name="ds">the engine DS window (base 0x0D48).</param>
    /// <param name="g">the 1CFC globals (CS:[0181..0198]).</param>
    /// <param name="screen">the VGA plane (ES:[off] once ES=0xA000).</param>
    /// <param name="dxIn">DX at entry (Ds.W(0x5FFF)).</param>
    /// <param name="bxIn">BX at entry (Ds.W(0x6001)).</param>
    /// <param name="siIn">SI at entry (descriptor pointer, Ds.W(0x3C12)).</param>
    public static void ScrollWindowClamp156F(DsPage ds, CsGlobals g, VgaScreen screen,
        int dxIn, int bxIn, int siIn)
    {
        ushort dx = (ushort)dxIn;
        ushort bx = (ushort)bxIn;
        ushort si = (ushort)siIn;
        ushort di = 0; // set by the 0BB3 call below

        // 156F lods AX,[SI]          — descriptor word 0 (clamp for DX)
        // 1570 sub DX,AX / 1572 jae / 1574 xor DX,DX
        //   saturating subtract: DX = (DX >= AX) ? DX - AX : 0
        ushort ax = ds.W(si); si = (ushort)(si + 2);
        if (dx < ax) dx = 0; else dx = (ushort)(dx - ax);

        // 1576 lods AX,[SI]          — descriptor word 1 (clamp for BX)
        // 1577 sub BX,AX / 1579 jae / 157B xor BX,BX
        ax = ds.W(si); si = (ushort)(si + 2);
        if (bx < ax) bx = 0; else bx = (ushort)(bx - ax);

        // 157D mov CX,0x10 / 1580 cmp BX,0xB8 / 1584 jbe 158B
        // 1586 mov CX,0xC8 / 1589 sub CX,BX
        //   CX = (BX <= 0xB8) ? 0x10 : (0xC8 - BX) mod 0x10000
        ushort cx;
        if (bx <= 0x00B8) cx = 0x0010;
        else cx = (ushort)(0x00C8 - bx);

        // 158B call 0BB3 — DI = ScreenOffsetFromCoords(BX, DX, [0198])
        di = (ushort)Blitter.ScreenOffsetFromCoords(bx, dx, g.Word0198);

        // 158E mov AX,0xA000 / 1591 mov ES,AX — ES becomes the VGA plane and
        // is NEVER restored (the handler mirrors this into EsSeg after return).
        // 1593 sub DX,0x140 / 1597 neg DX — DX = (0x140 - DX) mod 0x10000
        dx = (ushort)(0x0140 - dx);
        // 1599 cmp DX,0x10 / 159C jbe / 159E mov DX,0x10 — DX = min(DX,0x10)
        if (dx > 0x0010) dx = 0x0010;

        // 15A1/15A6/15AB/15B0/15B3/15B5/15BA — publish the geometry
        g.Word0183 = dx; // bytes per row (odd-byte path tests this)
        g.Word0185 = cx; // row count
        g.Word0181 = di; // destination FB offset
        bx = 0xFA00;     // video-tail staging pointer, persists across rows
        g.Word0187 = (ushort)(dx >> 1); // words per row (shr DX,1)
        g.Word0189 = cx; // row counter

        // ---- outer row loop, head @15BF ----
        while (true)
        {
            // 15BF mov CX,[0187] — re-read each row
            cx = g.Word0187;
            // 15C4 mov BP,[SI+0x20] — per-row mask word (EA wraps in 16 bits)
            ushort bp = ds.W((ushort)(si + 0x20));
            // 15C7 lods AX,[SI] / 15C8 mov DX,AX — per-row shift word
            ax = ds.W(si); si = (ushort)(si + 2);
            dx = ax;

            if (cx != 0) // 15CA jcxz 15F8
            {
                // ---- inner word loop @15CC, CX iterations ----
                do
                {
                    // 15CC mov AX,ES:[DI] — raw FB word at the screen offset
                    ax = (ushort)(screen.Segment[di] | (screen.Segment[(di + 1) & 0xFFFF] << 8));
                    // 15CF mov ES:[BX],AX — raw word -> video tail (BX wraps)
                    screen.Segment[bx] = (byte)ax;
                    screen.Segment[(bx + 1) & 0xFFFF] = (byte)(ax >> 8);
                    // 15D2 add BX,2
                    bx = (ushort)(bx + 2);
                    // 15D5 rol BP,1 — CF <- old BP bit15
                    bool cf = (bp & 0x8000) != 0;
                    bp = (ushort)((bp << 1) | (cf ? 1 : 0));
                    // 15D7 add DX,DX — CF <- old DX bit15
                    bool carry = (dx & 0x8000) != 0;
                    dx = (ushort)(dx << 1);
                    // 15D9 jb 15E5 — when the shift dropped a 1, AL keeps the
                    // raw FB byte (transcribed literally; the target does not
                    // zero it on the taken branch).
                    if (!carry)
                    {
                        // 15DB xor AL,AL / 15DD test BP,1 / 15E1 je / 15E3 mov AL,0x0F
                        byte al = (byte)((bp & 1) != 0 ? 0x0F : 0x00);
                        ax = (ushort)((ax & 0xFF00) | al);
                    }
                    // 15E5 rol BP,1
                    cf = (bp & 0x8000) != 0;
                    bp = (ushort)((bp << 1) | (cf ? 1 : 0));
                    // 15E7 add DX,DX
                    carry = (dx & 0x8000) != 0;
                    dx = (ushort)(dx << 1);
                    // 15E9 jb 15F5 — same taken-branch quirk for AH.
                    if (!carry)
                    {
                        // 15EB xor AH,AH / 15ED test BP,1 / 15F1 je / 15F3 mov AH,0x0F
                        byte ah = (byte)((bp & 1) != 0 ? 0x0F : 0x00);
                        ax = (ushort)((ax & 0x00FF) | (ah << 8));
                    }
                    // 15F5 stos ES:[DI],AX (DF=0) / 15F6 loop 15CC
                    screen.Segment[di] = (byte)ax;
                    screen.Segment[(di + 1) & 0xFFFF] = (byte)(ax >> 8);
                    di = (ushort)(di + 2);
                    cx = (ushort)(cx - 1);
                } while (cx != 0);
            }

            // ---- odd-byte path @15F8, runs when [0183] is odd ----
            if ((g.Word0183 & 1) != 0) // 15F8 test byte [0183],1 / 15FE je
            {
                // 1600 mov AL,ES:[DI] / 1603 mov ES:[BX],AL / 1606 inc BX / 1607 inc DI
                byte al = screen.Segment[di];
                screen.Segment[bx] = al;
                bx = (ushort)(bx + 1);
                di = (ushort)(di + 1);
                // 1608 add DX,DX / 160A jb 1616 — taken branch ends the row
                // here: BP is NOT shifted and the masked byte is NOT stored.
                bool carry = (dx & 0x8000) != 0;
                dx = (ushort)(dx << 1);
                if (!carry)
                {
                    // 160C xor AL,AL / 160E add BP,BP (CF <- old bit15)
                    al = 0x00;
                    carry = (bp & 0x8000) != 0;
                    bp = (ushort)(bp << 1);
                    // 1610 jae 1614 / 1612 mov AL,0x0F
                    if (carry) al = 0x0F;
                    // 1614 dec DI / 1615 stos ES:[DI],AL (DI += 1, net)
                    di = (ushort)(di - 1);
                    screen.Segment[di] = al;
                    di = (ushort)(di + 1);
                }
            }

            // ---- row tail @1616 ----
            // 1616 sub DI,[0183] / 161B add DI,0x140 — next row's screen offset
            di = (ushort)(di - g.Word0183);
            di = (ushort)(di + 0x0140);
            // 161F dec [0189] / 1624 jne 15BF — loop while the counter != 0
            g.Word0189 = (ushort)(g.Word0189 - 1);
            if (g.Word0189 == 0) break;
        }
        // 1626 ret far — GPR side effects unobservable (caller restores all);
        // ES stays 0xA000, mirrored by the handler into EsSeg.
    }

    /// <summary>
    /// 1CFC:1627 — strided FB row blit (far slot 0x4414). Copies
    /// Word0185 rows of Word0183 bytes from the contiguous video-tail source
    /// (A000:FA00, SI advancing with 16-bit wrap) into the framebuffer at
    /// dest offsets Word0181 + k*0x140. The target pushes/pops every GPR and
    /// both segments, so the routine is completely neutral at the boundary:
    /// the model touches no register file and no EsSeg. DF is 0 (rep movsb
    /// advances forward).
    /// </summary>
    public static void StridedRowBlit1627(CsGlobals g, VgaScreen screen)
    {
        // 1627-162F push AX..ES — boundary-neutral (the model simply never
        // mutates the register file).
        // 1630 mov BP,[0181] / 1635 mov BX,[0183] / 163A mov DX,[0185]
        ushort bp = g.Word0181; // destination FB offset of row 0
        ushort bx = g.Word0183; // bytes per row
        ushort dx = g.Word0185; // row count
        // 163F mov ES,0xA000 / 1644 mov DS,0xA000 / 1646 mov SI,0xFA00
        ushort si = 0xFA00;

        // ---- row loop @1649 ----
        do
        {
            // 1649 mov DI,BP / 164B mov CX,BX / 164D rep movsb (DF=0)
            ushort di = bp;
            ushort cx = bx;
            for (int i = 0; i < cx; i++)
            {
                screen.Segment[(di + i) & 0xFFFF] = screen.Segment[(si + i) & 0xFFFF];
            }
            si = (ushort)(si + cx); // rep movsb leaves SI past the copy
            // 164F add BP,0x140 / 1653 dec DX / 1654 jne 1649
            bp = (ushort)(bp + 0x0140);
            dx = (ushort)(dx - 1);
        } while (dx != 0);

        // 1656-165E pop ES..AX / 165F ret far — segments and GPRs restored.
    }
}