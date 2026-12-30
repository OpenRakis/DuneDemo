// ============================================================================
// RleDecoder.cs — native (no-emulation) port of the 1CFC self-modifying
// RLE / nibble-decoder family, 1CFC:0BBC-14CC.
//
// Transcribed 1:1 from re-spec\Blitter1Cfc.RleFamily.cs, which was itself
// transcribed from the LIVE Spice86 cfgcpu disassembly (emulator run with
// --Debug). The spec's Machine16 register model is replaced by plain int
// locals (each kept in 0..0xFFFF) with explicit half-register helpers
// (SetAl/SetAh/...); flags are cf/zf/sf locals updated at every flag-setting
// instruction, exactly as the 8086 sets them. OF is never read by any method
// in this family, so the spec's jle/jg branches (ClipWrap checks) are
// expressed as direct signed comparisons of the two operands (Jle/Jg helpers)
// — verified equivalent to the flag-sequence reading.
//
// The spec's push/pop pairs that are net no-ops (10AF/118B clip wrappers,
// 0CF7 row head/epilogue, 12BC/131F/13B2/1425 row loops) are collapsed to
// their net register effect, documented at each site.
//
// Conventions (inherited from the spec):
//   * `loop` decrements CX without touching flags; jcxz tests CX==0 only.
//   * Patchable bytes/words (modrm selector bytes, imm fields, loop rel8
//     bytes) are read/written at execution time through the CsGlobals slots,
//     exactly like the target's self-modification.
//   * DS:[SI] reads index the full 64K source image; ES:[DI] stores route
//     through EsStore (the engine stages ES: 0xA000 -> VGA plane, any other
//     segment -> the 1 MB heap window at (ES<<4)+off); CS slot accesses are
//     CsGlobals fields.
//   * LODS/STOS/REP STOSW respect the 8086 DF flag (CsGlobals.DirectionFlag).
// ============================================================================

namespace DuneRepro.Engine.Video;

using System;
using DuneRepro.Engine.Runtime;

public static partial class RleDecoder
{
    private static long _r0cf7Rows;   // DIAG: rows the 0CF7 row loop iterated
    private static long _r0cf7Pixels; // DIAG: pixels drawn by 0CF7

    // ------------------------------------------------------------------
    // 16-bit arithmetic (register values are always kept in 0..0xFFFF)
    // ------------------------------------------------------------------
    static int Add16(int a, int b) => (a + b) & 0xFFFF;
    static int Sub16(int a, int b) => (a - b) & 0xFFFF;
    static int Shl16(int v, int n) => (v << n) & 0xFFFF;
    static int Shr16(int v, int n) => (v >> n) & 0xFFFF;
    static int Inc16(int v) => (v + 1) & 0xFFFF;
    static int Dec16(int v) => (v - 1) & 0xFFFF;

    /// <summary>jle after sub/cmp is exactly a signed comparison of the two
    /// operands (equivalent to reading CF/ZF/OF after the 8086 sub).</summary>
    static bool Jle(int a, int b) => (short)(a & 0xFFFF) <= (short)(b & 0xFFFF);
    static bool Jg(int a, int b) => (short)(a & 0xFFFF) > (short)(b & 0xFFFF);

    // ------------------------------------------------------------------
    // Half-register discipline: word registers are int locals; every half
    // write goes through these helpers so AL/AH/BL/CH/DL/DH alias exactly.
    // ------------------------------------------------------------------
    static int Al(int ax) => ax & 0xFF;
    static int Ah(int ax) => (ax >> 8) & 0xFF;
    static int SetAl(int ax, int v) => (ax & 0xFF00) | (v & 0xFF);
    static int SetAh(int ax, int v) => (ax & 0x00FF) | ((v & 0xFF) << 8);
    static int Bl(int bx) => bx & 0xFF;
    static int SetBl(int bx, int v) => (bx & 0xFF00) | (v & 0xFF);
    static int Ch(int cx) => (cx >> 8) & 0xFF;
    static int SetCh(int cx, int v) => (cx & 0x00FF) | ((v & 0xFF) << 8);
    static int Dh(int dx) => (dx >> 8) & 0xFF;
    static int Dl(int dx) => dx & 0xFF;
    static int SetDh(int dx, int v) => (dx & 0x00FF) | ((v & 0xFF) << 8);

    // ------------------------------------------------------------------
    // 8-bit ALU (results kept in 0..0xFF; flags set by the caller inline)
    // ------------------------------------------------------------------
    static int Or8(int a, int b) => (a | b) & 0xFF;
    static int And8(int a, int b) => (a & b) & 0xFF;
    static int Add8(int a, int b) => (a + b) & 0xFF;
    static int Xor8(int a, int b) => (a ^ b) & 0xFF;
    static int Shr8(int v, int n) => (v >> n) & 0xFF;

    // ------------------------------------------------------------------
    // Patchable `add/sub DI, imm16` sites (81 /reg imm16: modrm C7 -> ADD,
    // EF -> SUB). The demo patches the modrm byte in place; the imm16 lives
    // in its own CsGlobals slot and is read at execution time.
    // ------------------------------------------------------------------
    static int PatchableAddSubDi(byte modrm, ushort imm, int di)
    {
        if (modrm == 0xC7) return Add16(di, imm);       // 81 C7 imm  add DI,imm16
        if (modrm == 0xEF) return Sub16(di, imm);       // 81 EF imm  sub DI,imm16
        throw new NotSupportedException($"1CFC: patchable DI site: unexpected modrm {modrm:X2}");
    }

    // ------------------------------------------------------------------
    // String primitives (DF-aware, exactly like the 8086)
    // ------------------------------------------------------------------

    /// <summary>LODSB: AL = DS:[SI]; SI steps by DF?-1:+1 (16-bit wrap).
    /// Touches no flags.</summary>
    static int Lodsb(CsGlobals g, MemSource source, ref int si)
    {
        int v = source[si & 0xFFFF];
        si = (si + (g.DirectionFlag ? -1 : 1)) & 0xFFFF;
        return v;
    }

    /// <summary>LODSW: AX = DS:[SI] (little endian); SI steps by DF?-2:+2.</summary>
    static int Lodsw(CsGlobals g, MemSource source, ref int si)
    {
        int s = si & 0xFFFF;
        int v = source[s] | (source[(s + 1) & 0xFFFF] << 8);
        si = (s + (g.DirectionFlag ? -2 : 2)) & 0xFFFF;
        return v;
    }

    public static long FbStosbWrites, FbRepStoswWrites, FbDirectWrites, FbStosbOr, FbStosbNonZero;

    // DIAG: histogram of stosb target pages (di>>8), 256 buckets of 256 bytes.
    // Answers "where do the decoder's ES:[DI] writes actually land?" — if the
    // visible framebuffer pages (0x00-0xF9) stay empty while 0xFA-0xFF absorb
    // everything, the writes are mis-routed to the video-tail scratch region.
    public static readonly long[] StosbDiPageHist = new long[256];

    /// <summary>STOSB: ES:[DI] = AL; DI steps by DF?-1:+1. No flags.</summary>
    static void Stosb(EsStore esStore, CsGlobals g, ref int di, int al)
    {
        FbStosbWrites++;
        FbStosbOr |= (uint)al;
        if (al != 0) FbStosbNonZero++;
        StosbDiPageHist[(di >> 8) & 0xFF]++;
        esStore.Store(di & 0xFFFF, al);
        di = (di + (g.DirectionFlag ? -1 : 1)) & 0xFFFF;
    }

    /// <summary>REP STOSW: CX iterations storing AX at ES:[DI], DI steps by
    /// DF?-2:+2 each iteration; CX ends at 0. No flags.</summary>
    static void RepStosw(EsStore esStore, CsGlobals g, ref int di, int ax, ref int cx)
    {
        int step = g.DirectionFlag ? -2 : 2;
        int lo = ax & 0xFF, hi = (ax >> 8) & 0xFF;
        for (int n = cx; n != 0; n = (n - 1) & 0xFFFF)
        {
            esStore.Store(di & 0xFFFF, lo);
            esStore.Store((di + 1) & 0xFFFF, hi);
            di = (di + step) & 0xFFFF;
        }
        cx = 0;
    }

    /// <summary>XLAT: AL = DS:[BX+AL]. Touches no flags.</summary>
    static int Xlat(MemSource source, int bx, int al) => source[(bx + al) & 0xFFFF];

    // ====================================================================
    // 1CFC:0BBC — RLE nibble decoder #1 (positive/negative token streams).
    // Entries: 0BBC (prologue: BP=[0BBD]; sub DI,BP x2; patchable row add)
    //          0BC7 (token loop — entered directly by 0D99@0E0A and 10AF@112A)
    // Incoming CX is unobservable (the token loop overwrites it before any
    // read); incoming AX is unobservable (mov CX,AX @0BCC is masked by the
    // following xor CH,CH, and the negative path zeroes AH @0C05 before its
    // only AX-with-AH read). Incoming DX supplies DL (nibble mask) / DH
    // (background colour); incoming BP is consumed by the prologue.
    // ====================================================================
    public static void Rle0BBC(EsStore esStore, CsGlobals g, MemSource source,
        int si, int di, int bx, int cx, int dx, int bp, int entry)
    {
        int ax = 0;
        bool cf = false, zf = false, sf = false;

        switch (entry)
        {
            case 0x0BBC: goto L_0BBC;
            case 0x0BC7: goto L_0BC7;
            default: throw new NotSupportedException($"1CFC:0BBC RLE family: unknown entry {entry:X4}");
        }

    L_0BBC:
        bp = g.Word0BBD;                                 // 0BBC  mov BP,imm16 — imm field IS slot [0BBD]
        di = Sub16(di, bp);                                 // 0BBF  sub DI,BP
        di = Sub16(di, bp);                                 // 0BC1  sub DI,BP
        di = PatchableAddSubDi(g.Byte0BC4, g.Word0BC5, di); // 0BC3  add/sub DI,imm16 (modrm @[0BC4], imm @[0BC5])

    L_0BC7:
        // --- token loop (external entry: 0D99@0E0A jmp, 10AF@112A jmp) ---
        for (;;)
        {
            ax = SetAl(ax, Lodsb(g, source, ref si));        // 0BC7  lods AL
            int o = Al(ax);
            o = Or8(o, o);
            ax = SetAl(ax, o);                                 // 0BC8  or AL,AL
            sf = (o & 0x80) != 0; zf = o == 0; cf = false;
            if (sf) goto L_0C02;                            // 0BCA  js 0C02 (negative token)

            // positive token: CX = token+1; BP -= CX
            cx = ax;                                       // 0BCC  mov CX,AX
            cx &= 0x00FF;                                 // 0BCE  xor CH,CH  (masks the AH half -> CX = token)
            cx = Inc16(cx);                                       // 0BD0  inc CX
            zf = cx == 0;                                     //      (inc flags; cf untouched)
            bp = Sub16(bp, cx);                                 // 0BD1  sub BP,CX

            // --- inner nibble loop @0BD3 ---
        L_0BD3:
            ax = SetAl(ax, Lodsb(g, source, ref si));        // 0BD3  lods AL
            ax = SetAh(ax, Al(ax));                                 // 0BD4  mov AH,AL
            int a2 = Al(ax);
            a2 = And8(a2, Dl(dx));
            ax = SetAl(ax, a2);                                 // 0BD6  and AL,DL
            zf = a2 == 0;
            if (zf) goto L_0BF7;                            // 0BD8  je 0BF7 (low nibble zero)
            a2 = Add8(a2, Dh(dx));
            ax = SetAl(ax, a2);                                 // 0BDA  add AL,DH
            Stosb(esStore, g, ref di, a2);                // 0BDC  stos ES:[DI],AL
            int h = Shr8(Ah(ax), 4);
            ax = SetAh(ax, h);                                 // 0BDD  shr AH,4
            zf = h == 0;
            if (zf) goto L_0BFD;                            // 0BE0  je 0BFD (high nibble zero)
        L_0BE2:
            ax = SetAl(ax, Ah(ax));                                 // 0BE2  mov AL,AH
            a2 = Add8(Al(ax), Dh(dx));
            ax = SetAl(ax, a2);                                 // 0BE4  add AL,DH
            Stosb(esStore, g, ref di, a2);                // 0BE6  stos ES:[DI],AL
            cx = (cx - 1) & 0xFFFF;                        // 0BE7  loop 0BD3 (no flags)
            if (cx != 0) goto L_0BD3;

            // --- row-end funnel @0BE9 ---
        L_0BE9:
            cf = false; zf = bp == 0;                      // 0BE9  or BP,BP (logic clears CF)
            if (!cf && !zf) goto L_0BC7;                 // 0BEB  ja 0BC7 (BP != 0 -> next token)
            bx = Dec16(bx);                                       // 0BED  dec BX
            zf = bx == 0;
            if (!zf) goto L_0BBC;                            // 0BEE  jne 0BBC (row loop -> prologue)
            // epilogue @0BF0: restore patchable modrm, ret far
        L_0BF0:
            g.Byte0BC4 = 0xC7;                               // 0BF0  mov byte CS:[0BC4],0xC7
            return;                                       // 0BF6  ret far

            // skip: low nibble was zero @0BF7
        L_0BF7:
            di = Inc16(di);                                       // 0BF7  inc DI
            zf = di == 0;                                      //      (inc flags)
            h = Shr8(Ah(ax), 4);
            ax = SetAh(ax, h);                                 // 0BF8  shr AH,4
            zf = h == 0;
            if (!zf) goto L_0BE2;                            // 0BFB  jne 0BE2 (high nibble present)
            // falls into 0BFD
        L_0BFD:
            di = Inc16(di);                                       // 0BFD  inc DI
            cx = (cx - 1) & 0xFFFF;                        // 0BFE  loop 0BD3 (no flags)
            if (cx != 0) goto L_0BD3;
            goto L_0BE9;                              // 0C00  jmp 0BE9

            // --- negative token fill @0C02 ---
        L_0C02:
            cx = 0x0101;                                      // 0C02  mov CX,0x0101
            ax = SetAh(ax, Xor8(Ah(ax), Ah(ax)));        // 0C05  xor AH,AH (AH=0; AL still holds the token)
            cx = Sub16(cx, ax);                                 // 0C07  sub CX,AX  (CX = 257-token)
            bp = Sub16(bp, cx);                                 // 0C09  sub BP,CX
            ax = SetAl(ax, Lodsb(g, source, ref si));        // 0C0B  lods AL (next stream byte)
            ax = Shl16(ax, 4);                             // 0C0C  shl AX,4
            zf = ax == 0;
            if (zf) goto L_0C29;                            // 0C0F  je 0C29 (token was 0)
            a2 = Shr8(Al(ax), 4);
            ax = SetAl(ax, a2);                                 // 0C11  shr AL,4
            zf = a2 == 0;
            if (zf) goto L_0C33;                            // 0C14  je 0C33 (high nibble of token zero)
            a2 = Add8(Al(ax), Dh(dx));
            ax = SetAl(ax, a2);                                 // 0C16  add AL,DH
            int oah = Ah(ax);
            zf = oah == 0;                                     // 0C18  or AH,AH (flags only)
            if (zf) goto L_0C41;                            // 0C1A  je 0C41 (AH was 0)
            ax = SetAh(ax, Add8(Ah(ax), Dh(dx)));        // 0C1C  add AH,DH
            RepStosw(esStore, g, ref di, ax, ref cx);       // 0C1E  rep stosw ES:[DI],AX
            // funnel @0C20
        L_0C20:
            cf = false; zf = bp == 0;                      // 0C20  or BP,BP
            if (!cf && !zf) goto L_0BC7;                 // 0C22  ja 0BC7
        L_0C24:
            bx = Dec16(bx);                                       // 0C24  dec BX
            zf = bx == 0;
            if (!zf) goto L_0BBC;                            // 0C25  jne 0BBC (row loop)
            goto L_0BF0;                             // 0C27  jmp 0BF0 (epilogue)

            // neg skip @0C29: token was 0 after <<4
        L_0C29:
            cx = Shl16(cx, 1);                               // 0C29  shl CX,1
            di = Add16(di, cx);                                 // 0C2B  add DI,CX
            cf = false; zf = bp == 0;                      // 0C2D  or BP,BP
            if (!cf && !zf) goto L_0BC7;                 // 0C2F  ja 0BC7
            goto L_0C24;                             // 0C31  jmp 0C24

            // neg skip @0C33: high nibble of token was 0
        L_0C33:
            ax = SetAl(ax, Ah(ax));                                 // 0C33  mov AL,AH
            a2 = Add8(Al(ax), Dh(dx));
            ax = SetAl(ax, a2);                                 // 0C35  add AL,DH
            // self-loop @0C37: fill CX pixels, DI advances forward
        L_0C37:
            di = Inc16(di);                                       // 0C37  inc DI
            Stosb(esStore, g, ref di, a2);                // 0C38  stos ES:[DI],AL
            cx = (cx - 1) & 0xFFFF;                        // 0C39  loop 0C37 (no flags)
            if (cx != 0) goto L_0C37;
            cf = false; zf = bp == 0;                      // 0C3B  or BP,BP
            if (cf || zf) goto L_0C24;                     // 0C3D  jbe 0C24 (BP <= 0 unsigned)
            goto L_0BC7;                             // 0C3F  jmp 0BC7

            // neg skip @0C41: AH was 0
        L_0C41:
            Stosb(esStore, g, ref di, Al(ax));                // 0C41  stos ES:[DI],AL
            di = Inc16(di);                                       // 0C42  inc DI
            cx = (cx - 1) & 0xFFFF;                        // 0C43  loop 0C41 (no flags)
            if (cx != 0) goto L_0C41;
            goto L_0C20;                             // 0C45  jmp 0C20
        }
    }

    // ====================================================================
    // 1CFC:0C47 — RLE nibble decoder #2 (shr AH,1 x4 variant).
    // Entries: 0C47 (prologue: BP=[0C48]; add DI,BP x2; patchable row add)
    //          0C52 (token loop — entered directly by 0D99@0E36)
    // Token fetch is `mov AL,[DS:SI]; inc SI` (NOT lods) — DF-independent.
    // Incoming CX/AX unobservable, same argument as Rle0BBC.
    // ====================================================================
    public static void Rle0C47(EsStore esStore, CsGlobals g, MemSource source,
        int si, int di, int bx, int cx, int dx, int bp, int entry)
    {
        int ax = 0;
        bool cf = false, zf = false, sf = false;

        switch (entry)
        {
            case 0x0C47: goto L_0C47;
            case 0x0C52: goto L_0C52;
            default: throw new NotSupportedException($"1CFC:0C47 RLE family: unknown entry {entry:X4}");
        }

    L_0C47:
        bp = g.Word0C48;                                 // 0C47  mov BP,imm16 — imm field IS slot [0C48]
        di = Add16(di, bp);                                 // 0C4A  add DI,BP
        di = Add16(di, bp);                                 // 0C4C  add DI,BP
        di = PatchableAddSubDi(g.Byte0C4F, g.Word0C50, di); // 0C4E  add/sub DI,imm16 (modrm @[0C4F], imm @[0C50])

    L_0C52:
        // --- token loop (external entry: 0D99@0E36 jmp) ---
        for (;;)
        {
            ax = SetAl(ax, source[si & 0xFFFF]);            // 0C52  mov AL,byte ptr DS:[SI]
            si = (si + 1) & 0xFFFF;                         // 0C54  inc SI (flags overwritten by or AL,AL)
            int o = Al(ax);
            o = Or8(o, o);
            ax = SetAl(ax, o);                                 // 0C55  or AL,AL
            sf = (o & 0x80) != 0; zf = o == 0; cf = false;
            if (sf) goto L_0CC3;                            // 0C57  js 0CC3 (negative token)

            // positive token
            cx = ax;                                       // 0C59  mov CX,AX
            cx &= 0x00FF;                                 // 0C5B  xor CH,CH
            cx = Inc16(cx);                                       // 0C5D  inc CX
            zf = cx == 0;
            bp = Sub16(bp, cx);                                 // 0C5E  sub BP,CX

            // --- inner nibble loop @0C60 ---
        L_0C60:
            ax = SetAl(ax, source[si & 0xFFFF]);            // 0C60  mov AL,byte ptr DS:[SI]
            si = (si + 1) & 0xFFFF;                         // 0C62  inc SI
            ax = SetAh(ax, Al(ax));                                 // 0C63  mov AH,AL
            int a2 = Al(ax);
            a2 = And8(a2, Dl(dx));
            ax = SetAl(ax, a2);                                 // 0C65  and AL,DL
            zf = a2 == 0;
            if (zf) goto L_0C8C;                            // 0C67  je 0C8C (low nibble zero)
            a2 = Add8(a2, Dh(dx));
            ax = SetAl(ax, a2);                                 // 0C69  add AL,DH
            Stosb(esStore, g, ref di, a2);                // 0C6B  stos ES:[DI],AL
            int h = Shr8(Ah(ax), 1);
            ax = SetAh(ax, h);                                 // 0C6C  shr AH,1
        L_0C6E:
            h = Shr8(Ah(ax), 1);
            ax = SetAh(ax, h);                                 // 0C6E  shr AH,1
            h = Shr8(Ah(ax), 1);
            ax = SetAh(ax, h);                                 // 0C70  shr AH,1
            h = Shr8(Ah(ax), 1);
            ax = SetAh(ax, h);                                 // 0C72  shr AH,1
            zf = h == 0;
            if (zf) goto L_0C91;                            // 0C74  je 0C91 (high nibble zero)
            ax = SetAl(ax, Ah(ax));                                 // 0C76  mov AL,AH
            a2 = Add8(Al(ax), Dh(dx));
            ax = SetAl(ax, a2);                                 // 0C78  add AL,DH
            Stosb(esStore, g, ref di, a2);                // 0C7A  stos ES:[DI],AL
            cx = (cx - 1) & 0xFFFF;                        // 0C7B  loop 0C60 (no flags)
            if (cx != 0) goto L_0C60;

            // --- row-end funnel @0C7D ---
        L_0C7D:
            cf = false; zf = bp == 0;                      // 0C7D  or BP,BP
            if (!cf && !zf) goto L_0C52;                 // 0C7F  ja 0C52 (BP != 0)
            bx = Dec16(bx);                                       // 0C81  dec BX
            zf = bx == 0;
            if (!zf) goto L_0C47;                            // 0C82  jne 0C47 (row loop -> prologue)
            // epilogue @0C84: cld, restore patchable modrm, ret far
            g.DirectionFlag = false;                           // 0C84  cld
            g.Byte0C4F = 0xC7;                                   // 0C85  mov byte CS:[0C4F],0xC7
            return;                                       // 0C8B  ret far

            // skip: low nibble was zero @0C8C
        L_0C8C:
            di = Dec16(di);                                       // 0C8C  dec DI
            zf = di == 0;                                      //      (dec flags)
            h = Shr8(Ah(ax), 1);
            ax = SetAh(ax, h);                                 // 0C8D  shr AH,1
            zf = h == 0;
            if (!zf) goto L_0C6E;                            // 0C8F  jne 0C6E (re-enter shr x4 at 2nd shr)
            // falls into 0C91
        L_0C91:
            di = Dec16(di);                                       // 0C91  dec DI
            cx = (cx - 1) & 0xFFFF;                        // 0C92  loop 0C60 (no flags)
            if (cx != 0) goto L_0C60;
            goto L_0C7D;                             // 0C94  jmp 0C7D

            // neg skip @0C96: token was 0 after shl CX,1; sub DI,CX
        L_0C96:
            cx = Shl16(cx, 1);                               // 0C96  shl CX,1
            di = Sub16(di, cx);                                 // 0C98  sub DI,CX
            cf = false; zf = bp == 0;                      // 0C9A  or BP,BP
            if (!cf && !zf) goto L_0C52;                 // 0C9C  ja 0C52
            goto L_0CB8;                             // 0C9E  jmp 0CB8

            // neg skip @0CA1: high nibble zero — backward fill loop
        L_0CA1:
            ax = SetAl(ax, Ah(ax));                                 // 0CA1  mov AL,AH
            a2 = Add8(Al(ax), Dh(dx));
            ax = SetAl(ax, a2);                                 // 0CA3  add AL,DH
            // self-loop @0CA5: fill CX pixels, DI advances backward
        L_0CA5:
            di = Dec16(di);                                       // 0CA5  dec DI
            zf = di == 0;
            Stosb(esStore, g, ref di, a2);                // 0CA6  stos ES:[DI],AL
            cx = (cx - 1) & 0xFFFF;                        // 0CA7  loop 0CA5 (no flags)
            if (cx != 0) goto L_0CA5;
            cf = false; zf = bp == 0;                      // 0CA9  or BP,BP
            if (!cf && !zf) goto L_0C52;                 // 0CAB  ja 0C52
            goto L_0CB8;                             // 0CAD  jmp 0CB8

            // neg skip @0CB0: AH was 0 — forward stos, backward DI
        L_0CB0:
            Stosb(esStore, g, ref di, Al(ax));                // 0CB0  stos ES:[DI],AL
            di = Dec16(di);                                       // 0CB1  dec DI
            cx = (cx - 1) & 0xFFFF;                        // 0CB2  loop 0CB0 (no flags)
            if (cx != 0) goto L_0CB0;
        L_0CB4:
            cf = false; zf = bp == 0;                      // 0CB4  or BP,BP
            if (!cf && !zf) goto L_0C52;                 // 0CB6  ja 0C52
            // falls into 0CB8
        L_0CB8:
            bx = Dec16(bx);                                       // 0CB8  dec BX
            zf = bx == 0;
            if (!zf) goto L_0C47;                            // 0CB9  jne 0C47 (row loop)
            // epilogue @0CBB
            g.DirectionFlag = false;                           // 0CBB  cld
            g.Byte0C4F = 0xC7;                                   // 0CBC  mov byte CS:[0C4F],0xC7
            return;                                       // 0CC2  ret far

            // --- negative token fill @0CC3 ---
        L_0CC3:
            cx = 0x0101;                                      // 0CC3  mov CX,0x0101
            ax = SetAh(ax, Xor8(Ah(ax), Ah(ax)));        // 0CC6  xor AH,AH
            cx = Sub16(cx, ax);                                 // 0CC8  sub CX,AX
            bp = Sub16(bp, cx);                                 // 0CCA  sub BP,CX
            ax = SetAl(ax, source[si & 0xFFFF]);            // 0CCC  mov AL,byte ptr DS:[SI]
            si = (si + 1) & 0xFFFF;                         // 0CCE  inc SI
            ax = Shl16(ax, 1);                             // 0CCF  shl AX,1
            zf = ax == 0;
            if (zf) goto L_0C96;                            // 0CD1  je 0C96
            ax = Shl16(ax, 1);                             // 0CD3  shl AX,1
            ax = Shl16(ax, 1);                             // 0CD5  shl AX,1
            ax = Shl16(ax, 1);                             // 0CD7  shl AX,1
            a2 = Shr8(Al(ax), 1);
            ax = SetAl(ax, a2);                                 // 0CD9  shr AL,1
            zf = a2 == 0;
            if (zf) goto L_0CA1;                            // 0CDB  je 0CA1
            a2 = Shr8(Al(ax), 1);
            ax = SetAl(ax, a2);                                 // 0CDD  shr AL,1
            a2 = Shr8(Al(ax), 1);
            ax = SetAl(ax, a2);                                 // 0CDF  shr AL,1
            a2 = Shr8(Al(ax), 1);
            ax = SetAl(ax, a2);                                 // 0CE1  shr AL,1
            a2 = Add8(Al(ax), Dh(dx));
            ax = SetAl(ax, a2);                                 // 0CE3  add AL,DH
            int oah = Ah(ax);
            zf = oah == 0;                                     // 0CE5  or AH,AH (flags only)
            if (zf) goto L_0CB0;                            // 0CE7  je 0CB0
            ax = SetAh(ax, Add8(Ah(ax), Dh(dx)));        // 0CE9  add AH,DH
            di = Dec16(di);                                       // 0CEB  dec DI
            // 0CEC  xchg AH,AL — swap the two halves of AX
            {
                int lo = ax & 0x00FF, hi = (ax >> 8) & 0x00FF;
                ax = (lo << 8) | hi;
            }
            RepStosw(esStore, g, ref di, ax, ref cx);       // 0CEE  rep stosw ES:[DI],AX
            di = Inc16(di);                                       // 0CF0  inc DI
            goto L_0CB4;                             // 0CF1  jmp 0CB4 (funnel)
        }
    }

    // ------------------------------------------------------------------
    // Extra half-register setter + the [0193] HIGH-byte alias of Word0192
    // (CS:[0192] is a word; [0193] is its high byte, written by 0CF7's
    // prologue and read by its pixel loop as the per-pixel addend AH).
    // ------------------------------------------------------------------
    static int SetDl(int dx, int v) => (dx & 0xFF00) | (v & 0xFF);
    static void Wr0193(CsGlobals g, int v) => g.Word0192 = (ushort)((g.Word0192 & 0x00FF) | ((v & 0xFF) << 8));
    static int Rd0193(CsGlobals g) => (g.Word0192 >> 8) & 0xFF;

    // ------------------------------------------------------------------
    // DiDance (0D99 neg path, two identical copies @0DF8 and @0E1D).
    // Spec sequence: AH=BL; dec AH; CH=AH; CL=0; AL=CL; shr CX,1 x2;
    // DI+=AX; DI+=CX. Net observable effect: DI += (BL-1)*320. The AX
    // (AH=BL-1) and CX (AH<<6) side effects are unobservable — every consumer
    // masks them (xor CH,CH @0BCC/0C5B, xor AH,AH @0C05/0CC6) before any read.
    // ------------------------------------------------------------------
    static int DiDance(int di, int bx) => Add16(di, (((bx & 0xFF) - 1) & 0xFF) * 320);

    // ====================================================================
    // 1CFC:0CF7 — 4bpp nibble unpacker. Single entry. The prologue converts
    // the caller's AX (pixels/row) and DI into scale slots
    // [0CF3]/[0D4F]/[0D7F]/[0D92]/[0193], then runs a static row loop
    // (loop 0D4E) over the incoming CX&0xFF rows.
    //
    // Push/pop bookkeeping (all net no-ops, modelled with saved locals):
    //   * push SI @0D51 / pop SI @0D7D — SI is restored every row, so the
    //     row-head `add SI,AX` only ever feeds BX (mov BX,SI @0D5A).
    //   * push DI @0D56 / pop DI @0D7C — the epilogue restores the row-head
    //     DI before the patchable add, which is what spaces consecutive rows
    //     0x140 apart; the pixel loop's own DI advance is rolled back.
    //   * push CX @0D57 / pop CX @0D7B — the row counter survives the pixel
    //     loop's CX=[0CF3] overwrite.
    // ====================================================================
    public static void Rle0CF7(EsStore esStore, CsGlobals g, MemSource source,
        int si, int ax, int di, int bx, int cx, int dx, int bp)
    {
        bool cf = false, zf = false;

        // --- prologue @0CF7 ---
        Wr0193(g, Ch(cx));                           // 0CF7  mov byte CS:[0193],CH
        // 0CFC xor CH,CH clears CH ONLY — the row-loop `loop 0D4E` counts
        // (CX>>8)&0xFF iterations, not CX&0xFF. Masking the whole register to
        // CX&0xFF here silently converted a 0xFD33 row count into 0x33.
        int rowCount = (cx >> 8) & 0xFF;
        cx &= 0x00FF;                                       // 0CFC  xor CH,CH
        ax &= 0x03FF;                                      // 0CFE  and AX,0x03FF (pixels/row)
        g.Word0CF3 = (ushort)ax;                    // 0D01  mov word CS:[0CF3],AX
        ax = di;                                                 // 0D05  mov AX,DI
        di &= 0x01FF;                                       // 0D07  and DI,0x01FF
        di = Add16(di, 3);                                     // 0D0B  add DI,3
        di = Shr16(di, 2);                                      // 0D0E  shr DI,2
        di = Shl16(di, 1);                                      // 0D11  shl DI,1
        g.Word0D4F = (ushort)di;                    // 0D13  mov word CS:[0D4F],DI
        g.Byte0D7F = 0xC7;                                  // 0D18  mov byte CS:[0D7F],0xC7
        zf = (ax & 0x2000) == 0;                    // 0D1E  test AX,0x2000 (flags only)
        if (!zf)                                                 // 0D21  je 0D2C
        {
            g.Byte0D7F = 0xEF;                             // 0D23  mov byte CS:[0D7F],0xEF
            bx = Add16(bx, cx);                              // 0D29  add BX,CX
            bx = Dec16(bx);                                     // 0D2B  dec BX
        }
        g.Byte0D92 = 0x47;                                  // 0D2C  mov byte CS:[0D92],0x47 (inc DI)
        zf = (ax & 0x4000) == 0;                    // 0D32  test AX,0x4000 (flags only)
        if (!zf)                                                 // 0D35  je 0D44
        {
            g.Byte0D92 = 0x4F;                             // 0D37  mov byte CS:[0D92],0x4F (dec DI)
            dx = Add16(dx, g.Word0CF3); // 0D3D  add DX,word CS:[0CF3]
            dx = Dec16(dx);                                     // 0D42  dec DX
            g.DirectionFlag = true;                        // 0D43  std
        }
        di = Blitter.ScreenOffsetFromCoords(bx, dx, g.Word0198); // 0D44  call 0B99 -> DI
        bx = 0;                                                        // 0D47  xor BX,BX
        g.Word0CF5 = (ushort)bx;                    // 0D49  mov word CS:[0CF5],BX

        // --- row head @0D4E (static row loop: loop 0D4E @0D8E) ---
        DuneRepro.Engine.Runtime.SceneSystem.Dbg($"0CF7 enter si={si:X4} ax={ax:X4} di={di:X4} bx={bx:X4} cx={cx:X4} dx={dx:X4} bp={bp:X4}");
    L_0D4E:
        _r0cf7Rows++;
        ax = g.Word0D4F;                            // 0D4E  mov AX,imm16 — imm field IS slot [0D4F]
        int siSaved = si;                                      // 0D51  push SI (pop @0D7D restores)
        // 0D52 F6E7 mul BH (8-bit): AX = AL*BH; CF=OF=(product>0xFF) — the
        // flags are dead here: the pixel loop's first shr AL,1 @0D68 overwrites
        // CF before the jae @0D6B reads it.
        {
            uint p = (uint)Al(ax) * (uint)Bl(bx);
            ax = (int)(p & 0xFFFF);
        }
        si = Add16(si, ax);                               // 0D54  add SI,AX
        int diSaved = di;                                      // 0D56  push DI (pop @0D7C restores)
        int cxSaved = cx;                                      // 0D57  push CX (pop @0D7B restores)
        dx = 0;                                                        // 0D58  xor DX,DX
        bx = si;                                                        // 0D5A  mov BX,SI
        cx = g.Word0CF3;                            // 0D5C  mov CX,word CS:[0CF3]
        ax = SetAh(ax, Rd0193(g));        // 0D61  mov AH,byte CS:[0193]

        // --- pixel loop @0D66 (stos honours the live DF flag) ---
    L_0D66:
        _r0cf7Pixels++;
        ax = SetAl(ax, Dh(dx));                            // 0D66  mov AL,DH
        {
            int pre = Al(ax);
            ax = SetAl(ax, Shr8(pre, 1));              // 0D68  shr AL,1
            cf = (pre & 1) != 0;                                 //      CF = bit0 of DH
        }
        ax = SetAl(ax, Xlat(source, bx, Al(ax)));      // 0D6A  xlat (AL = DS:[BX+AL]; no flags)
        if (!cf) goto L_0D70;                          // 0D6B  jae 0D70 (CF=0: skip shr AL,4)
        ax = SetAl(ax, Shr8(Al(ax), 4));              // 0D6D  shr AL,4
    L_0D70:
        {
            int v = And8(Al(ax), 0x0F);
            ax = SetAl(ax, v);                                     // 0D70  and AL,0x0F
            zf = v == 0;
        }
        if (zf) goto L_0D92;                             // 0D72  je 0D92 (zero nibble path)
        {
            int v = Add8(Al(ax), Ah(ax));         // 0D74  add AL,AH
            ax = SetAl(ax, v);
            Stosb(esStore, g, ref di, v);              // 0D76  stos ES:[DI],AL
        }
        dx = Add16(dx, bp);                                    // 0D77  add DX,BP
        cx = (cx - 1) & 0xFFFF;                            // 0D79  loop 0D66 (no flags)
        if (cx != 0) goto L_0D66;

        // --- epilogue @0D7B ---
    L_0D7B:
        cx = cxSaved;                                                  // 0D7B  pop CX
        di = diSaved;                                                  // 0D7C  pop DI
        si = siSaved;                                                  // 0D7D  pop SI
        di = PatchableAddSubDi(g.Byte0D7F, g.Word0D80, di); // 0D7E  add/sub DI,imm16 (modrm @[0D7F], imm @[0D80])
        bx = g.Word0CF5;                            // 0D82  mov BX,word CS:[0CF5]
        bx = Add16(bx, bp);                                    // 0D87  add BX,BP
        g.Word0CF5 = (ushort)bx;                    // 0D89  mov word CS:[0CF5],BX
        cx = (cx - 1) & 0xFFFF;                            // 0D8E  loop 0D4E (static row loop)
        if (cx != 0) goto L_0D4E;
        DuneRepro.Engine.Runtime.SceneSystem.Dbg($"0CF7 exit rows={_r0cf7Rows} pixels={_r0cf7Pixels}");
        g.DirectionFlag = false;                        // 0D90  cld
        return;                                                       // 0D91  ret far

        // --- zero-nibble path @0D92: patchable byte [0D92] = 47 (inc DI) or 4F (dec DI) ---
    L_0D92:
        {
            byte patch = g.Byte0D92;
            if (patch == 0x47) di = Inc16(di);        // 0D92  inc DI
            else if (patch == 0x4F) di = Dec16(di);   // 0D92  dec DI
            else throw new NotSupportedException($"1CFC:0CF7 zero path @0D92: unexpected patch byte {patch:X2}");
        }
        dx = Add16(dx, bp);                                    // 0D93  add DX,BP
        cx = (cx - 1) & 0xFFFF;                            // 0D95  loop 0D66 (no flags)
        if (cx != 0) goto L_0D66;
        goto L_0D7B;                                            // 0D97  jmp 0D7B (epilogue)
    }

    // ====================================================================
    // 1CFC:0D99 — RLE dispatcher. DI<0 selects the negative path (0C47/0BBC
    // family with backwards row advance); DI>=0 selects the positive path
    // (12BC family, or 0CF7 when DI bits 13-14 are set).
    // ====================================================================
    public static void Dispatch0D99(EsStore esStore, CsGlobals g, MemSource source,
        int si, int di, int bx, int cx, int dx)
    {
        bool sf = (di & 0x8000) != 0;              // 0D99  or DI,DI (logic clears CF too)
        if (sf) goto L_0DC3;                        // 0D9B  js 0DC3 (negative DI)

        // --- positive path ---
        int ax = di;                                       // 0D9D  mov AX,DI
        int bp = 0x0100;                                // 0D9F  mov BP,0x0100
        bool zf = (ax & 0x6000) == 0;       // 0DA2  test AX,0x6000 (flags only)
        if (zf) goto L_0DAA;                            // 0DA5  je 0DAA
        Rle0CF7(esStore, g, source, si, ax, di, bx, cx, dx, bp); // 0DA7  jmp near 0CF7
        return;                                                       // (0CF7 ret far -> 0D99's caller)

    L_0DAA:
        ax &= 0x01FF;                                      // 0DAA  and AX,0x01FF
        ax = Add16(ax, 3);                                    // 0DAD  add AX,3
        ax = Shr16(ax, 2);                                   // 0DB0  shr AX,2
        g.Word12BD = (ushort)ax;                    // 0DB3  mov word CS:[12BD],AX
        di = Blitter.ScreenOffsetFromCoords(bx, dx, g.Word0198); // 0DB7  call 0B99 -> DI
        dx = SetDh(dx, Ch(cx));                             // 0DBA  mov DH,CH
        cx &= 0x00FF;                                          // 0DBC  xor CH,CH
        dx = SetDl(dx, 0x0F);                                   // 0DBE  mov DL,0x0F
        Rle12BC(esStore, g, source, si, di, cx, dx);   // 0DC0  jmp near 12BC
        return;

        // --- negative path @0DC3 ---
    L_0DC3:
        ax = di;                                                  // 0DC3  mov AX,DI
        ax &= 0x1FFF;                                      // 0DC5  and AX,0x1FFF
        g.Word0CF3 = (ushort)ax;                    // 0DC8  mov word CS:[0CF3],AX
        ax = Add16(ax, 3);                                    // 0DCC  add AX,3
        ax = Shr16(ax, 2);                                   // 0DCF  shr AX,2
        ax = Shl16(ax, 1);                                    // 0DD2  shl AX,1
        bp = ax;                                                 // 0DD4  mov BP,AX
        ax = di;                                                 // 0DD6  mov AX,DI (reload original DI)
        di = Blitter.ScreenOffsetFromCoords(bx, dx, g.Word0198); // 0DD8  call 0B99 -> DI (AX preserved)
        dx = SetDh(dx, Ch(cx));                             // 0DDB  mov DH,CH
        cx &= 0x00FF;                                          // 0DDD  xor CH,CH
        dx = SetDl(dx, 0x0F);                                   // 0DDF  mov DL,0x0F
        bx = cx;                                                 // 0DE1  mov BX,CX (row count)
        zf = (ax & 0x4000) == 0;       // 0DE3  test AX,0x4000 (flags only)
        if (!zf) goto L_0E0D;                       // 0DE6  jne 0E0D (bit14 set -> 0C47 family)

        g.Word0BBD = (ushort)bp;                     // 0DE8  mov word CS:[0BBD],BP
        zf = (ax & 0x2000) == 0;       // 0DED  test AX,0x2000 (flags only)
        if (zf) goto L_0E0A;                            // 0DF0  je 0E0A
        g.Byte0BC4 = 0xEF;                            // 0DF2  mov byte CS:[0BC4],0xEF (patch -> sub DI)
        di = DiDance(di, bx);                             // 0DF8-0E08  DI += (BL-1)*320
    L_0E0A:
        Rle0BBC(esStore, g, source, si, di, bx, cx, dx, bp, 0x0BC7); // 0E0A  jmp near 0BC7
        return;

    L_0E0D:
        g.Word0C48 = (ushort)bp;                     // 0E0D  mov word CS:[0C48],BP
        zf = (ax & 0x2000) == 0;       // 0E12  test AX,0x2000 (flags only)
        if (zf) goto L_0E2F;                            // 0E15  je 0E2F
        g.Byte0C4F = 0xEF;                            // 0E17  mov byte CS:[0C4F],0xEF (patch -> sub DI)
        di = DiDance(di, bx);                             // 0E1D-0E2D  DI += (BL-1)*320
    L_0E2F:
        di = Add16(di, g.Word0CF3); // 0E2F  add DI,word CS:[0CF3]
        di = Dec16(di);                                      // 0E34  dec DI
        g.DirectionFlag = true;                        // 0E35  std
        Rle0C47(esStore, g, source, si, di, bx, cx, dx, bp, 0x0C52); // 0E36  jmp near 0C52
        return;
    }

    // ====================================================================
    // 1CFC:0E3F — clipped RLE decoder W1 (positive/negative token streams).
    // Row loop re-enters the prologue via `jne near 0E3F` @0EE7.
    //
    // pushf/popf: the prologue @0E46 pushes once per row; every row consumes
    // that push at exactly one popf site (0E6E pos-exhausted, 0E89 neg-
    // exhausted). Head @0E9E never pushes. Flag depth stays <= 1, so one
    // savedCf local suffices; the only flag read after a popf is CF (the jae
    // right after each popf).
    // ====================================================================
    public static void Rle0E3F(EsStore esStore, CsGlobals g, MemSource source,
        int si, int di, int bx, int cx, int dx)
    {
        bool cf = false, zf = false, sf = false;
        bool savedCf = false;
        int ax = 0, bp = 0;
        for (;;)
        {
            // --- prologue @0E3F (re-entered per row) ---
            bp = g.Word0E3B;                              // 0E3F mov BP,word CS:[0E3B]
            {
                int pre = bp;
                bp = Shr16(pre, 1);                        // 0E44 shr BP,1
                savedCf = (pre & 1) != 0;                  // CF = bit0 of old BP
            }
            // 0E46 pushf (savedCf = the only flag read after a popf)
            if (cx == 0) goto L_0E51;                      // 0E47 jcxz 0E51
            sf = (Dl(dx) & 0x80) != 0;                // 0E49 or DL,DL
            if (sf) goto L_0E7A;                          // 0E4B js 0E7A (negative)
            goto L_0E5D;                                    // 0E4D jmp 0E5D

            // positive token loop: merge head @0E4F
        L_0E4F:
            si = Add16(si, cx);                             // 0E4F add SI,CX
        L_0E51:
            ax = SetAl(ax, Lodsb(g, source, ref si));    // 0E51 lods AL
            ax = SetAh(ax, 0);                                    // 0E52 xor AH,AH  -> CX=AX=token
            dx = SetDl(dx, Al(ax));                        // 0E54 mov DL,AL (persists into next row's prologue)
            sf = (Al(ax) & 0x80) != 0;                // 0E56 or AL,AL
            if (sf) goto L_0E74;                        // 0E58 js 0E74 (negative token)
            cx = ax;                                                  // 0E5A mov CX,AX
            cx = Inc16(cx);                                        // 0E5C inc CX
        L_0E5D:
            {
                int preBp = bp;
                bp = Sub16(bp, cx);                            // 0E5D sub BP,CX
                cf = preBp < cx;                                    // unsigned borrow
            }
            if (!cf) goto L_0E4F;                             // 0E5F jae 0E4F (consume token)

            // positive exhausted @0E61
            cx = Add16(cx, bp);                             // 0E61 add CX,BP
            si = Add16(si, cx);                             // 0E63 add SI,CX
            cx = bp;                                                     // 0E65 mov CX,BP
            cx = Sub16(0, cx);                                   // 0E67 neg CX (flags unread)
            bp = g.Word0E3D;                              // 0E69 mov BP,word CS:[0E3D]
            cf = savedCf;                                            // 0E6E popf
            if (!cf) goto L_0E9E;                              // 0E6F jae 0E9E
            ax = SetAl(ax, Lodsb(g, source, ref si));       // 0E71 lods AL
            goto L_0E8F;                                              // 0E72 jmp 0E8F

            // negative token loop @0E74
        L_0E74:
            cx = 0x0101;                                             // 0E74 mov CX,0x0101
            cx = Sub16(cx, ax);                                   // 0E77 sub CX,AX
            si = (si + 1) & 0xFFFF;                            // 0E79 inc SI
        L_0E7A:
            {
                int preBp = bp;
                bp = Sub16(bp, cx);                            // 0E7A sub BP,CX
                cf = preBp < cx;
            }
            if (!cf) goto L_0E51;                             // 0E7C jae 0E51 (merge to lods)

            // negative exhausted @0E7E
            ax = SetAh(ax, 0);                                    // 0E7E xor AH,AH
            cx = bp;                                                     // 0E80 mov CX,BP
            cx = Sub16(0, cx);                                   // 0E82 neg CX (flags unread)
            bp = g.Word0E3D;                              // 0E84 mov BP,word CS:[0E3D]
            cf = savedCf;                                            // 0E89 popf
            if (!cf) goto L_0E9E;                              // 0E8A jae 0E9E
            ax = SetAl(ax, source[(si - 1) & 0xFFFF]);  // 0E8C mov AL,byte DS:[SI-1] (SI NOT advanced)

            // nibble emit @0E8F
        L_0E8F:
            ax = SetAl(ax, Shr8(Al(ax), 4));              // 0E8F shr AL,4
            zf = Al(ax) == 0;                                    // (shr sets ZF)
            if (zf) goto L_0E99;                              // 0E92 je 0E99
            {
                int v = Add8(Al(ax), Dh(dx));           // 0E94 add AL,DH
                ax = SetAl(ax, v);
                FbDirectWrites++;
                esStore.Store(di & 0xFFFF, v);    // 0E96 mov byte ES:[DI],AL
            }
        L_0E99:
            di = Inc16(di);                                      // 0E99 inc DI
            cx = Dec16(cx);                                                  // 0E9A dec CX
            bp = Dec16(bp);                                                  // 0E9B dec BP
            zf = bp == 0;
            if (zf) goto L_0ED9;                                // 0E9C je 0ED9 (row end when BP==0)

            // head @0E9E (NO pushf — unlike the prologue)
        L_0E9E:
            bp = Shr16(bp, 1);                                    // 0E9E shr BP,1
            if (cx == 0) goto L_0EA9;                    // 0EA0 jcxz 0EA9
            sf = (Dl(dx) & 0x80) != 0;                // 0EA2 or DL,DL
            if (!sf) goto L_0EB5;                            // 0EA4 jns 0EB5
            goto L_0EFC;                                              // 0EA6 jmp 0EFC (negative inner)

            // token loop (head path) @0EA9
        L_0EA9:
            ax = SetAl(ax, Lodsb(g, source, ref si));    // 0EA9 lods AL
            ax = SetAh(ax, 0);                                    // 0EAA xor AH,AH
            dx = SetDl(dx, Al(ax));                        // 0EAC mov DL,AL
            sf = (Al(ax) & 0x80) != 0;                // 0EAE or AL,AL
            if (sf) goto L_0EF6;                        // 0EB0 js 0EF6 (negative token)
            cx = ax;                                                  // 0EB2 mov CX,AX
            cx = Inc16(cx);                                        // 0EB4 inc CX
        L_0EB5:
            {
                int preBp = bp;
                bp = Sub16(bp, cx);                            // 0EB5 sub BP,CX
                cf = preBp < cx;
            }
            if (!cf) goto L_0EBD;                            // 0EB7 jae 0EBD (inner pixel loop)
            cx = Add16(cx, bp);                             // 0EB9 add CX,BP
            zf = cx == 0;
            if (zf) goto L_0ED5;                            // 0EBB je 0ED5

            // inner pixel loop @0EBD
        L_0EBD:
            ax = SetAl(ax, Lodsb(g, source, ref si));    // 0EBD lods AL
            ax = SetAh(ax, Al(ax));                            // 0EBE mov AH,AL
            {
                int v = And8(Al(ax), 0x0F);
                ax = SetAl(ax, v);                                     // 0EC0 and AL,0x0F
                zf = v == 0;
            }
            if (zf) goto L_0EEC;                            // 0EC2 je 0EEC (zero nibble)
            {
                int v = Add8(Al(ax), Dh(dx));           // 0EC4 add AL,DH
                ax = SetAl(ax, v);
                Stosb(esStore, g, ref di, v);              // 0EC6 stos ES:[DI],AL
            }
            ax = SetAh(ax, Shr8(Ah(ax), 1));              // 0EC7 shr AH,1
        L_0EC9:
            ax = SetAh(ax, Shr8(Ah(ax), 3));              // 0EC9 shr AH,3
            zf = Ah(ax) == 0;                                    // (shr sets ZF)
            if (zf) goto L_0EF1;                            // 0ECC je 0EF1
            ax = SetAl(ax, Ah(ax));                            // 0ECE mov AL,AH
            {
                int v = Add8(Al(ax), Dh(dx));           // 0ED0 add AL,DH
                ax = SetAl(ax, v);
                Stosb(esStore, g, ref di, v);              // 0ED2 stos ES:[DI],AL
            }
            cx = (cx - 1) & 0xFFFF;                            // 0ED3 loop 0EBD
            if (cx != 0) goto L_0EBD;

            // funnel @0ED5
        L_0ED5:
            sf = (bp & 0x8000) != 0;              // 0ED5 or BP,BP
            if (!sf) goto L_0EA9;                            // 0ED7 jns 0EA9 (BP >= 0: next token)
            // row end @0ED9
        L_0ED9:
            cx = bp;                                                  // 0ED9 mov CX,BP
            cx = Sub16(0, cx);                                   // 0EDB neg CX (flags unread)
            di = Sub16(di, g.Word0E3D); // 0EDD sub DI,word CS:[0E3D]
            di = Add16(di, 0x0140);                    // 0EE2 add DI,0x0140
            bx = Dec16(bx);                                          // 0EE6 dec BX
            if (bx != 0) continue;                     // 0EE7 jne near 0E3F (row loop -> prologue)
            return;                                                // 0EEB ret far

            // skip @0EEC: re-enters the shr AH,1 chain mid-body
        L_0EEC:
            di = Inc16(di);                                      // 0EEC inc DI
            ax = SetAh(ax, Shr8(Ah(ax), 1));        // 0EED shr AH,1
            zf = Ah(ax) == 0;
            if (!zf) goto L_0EC9;                            // 0EEF jne 0EC9 (2nd shr of the pair)
            // falls into 0EF1
        L_0EF1:
            di = Inc16(di);                                      // 0EF1 inc DI
            cx = (cx - 1) & 0xFFFF;                            // 0EF2 loop 0EBD
            if (cx != 0) goto L_0EBD;
            goto L_0ED5;                                            // 0EF4 jmp 0ED5

            // negative fill @0EF6
        L_0EF6:
            cx = 0x0101;                                             // 0EF6 mov CX,0x0101
            cx = Sub16(cx, ax);                                   // 0EF9 sub CX,AX
            si = (si + 1) & 0xFFFF;                            // 0EFB inc SI
        L_0EFC:
            {
                int preBp = bp;
                bp = Sub16(bp, cx);                            // 0EFC sub BP,CX
                cf = preBp < cx;
            }
            if (!cf) goto L_0F04;                             // 0EFE jae 0F04
            cx = Add16(cx, bp);                             // 0F00 add CX,BP
            zf = cx == 0;
            if (zf) goto L_0F1F;                                // 0F02 je 0F1F
        L_0F04:
            ax = SetAl(ax, source[(si - 1) & 0xFFFF]);  // 0F04 mov AL,byte DS:[SI-1] (SI NOT advanced)
            ax = Shl16(ax, 1);                                              // 0F07 shl AX,1
            zf = ax == 0;
            if (zf) goto L_0F25;                            // 0F09 je 0F25
            ax = Shl16(ax, 3);                                    // 0F0B shl AX,3
            ax = SetAl(ax, Shr8(Al(ax), 1));        // 0F0E shr AL,1
            zf = Al(ax) == 0;
            if (zf) goto L_0F2B;                            // 0F10 je 0F2B
            ax = SetAl(ax, Shr8(Al(ax), 3));        // 0F12 shr AL,3
            {
                int v = Add8(Al(ax), Dh(dx));           // 0F15 add AL,DH
                ax = SetAl(ax, v);
            }
            zf = Ah(ax) == 0;                                    // 0F17 or AH,AH — AH is always 0 here
            if (zf) goto L_0F35;                            // 0F19 je 0F35
            ax = SetAh(ax, Add8(Ah(ax), Dh(dx)));  // 0F1B add AH,DH (dead: AH==0 always -> zf)
            RepStosw(esStore, g, ref di, ax, ref cx);  // 0F1D rep stosw
            // funnel @0F1F
        L_0F1F:
            sf = (bp & 0x8000) != 0;              // 0F1F or BP,BP
            if (sf) goto L_0ED9;                            // 0F21 js 0ED9 (row end)
            goto L_0EA9;                                              // 0F23 jmp 0EA9

            // neg skip @0F25
        L_0F25:
            cx = Shl16(cx, 1);                                     // 0F25 shl CX,1
            di = Add16(di, cx);                             // 0F27 add DI,CX
            goto L_0F1F;                                              // 0F29 jmp 0F1F
            // neg skip @0F2B: backward fill loop
        L_0F2B:
            ax = SetAl(ax, Ah(ax));                            // 0F2B mov AL,AH
            {
                int v = Add8(Al(ax), Dh(dx));           // 0F2D add AL,DH
                ax = SetAl(ax, v);
            }
        L_0F2F:
            di = Inc16(di);                                      // 0F2F inc DI
            Stosb(esStore, g, ref di, Al(ax));              // 0F30 stos ES:[DI],AL
            cx = (cx - 1) & 0xFFFF;                            // 0F31 loop 0F2F
            if (cx != 0) goto L_0F2F;
            goto L_0F1F;                                              // 0F33 jmp 0F1F
            // neg skip @0F35
        L_0F35:
            Stosb(esStore, g, ref di, Al(ax));              // 0F35 stos ES:[DI],AL
            di = Inc16(di);                                      // 0F36 inc DI
            cx = (cx - 1) & 0xFFFF;                            // 0F37 loop 0F35
            if (cx != 0) goto L_0F35;
            goto L_0F1F;                                              // 0F39 jmp 0F1F
        }
    }

    // ====================================================================
    // 1CFC:0F3B — clipped RLE decoder W2 sibling of 0E3F. Same token shape
    // but several branch polarities differ (all verified against the live
    // disassembly, all REAL):
    //   * prologue: or BP,BP; jne 0F4C — when [0E3B]==0 it takes BP=[0E3D]
    //     and jumps to head @0FAE, skipping the prologue pushf;
    //   * emit @0FA4: jne 0FAE (continue to head) — INVERTED vs 0E3F's
    //     0E9C je (row end);
    //   * emit @105C: and AL,0x0F — vs 0E8F's shr AL,4;
    //   * row end @10A0 does NOT set CX=-BP (0E3F's 0ED9 does).
    // pushf/popf: head @0FAE pushes; prologue @0F4E pushes; the four popf
    // sites (0F76/0F91/0FF5/1056) each consume exactly one push. Flag depth
    // stays <= 1 — one savedCf local.
    // ====================================================================
    public static void Rle0F3B(EsStore esStore, CsGlobals g, MemSource source,
        int si, int di, int bx, int cx, int dx)
    {
        bool cf = false, zf = false, sf = false;
        bool savedCf = false;
        int ax = 0, bp = 0;
        for (;;)
        {
            // --- prologue @0F3B (re-entered per row via jne near 0F3B @10AA) ---
            bp = g.Word0E3B;                              // 0F3B mov BP,word CS:[0E3B]
            zf = bp == 0;                                    // 0F40 or BP,BP
            if (!zf) goto L_0F4C;                            // 0F42 jne 0F4C
            bp = g.Word0E3D;                              // 0F44 mov BP,word CS:[0E3D]
            goto L_0FAE;                                            // 0F49 jmp 0FAE (head, no prologue pushf)
            // 0F4B 90 nop
        L_0F4C:
            {
                int pre = bp;
                bp = Shr16(pre, 1);                        // 0F4C shr BP,1
                savedCf = (pre & 1) != 0;
            }
            // 0F4E pushf
            if (cx == 0) goto L_0F59;                      // 0F4F jcxz 0F59
            sf = (Dl(dx) & 0x80) != 0;                // 0F51 or DL,DL
            if (sf) goto L_0F82;                          // 0F53 js 0F82 (negative)
            goto L_0F65;                                    // 0F55 jmp 0F65

            // positive token loop: merge head @0F57
        L_0F57:
            si = Add16(si, cx);                             // 0F57 add SI,CX
        L_0F59:
            ax = SetAl(ax, Lodsb(g, source, ref si));    // 0F59 lods AL
            ax = SetAh(ax, 0);                                    // 0F5A xor AH,AH -> CX=AX=token
            dx = SetDl(dx, Al(ax));                        // 0F5C mov DL,AL (persists into next row's prologue)
            sf = (Al(ax) & 0x80) != 0;                // 0F5E or AL,AL
            if (sf) goto L_0F7C;                        // 0F60 js 0F7C (negative token)
            cx = ax;                                                  // 0F62 mov CX,AX
            cx = Inc16(cx);                                        // 0F64 inc CX
        L_0F65:
            {
                int preBp = bp;
                bp = Sub16(bp, cx);                            // 0F65 sub BP,CX
                cf = preBp < cx;
            }
            if (!cf) goto L_0F57;                             // 0F67 jae 0F57 (consume token)

            // positive exhausted @0F69
            cx = Add16(cx, bp);                             // 0F69 add CX,BP
            si = Add16(si, cx);                             // 0F6B add SI,CX
            cx = bp;                                                     // 0F6D mov CX,BP
            cx = Sub16(0, cx);                                   // 0F6F neg CX (flags unread)
            bp = g.Word0E3D;                              // 0F71 mov BP,word CS:[0E3D]
            cf = savedCf;                                            // 0F76 popf
            if (!cf) goto L_0FAE;                              // 0F77 jae 0FAE
            ax = SetAl(ax, Lodsb(g, source, ref si));       // 0F79 lods AL
            goto L_0F97;                                              // 0F7A jmp 0F97

            // negative token loop @0F7C
        L_0F7C:
            cx = 0x0101;                                             // 0F7C mov CX,0x0101
            cx = Sub16(cx, ax);                                   // 0F7F sub CX,AX
            si = (si + 1) & 0xFFFF;                            // 0F81 inc SI
        L_0F82:
            {
                int preBp = bp;
                bp = Sub16(bp, cx);                            // 0F82 sub BP,CX
                cf = preBp < cx;
            }
            if (!cf) goto L_0F59;                             // 0F84 jae 0F59 (merge to lods)

            // negative exhausted @0F86
            ax = SetAh(ax, 0);                                    // 0F86 xor AH,AH
            cx = bp;                                                     // 0F88 mov CX,BP
            cx = Sub16(0, cx);                                   // 0F8A neg CX (flags unread)
            bp = g.Word0E3D;                              // 0F8C mov BP,word CS:[0E3D]
            cf = savedCf;                                            // 0F91 popf
            if (!cf) goto L_0FAE;                              // 0F92 jae 0FAE
            ax = SetAl(ax, source[(si - 1) & 0xFFFF]);  // 0F94 mov AL,byte DS:[SI-1] (SI NOT advanced)

            // nibble emit @0F97
        L_0F97:
            ax = SetAl(ax, Shr8(Al(ax), 4));              // 0F97 shr AL,4
            zf = Al(ax) == 0;
            if (zf) goto L_0FA1;                            // 0F9A je 0FA1
            {
                int v = Add8(Al(ax), Dh(dx));           // 0F9C add AL,DH
                ax = SetAl(ax, v);
                FbDirectWrites++;
                esStore.Store(di & 0xFFFF, v);    // 0F9E mov byte ES:[DI],AL
            }
        L_0FA1:
            di = Inc16(di);                                      // 0FA1 inc DI
            cx = Dec16(cx);                                                  // 0FA2 dec CX
            bp = Dec16(bp);                                                  // 0FA3 dec BP
            if (bp != 0) goto L_0FAE;                    // 0FA4 jne 0FAE (INVERTED vs 0E3F 0E9C je — REAL)
            bp = g.Word0E39;                              // 0FA6 mov BP,word CS:[0E39]
            goto L_106A;                                           // 0FAB jmp near 106A

            // head @0FAE (HAS pushf — unlike 0E9E/106A heads)
        L_0FAE:
            {
                int pre = bp;
                bp = Shr16(pre, 1);                        // 0FAE shr BP,1
                savedCf = (pre & 1) != 0;
            }
            // 0FB0 pushf
            if (cx == 0) goto L_0FBA;                      // 0FB1 jcxz 0FBA
            sf = (Dl(dx) & 0x80) != 0;                // 0FB3 or DL,DL
            if (!sf) goto L_0FC6;                            // 0FB5 jns 0FC6
            goto L_100C;                                           // 0FB7 jmp 100C (negative inner)
            // 0FB9 90 nop
            // token loop (head path) @0FBA
        L_0FBA:
            ax = SetAl(ax, Lodsb(g, source, ref si));    // 0FBA lods AL
            ax = SetAh(ax, 0);                                    // 0FBB xor AH,AH
            dx = SetDl(dx, Al(ax));                        // 0FBD mov DL,AL
            sf = (Al(ax) & 0x80) != 0;                // 0FBF or AL,AL
            if (sf) goto L_1006;                        // 0FC1 js 1006 (negative token)
            cx = ax;                                                  // 0FC3 mov CX,AX
            cx = Inc16(cx);                                        // 0FC5 inc CX
        L_0FC6:
            {
                int preBp = bp;
                bp = Sub16(bp, cx);                            // 0FC6 sub BP,CX
                cf = preBp < cx;
            }
            if (!cf) goto L_0FCE;                            // 0FC8 jae 0FCE (inner pixel loop)
            cx = Add16(cx, bp);                             // 0FCA add CX,BP
            zf = cx == 0;
            if (zf) goto L_0FE6;                            // 0FCC je 0FE6

            // inner pixel loop @0FCE
        L_0FCE:
            ax = SetAl(ax, Lodsb(g, source, ref si));    // 0FCE lods AL
            ax = SetAh(ax, Al(ax));                            // 0FCF mov AH,AL
            {
                int v = And8(Al(ax), 0x0F);
                ax = SetAl(ax, v);                                     // 0FD1 and AL,0x0F
                zf = v == 0;
            }
            if (zf) goto L_0FFC;                            // 0FD3 je 0FFC (zero nibble)
            {
                int v = Add8(Al(ax), Dh(dx));           // 0FD5 add AL,DH
                ax = SetAl(ax, v);
                Stosb(esStore, g, ref di, v);              // 0FD7 stos ES:[DI],AL
            }
            ax = SetAh(ax, Shr8(Ah(ax), 1));              // 0FD8 shr AH,1
        L_0FDA:
            ax = SetAh(ax, Shr8(Ah(ax), 3));              // 0FDA shr AH,3
            zf = Ah(ax) == 0;
            if (zf) goto L_1001;                            // 0FDD je 1001
            ax = SetAl(ax, Ah(ax));                            // 0FDF mov AL,AH
            {
                int v = Add8(Al(ax), Dh(dx));           // 0FE1 add AL,DH
                ax = SetAl(ax, v);
                Stosb(esStore, g, ref di, v);              // 0FE3 stos ES:[DI],AL
            }
            cx = (cx - 1) & 0xFFFF;                            // 0FE4 loop 0FCE
            if (cx != 0) goto L_0FCE;

            // funnel @0FE6
        L_0FE6:
            sf = (bp & 0x8000) != 0;              // 0FE6 or BP,BP
            if (!sf) goto L_0FBA;                            // 0FE8 jns 0FBA (BP >= 0: next token)
            // row-end-ish @0FEA
            cx = bp;                                                  // 0FEA mov CX,BP
            cx = Sub16(0, cx);                                   // 0FEC neg CX (flags unread)
            bp = g.Word0E39;                              // 0FEE mov BP,word CS:[0E39]
            ax = SetAh(ax, 0);                                    // 0FF3 xor AH,AH
            cf = savedCf;                                            // 0FF5 popf
            if (!cf) goto L_106A;                              // 0FF6 jae 106A
            ax = SetAl(ax, Lodsb(g, source, ref si));       // 0FF8 lods AL
            goto L_105C;                                              // 0FF9 jmp 105C
            // 0FFB 90 nop
            // skip @0FFC
        L_0FFC:
            di = Inc16(di);                                      // 0FFC inc DI
            ax = SetAh(ax, Shr8(Ah(ax), 1));        // 0FFD shr AH,1
            zf = Ah(ax) == 0;
            if (!zf) goto L_0FDA;                            // 0FFF jne 0FDA (2nd shr of the pair)
            // falls into 1001
        L_1001:
            di = Inc16(di);                                      // 1001 inc DI
            cx = (cx - 1) & 0xFFFF;                            // 1002 loop 0FCE
            if (cx != 0) goto L_0FCE;
            goto L_0FE6;                                            // 1004 jmp 0FE6

            // negative fill @1006
        L_1006:
            cx = 0x0101;                                             // 1006 mov CX,0x0101
            cx = Sub16(cx, ax);                                   // 1009 sub CX,AX
            si = (si + 1) & 0xFFFF;                            // 100B inc SI
        L_100C:
            {
                int preBp = bp;
                bp = Sub16(bp, cx);                            // 100C sub BP,CX
                cf = preBp < cx;
            }
            if (!cf) goto L_1014;                             // 100E jae 1014
            cx = Add16(cx, bp);                             // 1010 add CX,BP
            zf = cx == 0;
            if (zf) goto L_1045;                                // 1012 je 1045
        L_1014:
            ax = SetAl(ax, source[(si - 1) & 0xFFFF]);  // 1014 mov AL,byte DS:[SI-1] (SI NOT advanced)
            ax = Shl16(ax, 1);                                              // 1017 shl AX,1
            zf = ax == 0;
            if (zf) goto L_1031;                            // 1019 je 1031
            ax = Shl16(ax, 3);                                    // 101B shl AX,3
            ax = SetAl(ax, Shr8(Al(ax), 1));        // 101E shr AL,1
            zf = Al(ax) == 0;
            if (zf) goto L_1037;                            // 1020 je 1037
            ax = SetAl(ax, Shr8(Al(ax), 3));        // 1022 shr AL,3
            {
                int v = Add8(Al(ax), Dh(dx));           // 1025 add AL,DH
                ax = SetAl(ax, v);
            }
            zf = Ah(ax) == 0;                                    // 1027 or AH,AH — AH is always 0 here
            if (zf) goto L_1041;                            // 1029 je 1041
            ax = SetAh(ax, Add8(Ah(ax), Dh(dx)));  // 102B add AH,DH (dead: AH==0 always -> zf)
            RepStosw(esStore, g, ref di, ax, ref cx);  // 102D rep stosw
            goto L_1045;                                            // 102F jmp 1045
            // neg skip @1031
        L_1031:
            cx = Shl16(cx, 1);                                     // 1031 shl CX,1
            di = Add16(di, cx);                             // 1033 add DI,CX
            goto L_1045;                                            // 1035 jmp 1045
            // neg skip @1037: backward fill loop
        L_1037:
            ax = SetAl(ax, Ah(ax));                            // 1037 mov AL,AH
            {
                int v = Add8(Al(ax), Dh(dx));           // 1039 add AL,DH
                ax = SetAl(ax, v);
            }
        L_103B:
            di = Inc16(di);                                      // 103B inc DI
            Stosb(esStore, g, ref di, Al(ax));              // 103C stos ES:[DI],AL
            cx = (cx - 1) & 0xFFFF;                            // 103D loop 103B
            if (cx != 0) goto L_103B;
            goto L_1045;                                            // 103F jmp 1045
            // neg skip @1041
        L_1041:
            Stosb(esStore, g, ref di, Al(ax));              // 1041 stos ES:[DI],AL
            di = Inc16(di);                                      // 1042 inc DI
            cx = (cx - 1) & 0xFFFF;                            // 1043 loop 1041
            if (cx != 0) goto L_1041;
            // falls into 1045
        L_1045:
            sf = (bp & 0x8000) != 0;              // 1045 or BP,BP
            if (!sf) goto L_0FBA;                            // 1047 jns near 0FBA
            // exhausted @104B
            ax = SetAh(ax, 0);                                    // 104B xor AH,AH
            cx = bp;                                                     // 104D mov CX,BP
            cx = Sub16(0, cx);                                   // 104F neg CX (flags unread)
            bp = g.Word0E39;                              // 1051 mov BP,word CS:[0E39]
            cf = savedCf;                                            // 1056 popf
            if (!cf) goto L_106A;                              // 1057 jae 106A
            ax = SetAl(ax, source[(si - 1) & 0xFFFF]);  // 1059 mov AL,byte DS:[SI-1] (SI NOT advanced)
            // nibble emit @105C
        L_105C:
            {
                int v = And8(Al(ax), 0x0F);
                ax = SetAl(ax, v);                                     // 105C and AL,0x0F (vs 0E8F shr AL,4)
                zf = v == 0;
            }
            if (zf) goto L_1065;                            // 105E je 1065
            {
                int v = Add8(Al(ax), Dh(dx));           // 1060 add AL,DH
                ax = SetAl(ax, v);
                FbDirectWrites++;
                esStore.Store(di & 0xFFFF, v);    // 1062 mov byte ES:[DI],AL
            }
        L_1065:
            di = Inc16(di);                                      // 1065 inc DI
            cx = Dec16(cx);                                                  // 1066 dec CX
            bp = Dec16(bp);                                                  // 1067 dec BP
            if (bp == 0) goto L_10A0;                    // 1068 je 10A0 (row end — normal polarity)

            // head @106A (NO pushf)
        L_106A:
            bp = Shr16(bp, 1);                                    // 106A shr BP,1
            if (cx == 0) goto L_1076;                    // 106C jcxz 1076
            sf = (Dl(dx) & 0x80) != 0;                // 106E or DL,DL
            if (sf) goto L_1096;                            // 1070 js 1096 (negative)
            goto L_1082;                                           // 1072 jmp 1082
            // token loop @1074
        L_1074:
            si = Add16(si, cx);                             // 1074 add SI,CX
        L_1076:
            ax = SetAl(ax, Lodsb(g, source, ref si));    // 1076 lods AL
            ax = SetAh(ax, 0);                                    // 1077 xor AH,AH
            dx = SetDl(dx, Al(ax));                        // 1079 mov DL,AL
            sf = (Al(ax) & 0x80) != 0;                // 107B or AL,AL
            if (sf) goto L_1090;                            // 107D js 1090 (negative token)
            cx = ax;                                                  // 107F mov CX,AX
            cx = Inc16(cx);                                        // 1081 inc CX
        L_1082:
            {
                int preBp = bp;
                bp = Sub16(bp, cx);                            // 1082 sub BP,CX
                cf = preBp < cx;
            }
            if (!cf) goto L_1074;                             // 1084 jae 1074 (consume token)
            cx = Add16(cx, bp);                             // 1086 add CX,BP
            si = Add16(si, cx);                             // 1088 add SI,CX
            cx = bp;                                                     // 108A mov CX,BP
            cx = Sub16(0, cx);                                   // 108C neg CX (flags unread)
            goto L_10A0;                                           // 108E jmp 10A0 (row end)

            // negative token loop @1090
        L_1090:
            cx = 0x0101;                                             // 1090 mov CX,0x0101
            cx = Sub16(cx, ax);                                   // 1093 sub CX,AX
            si = (si + 1) & 0xFFFF;                            // 1095 inc SI
        L_1096:
            {
                int preBp = bp;
                bp = Sub16(bp, cx);                            // 1096 sub BP,CX
                cf = preBp < cx;
            }
            if (!cf) goto L_1076;                             // 1098 jae 1076 (merge to lods)
            ax = SetAh(ax, 0);                                    // 109A xor AH,AH
            cx = bp;                                                     // 109C mov CX,BP
            cx = Sub16(0, cx);                                   // 109E neg CX (flags unread)
            // row end @10A0
        L_10A0:
            di = Sub16(di, g.Word0E3D); // 10A0 sub DI,word CS:[0E3D]
            di = Add16(di, 0x0140);                    // 10A5 add DI,0x0140
            bx = Dec16(bx);                                          // 10A9 dec BX
            if (bx != 0) continue;                     // 10AA jne near 0F3B (row loop -> prologue)
            return;                                                // 10AE ret far
        }
    }

    // ====================================================================
    // Chunk 4 — unsigned-compare helpers, family patch tables/helpers, and
    // the two clip wrappers (10AF / 118B) with their tail dispatch blocks
    // (11EB → 131F family, 122F → 13B2 family, 125F → 1425 family).
    //
    // The wrappers consume the token stream at DS:[SI] and compute clip
    // rectangles from the caller's stack frame: SS:[BP+0/2/4/6] arrive as
    // frame0/frame2/frame4/frame6 (every SS read in both wrappers uses the
    // INCOMING BP, so the frame words fully replace the BP register). The
    // spec's push/pop pairs are net no-ops and are elided, with the net
    // register effect documented at each site.
    // ====================================================================

    /// <summary>jbe/jae after sub/cmp: unsigned &lt;= / &gt;= . Also valid for
    /// the 8-bit cmp AL,DL sites (operands already kept in 0..0xFF).</summary>
    static bool Ule(int a, int b) => (a & 0xFFFF) <= (b & 0xFFFF);
    static bool Uge(int a, int b) => (a & 0xFFFF) >= (b & 0xFFFF);

    // Prelogue patch tables for the dynamic-row-loop families: the CS words at
    // 1227 / 12B4, indexed by (frame0-dx)&3. Values = the +0 prelogue entries.
    static readonly int[] Table1227 = { 0x131F, 0x13A1, 0x1395, 0x1384 };
    static readonly int[] Table12B4 = { 0x1425, 0x14B9, 0x14AB, 0x1498 };

    // Patch a 131F-family prelogue's imm8/imm16 fields ([E+2]/[E+4] in CS).
    // The dispatch writes the two fields at separate points with different
    // values; nothing reads them in between, so one combined call is exact.
    static void Patch131F(CsGlobals g, int entry, int imm8, int imm16)
    {
        switch (entry)
        {
            case 0x131F: g.Byte1321 = (byte)imm8; g.Word1323 = (ushort)imm16; break;
            case 0x13A1: g.Byte13A3 = (byte)imm8; g.Word13A5 = (ushort)imm16; break;
            case 0x1395: g.Byte1397 = (byte)imm8; g.Word1399 = (ushort)imm16; break;
            case 0x1384: g.Byte1386 = (byte)imm8; g.Word1388 = (ushort)imm16; break;
            default: throw new NotSupportedException($"131F-family patch: unknown entry {entry:X4}");
        }
    }

    // Patch a 1425-family prelogue's imm8/imm16 fields ([E+2]/[E+4] in CS).
    static void Patch1425(CsGlobals g, int entry, int imm8, int imm16)
    {
        switch (entry)
        {
            case 0x1425: g.Byte1427 = (byte)imm8; g.Word1429 = (ushort)imm16; break;
            case 0x14B9: g.Byte14BB = (byte)imm8; g.Word14BD = (ushort)imm16; break;
            case 0x14AB: g.Byte14AD = (byte)imm8; g.Word14AF = (ushort)imm16; break;
            case 0x1498: g.Byte149A = (byte)imm8; g.Word149C = (ushort)imm16; break;
            default: throw new NotSupportedException($"1425-family patch: unknown entry {entry:X4}");
        }
    }

    // ====================================================================
    // 1CFC:10AF — clip wrapper W1 (reached via 118B@118D js near, and via
    // the 1CFC:0100-017B veneer). Consumes the token stream to compute the
    // clip rectangles, then tails into 0BC7 / 0E3F / 0F3B with the slot
    // state set. frame0/2/4/6 = SS:[BP+0/2/4/6] at the INCOMING BP.
    // ====================================================================
    public static void ClipWrap10AF(EsStore esStore, CsGlobals g, MemSource source,
        int si, int di, int bx, int cx, int dx,
        int frame0, int frame2, int frame4, int frame6)
    {
        // All locals declared up front (goto/label scope discipline).
        int ax = 0, bp = 0, sum = 0, preCx = 0, preDi = 0;

        ax = source[(si - 1) & 0xFFFF];        // 10AF 8A44FF     mov AL,byte DS:[SI-1]
        Wr0193(g, Al(ax));                              // 10B2 2EA29301   mov byte CS:[0193],AL
        di &= 0x1FFF;                                     // 10B6 81E7FF1F   and DI,0x1FFF
        g.Word12BD = (ushort)di;                   // 10BA 2E893EBD12   mov word CS:[12BD],DI
        di = Add16(di, 3);                              // 10BF 83C703       add DI,3
        di = Shr16(di, 2);                               // 10C2 C1EF02       shr DI,2
        di = Shl16(di, 1);                                // 10C5 D1E7           shl DI,1
        ax = frame2;                                             // 10C7 8B4602         mov AX,word SS:[BP+2]
        ax = Sub16(ax, bx);                              // 10CA 2BC3           sub AX,BX
        if (Jle(frame2, bx)) goto L_10FA;                // 10CC 7E2C             jle 10FA
        preCx = cx;
        cx = Sub16(cx, ax);                              // 10CE 2BC8           sub CX,AX
        if (Ule(preCx, ax)) goto L_112D;                // 10D0 765B             jbe 112D (ret far)
        bx = Add16(bx, ax);                               // 10D2 03D8             add BX,AX
        // push DX/CX/BP @10D4-D6; pop BP/CX/DX @10F7-F9 — net effect: DX keeps
        // its incoming value (pop DX discards the mul's hi), CX/BP unchanged.
        {
            uint p = (uint)ax * (uint)di;   // 10D7 F7E7           mul DI (DX:AX = AX*DI)
            ax = (int)(p & 0xFFFF);                    //      flags CF=OF=(hi!=0): dead
        }
        bp = ax;                                              // 10D9 8BE8           mov BP,AX
        ax = SetAh(ax, 0);                        // 10DB 32E4           xor AH,AH

        // token consume loop @10DD
        for (;;)
        {
            ax = SetAl(ax, Lodsb(g, source, ref si)); // 10DD AC               lods AL
            // 10DE 0AC0 or AL,AL; 10E0 780B js 10ED  (SF = AL&0x80)
            if ((ax & 0xFF) >= 0x80) goto L_10ED;
            cx = ax;                                              // 10E2 8BC8           mov CX,AX (token; AH=0)
            cx = Inc16(cx);                                   // 10E4 41               inc CX
            si = Add16(si, cx);                             // 10E5 03F1           add SI,CX
            bp = Sub16(bp, cx);                             // 10E7 2BE9           sub BP,CX
            if (bp != 0) continue;                          // 10E9 75F2             jne 10DD (ZF from sub)
            break;                                      // 10EB EB0A             jmp 10F7 (pops elided -> clip check 1)
            // negative token @10ED
        L_10ED:
            cx = 0x0101;                                         // 10ED B90101         mov CX,0x0101
            cx = Sub16(cx, ax);                             // 10F0 2BC8           sub CX,AX
            si = Inc16(si);                                         // 10F2 46               inc SI
            bp = Sub16(bp, cx);                             // 10F3 2BE9           sub BP,CX
            if (bp != 0) continue;                          // 10F5 75E6             jne 10DD
        }
        // pops @10F7-F9 elided (net no-op; see above)

        // clip check 1 @10FA: AX = BX + CX - SS:[BP+6]
    L_10FA:
        sum = Add16(bx, cx);                    // 10FA 8BC3 mov AX,BX; 10FC 03C1 add AX,CX
        ax = Sub16(sum, frame6);      // 10FE 2B4606         sub AX,word SS:[BP+6]
        if (Ule(sum, frame6)) goto L_1107;               // 1101 7604             jbe 1107
        preCx = cx;
        cx = Sub16(cx, ax);                             // 1103 2BC8           sub CX,AX
        if (Ule(preCx, ax)) goto L_112D;                // 1105 7626             jbe 112D (ret far)

        // clip check 2 @1107: AX = DX + DI + DI - SS:[BP+4]  (DI added TWICE)
    L_1107:
        sum = Add16(dx, di);                        // 1107 8BC2 mov AX,DX; 1109 03C7 add AX,DI
        sum = Add16(sum, di);                        // 110B 03C7           add AX,DI
        ax = Sub16(sum, frame4);      // 110D 2B4604         sub AX,word SS:[BP+4]
        if (Jg(sum, frame4)) goto L_1155;                // 1110 7F43             jg 1155

        // clip check 3 @1112: AX = SS:[BP] - DX
        ax = frame0;                                             // 1112 8B4600         mov AX,word SS:[BP]
        ax = Sub16(ax, dx);                                   // 1115 2BC2           sub AX,DX
        if (Jg(frame0, dx)) goto L_112E;                   // 1117 7F15             jg 112E

        // fallthrough @1119: plain RLE (0BBC family)
        g.Word0BBD = (ushort)di;                   // 1119 2E893EBD0B     mov word CS:[0BBD],DI
        bp = di;                                                 // 111E 8BEF           mov BP,DI
        di = Blitter.ScreenOffsetFromCoords(bx, dx, g.Word0198); // 1120 E876FA         call 0B99 -> DI
        bx = cx;                                              // 1123 8BD9           mov BX,CX
        dx = g.Word0192;                               // 1125 2E8B169201     mov DX,word CS:[0192]
        Rle0BBC(esStore, g, source, si, di, bx, cx, dx, bp, 0x0BC7); // 112A E99AFA jmp near 0BC7
        return;
        // ret far @112D
    L_112D:
        return;                                      // 112D CB               ret far

        // clip-tail @112E: 0E3F family
    L_112E:
        if (Uge(ax, g.Word12BD)) goto L_112D;    // 1133 73F8 jae 112D (112E cmp AX,[12BD]; flags only)
        bp = di;                                                 // 1135 8BEF           mov BP,DI
        bp = Shl16(bp, 1);                               // 1137 D1E5           shl BP,1
        bp = Sub16(bp, ax);                              // 1139 2BE8           sub BP,AX
        g.Word0E3D = (ushort)bp;                     // 113B 2E892E3D0E     mov word CS:[0E3D],BP
        g.Word0E3B = (ushort)ax;                     // 1140 2EA33B0E         mov word CS:[0E3B],AX
        dx = Add16(dx, ax);                              // 1144 03D0             add DX,AX
        di = Blitter.ScreenOffsetFromCoords(bx, dx, g.Word0198); // 1146 E850FA         call 0B99 -> DI
        dx = g.Word0192;                               // 1149 2E8B169201     mov DX,word CS:[0192]
        bx = cx;                                              // 114E 8BD9           mov BX,CX
        cx = 0;                                              // 1150 33C9           xor CX,CX
        Rle0E3F(esStore, g, source, si, di, bx, cx, dx); // 1152 E9EAFC         jmp near 0E3F
        return;

        // clip-tail @1155: 0F3B family
    L_1155:
        sum = Shl16(di, 1);                               // 1155 D1E7           shl DI,1
        di = Sub16(sum, ax);                             // 1157 2BF8           sub DI,AX
        if (Jle(sum, ax)) goto L_112D;                   // 1159 7ED2             jle 112D (ret far)
        g.Word0E39 = (ushort)ax;                      // 115B 2EA3390E         mov word CS:[0E39],AX
        g.Word0E3B = 0;                                          // 115F 2EC7063B0E0000  mov word CS:[0E3B],0
        ax = frame0;                                             // 1166 8B4600         mov AX,word SS:[BP]
        ax = Sub16(ax, dx);                                   // 1169 2BC2           sub AX,DX
        if (Jle(frame0, dx)) goto L_1177;                // 116B 7E0A             jle 1177
        g.Word0E3B = (ushort)ax;                     // 116D 2EA33B0E         mov word CS:[0E3B],AX
        preDi = di;
        di = Sub16(di, ax);                             // 1171 2BF8           sub DI,AX
        if (Jle(preDi, ax)) goto L_112D;                // 1173 7EB8             jle 112D (ret far)
        dx = Add16(dx, ax);                              // 1175 03D0             add DX,AX
        // tail @1177
    L_1177:
        g.Word0E3D = (ushort)di;                      // 1177 2E893E3D0E     mov word CS:[0E3D],DI
        di = Blitter.ScreenOffsetFromCoords(bx, dx, g.Word0198); // 117C E81AFA         call 0B99 -> DI
        dx = g.Word0192;                               // 117F 2E8B169201     mov DX,word CS:[0192]
        bx = cx;                                              // 1184 8BD9           mov BX,CX
        cx = 0;                                              // 1186 33C9           xor CX,CX
        Rle0F3B(esStore, g, source, si, di, bx, cx, dx); // 1188 E9B0FD         jmp near 0F3B
        return;
    }

    // ====================================================================
    // 1CFC:118B — clip wrapper W2 (veneer slot 0112). Same clip logic as
    // 10AF but tails into 12BC / 11EB / 122F / 125F dispatch blocks.
    // DI < 0 delegates wholesale to ClipWrap10AF (118D js near).
    // ====================================================================
    public static void ClipWrap118B(EsStore esStore, CsGlobals g, MemSource source,
        int si, int di, int bx, int cx, int dx,
        int frame0, int frame2, int frame4, int frame6)
    {
        int ax = 0, sum = 0, preCx = 0, entry = 0, imm8 = 0, cxHalf = 0;

        if ((di & 0x8000) != 0)
        {
            // 118B 0BFF or DI,DI; 118D 0F88 js near 10AF
            ClipWrap10AF(esStore, g, source, si, di, bx, cx, dx, frame0, frame2, frame4, frame6);
            return;
        }

        ax = source[(si - 1) & 0xFFFF];        // 1191 8A44FF     mov AL,byte DS:[SI-1]
        Wr0193(g, Al(ax));                              // 1194 2EA29301     mov byte CS:[0193],AL
        g.Word12BD = (ushort)di;                    // 1198 2E893EBD12   mov word CS:[12BD],DI (RAW — no 0x1FFF mask, differs from 10AF)
        di = Add16(di, 3);                              // 119D 83C703       add DI,3
        di = Shr16(di, 2);                               // 11A0 C1EF02       shr DI,2
        di = Shl16(di, 1);                                // 11A3 D1E7           shl DI,1
        ax = frame2;                                             // 11A5 8B4602         mov AX,word SS:[BP+2]
        ax = Sub16(ax, bx);                              // 11A8 2BC3           sub AX,BX
        if (Jle(frame2, bx)) goto L_11B7;                // 11AA 7E0B             jle 11B7
        preCx = cx;
        cx = Sub16(cx, ax);                              // 11AC 2BC8           sub CX,AX
        if (Ule(preCx, ax)) goto L_11EA;                // 11AE 763A             jbe 11EA (ret far)
        bx = Add16(bx, ax);                               // 11B0 03D8             add BX,AX

        // SI-advance loop @11B2: SI += DI per iteration, AX times. On this
        // path AX = frame2-bx is signed-positive, so 1..0x7FFF iterations.
        for (;;)
        {
            si = Add16(si, di);                           // 11B2 03F7           add SI,DI
            ax = Dec16(ax);                                    // 11B4 48               dec AX
            if (ax != 0) continue;                           // 11B5 75FB             jne 11B2
            break;
        }

        // clip check 1 @11B7: AX = BX + CX - SS:[BP+6]
    L_11B7:
        sum = Add16(bx, cx);                    // 11B7 8BC3 mov AX,BX; 11B9 03C1 add AX,CX
        ax = Sub16(sum, frame6);      // 11BB 2B4606         sub AX,word SS:[BP+6]
        if (Ule(sum, frame6)) goto L_11C4;               // 11BE 7604             jbe 11C4
        preCx = cx;
        cx = Sub16(cx, ax);                             // 11C0 2BC8           sub CX,AX
        if (Ule(preCx, ax)) goto L_11EA;                // 11C2 7626             jbe 11EA (ret far)

        // clip check 2 @11C4: AX = DX + CS:[12BD] - SS:[BP+4]  (SLOT, not DI —
        // differs from 10AF's check2 which adds DI twice)
    L_11C4:
        sum = Add16(dx, g.Word12BD);     // 11C4 8BC2 mov AX,DX; 11C6 2E0306BD12 add AX,word CS:[12BD]
        ax = Sub16(sum, frame4);      // 11CB 2B4604         sub AX,word SS:[BP+4]
        if (Jg(sum, frame4)) goto L_122F;                // 11CE 7F5F             jg 122F

        // clip check 3 @11D0: AX = SS:[BP] - DX
        ax = frame0;                                             // 11D0 8B4600         mov AX,word SS:[BP]
        ax = Sub16(ax, dx);                                   // 11D3 2BC2           sub AX,DX
        if (Jg(frame0, dx)) goto L_11EB;                   // 11D5 7F14             jg 11EB

        // fallthrough @11D7: plain RLE (12BC family)
        ax = Shr16(di, 1);                                // 11D7 8BC7 mov AX,DI; 11D9 D1E8 shr AX,1
        g.Word12BD = (ushort)ax;                      // 11DB 2EA3BD12         mov word CS:[12BD],AX
        di = Blitter.ScreenOffsetFromCoords(bx, dx, g.Word0198); // 11DF E8B7F9         call 0B99 -> DI
        dx = g.Word0192;                               // 11E2 2E8B169201     mov DX,word CS:[0192]
        Rle12BC(esStore, g, source, si, di, cx, dx);    // 11E7 E9D200         jmp near 12BC
        return;
        // ret far @11EA
    L_11EA:
        return;                                      // 11EA CB               ret far

        // dispatch block @11EB (131F family)
    L_11EB:
        sum = Sub16(g.Word12BD, ax);           // 11EB 2E2906BD12     sub word CS:[12BD],AX
        g.Word12BD = (ushort)sum;
        if (Jle(sum, 0)) goto L_11EA;                   // 11F0 7EF8             jle 11EA (ret far)
        // push SI @11F2 / pop SI @1216: net no-op — SI keeps its incoming value
        dx = Add16(dx, ax);                              // 11F3 03D0             add DX,AX
        entry = Table1227[ax & 3];          // 11F5-F7 mov SI,AX; and SI,3; 11FA shl SI,1; 11FC table read
        di = Shr16(di, 1);                                      // 1201 D1EF           shr DI,1
        ax = Shr16(ax, 1);                                      // 1203 D1E8           shr AX,1
        imm8 = Al(ax);                             //      (1205 2E884402 mov byte CS:[SI+2],AL)
        ax = Shr16(ax, 1);                                      // 1209 D1E8           shr AX,1
        di = Sub16(di, ax);                             // 120B 2BF8           sub DI,AX
        Patch131F(g, entry, imm8, di);    // 120D 2E897C04         mov word CS:[SI+4],DI
        di = Blitter.ScreenOffsetFromCoords(bx, dx, g.Word0198); // 1211 E885F9         call 0B99 -> DI
        // bp=si @1214; pop SI @1216 (no-op)
        sum = entry;                                            // 1217 8BC5           mov AX,BP
        sum = Sub16(sum, 0x1357);                      // 1219 2D5713         sub AX,0x1357
        g.Byte1356 = (byte)Al(sum);                  // 121C 2EA25613         mov byte CS:[1356],AL (row-loop rel8)
        dx = g.Word0192;                               // 1220 2E8B169201     mov DX,word CS:[0192]
        Rle131FFamily(esStore, g, source, si, di, cx, dx, entry); // 1225 FFE5             jmp near BP
        return;

        // dispatch block @122F (13B2 family)
    L_122F:
        sum = Sub16(g.Word12BD, ax);           // 122F sub word CS:[12BD],AX
        g.Word12BD = (ushort)sum;
        if (Jle(sum, 0)) goto L_11EA;                   // 1234 7EB4             jle 11EA (ret far)
        ax = frame0;                                             // 1236 8B4600         mov AX,word SS:[BP]
        ax = Sub16(ax, dx);                                   // 1239 2BC2           sub AX,DX
        if (Jg(frame0, dx)) goto L_125F;                   // 123B 7F22             jg 125F
        // fallthrough @123D: 13B2 family
        ax = g.Word12BD;                                    // 123D 2EA1BD12         mov AX,word CS:[12BD]
        g.Word13B6 = (ushort)ax;                       // 1241 2EA3B613         mov word CS:[13B6],AX (patch 13B5 imm16)
        ax = Add16(ax, 3);                                    // 1245 050300         add AX,3
        ax = Shr16(ax, 1);                                    // 1248 D1E8           shr AX,1
        ax = SetAl(ax, And8(Al(ax), 0xFE)); // 124A 24FE           and AL,0xFE
        di = Sub16(di, ax);                             // 124C 2BF8           sub DI,AX
        ax = di;                                                 // 124E 8BC7           mov AX,DI
        g.Byte13B4 = (byte)Al(ax);                   // 1250 2EA2B413         mov byte CS:[13B4],AL (patch 13B2 imm8)
        di = Blitter.ScreenOffsetFromCoords(bx, dx, g.Word0198); // 1254 E842F9         call 0B99 -> DI
        dx = g.Word0192;                               // 1257 2E8B169201     mov DX,word CS:[0192]
        Rle13B2(esStore, g, source, si, di, cx, dx, 0x13B5); // 125C E95601         jmp near 13B5
        return;

        // dispatch block @125F (1425 family)
    L_125F:
        sum = Sub16(g.Word12BD, ax);           // 125F sub word CS:[12BD],AX
        g.Word12BD = (ushort)sum;
        if (Jle(sum, 0)) goto L_11EA;                   // 1264 7E84             jle 11EA (ret far)
        // push CX @1266 / pop CX @12A0: net no-op — CX keeps its incoming value
        cxHalf = Shr16(ax, 1);                             // 1267 mov CX,AX; 1269 D1E9 shr CX,1
        si = Add16(si, cxHalf);                       // 126B 03F1           add SI,CX
        // push SI @126D / pop SI @129F: net no-op
        dx = Add16(dx, ax);                              // 126E 03D0             add DX,AX
        entry = Table12B4[ax & 3];           // 1270-1277 mov SI,AX; and SI,3; shl SI,1; table read
        ax = Add16(ax, g.Word12BD);      // 127C 2E0306BD12     add AX,word CS:[12BD] (UPDATED)
        ax = Add16(ax, 3);                                    // 1281 050300         add AX,3
        ax = Shr16(ax, 1);                                    // 1284 D1E8           shr AX,1
        ax = SetAl(ax, And8(Al(ax), 0xFE)); // 1286 24FE           and AL,0xFE
        di = Sub16(di, ax);                             // 1288 2BF8           sub DI,AX
        ax = di;                                                 // 128A 8BC7           mov AX,DI
        ax = Add16(ax, cxHalf);                       // 128C 03C1           add AX,CX
        imm8 = Al(ax);                             //      (128E 2E884402 mov byte CS:[SI+2],AL)
        ax = g.Word12BD;                               // 1292 2EA1BD12         mov AX,word CS:[12BD]
        Patch1425(g, entry, imm8, ax);    // 1296 2E894404         mov word CS:[SI+4],AX
        di = Blitter.ScreenOffsetFromCoords(bx, dx, g.Word0198); // 129A E8FCF8         call 0B99 -> DI
        // bp=si @129D; pop SI @129F; pop CX @12A0 (no-ops)
        sum = entry;                                            // 12A1 8BC5           mov AX,BP
        sum = Sub16(sum, 0x146C);                      // 12A3 2D6C14         sub AX,0x146C
        g.Byte146B = (byte)Al(sum);                   // 12A6 2EA26B14         mov byte CS:[146B],AL (row-loop rel8)
        dx = g.Word0192;                               // 12AA 2E8B169201     mov DX,word CS:[0192]
        entry = Add16(entry, 3);                          // 12AF 83C503         add BP,3
        Rle1425Family(esStore, g, source, si, di, cx, dx, entry); // 12B2 FFE5             jmp near BP
        return;
    }

    // ====================================================================
    // Chunk 5 — the four clipped RLE row-decoder families.
    //
    // 12BC: static row loop (loop 12BC); BP = words/row re-read from slot
    //   [12BD] in the prologue; 4-nibble-per-word decode, DI += 0x140/row.
    // 131F family: dynamic row loop — rel8 byte @[1356] patched by the 11EB
    //   dispatch so rows re-enter one of four prelogues {131F,1384,1395,13A1}.
    // 13B2 family: static row loop into the +0 prologue (rows 2+ advance SI
    //   by imm8 @[13B4]); per-pixel clip cmp DI,BP after every stos.
    // 1425 family: dynamic row loop via @[146B]; 8 entries in 4 +0/+3 pairs.
    //
    // Each family's row loop begins at the prologue (or a patched prelogue),
    // which pushes DI; the row-end `pop DI` restores the row-start DI, modeled
    // as di0 captured at the top of the loop.
    // ====================================================================

    // 1CFC:12BC — 4-nibble-per-word decoder (no clip). BX is scratch (BL).
    public static void Rle12BC(EsStore esStore, CsGlobals g, MemSource source,
        int si, int di, int cx, int dx)
    {
        int ax = 0, bx = 0, bp = 0, di0 = 0;

        for (;;)
        {
        L_12BC_PRO:
            bp = g.Word12BD;                   // 12BC prologue: mov BP,imm16 (imm field IS slot [12BD])
            di0 = di;                                   // 12BF 57 push DI (row-end pop restores di0)

            // row head @12C0
        L_12C0:
            ax = Lodsw(g, source, ref si);    // 12C0 AD               lods AX
            bx = SetBl(bx, Al(ax));                        // 12C1 8AD8           mov BL,AL
            ax = SetAl(ax, And8(Al(ax), Dl(dx)));           // 12C3 22C2           and AL,DL
            if (Al(ax) == 0) goto L_12F2;     // 12C5 742B             je 12F2 (ZF from and)
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 12C7 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 12C9 AA             stos ES:[DI],AL
            bx = SetBl(bx, Shr8(Bl(bx), 4));  // 12CA C0EB04         shr BL,4
            if (Bl(bx) == 0) goto L_12FC;     // 12CD 742D             je 12FC (ZF from shr)
            ax = SetAl(ax, Bl(bx));                        // 12CF 8AC3           mov AL,BL
        L_12D1:
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 12D1 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 12D3 AA             stos ES:[DI],AL
            ax = SetAl(ax, Ah(ax));                        // 12D4 8AC4           mov AL,AH
        L_12D6:
            ax = SetAl(ax, And8(Al(ax), Dl(dx)));           // 12D6 22C2           and AL,DL
            if (Al(ax) == 0) goto L_1311;     // 12D8 7437             je 1311
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 12DA 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 12DC AA             stos ES:[DI],AL
            ax = SetAh(ax, Shr8(Ah(ax), 4));  // 12DD C0EC04         shr AH,4
        L_12E0:
            if (Ah(ax) == 0) goto L_1319;     // 12E0 7437             je 1319 (ZF from shr)
            ax = SetAl(ax, Ah(ax));                        // 12E2 8AC4           mov AL,AH
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 12E4 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 12E6 AA             stos ES:[DI],AL
            bp = Dec16(bp);                              // 12E7 4D             dec BP
            if (bp != 0) goto L_12C0;           // 12E8 75D6             jne 12C0 (ZF from dec)

            // row end @12EA (= duplicate copy @1309; pop DI; add DI,0x140; loop 12BC)
        L_12EA_ROWEND:
            di = Add16(di0, 0x140);         // 12EA pop DI; 12EB add DI,0x140
            cx = Dec16(cx);                                    // 12EF E2CB           loop 12BC
            if (cx != 0) goto L_12BC_PRO;     // -> prologue (re-reads [12BD])
            return;                                   // 12F1 CB               ret far

            // skip @12F2
        L_12F2:
            di = Inc16(di);                                    // 12F2 47               inc DI
            if ((Al(ax) | Bl(bx)) == 0) goto L_12FC; // 12F3 0AC3 or AL,BL; 12F5 je 12FC
            ax = SetAl(ax, Shr8(Al(ax), 4));  // 12F7 C0E804         shr AL,4
            goto L_12D1;                              // 12FA EBD5             jmp 12D1
            // skip @12FC
        L_12FC:
            di = Inc16(di);                                    // 12FC 47               inc DI
            ax = SetAl(ax, Ah(ax));                        // 12FD 8AC4           mov AL,AH
            if (Al(ax) != 0) goto L_12D6;      // 12FF 0AC0 or AL,AL; 1301 jne 12D6
        L_1303:
            di = Add16(di, 2);                            // 1303 83C702         add DI,2
            bp = Dec16(bp);                              // 1306 4D             dec BP
            if (bp != 0) goto L_12C0;           // 1307 75B7             jne 12C0
            goto L_12EA_ROWEND;                   // falls into row end
            // skip @1311
        L_1311:
            ax = SetAh(ax, Shr8(Ah(ax), 4));  // 1311 C0EC04         shr AH,4
            if (Ah(ax) == 0) goto L_1303;      // 1314 74ED             je 1303
            di = Inc16(di);                                    // 1316 47               inc DI
            goto L_12E0;                             // 1317 EBC7             jmp 12E0
            // skip @1319
        L_1319:
            di = Inc16(di);                                    // 1319 47               inc DI
            bp = Dec16(bp);                              // 131A 4D             dec BP
            if (bp != 0) goto L_12C0;           // 131B 75A3             jne 12C0
            goto L_12EA_ROWEND;                   // 131D EBEA             jmp row end
        }
    }

    // 1CFC:131F family — dynamic row loop over prelogues {131F,1384,1395,13A1}.
    // Each prelogue's imm8 (add SI,imm8) / imm16 (mov BP,imm16) live in the
    // patched CS slot pair (see Patch131F); read them at run time from g.
    public static void Rle131FFamily(EsStore esStore, CsGlobals g, MemSource source,
        int si, int di, int cx, int dx, int entry)
    {
        int ax = 0, bx = 0, bp = 0, di0 = 0;

        for (;;)
        {
            di0 = di; // row-start DI (row-end `pop DI` restores this value)
            switch (entry)
            {
                case 0x131F: goto L_131F_PRE;
                case 0x1384: goto L_1384_PRE;
                case 0x1395: goto L_1395_PRE;
                case 0x13A1: goto L_13A1_PRE;
                default: throw new NotSupportedException($"1CFC:131F RLE family: unknown entry {entry:X4}");
            }

            // prelogue 131F: add SI,imm8@[1321]; mov BP,imm16@[1323]; push DI
        L_131F_PRE:
            si = Add16(si, g.Byte1321);         // 131F 83C6xx add SI,imm8 (imm8 patched by 11EB)
            bp = g.Word1323;                  // 1322 BDxxxx mov BP,imm16 (patched by 11EB)
            // (push DI @1325 no-op)
            // shared body head @1326
        L_1326_BODY:
            ax = Lodsw(g, source, ref si);    // 1326 AD               lods AX
            bx = SetBl(bx, Al(ax));                        // 1327 8AD8           mov BL,AL
            ax = SetAl(ax, And8(Al(ax), Dl(dx)));           // 1329 22C2           and AL,DL
            if (Al(ax) == 0) goto L_1358;      // 132B 742B             je 1358
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 132D 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 132F AA             stos ES:[DI],AL
            bx = SetBl(bx, Shr8(Bl(bx), 4));  // 1330 C0EB04         shr BL,4
            if (Bl(bx) == 0) goto L_1362;      // 1333 742D             je 1362
            ax = SetAl(ax, Bl(bx));                        // 1335 8AC3           mov AL,BL
        L_1337:
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 1337 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 1339 AA             stos ES:[DI],AL
            ax = SetAl(ax, Ah(ax));                        // 133A 8AC4           mov AL,AH
        L_133C:
            ax = SetAl(ax, And8(Al(ax), Dl(dx)));           // 133C 22C2           and AL,DL
            if (Al(ax) == 0) goto L_1376;      // 133E 7436             je 1376
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 1340 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 1342 AA             stos ES:[DI],AL
            ax = SetAh(ax, Shr8(Ah(ax), 4));  // 1343 C0EC04         shr AH,4
        L_1346:
            if (Ah(ax) == 0) goto L_137E;      // 1346 7436             je 137E
            ax = SetAl(ax, Ah(ax));                        // 1348 8AC4           mov AL,AH
        L_134A:
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 134A 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 134C AA             stos ES:[DI],AL
            bp = Dec16(bp);                              // 134D 4D             dec BP
            if (bp != 0) goto L_1326_BODY;     // 134E 75D6             jne 1326

            // row end @1350 (= duplicate @136F): pop DI; add DI,0x140; loop->[1356]
        L_131F_ROWEND:
            di = Add16(di0, 0x140);
            cx = Dec16(cx);                                    // 1355 E2xx           loop -> [1356] (dynamic)
            if (cx != 0)
            {
                entry = 0x1357 + (sbyte)g.Byte1356;  // patched rel8 target
                continue;
            }
            return;                                   // 1357 CB               ret far

            // skip @1358
        L_1358:
            di = Inc16(di);                                    // 1358 47               inc DI
            if ((Al(ax) | Bl(bx)) == 0) goto L_1362; // 1359 0AC3 or AL,BL; 135B je 1362
            ax = SetAl(ax, Shr8(Al(ax), 4));  // 135D C0E804         shr AL,4
            goto L_1337;                             // 1360 EBD5             jmp 1337
            // skip @1362
        L_1362:
            di = Inc16(di);                                    // 1362 47               inc DI
            ax = SetAl(ax, Ah(ax));                        // 1363 8AC4           mov AL,AH
            if (Al(ax) != 0) goto L_133C;         // 1365 0AC0 or AL,AL; 1367 jne 133C
        L_1369:
            di = Add16(di, 2);                            // 1369 83C702         add DI,2
            bp = Dec16(bp);                              // 136C 4D             dec BP
            if (bp != 0) goto L_1326_BODY;     // 136D 75B7             jne 1326
            goto L_131F_ROWEND;                   // falls into row end tail
            // skip @1376
        L_1376:
            ax = SetAh(ax, Shr8(Ah(ax), 4));  // 1376 C0EC04         shr AH,4
            if (Ah(ax) == 0) goto L_1369;      // 1379 74EE             je 1369
            di = Inc16(di);                                    // 137B 47               inc DI
            goto L_1346;                             // 137C EBC8             jmp 1346
            // skip @137E
        L_137E:
            di = Inc16(di);                                    // 137E 47               inc DI
            bp = Dec16(bp);                              // 137F 4D             dec BP
            if (bp != 0) goto L_1326_BODY;     // 1380 75A4             jne 1326
            goto L_131F_ROWEND;                   // 1382 EBEB             jmp row end

            // prelogue 1384: add SI,imm8@[1386]; mov BP,imm16@[1388]; lods AL;
            // cmp AL,DL; jbe 137E; shr AL,4; jmp 134A
        L_1384_PRE:
            si = Add16(si, g.Byte1386);
            bp = g.Word1388;
            ax = SetAl(ax, Lodsb(g, source, ref si)); // 138B AC lods AL
            if (Ule(Al(ax), Dl(dx))) goto L_137E;      // 138C 3AC2 cmp AL,DL; 138E jbe 137E
            ax = SetAl(ax, Shr8(Al(ax), 4));  // 1390 C0E804         shr AL,4
            goto L_134A;                             // 1393 EBB5             jmp 134A
            // prelogue 1395: add SI,imm8@[1397]; mov BP,imm16@[1399]; lods AL;
            // mov AH,AL; jmp 133C
        L_1395_PRE:
            si = Add16(si, g.Byte1397);
            bp = g.Word1399;
            ax = SetAl(ax, Lodsb(g, source, ref si)); // 139C AC lods AL
            ax = SetAh(ax, Al(ax));                     // 139D 8AE0           mov AH,AL
            goto L_133C;                             // 139F EB9B             jmp 133C
            // prelogue 13A1: add SI,imm8@[13A3]; mov BP,imm16@[13A5]; lods AX;
            // and AL,0xF0; je 1362; shr AL,4; jmp 1337
        L_13A1_PRE:
            si = Add16(si, g.Byte13A3);
            bp = g.Word13A5;
            ax = Lodsw(g, source, ref si);    // 13A8 AD               lods AX
            ax = SetAl(ax, And8(Al(ax), 0xF0)); // 13A9 24F0           and AL,0xF0
            if (Al(ax) == 0) goto L_1362;      // 13AB 74B5             je 1362
            ax = SetAl(ax, Shr8(Al(ax), 4));  // 13AD C0E804         shr AL,4
            goto L_1337;                             // 13B0 EB85             jmp 1337
        }
    }

    // 1CFC:13B2 family — clipped 4-nibble decoder. Static row loop into the
    // +0 prologue 13B2 (rows 2+ advance SI by imm8 @[13B4]); per-pixel clip
    // cmp DI,BP after every stos. Entry 13B5 = +3 (dispatch 122F did its own
    // advance... it did NOT — 122F enters at 13B5, so row 1 keeps SI).
    public static void Rle13B2(EsStore esStore, CsGlobals g, MemSource source,
        int si, int di, int cx, int dx, int entry)
    {
        int ax = 0, bx = 0, bp = 0, di0 = 0;

        if (entry != 0x13B2 && entry != 0x13B5)
            throw new NotSupportedException($"1CFC:13B2 RLE family: unknown entry {entry:X4}");
        if (entry == 0x13B2)
            si = Add16(si, g.Byte13B4);      // 13B2 prologue: add SI,imm8 (imm8 @[13B4], patched by 122F)

        for (;;)
        {
            // L_13B5: mov BP,imm16 (imm field @[13B6], patched by 122F); push DI no-op
            bp = Add16(g.Word13B6, di); // 13B5 mov BP,[13B6]; 13B9 add BP,DI (clip boundary)
            di0 = di;

            // row head @13BB
        L_13BB:
            ax = Lodsw(g, source, ref si);    // 13BB AD               lods AX
            bx = SetBl(bx, Al(ax));                        // 13BC 8AD8           mov BL,AL
            ax = SetAl(ax, And8(Al(ax), Dl(dx)));           // 13BE 22C2           and AL,DL
            if (Al(ax) == 0) goto L_13FA;      // 13C0 7438             je 13FA
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 13C2 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 13C4 AA             stos ES:[DI],AL
            if (Uge(di, bp)) goto L_13F2;      // 13C5 3BFD cmp DI,BP; 13C7 jae 13F2 (clip reached)
            bx = SetBl(bx, Shr8(Bl(bx), 4));  // 13C9 C0EB04         shr BL,4
            if (Bl(bx) == 0) goto L_1408;      // 13CC 743A             je 1408
            ax = SetAl(ax, Bl(bx));                        // 13CE 8AC3           mov AL,BL
        L_13D0:
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 13D0 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 13D2 AA             stos ES:[DI],AL
            if (Uge(di, bp)) goto L_13F2;      // 13D5 731B             jae 13F2
            ax = SetAl(ax, Ah(ax));                        // 13D7 8AC4           mov AL,AH
        L_13D9:
            ax = SetAl(ax, And8(Al(ax), Dl(dx)));           // 13D9 22C2           and AL,DL
            if (Al(ax) == 0) goto L_1418;      // 13DB 743B             je 1418
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 13DD 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 13DF AA             stos ES:[DI],AL
            if (Uge(di, bp)) goto L_13F2;      // 13E2 730E             jae 13F2
            ax = SetAh(ax, Shr8(Ah(ax), 4));  // 13E4 C0EC04         shr AH,4
        L_13E7:
            if (Ah(ax) == 0) goto L_1422;      // 13E7 7439             je 1422 (je HERE; jne in 13B2's 1420 — REAL)
            ax = SetAl(ax, Ah(ax));                        // 13E9 8AC4           mov AL,AH
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 13EB 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 13ED AA             stos ES:[DI],AL
        L_13EE:
            if (Uge(di, bp)) goto L_13F2;      // 13EE 3BFD cmp DI,BP; 13F0 jb 13BB
            goto L_13BB;                        // (di < bp -> next word)

            // row end @13F2
        L_13F2:
            di = Add16(di0, 0x140);         // 13F2 pop DI; 13F3 add DI,0x140
            cx = Dec16(cx);                                    // 13F7 E2B9           loop 13B2 (static)
            if (cx != 0)
            {
                si = Add16(si, g.Byte13B4);  // row loop re-enters the +0 prologue 13B2
                continue;
            }
            return;                                   // 13F9 CB               ret far

            // skip @13FA
        L_13FA:
            di = Inc16(di);                                    // 13FA 47               inc DI
            if (Uge(di, bp)) goto L_13F2;         // 13FB 3BFD cmp DI,BP; 13FD jae 13F2
            if ((Al(ax) | Bl(bx)) == 0) goto L_1408; // 13FF 0AC3 or AL,BL; 1401 je 1408
            ax = SetAl(ax, Shr8(Al(ax), 4));  // 1403 C0E804         shr AL,4
            goto L_13D0;                             // 1406 EBC8             jmp 13D0
            // skip @1408
        L_1408:
            di = Inc16(di);                                    // 1408 47               inc DI
            if (Uge(di, bp)) goto L_13F2;         // 1409 3BFD cmp DI,BP; 140B jae 13F2
            ax = SetAl(ax, Ah(ax));                        // 140D 8AC4           mov AL,AH
            if (Al(ax) != 0) goto L_13D9;         // 140F 0AC0 or AL,AL; 1411 jne 13D9
            di = Add16(di, 2);                            // 1413 83C702         add DI,2
            goto L_13EE;                             // 1416 EBD6             jmp 13EE
            // skip @1418
        L_1418:
            di = Inc16(di);                                    // 1418 47               inc DI
            if (Uge(di, bp)) goto L_13F2;         // 1419 3BFD cmp DI,BP; 141B jae 13F2
            ax = SetAh(ax, Shr8(Ah(ax), 4));  // 141D C0EC04         shr AH,4
            if (Ah(ax) != 0) goto L_13E7;         // 1420 75C5 jne 13E7 (jne HERE vs je @1493 in 1425 family — REAL)
            // falls into 1422
        L_1422:
            di = Inc16(di);                                    // 1422 47               inc DI
            goto L_13EE;                             // 1423 EBC9             jmp 13EE
        }
    }

    // 1CFC:1425 family — clipped sibling of 13B2 with DYNAMIC row loop:
    // rel8 byte @[146B] patched by the 125F dispatch so rows re-enter one of
    // four prelogues {1425,1498,14AB,14B9} (each a +0/+3 pair; the +3 entry
    // skips the prelogue's add SI).
    public static void Rle1425Family(EsStore esStore, CsGlobals g, MemSource source,
        int si, int di, int cx, int dx, int entry)
    {
        int ax = 0, bx = 0, bp = 0, di0 = 0;

        for (;;)
        {
            di0 = di; // row-start DI (row-end `pop DI` restores this value)
            switch (entry)
            {
                case 0x1425: goto L_1425_PRE;
                case 0x1428: goto L_1428_PRE;
                case 0x1498: goto L_1498_PRE;
                case 0x149B: goto L_149B_PRE;
                case 0x14AB: goto L_14AB_PRE;
                case 0x14AE: goto L_14AE_PRE;
                case 0x14B9: goto L_14B9_PRE;
                case 0x14BC: goto L_14BC_PRE;
                default: throw new NotSupportedException($"1CFC:1425 RLE family: unknown entry {entry:X4}");
            }

            // prelogue 1425 (+0): add SI,imm8@[1427]; then 1428 (+3):
            // mov BP,imm16@[1429]; push DI no-op; add BP,DI; -> body head 142E
        L_1425_PRE:
            si = Add16(si, g.Byte1427);
        L_1428_PRE:
            bp = g.Word1429;
            bp = Add16(bp, di);               // 142C 03EF           add BP,DI (clip boundary)
            // shared body head @142E
        L_142E_BODY:
            ax = Lodsw(g, source, ref si);    // 142E AD               lods AX
            bx = SetBl(bx, Al(ax));                        // 142F 8AD8           mov BL,AL
            ax = SetAl(ax, And8(Al(ax), Dl(dx)));           // 1431 22C2           and AL,DL
            if (Al(ax) == 0) goto L_146D;      // 1433 7438             je 146D
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 1435 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 1437 AA             stos ES:[DI],AL
            if (Uge(di, bp)) goto L_1465;      // 1438 3BFD cmp DI,BP; 143A jae 1465
            bx = SetBl(bx, Shr8(Bl(bx), 4));  // 143C C0EB04         shr BL,4
            if (Bl(bx) == 0) goto L_147B;      // 143F 743A             je 147B
            ax = SetAl(ax, Bl(bx));                        // 1441 8AC3           mov AL,BL
        L_1443:
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 1443 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 1445 AA             stos ES:[DI],AL
            if (Uge(di, bp)) goto L_1465;      // 1446 3BFD cmp DI,BP; 1448 jae 1465
            ax = SetAl(ax, Ah(ax));                        // 144A 8AC4           mov AL,AH
        L_144C:
            ax = SetAl(ax, And8(Al(ax), Dl(dx)));           // 144C 22C2           and AL,DL
            if (Al(ax) == 0) goto L_148B;      // 144E 743B             je 148B
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 1450 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 1452 AA             stos ES:[DI],AL
            if (Uge(di, bp)) goto L_1465;      // 1453 3BFD cmp DI,BP; 1455 jae 1465
            ax = SetAh(ax, Shr8(Ah(ax), 4));  // 1457 C0EC04         shr AH,4
        L_145A:
            if (Ah(ax) == 0) goto L_1495;      // 145A 7439             je 1495 (je HERE vs jne @1420 in 13B2 family — REAL)
            ax = SetAl(ax, Ah(ax));                        // 145C 8AC4           mov AL,AH
        L_145E:
            ax = SetAl(ax, Add8(Al(ax), Dh(dx))); // 145E 02C6           add AL,DH
            Stosb(esStore, g, ref di, Al(ax)); // 1460 AA             stos ES:[DI],AL
        L_1461:
            if (Uge(di, bp)) goto L_1465;      // 1461 3BFD cmp DI,BP; 1463 jb 142E
            goto L_142E_BODY;                    // (di < bp -> next word)

            // row end @1465
        L_1465:
            di = Add16(di0, 0x140);         // 1465 pop DI; 1466 add DI,0x140
            cx = Dec16(cx);                                    // 146A E2xx           loop -> [146B] (dynamic)
            if (cx != 0)
            {
                entry = 0x146C + (sbyte)g.Byte146B;  // patched rel8 target
                continue;
            }
            return;                                   // 146C CB               ret far

            // skip @146D
        L_146D:
            di = Inc16(di);                                    // 146D 47               inc DI
            if (Uge(di, bp)) goto L_1465;         // 146E 3BFD cmp DI,BP; 1470 jae 1465
            if ((Al(ax) | Bl(bx)) == 0) goto L_147B; // 1472 0AC3 or AL,BL; 1474 je 147B
            ax = SetAl(ax, Shr8(Al(ax), 4));  // 1476 C0E804         shr AL,4
            goto L_1443;                             // 1479 EBC8             jmp 1443
            // skip @147B
        L_147B:
            di = Inc16(di);                                    // 147B 47               inc DI
            if (Uge(di, bp)) goto L_1465;         // 147C 3BFD cmp DI,BP; 147E jae 1465
            ax = SetAl(ax, Ah(ax));                        // 1480 8AC4           mov AL,AH
            if (Al(ax) != 0) goto L_144C;         // 1482 0AC0 or AL,AL; 1484 jne 144C
            di = Add16(di, 2);                            // 1486 83C702         add DI,2
            goto L_1461;                             // 1489 EBD6             jmp 1461
            // skip @148B
        L_148B:
            di = Inc16(di);                                    // 148B 47               inc DI
            if (Uge(di, bp)) goto L_1465;         // 148C 3BFD cmp DI,BP; 148E jae 1465
            ax = SetAh(ax, Shr8(Ah(ax), 4));  // 1490 C0EC04         shr AH,4
            if (Ah(ax) == 0) goto L_145A;         // 1493 74C5             je 145A (je HERE — REAL)
            // falls into 1495
        L_1495:
            di = Inc16(di);                                    // 1495 47               inc DI
            goto L_1461;                             // 1496 EBC9             jmp 1461

            // prelogue 1498 (+0): add SI,imm8@[149A]; then 149B (+3):
            // mov BP,imm16@[149C]; lods AL; cmp AL,DL; jbe 1495; shr AL,4; jmp 145E
        L_1498_PRE:
            si = Add16(si, g.Byte149A);
        L_149B_PRE:
            bp = g.Word149C;
            bp = Add16(bp, di);
            ax = SetAl(ax, Lodsb(g, source, ref si)); // 14A1 AC lods AL
            if (Ule(Al(ax), Dl(dx))) goto L_1495;      // 14A2 3AC2 cmp AL,DL; 14A4 jbe 1495
            ax = SetAl(ax, Shr8(Al(ax), 4));  // 14A6 C0E804         shr AL,4
            goto L_145E;                             // 14A9 EBB3             jmp 145E
            // prelogue 14AB (+0): add SI,imm8@[14AD]; then 14AE (+3):
            // mov BP,imm16@[14AF]; lods AL; mov AH,AL; jmp 144C
        L_14AB_PRE:
            si = Add16(si, g.Byte14AD);
        L_14AE_PRE:
            bp = g.Word14AF;
            bp = Add16(bp, di);
            ax = SetAl(ax, Lodsb(g, source, ref si)); // 14B4 AC lods AL
            ax = SetAh(ax, Al(ax));                     // 14B5 8AE0           mov AH,AL
            goto L_144C;                             // 14B7 EB93             jmp 144C
            // prelogue 14B9 (+0): add SI,imm8@[14BB]; then 14BC (+3):
            // mov BP,imm16@[14BD]; lods AX; and AL,0xF0; je 147B; shr AL,4; jmp 1443
        L_14B9_PRE:
            si = Add16(si, g.Byte14BB);
        L_14BC_PRE:
            bp = g.Word14BD;
            bp = Add16(bp, di);
            ax = Lodsw(g, source, ref si);    // 14C2 AD               lods AX
            ax = SetAl(ax, And8(Al(ax), 0xF0)); // 14C3 24F0           and AL,0xF0
            if (Al(ax) == 0) goto L_147B;      // 14C5 74B4             je 147B
            ax = SetAl(ax, Shr8(Al(ax), 4));  // 14C7 C0E804         shr AL,4
            goto L_1443;                             // 14CA E976FF         jmp near 1443
        }
    }
}
