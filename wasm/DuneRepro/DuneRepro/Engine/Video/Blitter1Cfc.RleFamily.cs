// ============================================================================
// Blitter1Cfc.RleFamily.cs — the 1CFC self-modifying RLE / nibble-decoder
// family (1CFC:0BBC-14CC), transcribed 1:1 from the LIVE Spice86 cfgcpu
// disassembly (emulator run with --Debug; DS == CS == ES == 0x1CFC during
// blitter execution, verified via read_cpu_state).
//
// Transcription conventions (see docs/re and asm-re conventions):
//   * Every instruction is one line, commented `; OOOO  mnemonic` with the
//     target segment:offset. Labels L_OOOO mirror target addresses.
//   * Functions with several external entries take `int entry`; the entry
//     switch dispatches with gotos, exactly like the target's jmp table.
//   * Patchable bytes/words (modrm selector bytes, imm fields, loop rel8
//     bytes) are READ AT EXECUTION TIME through m.Rd8/Rd16(m.CS, off) and
//     WRITTEN with m.Wr8/Wr16 — the self-modification is modelled, not
//     assumed constant.
//   * `loop` decrements CX without touching flags; jcxz tests CX==0 only.
//   * The dynamic row loops of the 131F/1425 families re-enter through the
//     for(;;)/switch(entry)/continue pattern: the row-loop rel8 byte is a
//     runtime-patched slot, so the re-entry target is computed at run time.
// ============================================================================

namespace DuneRepro.Engine.Video;

using System;
using DuneRepro.Engine.Virtual8086;

public static partial class Blitter1Cfc
{
    // --------------------------------------------------------------------
    // Patchable `add/sub DI, imm16` sites. The instruction is 81 /reg imm16
    // where the modrm byte selects the operation: C7 -> ADD DI,imm16,
    // EF -> SUB DI,imm16 (81 /5). The demo patches these in place
    // (0D99 writes EF; the 0BBC/0C47 epilogues restore C7).
    // --------------------------------------------------------------------
    private static void PatchableAddSubDiImm16(Machine16 m, int modrmOffset, int immOffset)
    {
        byte modrm = m.Rd8(m.CS, modrmOffset);
        ushort imm = m.Rd16(m.CS, immOffset);
        if (modrm == 0xC7) m.R.DI = m.Add16(m.R.DI, imm);        // 81 C7 imm  add DI,imm16
        else if (modrm == 0xEF) m.R.DI = m.Sub16(m.R.DI, imm);   // 81 EF imm  sub DI,imm16
        else throw new NotSupportedException($"1CFC: patchable DI site @ {modrmOffset:X4}: unexpected modrm {modrm:X2}");
    }

    // ====================================================================
    // 1CFC:0BBC — RLE nibble decoder #1 (positive/negative token streams).
    // Entries: 0BBC (prologue: BP=[0BBD]; sub DI,BP x2; patchable row add)
    //          0BC7 (token loop — entered directly by 0D99@0E0A and 10AF@112A)
    // ====================================================================
    public static void Rle0BBC(Machine16 m, int entry)
    {
        switch (entry)
        {
            case 0x0BBC: goto L_0BBC;
            case 0x0BC7: goto L_0BC7;
            default: throw new NotSupportedException($"1CFC:0BBC RLE family: unknown entry {entry:X4}");
        }

    L_0BBC:
        m.R.BP = m.Rd16(m.CS, 0x0BBD);          // 0BBC 2E... BD1400  mov BP,imm16 — imm field IS slot [0BBD]
        m.R.DI = m.Sub16(m.R.DI, m.R.BP);       // 0BBF 2BFD        sub DI,BP
        m.R.DI = m.Sub16(m.R.DI, m.R.BP);       // 0BC1 2BFD        sub DI,BP
        PatchableAddSubDiImm16(m, 0x0BC4, 0x0BC5); // 0BC3 81C74001  add/sub DI,0x0140 (modrm @[0BC4], imm @[0BC5])

    L_0BC7:
        // --- token loop (external entry: 0D99@0E0A jmp, 10AF@112A jmp) ---
        for (;;)
        {
            m.R.AL = m.Lodsb();                    // 0BC7 AC          lods AL
            m.R.AL = m.Or8(m.R.AL, m.R.AL);        // 0BC8 0AC0        or AL,AL
            if (m.SignFlag) goto L_0C02;            // 0BCA 7836        js 0C02 (negative token)

            // positive token: CX = token+1; BP -= CX
            m.R.CX = m.R.AX;                        // 0BCC 8BC8        mov CX,AX
            m.R.CH = 0;                               // 0BCE 32ED        xor CH,CH
            m.R.CX = m.Inc16(m.R.CX);                 // 0BD0 41          inc CX
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);        // 0BD1 2BE9        sub BP,CX

            // --- inner nibble loop @0BD3 ---
        L_0BD3:
            m.R.AL = m.Lodsb();                    // 0BD3 AC          lods AL
            m.R.AH = m.R.AL;                        // 0BD4 8AE0        mov AH,AL
            m.R.AL = m.And8(m.R.AL, m.R.DL);                  // 0BD6 22C2        and AL,DL
            if (m.ZeroFlag) goto L_0BF7;            // 0BD8 741D        je 0BF7 (low nibble zero)
            m.R.AL = m.Add8(m.R.AL, m.R.DH);        // 0BDA 02C6        add AL,DH
            m.Stosb();                                // 0BDC AA          stos ES:[DI],AL
            m.R.AH = m.Shr8(m.R.AH, 4);             // 0BDD C0EC04      shr AH,4
            if (m.ZeroFlag) goto L_0BFD;            // 0BE0 741B        je 0BFD (high nibble zero)
            L_0BE2:
            m.R.AL = m.R.AH;                        // 0BE2 8AC4        mov AL,AH
            m.R.AL = m.Add8(m.R.AL, m.R.DH);        // 0BE4 02C6        add AL,DH
            m.Stosb();                                // 0BE6 AA          stos ES:[DI],AL
            m.R.CX = (ushort)(m.R.CX - 1);            // 0BE7 E2EA        loop 0BD3 (no flags)
            if (m.R.CX != 0) goto L_0BD3;

            // --- row-end funnel @0BE9 ---
        L_0BE9:
            m.Or16(m.R.BP, m.R.BP);                 // 0BE9 0BED        or BP,BP
            if (!m.CarryFlag && !m.ZeroFlag) goto L_0BC7; // 0BEB 77DA   ja 0BC7 (BP > 0 -> next token)
            m.R.BX = m.Dec16(m.R.BX);               // 0BED 4B          dec BX
            if (!m.ZeroFlag) goto L_0BBC;            // 0BEE 75CC        jne 0BBC (row loop -> prologue)
            // epilogue @0BF0: restore patchable modrm, ret far
            L_0BF0:
            m.Wr8(m.CS, 0x0BC4, 0xC7);             // 0BF0 2EC606C40BC7  mov byte CS:[0BC4],0xC7
            return;                                   // 0BF6 CB          ret far

            // skip: low nibble was zero @0BF7
        L_0BF7:
            m.R.DI = m.Inc16(m.R.DI);              // 0BF7 47          inc DI
            m.R.AH = m.Shr8(m.R.AH, 4);            // 0BF8 C0EC04      shr AH,4
            if (!m.ZeroFlag) goto L_0BE2;           // 0BFB 75E5        jne 0BE2 (high nibble present)
            // falls into 0BFD
        L_0BFD:
            m.R.DI = m.Inc16(m.R.DI);              // 0BFD 47          inc DI
            m.R.CX = (ushort)(m.R.CX - 1);         // 0BFE E2D3        loop 0BD3
            if (m.R.CX != 0) goto L_0BD3;
            goto L_0BE9;                              // 0C00 EBE7        jmp 0BE9

            // --- negative token fill @0C02 ---
        L_0C02:
            m.R.CX = 0x0101;                          // 0C02 B90101      mov CX,0x0101
            m.R.AH = m.Xor8(m.R.AH, m.R.AH);        // 0C05 32E4        xor AH,AH
            m.R.CX = m.Sub16(m.R.CX, m.R.AX);        // 0C07 2BC8        sub CX,AX  (CX = 257-token)
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);        // 0C09 2BE9        sub BP,CX
            m.R.AL = m.Lodsb();                    // 0C0B AC          lods AL
            m.R.AX = m.Shl16(m.R.AX, 4);           // 0C0C C1E004      shl AX,4
            if (m.ZeroFlag) goto L_0C29;            // 0C0F 7418        je 0C29
            m.R.AL = m.Shr8(m.R.AL, 4);            // 0C11 C0E804      shr AL,4
            if (m.ZeroFlag) goto L_0C33;            // 0C14 741D        je 0C33
            m.R.AL = m.Add8(m.R.AL, m.R.DH);        // 0C16 02C6        add AL,DH
            m.Or8(m.R.AH, m.R.AH);                  // 0C18 0AE4        or AH,AH (flags only)
            if (m.ZeroFlag) goto L_0C41;            // 0C1A 7425        je 0C41
            m.R.AH = m.Add8(m.R.AH, m.R.DH);        // 0C1C 02E6        add AH,DH
            m.RepStosw();                            // 0C1E F3AB        rep stosw ES:[DI],AX
            // funnel @0C20
        L_0C20:
            m.Or16(m.R.BP, m.R.BP);                 // 0C20 0BED        or BP,BP
            if (!m.CarryFlag && !m.ZeroFlag) goto L_0BC7; // 0C22 77A3   ja 0BC7
            L_0C24:
            m.R.BX = m.Dec16(m.R.BX);               // 0C24 4B          dec BX
            if (!m.ZeroFlag) goto L_0BBC;            // 0C25 7595        jne 0BBC (row loop)
            goto L_0BF0;                             // 0C27 EBC7        jmp 0BF0 (epilogue)

            // neg skip @0C29: token was 0 after <<4
        L_0C29:
            m.R.CX = m.Shl16(m.R.CX, 1);           // 0C29 D1E1        shl CX,1
            m.R.DI = m.Add16(m.R.DI, m.R.CX);       // 0C2B 03F9        add DI,CX
            m.Or16(m.R.BP, m.R.BP);                 // 0C2D 0BED        or BP,BP
            if (!m.CarryFlag && !m.ZeroFlag) goto L_0BC7; // 0C2F 7796   ja 0BC7
            goto L_0C24;                             // 0C31 EBF1        jmp 0C24

            // neg skip @0C33: high nibble of token was 0
        L_0C33:
            m.R.AL = m.R.AH;                        // 0C33 8AC4        mov AL,AH
            m.R.AL = m.Add8(m.R.AL, m.R.DH);        // 0C35 02C6        add AL,DH
            // self-loop @0C37: fill CX pixels, DI advances forward
        L_0C37:
            m.R.DI = m.Inc16(m.R.DI);              // 0C37 47          inc DI
            m.Stosb();                                // 0C38 AA          stos ES:[DI],AL
            m.R.CX = (ushort)(m.R.CX - 1);            // 0C39 E2FC        loop 0C37
            if (m.R.CX != 0) goto L_0C37;
            m.Or16(m.R.BP, m.R.BP);                 // 0C3B 0BED        or BP,BP
            if (m.CarryFlag || m.ZeroFlag) goto L_0C24; // 0C3D 76E5     jbe 0C24 (BP <= 0)
            goto L_0BC7;                             // 0C3F EB86        jmp 0BC7

            // neg skip @0C41: AH was 0
        L_0C41:
            m.Stosb();                                // 0C41 AA          stos ES:[DI],AL
            m.R.DI = m.Inc16(m.R.DI);              // 0C42 47          inc DI
            m.R.CX = (ushort)(m.R.CX - 1);            // 0C43 E2FC        loop 0C41
            if (m.R.CX != 0) goto L_0C41;
            goto L_0C20;                             // 0C45 EBD9        jmp 0C20
        }
    }

    // ====================================================================
    // 1CFC:0C47 — RLE nibble decoder #2 (shr AH,1 x4 variant).
    // Entries: 0C47 (prologue: BP=[0C48]; add DI,BP x2; patchable row add)
    //          0C52 (token loop — entered directly by 0D99@0E36)
    // Token fetch is `mov AL,[DS:SI]; inc SI` (NOT lods) — same flags effect.
    // ====================================================================
    public static void Rle0C47(Machine16 m, int entry)
    {
        switch (entry)
        {
            case 0x0C47: goto L_0C47;
            case 0x0C52: goto L_0C52;
            default: throw new NotSupportedException($"1CFC:0C47 RLE family: unknown entry {entry:X4}");
        }

    L_0C47:
        m.R.BP = m.Rd16(m.CS, 0x0C48);          // 0C47 BD2A00        mov BP,imm16 — imm field IS slot [0C48]
        m.R.DI = m.Add16(m.R.DI, m.R.BP);       // 0C4A 03FD        add DI,BP
        m.R.DI = m.Add16(m.R.DI, m.R.BP);       // 0C4C 03FD        add DI,BP
        PatchableAddSubDiImm16(m, 0x0C4F, 0x0C50); // 0C4E 81C74001  add/sub DI,0x0140 (modrm @[0C4F], imm @[0C50])

    L_0C52:
        // --- token loop (external entry: 0D99@0E36 jmp) ---
        for (;;)
        {
            m.R.AL = m.Rd8(m.DS, m.R.SI);       // 0C52 8A04        mov AL,byte ptr DS:[SI]
            m.R.SI = (ushort)(m.R.SI + 1);       // 0C54 46          inc SI (flags overwritten by or AL,AL)
            m.R.AL = m.Or8(m.R.AL, m.R.AL);        // 0C55 0AC0        or AL,AL
            if (m.SignFlag) goto L_0CC3;            // 0C57 786A        js 0CC3 (negative token)

            // positive token
            m.R.CX = m.R.AX;                        // 0C59 8BC8        mov CX,AX
            m.R.CH = 0;                               // 0C5B 32ED        xor CH,CH
            m.R.CX = m.Inc16(m.R.CX);                 // 0C5D 41          inc CX
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);        // 0C5E 2BE9        sub BP,CX

            // --- inner nibble loop @0C60 ---
        L_0C60:
            m.R.AL = m.Rd8(m.DS, m.R.SI);       // 0C60 8A04        mov AL,byte ptr DS:[SI]
            m.R.SI = (ushort)(m.R.SI + 1);       // 0C62 46          inc SI
            m.R.AH = m.R.AL;                        // 0C63 8AE0        mov AH,AL
            m.R.AL = m.And8(m.R.AL, m.R.DL);                  // 0C65 22C2        and AL,DL
            if (m.ZeroFlag) goto L_0C8C;            // 0C67 7423        je 0C8C (low nibble zero)
            m.R.AL = m.Add8(m.R.AL, m.R.DH);        // 0C69 02C6        add AL,DH
            m.Stosb();                                // 0C6B AA          stos ES:[DI],AL
            m.R.AH = m.Shr8(m.R.AH, 1);            // 0C6C D0EC        shr AH,1
            L_0C6E:
            m.R.AH = m.Shr8(m.R.AH, 1);            // 0C6E D0EC        shr AH,1
            m.R.AH = m.Shr8(m.R.AH, 1);            // 0C70 D0EC        shr AH,1
            m.R.AH = m.Shr8(m.R.AH, 1);            // 0C72 D0EC        shr AH,1
            if (m.ZeroFlag) goto L_0C91;            // 0C74 741B        je 0C91 (high nibble zero)
            m.R.AL = m.R.AH;                        // 0C76 8AC4        mov AL,AH
            m.R.AL = m.Add8(m.R.AL, m.R.DH);        // 0C78 02C6        add AL,DH
            m.Stosb();                                // 0C7A AA          stos ES:[DI],AL
            m.R.CX = (ushort)(m.R.CX - 1);            // 0C7B E2E3        loop 0C60 (no flags)
            if (m.R.CX != 0) goto L_0C60;

            // --- row-end funnel @0C7D ---
        L_0C7D:
            m.Or16(m.R.BP, m.R.BP);                 // 0C7D 0BED        or BP,BP
            if (!m.CarryFlag && !m.ZeroFlag) goto L_0C52; // 0C7F 77D1   ja 0C52 (BP > 0)
            m.R.BX = m.Dec16(m.R.BX);               // 0C81 4B          dec BX
            if (!m.ZeroFlag) goto L_0C47;            // 0C82 75C3        jne 0C47 (row loop -> prologue)
            // epilogue @0C84: cld, restore patchable modrm, ret far
            m.DirectionFlag = false;                 // 0C84 FC          cld
            m.Wr8(m.CS, 0x0C4F, 0xC7);             // 0C85 2EC6064F0CC7  mov byte CS:[0C4F],0xC7
            return;                                   // 0C8B CB          ret far

            // skip: low nibble was zero @0C8C
        L_0C8C:
            m.R.DI = m.Dec16(m.R.DI);              // 0C8C 4F          dec DI
            m.R.AH = m.Shr8(m.R.AH, 1);            // 0C8D D0EC        shr AH,1
            if (!m.ZeroFlag) goto L_0C6E;           // 0C8F 75DD        jne 0C6E (re-enter shr x4 at 2nd shr)
            // falls into 0C91
        L_0C91:
            m.R.DI = m.Dec16(m.R.DI);              // 0C91 4F          dec DI
            m.R.CX = (ushort)(m.R.CX - 1);         // 0C92 E2CC        loop 0C60
            if (m.R.CX != 0) goto L_0C60;
            goto L_0C7D;                             // 0C94 EBE7        jmp 0C7D

            // neg skip @0C96: token was 0 after <<1... (shl CX,1; sub DI,CX)
        L_0C96:
            m.R.CX = m.Shl16(m.R.CX, 1);           // 0C96 D1E1        shl CX,1
            m.R.DI = m.Sub16(m.R.DI, m.R.CX);       // 0C98 2BF9        sub DI,CX
            m.Or16(m.R.BP, m.R.BP);                 // 0C9A 0BED        or BP,BP
            if (!m.CarryFlag && !m.ZeroFlag) goto L_0C52; // 0C9C 77B4   ja 0C52
            goto L_0CB8;                             // 0C9E EB18        jmp 0CB8

            // neg skip @0CA1: high nibble zero — backward fill loop
        L_0CA1:
            m.R.AL = m.R.AH;                        // 0CA1 8AC4        mov AL,AH
            m.R.AL = m.Add8(m.R.AL, m.R.DH);        // 0CA3 02C6        add AL,DH
            // self-loop @0CA5: fill CX pixels, DI advances backward
        L_0CA5:
            m.R.DI = m.Dec16(m.R.DI);              // 0CA5 4F          dec DI
            m.Stosb();                                // 0CA6 AA          stos ES:[DI],AL
            m.R.CX = (ushort)(m.R.CX - 1);            // 0CA7 E2FC        loop 0CA5
            if (m.R.CX != 0) goto L_0CA5;
            m.Or16(m.R.BP, m.R.BP);                 // 0CA9 0BED        or BP,BP
            if (!m.CarryFlag && !m.ZeroFlag) goto L_0C52; // 0CAB 77A5   ja 0C52
            goto L_0CB8;                             // 0CAD EB09        jmp 0CB8

            // neg skip @0CB0: AH was 0 — forward stos, backward DI
        L_0CB0:
            m.Stosb();                                // 0CB0 AA          stos ES:[DI],AL
            m.R.DI = m.Dec16(m.R.DI);              // 0CB1 4F          dec DI
            m.R.CX = (ushort)(m.R.CX - 1);            // 0CB2 E2FC        loop 0CB0
            if (m.R.CX != 0) goto L_0CB0;
            L_0CB4:
            m.Or16(m.R.BP, m.R.BP);                 // 0CB4 0BED        or BP,BP
            if (!m.CarryFlag && !m.ZeroFlag) goto L_0C52; // 0CB6 779A   ja 0C52
            // falls into 0CB8
        L_0CB8:
            m.R.BX = m.Dec16(m.R.BX);               // 0CB8 4B          dec BX
            if (!m.ZeroFlag) goto L_0C47;            // 0CB9 758C        jne 0C47 (row loop)
            // epilogue @0CBB
            m.DirectionFlag = false;                 // 0CBB FC          cld
            m.Wr8(m.CS, 0x0C4F, 0xC7);             // 0CBC 2EC6064F0CC7  mov byte CS:[0C4F],0xC7
            return;                                   // 0CC2 CB          ret far

            // --- negative token fill @0CC3 ---
        L_0CC3:
            m.R.CX = 0x0101;                          // 0CC3 B90101      mov CX,0x0101
            m.R.AH = m.Xor8(m.R.AH, m.R.AH);        // 0CC6 32E4        xor AH,AH
            m.R.CX = m.Sub16(m.R.CX, m.R.AX);        // 0CC8 2BC8        sub CX,AX
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);        // 0CCA 2BE9        sub BP,CX
            m.R.AL = m.Rd8(m.DS, m.R.SI);        // 0CCC 8A04        mov AL,byte ptr DS:[SI]
            m.R.SI = (ushort)(m.R.SI + 1);        // 0CCE 46          inc SI
            m.R.AX = m.Shl16(m.R.AX, 1);            // 0CCF D1E0        shl AX,1
            if (m.ZeroFlag) goto L_0C96;             // 0CD1 74C3        je 0C96
            m.R.AX = m.Shl16(m.R.AX, 1);            // 0CD3 D1E0        shl AX,1
            m.R.AX = m.Shl16(m.R.AX, 1);            // 0CD5 D1E0        shl AX,1
            m.R.AX = m.Shl16(m.R.AX, 1);            // 0CD7 D1E0        shl AX,1
            m.R.AL = m.Shr8(m.R.AL, 1);             // 0CD9 D0E8        shr AL,1
            if (m.ZeroFlag) goto L_0CA1;             // 0CDB 74C4        je 0CA1
            m.R.AL = m.Shr8(m.R.AL, 1);             // 0CDD D0E8        shr AL,1
            m.R.AL = m.Shr8(m.R.AL, 1);             // 0CDF D0E8        shr AL,1
            m.R.AL = m.Shr8(m.R.AL, 1);             // 0CE1 D0E8        shr AL,1
            m.R.AL = m.Add8(m.R.AL, m.R.DH);        // 0CE3 02C6        add AL,DH
            m.Or8(m.R.AH, m.R.AH);                  // 0CE5 0AE4        or AH,AH (flags only)
            if (m.ZeroFlag) goto L_0CB0;             // 0CE7 74C7        je 0CB0
            m.R.AH = m.Add8(m.R.AH, m.R.DH);        // 0CE9 02E6        add AH,DH
            m.R.DI = m.Dec16(m.R.DI);               // 0CEB 4F          dec DI
            (m.R.AH, m.R.AL) = (m.R.AL, m.R.AH);    // 0CEC 86E0        xchg AH,AL
            m.RepStosw();                            // 0CEE F3AB        rep stosw ES:[DI],AX
            m.R.DI = m.Inc16(m.R.DI);               // 0CF0 47          inc DI
            goto L_0CB4;                             // 0CF1 EBC1        jmp 0CB4 (funnel)
        }
    }

    // ====================================================================
    // 1CFC:0CF7 — 4bpp nibble unpacker with backwards (DF=1) pixel stores.
    // Single entry. Prologue converts the caller's AX (pixels/row) and DI
    // into scale slots [0CF3]/[0D4F]/[0D7F]/[0D92]/[0193], then runs a
    // static row loop (loop 0D4E) over CX rows.
    // ====================================================================
    public static void Rle0CF7(Machine16 m)
    {
        // --- prologue @0CF7 ---
        m.Wr8(m.CS, 0x0193, m.R.CH);           // 0CF7 2E882E9301      mov byte CS:[0193],CH
        m.R.CH = m.Xor8(m.R.CH, m.R.CH);        // 0CFC 32ED           xor CH,CH
        m.R.AX = m.And16(m.R.AX, 0x03FF);      // 0CFE 25FF03          and AX,0x03FF (pixels/row)
        m.Wr16(m.CS, 0x0CF3, m.R.AX);          // 0D01 2EA3F30C        mov word CS:[0CF3],AX
        m.R.AX = m.R.DI;                        // 0D05 8BC7           mov AX,DI
        m.R.DI = m.And16(m.R.DI, 0x01FF);      // 0D07 81E7FF01        and DI,0x01FF
        m.R.DI = m.Add16(m.R.DI, 3);            // 0D0B 83C703          add DI,3
        m.R.DI = (ushort)(m.R.DI >> 2);         // 0D0E C1EF02          shr DI,2
        m.R.DI = m.Shl16(m.R.DI, 1);            // 0D11 D1E7           shl DI,1
        m.Wr16(m.CS, 0x0D4F, m.R.DI);          // 0D13 2E893E4F0D      mov word CS:[0D4F],DI
        m.Wr8(m.CS, 0x0D7F, 0xC7);              // 0D18 2EC6067F0DC7   mov byte CS:[0D7F],0xC7
        m.And16(m.R.AX, 0x2000);                 // 0D1E A90020         test AX,0x2000 (flags only)
        if (!m.ZeroFlag)                         // 0D21 7409           je 0D2C
        {
            m.Wr8(m.CS, 0x0D7F, 0xEF);          // 0D23 2EC6067F0DEF   mov byte CS:[0D7F],0xEF
            m.R.BX = m.Add16(m.R.BX, m.R.CX);   // 0D29 03D9           add BX,CX
            m.R.BX = m.Dec16(m.R.BX);            // 0D2B 4B             dec BX
        }
        m.Wr8(m.CS, 0x0D92, 0x47);              // 0D2C 2EC606920D47   mov byte CS:[0D92],0x47 (inc DI)
        m.And16(m.R.AX, 0x4000);                 // 0D32 A90040         test AX,0x4000 (flags only)
        if (!m.ZeroFlag)                         // 0D35 740D           je 0D44
        {
            m.Wr8(m.CS, 0x0D92, 0x4F);          // 0D37 2EC606920D4F   mov byte CS:[0D92],0x4F (dec DI)
            m.R.DX = m.Add16(m.R.DX, m.Rd16(m.CS, 0x0CF3)); // 0D3D 2E0316F30C  add DX,word CS:[0CF3]
            m.R.DX = m.Dec16(m.R.DX);            // 0D42 4A             dec DX
            m.DirectionFlag = true;                // 0D43 FD             std
        }
        m.R.DI = ScreenOffsetFromCoords(m);    // 0D44 E852FE         call 0B99 -> DI
        m.R.BX = 0;                               // 0D47 33DB           xor BX,BX
        m.Wr16(m.CS, 0x0CF5, m.R.BX);          // 0D49 2E891EF50C      mov word CS:[0CF5],BX

        // --- row head @0D4E (static row loop: loop 0D4E @0D8E) ---
    L_0D4E:
        m.R.AX = m.Rd16(m.CS, 0x0D4F);        // 0D4E B80200         mov AX,imm16 — imm field IS slot [0D4F]
        m.Push16(m.R.SI);                       // 0D51 56             push SI
        // 0D52 F6E7 mul BH (8-bit): AX = AL*BH; CF=OF=(AX>0xFF); ZF/SF untouched
        {
            uint p = (uint)m.R.AL * m.R.BH;
            m.R.AX = (ushort)p;
            bool high = p > 0xFF;
            m.CarryFlag = high;
            m.OverflowFlag = high;
        }
        m.R.SI = m.Add16(m.R.SI, m.R.AX);    // 0D54 03F0           add SI,AX
        m.Push16(m.R.DI);                       // 0D56 57             push DI
        m.Push16(m.R.CX);                       // 0D57 51             push CX
        m.R.DX = m.Xor16(m.R.DX, m.R.DX);    // 0D58 33D2           xor DX,DX
        m.R.BX = m.R.SI;                        // 0D5A 8BDE           mov BX,SI
        m.R.CX = m.Rd16(m.CS, 0x0CF3);        // 0D5C 2E8B0EF30C      mov CX,word CS:[0CF3]
        m.R.AH = m.Rd8(m.CS, 0x0193);        // 0D61 2E8A269301      mov AH,byte CS:[0193]

        // --- pixel loop @0D66 (DF=1: stos decrements DI) ---
    L_0D66:
        m.R.AL = m.R.DH;                        // 0D66 8AC6           mov AL,DH
        m.R.AL = m.Shr8(m.R.AL, 1);            // 0D68 D0E8           shr AL,1 (CF = bit0 of DH)
        m.Xlat();                                 // 0D6A D7             xlat (AL = DS:[BX+AL])
        if (!m.CarryFlag) goto L_0D70;         // 0D6B 7303           jae 0D70 (CF=0: skip shr AL,4)
        m.R.AL = m.Shr8(m.R.AL, 4);             // 0D6D C0E804         shr AL,4
    L_0D70:
        m.R.AL = m.And8(m.R.AL, 0x0F);          // 0D70 240F           and AL,0x0F
        if (m.ZeroFlag) goto L_0D92;            // 0D72 741E           je 0D92 (zero nibble path)
        m.R.AL = m.Add8(m.R.AL, m.R.AH);        // 0D74 02C4           add AL,AH
        m.Stosb();                                // 0D76 AA             stos ES:[DI],AL (DF=1 -> DI--)
        m.R.DX = m.Add16(m.R.DX, m.R.BP);     // 0D77 03D5           add DX,BP
        m.R.CX = (ushort)(m.R.CX - 1);            // 0D79 E2EB           loop 0D66 (no flags)
        if (m.R.CX != 0) goto L_0D66;

        // --- epilogue @0D7B ---
    L_0D7B:
        m.R.CX = m.Pop16();                       // 0D7B 59             pop CX
        m.R.DI = m.Pop16();                       // 0D7C 5F             pop DI
        m.R.SI = m.Pop16();                       // 0D7D 5E             pop SI
        PatchableAddSubDiImm16(m, 0x0D7F, 0x0D80); // 0D7E 81C74001     add/sub DI,0x0140 (modrm @[0D7F], imm @[0D80])
        m.R.BX = m.Rd16(m.CS, 0x0CF5);        // 0D82 2E8B1EF50C      mov BX,word CS:[0CF5]
        m.R.BX = m.Add16(m.R.BX, m.R.BP);     // 0D87 03DD           add BX,BP
        m.Wr16(m.CS, 0x0CF5, m.R.BX);          // 0D89 2E891EF50C      mov word CS:[0CF5],BX
        m.R.CX = (ushort)(m.R.CX - 1);            // 0D8E E2BE           loop 0D4E (static row loop)
        if (m.R.CX != 0) goto L_0D4E;
        m.DirectionFlag = false;                 // 0D90 FC             cld
        return;                                   // 0D91 CB             ret far

        // --- zero-nibble path @0D92: patchable byte [0D92] = 47 (inc DI) or 4F (dec DI) ---
    L_0D92:
        {
            byte patch = m.Rd8(m.CS, 0x0D92);
            if (patch == 0x47) m.R.DI = m.Inc16(m.R.DI);      // 0D92 47  inc DI
            else if (patch == 0x4F) m.R.DI = m.Dec16(m.R.DI); // 0D92 4F  dec DI
            else throw new NotSupportedException($"1CFC:0CF7 zero path @0D92: unexpected patch byte {patch:X2}");
        }
        m.R.DX = m.Add16(m.R.DX, m.R.BP);     // 0D93 03D5           add DX,BP
        m.R.CX = (ushort)(m.R.CX - 1);            // 0D95 E2CF           loop 0D66
        if (m.R.CX != 0) goto L_0D66;
        goto L_0D7B;                             // 0D97 EBE2           jmp 0D7B (epilogue)
    }

    // ====================================================================
    // 1CFC:0D99 — RLE dispatcher. DI<0 selects the negative path (0C47/0BBC
    // family with backwards row advance); DI>=0 selects the positive path
    // (12BC family, or 0CF7 when DI bits 13-14 are set).
    // ====================================================================
    public static void Dispatch0D99(Machine16 m)
    {
        m.Or16(m.R.DI, m.R.DI);              // 0D99 0BFF           or DI,DI
        if (m.SignFlag) goto L_0DC3;           // 0D9B 7826           js 0DC3 (negative DI)

        // --- positive path ---
        m.R.AX = m.R.DI;                        // 0D9D 8BC7           mov AX,DI
        m.R.BP = 0x0100;                        // 0D9F BD0001         mov BP,0x0100 (flows into 0CF7 pixel loop)
        m.And16(m.R.AX, 0x6000);              // 0DA2 A90060         test AX,0x6000 (flags only)
        if (m.ZeroFlag) goto L_0DAA;           // 0DA5 7403           je 0DAA
        goto L_0CF7_ENTRY;                       // 0DA7 E94DFF         jmp near 0CF7
        // (0CF7 entry handled below via managed call)

    L_0DAA:
        m.R.AX = m.And16(m.R.AX, 0x01FF);   // 0DAA 25FF01         and AX,0x01FF
        m.R.AX = m.Add16(m.R.AX, 3);            // 0DAD 050300         add AX,3
        m.R.AX = (ushort)(m.R.AX >> 2);        // 0DB0 C1E802         shr AX,2
        m.Wr16(m.CS, 0x12BD, m.R.AX);          // 0DB3 2EA3BD12         mov word CS:[12BD],AX
        m.R.DI = ScreenOffsetFromCoords(m);    // 0DB7 E8DFFD         call 0B99 -> DI
        m.R.DH = m.R.CH;                        // 0DBA 8AF5           mov DH,CH
        m.R.CH = m.Xor8(m.R.CH, m.R.CH);      // 0DBC 32ED           xor CH,CH
        m.R.DL = 0x0F;                            // 0DBE B20F           mov DL,0x0F
        goto L_12BC_ENTRY;                       // 0DC0 E9F904         jmp near 12BC

        // --- negative path @0DC3 ---
    L_0DC3:
        m.R.AX = m.R.DI;                        // 0DC3 8BC7           mov AX,DI
        m.R.AX = m.And16(m.R.AX, 0x1FFF);   // 0DC5 25FF1F         and AX,0x1FFF
        m.Wr16(m.CS, 0x0CF3, m.R.AX);          // 0DC8 2EA3F30C         mov word CS:[0CF3],AX
        m.R.AX = m.Add16(m.R.AX, 3);            // 0DCC 050300         add AX,3
        m.R.AX = (ushort)(m.R.AX >> 2);        // 0DCF C1E802         shr AX,2
        m.R.AX = m.Shl16(m.R.AX, 1);            // 0DD2 D1E0           shl AX,1
        m.R.BP = m.R.AX;                        // 0DD4 8BE8           mov BP,AX
        m.R.AX = m.R.DI;                        // 0DD6 8BC7           mov AX,DI (reload original DI)
        m.R.DI = ScreenOffsetFromCoords(m);    // 0DD8 E8BEFD         call 0B99 -> DI (AX preserved)
        m.R.DH = m.R.CH;                        // 0DDB 8AF5           mov DH,CH
        m.R.CH = m.Xor8(m.R.CH, m.R.CH);      // 0DDD 32ED           xor CH,CH
        m.R.DL = 0x0F;                            // 0DDF B20F           mov DL,0x0F
        m.R.BX = m.R.CX;                        // 0DE1 8BD9           mov BX,CX (row count)
        m.And16(m.R.AX, 0x4000);              // 0DE3 A90040         test AX,0x4000 (flags only)
        if (!m.ZeroFlag) goto L_0E0D;           // 0DE6 7525           jne 0E0D (bit14 set -> 0C47 family)

        m.Wr16(m.CS, 0x0BBD, m.R.BP);          // 0DE8 2E892EBD0B       mov word CS:[0BBD],BP
        m.And16(m.R.AX, 0x2000);              // 0DED A90020         test AX,0x2000 (flags only)
        if (m.ZeroFlag) goto L_0E0A;           // 0DF0 7418           je 0E0A
        m.Wr8(m.CS, 0x0BC4, 0xEF);              // 0DF2 2EC606C40BEF     mov byte CS:[0BC4],0xEF (patch -> sub DI)
        DiDance(m);                                // 0DF8-0E08          DI += (BL-1)*320
    L_0E0A:
        goto L_0BC7_ENTRY;                       // 0E0A E9BAFD         jmp near 0BC7 (token loop)

    L_0E0D:
        m.Wr16(m.CS, 0x0C48, m.R.BP);          // 0E0D 2E892E480C       mov word CS:[0C48],BP
        m.And16(m.R.AX, 0x2000);              // 0E12 A90020         test AX,0x2000 (flags only)
        if (m.ZeroFlag) goto L_0E2F;           // 0E15 7418           je 0E2F
        m.Wr8(m.CS, 0x0C4F, 0xEF);              // 0E17 2EC6064F0CEF     mov byte CS:[0C4F],0xEF (patch -> sub DI)
        DiDance(m);                                // 0E1D-0E2D          DI += (BL-1)*320
    L_0E2F:
        m.R.DI = m.Add16(m.R.DI, m.Rd16(m.CS, 0x0CF3)); // 0E2F 2E033EF30C  add DI,word CS:[0CF3]
        m.R.DI = m.Dec16(m.R.DI);               // 0E34 4F             dec DI
        m.DirectionFlag = true;                // 0E35 FD             std
        goto L_0C52_ENTRY;                       // 0E36 E919FE         jmp near 0C52 (token loop)

        // The three `jmp near` targets are managed calls:
    L_0CF7_ENTRY:
        Rle0CF7(m);
        return;                                   // 0CF7 ... ret far (returns to 0D99's caller)
    L_12BC_ENTRY:
        Rle12BC(m);
        return;
    L_0BC7_ENTRY:
        Rle0BBC(m, 0x0BC7);
        return;
    L_0C52_ENTRY:
        Rle0C47(m, 0x0C52);
        return;
    }

    // DiDance (0D99 neg path, two identical copies @0DF8 and @0E1D):
    // AH=BL; dec AH; CH=AH; CL=0; AL=CL; shr CX,1 x2; DI+=AX; DI+=CX
    // net effect: DI += (BL-1)*320. Flags during the dance are unobservable
    // (overwritten before any read), but modelled faithfully anyway.
    private static void DiDance(Machine16 m)
    {
        m.R.AH = m.R.BL;                        // mov AH,BL
        m.R.AH = m.Dec8(m.R.AH);                 // dec AH
        m.R.CH = m.R.AH;                        // mov CH,AH
        m.R.CL = m.Xor8(m.R.CL, m.R.CL);        // xor CL,CL
        m.R.AL = m.R.CL;                        // mov AL,CL
        m.R.CX = m.Shr16(m.R.CX, 1);            // shr CX,1
        m.R.CX = m.Shr16(m.R.CX, 1);            // shr CX,1
        m.R.DI = m.Add16(m.R.DI, m.R.AX);      // add DI,AX
        m.R.DI = m.Add16(m.R.DI, m.R.CX);      // add DI,CX
    }

    // ====================================================================
    // 1CFC:0E3F — clipped RLE decoder W1 (positive/negative token streams,
    // row loop re-enters the prologue via `jne near 0E3F`).
    // ====================================================================
    public static void Rle0E3F(Machine16 m)
    {
        for (;;)
        {
            // --- prologue @0E3F (re-entered per row) ---
            m.R.BP = m.Rd16(m.CS, 0x0E3B);   // 0E3F 2E8B2E3B0E       mov BP,word CS:[0E3B]
            m.R.BP = m.Shr16(m.R.BP, 1);            // 0E44 D1ED           shr BP,1
            m.Push16(m.FlagRegister16);              // 0E46 9C               pushf
            if (m.R.CX == 0) goto L_0E51;      // 0E47 E308             jcxz 0E51
            m.Or8(m.R.DL, m.R.DL);                 // 0E49 0AD2           or DL,DL
            if (m.SignFlag) goto L_0E7A;      // 0E4B 782D             js 0E7A (negative)
            goto L_0E5D;                        // 0E4D EB0E             jmp 0E5D

            // positive token loop: merge head @0E4F
        L_0E4F:
            m.R.SI = m.Add16(m.R.SI, m.R.CX);   // 0E4F 03F1           add SI,CX
        L_0E51:
            m.R.AL = m.Lodsb();                 // 0E51 AC               lods AL
            m.R.AH = m.Xor8(m.R.AH, m.R.AH);   // 0E52 32E4           xor AH,AH
            m.R.DL = m.R.AL;                      // 0E54 8AD0           mov DL,AL
            m.Or8(m.R.AL, m.R.AL);                // 0E56 0AC0           or AL,AL
            if (m.SignFlag) goto L_0E74;     // 0E58 781A             js 0E74 (negative token)
            m.R.CX = m.R.AX;                      // 0E5A 8BC8           mov CX,AX
            m.R.CX = m.Inc16(m.R.CX);            // 0E5C 41               inc CX
        L_0E5D:
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);   // 0E5D 2BE9           sub BP,CX
            if (!m.CarryFlag) goto L_0E4F;      // 0E5F 73EE             jae 0E4F (BP >= CX: consume token)

            // positive exhausted @0E61
            m.R.CX = m.Add16(m.R.CX, m.R.BP);   // 0E61 03CD           add CX,BP
            m.R.SI = m.Add16(m.R.SI, m.R.CX);   // 0E63 03F1           add SI,CX
            m.R.CX = m.R.BP;                      // 0E65 8BCD           mov CX,BP
            m.R.CX = m.Sub16(0, m.R.CX);         // 0E67 F7D9           neg CX
            m.R.BP = m.Rd16(m.CS, 0x0E3D);   // 0E69 2E8B2E3D0E       mov BP,word CS:[0E3D]
            m.FlagRegister16 = m.Pop16();         // 0E6E 9D               popf
            if (!m.CarryFlag) goto L_0E9E;      // 0E6F 732D             jae 0E9E
            m.R.AL = m.Lodsb();                 // 0E71 AC               lods AL
            goto L_0E8F;                        // 0E72 EB1B             jmp 0E8F

            // negative token loop @0E74
        L_0E74:
            m.R.CX = 0x0101;                       // 0E74 B90101         mov CX,0x0101
            m.R.CX = m.Sub16(m.R.CX, m.R.AX);   // 0E77 2BC8           sub CX,AX
            m.R.SI = (ushort)(m.R.SI + 1);      // 0E79 46               inc SI
        L_0E7A:
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);   // 0E7A 2BE9           sub BP,CX
            if (!m.CarryFlag) goto L_0E51;       // 0E7C 73D3             jae 0E51 (merge to lods — skips add SI,CX)

            // negative exhausted @0E7E
            m.R.AH = m.Xor8(m.R.AH, m.R.AH);   // 0E7E 32E4           xor AH,AH
            m.R.CX = m.R.BP;                      // 0E80 8BCD           mov CX,BP
            m.R.CX = m.Sub16(0, m.R.CX);        // 0E82 F7D9           neg CX
            m.R.BP = m.Rd16(m.CS, 0x0E3D);   // 0E84 2E8B2E3D0E       mov BP,word CS:[0E3D]
            m.FlagRegister16 = m.Pop16();         // 0E89 9D               popf
            if (!m.CarryFlag) goto L_0E9E;      // 0E8A 7312             jae 0E9E
            m.R.AL = m.Rd8(m.DS, (ushort)(m.R.SI - 1)); // 0E8C 8A44FF     mov AL,byte DS:[SI-1]

            // nibble emit @0E8F
        L_0E8F:
            m.R.AL = m.Shr8(m.R.AL, 4);         // 0E8F C0E804         shr AL,4
            if (m.ZeroFlag) goto L_0E99;        // 0E92 7405           je 0E99
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 0E94 02C6           add AL,DH
            m.Wr8(m.ES, m.R.DI, m.R.AL);        // 0E96 268805         mov byte ES:[DI],AL
        L_0E99:
            m.R.DI = m.Inc16(m.R.DI);          // 0E99 47               inc DI
            m.R.CX = m.Dec16(m.R.CX);           // 0E9A 49               dec CX
            m.R.BP = m.Dec16(m.R.BP);           // 0E9B 4D               dec BP
            if (m.ZeroFlag) goto L_0ED9;        // 0E9C 743B             je 0ED9 (row end when BP==0)

            // head @0E9E (NO pushf — unlike the prologue)
        L_0E9E:
            m.R.BP = m.Shr16(m.R.BP, 1);       // 0E9E D1ED           shr BP,1
            if (m.R.CX == 0) goto L_0EA9;      // 0EA0 E307             jcxz 0EA9
            m.Or8(m.R.DL, m.R.DL);              // 0EA2 0AD2           or DL,DL
            if (!m.SignFlag) goto L_0EB5;       // 0EA4 790F             jns 0EB5
            goto L_0EFC;                        // 0EA6 EB54             jmp 0EFC (negative inner)
            // 0EA8 90 nop
            // token loop (head path) @0EA9
        L_0EA9:
            m.R.AL = m.Lodsb();                 // 0EA9 AC               lods AL
            m.R.AH = m.Xor8(m.R.AH, m.R.AH);   // 0EAA 32E4           xor AH,AH
            m.R.DL = m.R.AL;                      // 0EAC 8AD0           mov DL,AL
            m.Or8(m.R.AL, m.R.AL);                // 0EAE 0AC0           or AL,AL
            if (m.SignFlag) goto L_0EF6;        // 0EB0 7844             js 0EF6 (negative token)
            m.R.CX = m.R.AX;                      // 0EB2 8BC8           mov CX,AX
            m.R.CX = m.Inc16(m.R.CX);           // 0EB4 41               inc CX
        L_0EB5:
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);   // 0EB5 2BE9           sub BP,CX
            if (!m.CarryFlag) goto L_0EBD;      // 0EB7 7304             jae 0EBD (inner pixel loop)
            m.R.CX = m.Add16(m.R.CX, m.R.BP);   // 0EB9 03CD           add CX,BP
            if (m.ZeroFlag) goto L_0ED5;        // 0EBB 7418             je 0ED5

            // inner pixel loop @0EBD
        L_0EBD:
            m.R.AL = m.Lodsb();                 // 0EBD AC               lods AL
            m.R.AH = m.R.AL;                      // 0EBE 8AE0           mov AH,AL
            m.R.AL = m.And8(m.R.AL, 0x0F);     // 0EC0 240F           and AL,0x0F
            if (m.ZeroFlag) goto L_0EEC;        // 0EC2 7428             je 0EEC
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 0EC4 02C6           add AL,DH
            m.Stosb();                             // 0EC6 AA             stos ES:[DI],AL
            m.R.AH = m.Shr8(m.R.AH, 1);         // 0EC7 D0EC           shr AH,1
            L_0EC9:
            m.R.AH = m.Shr8(m.R.AH, 3);         // 0EC9 C0EC03         shr AH,3
            if (m.ZeroFlag) goto L_0EF1;        // 0ECC 7423             je 0EF1
            m.R.AL = m.R.AH;                      // 0ECE 8AC4           mov AL,AH
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 0ED0 02C6           add AL,DH
            m.Stosb();                             // 0ED2 AA             stos ES:[DI],AL
            m.R.CX = (ushort)(m.R.CX - 1);     // 0ED3 E2E8           loop 0EBD
            if (m.R.CX != 0) goto L_0EBD;

            // funnel @0ED5
        L_0ED5:
            m.Or16(m.R.BP, m.R.BP);            // 0ED5 0BED           or BP,BP
            if (!m.SignFlag) goto L_0EA9;       // 0ED7 79D0             jns 0EA9 (BP >= 0: next token)
            // row end @0ED9
        L_0ED9:
            m.R.CX = m.R.BP;                      // 0ED9 8BCD           mov CX,BP
            m.R.CX = m.Sub16(0, m.R.CX);       // 0EDB F7D9           neg CX
            m.R.DI = m.Sub16(m.R.DI, m.Rd16(m.CS, 0x0E3D)); // 0EDD 2E2B3E3D0E  sub DI,word CS:[0E3D]
            m.R.DI = m.Add16(m.R.DI, 0x0140);  // 0EE2 81C74001       add DI,0x0140
            m.R.BX = m.Dec16(m.R.BX);            // 0EE6 4B               dec BX
            if (!m.ZeroFlag) continue;           // 0EE7 0F8554FF         jne near 0E3F (row loop -> prologue)
            return;                              // 0EEB CB               ret far

            // skip @0EEC: re-enters the shr AH,1 chain mid-body
        L_0EEC:
            m.R.DI = m.Inc16(m.R.DI);          // 0EEC 47               inc DI
            m.R.AH = m.Shr8(m.R.AH, 1);        // 0EED D0EC           shr AH,1
            if (!m.ZeroFlag) goto L_0EC9;       // 0EEF 75D8             jne 0EC9 (2nd shr of the pair)
            // falls into 0EF1
        L_0EF1:
            m.R.DI = m.Inc16(m.R.DI);          // 0EF1 47               inc DI
            m.R.CX = (ushort)(m.R.CX - 1);     // 0EF2 E2C9           loop 0EBD
            if (m.R.CX != 0) goto L_0EBD;
            goto L_0ED5;                        // 0EF4 EBDF             jmp 0ED5

            // negative fill @0EF6
        L_0EF6:
            m.R.CX = 0x0101;                       // 0EF6 B90101         mov CX,0x0101
            m.R.CX = m.Sub16(m.R.CX, m.R.AX);   // 0EF9 2BC8           sub CX,AX
            m.R.SI = (ushort)(m.R.SI + 1);      // 0EFB 46               inc SI
        L_0EFC:
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);   // 0EFC 2BE9           sub BP,CX
            if (!m.CarryFlag) goto L_0F04;       // 0EFE 7304             jae 0F04
            m.R.CX = m.Add16(m.R.CX, m.R.BP);   // 0F00 03CD           add CX,BP
            if (m.ZeroFlag) goto L_0F1F;        // 0F02 741B             je 0F1F
        L_0F04:
            m.R.AL = m.Rd8(m.DS, (ushort)(m.R.SI - 1)); // 0F04 8A44FF     mov AL,byte DS:[SI-1]
            m.R.AX = m.Shl16(m.R.AX, 1);         // 0F07 D1E0           shl AX,1
            if (m.ZeroFlag) goto L_0F25;        // 0F09 741A             je 0F25
            m.R.AX = m.Shl16(m.R.AX, 3);        // 0F0B C1E003         shl AX,3
            m.R.AL = m.Shr8(m.R.AL, 1);          // 0F0E D0E8           shr AL,1
            if (m.ZeroFlag) goto L_0F2B;        // 0F10 7419             je 0F2B
            m.R.AL = m.Shr8(m.R.AL, 3);          // 0F12 C0E803         shr AL,3
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 0F15 02C6           add AL,DH
            m.Or8(m.R.AH, m.R.AH);               // 0F17 0AE4           or AH,AH (flags only)
            if (m.ZeroFlag) goto L_0F35;        // 0F19 741A             je 0F35
            m.R.AH = m.Add8(m.R.AH, m.R.DH);   // 0F1B 02E6           add AH,DH
            m.RepStosw();                          // 0F1D F3AB           rep stosw ES:[DI],AX
            // funnel @0F1F
        L_0F1F:
            m.Or16(m.R.BP, m.R.BP);            // 0F1F 0BED           or BP,BP
            if (m.SignFlag) goto L_0ED9;        // 0F21 78B6             js 0ED9 (row end)
            goto L_0EA9;                        // 0F23 EB84             jmp 0EA9

            // neg skip @0F25
        L_0F25:
            m.R.CX = m.Shl16(m.R.CX, 1);       // 0F25 D1E1           shl CX,1
            m.R.DI = m.Add16(m.R.DI, m.R.CX);   // 0F27 03F9           add DI,CX
            goto L_0F1F;                        // 0F29 EBF4             jmp 0F1F
            // neg skip @0F2B: backward fill loop
        L_0F2B:
            m.R.AL = m.R.AH;                      // 0F2B 8AC4           mov AL,AH
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 0F2D 02C6           add AL,DH
        L_0F2F:
            m.R.DI = m.Inc16(m.R.DI);          // 0F2F 47               inc DI
            m.Stosb();                             // 0F30 AA             stos ES:[DI],AL
            m.R.CX = (ushort)(m.R.CX - 1);     // 0F31 E2FC           loop 0F2F
            if (m.R.CX != 0) goto L_0F2F;
            goto L_0F1F;                        // 0F33 EBEA             jmp 0F1F
            // neg skip @0F35
        L_0F35:
            m.Stosb();                             // 0F35 AA             stos ES:[DI],AL
            m.R.DI = m.Inc16(m.R.DI);          // 0F36 47               inc DI
            m.R.CX = (ushort)(m.R.CX - 1);     // 0F37 E2FC           loop 0F35
            if (m.R.CX != 0) goto L_0F35;
            goto L_0F1F;                        // 0F39 EBE4             jmp 0F1F
        }
    }

    // ====================================================================
    // 1CFC:0F3B — clipped RLE decoder W2 sibling of 0E3F. Same token shape
    // but several branch polarities differ (see 0FA4 jne vs 0E9C je, and
    // 1420 jne vs 1493 je in the 13B2/1425 families). Row loop re-enters
    // the prologue via `jne near 0F3B`.
    // ====================================================================
    public static void Rle0F3B(Machine16 m)
    {
        for (;;)
        {
            // --- prologue @0F3B (re-entered per row) ---
            m.R.BP = m.Rd16(m.CS, 0x0E3B);   // 0F3B 2E8B2E3B0E       mov BP,word CS:[0E3B]
            m.Or16(m.R.BP, m.R.BP);              // 0F40 0BED           or BP,BP
            if (!m.ZeroFlag) goto L_0F4C;       // 0F42 7508             jne 0F4C
            m.R.BP = m.Rd16(m.CS, 0x0E3D);   // 0F44 2E8B2E3D0E       mov BP,word CS:[0E3D]
            goto L_0FAE;                       // 0F49 EB63             jmp 0FAE
            // 0F4B 90 nop
        L_0F4C:
            m.R.BP = m.Shr16(m.R.BP, 1);       // 0F4C D1ED           shr BP,1
            m.Push16(m.FlagRegister16);           // 0F4E 9C               pushf
            if (m.R.CX == 0) goto L_0F59;      // 0F4F E308             jcxz 0F59
            m.Or8(m.R.DL, m.R.DL);                // 0F51 0AD2           or DL,DL
            if (m.SignFlag) goto L_0F82;        // 0F53 782D             js 0F82 (negative)
            goto L_0F65;                        // 0F55 EB0E             jmp 0F65

            // positive token loop: merge head @0F57
        L_0F57:
            m.R.SI = m.Add16(m.R.SI, m.R.CX);   // 0F57 03F1           add SI,CX
        L_0F59:
            m.R.AL = m.Lodsb();                 // 0F59 AC               lods AL
            m.R.AH = m.Xor8(m.R.AH, m.R.AH);   // 0F5A 32E4           xor AH,AH
            m.R.DL = m.R.AL;                      // 0F5C 8AD0           mov DL,AL
            m.Or8(m.R.AL, m.R.AL);                // 0F5E 0AC0           or AL,AL
            if (m.SignFlag) goto L_0F7C;        // 0F60 781A             js 0F7C (negative token)
            m.R.CX = m.R.AX;                      // 0F62 8BC8           mov CX,AX
            m.R.CX = m.Inc16(m.R.CX);           // 0F64 41               inc CX
        L_0F65:
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);   // 0F65 2BE9           sub BP,CX
            if (!m.CarryFlag) goto L_0F57;      // 0F67 73EE             jae 0F57 (consume token)

            // positive exhausted @0F69
            m.R.CX = m.Add16(m.R.CX, m.R.BP);   // 0F69 03CD           add CX,BP
            m.R.SI = m.Add16(m.R.SI, m.R.CX);   // 0F6B 03F1           add SI,CX
            m.R.CX = m.R.BP;                      // 0F6D 8BCD           mov CX,BP
            m.R.CX = m.Sub16(0, m.R.CX);        // 0F6F F7D9           neg CX
            m.R.BP = m.Rd16(m.CS, 0x0E3D);   // 0F71 2E8B2E3D0E       mov BP,word CS:[0E3D]
            m.FlagRegister16 = m.Pop16();          // 0F76 9D               popf
            if (!m.CarryFlag) goto L_0FAE;      // 0F77 7335             jae 0FAE
            m.R.AL = m.Lodsb();                 // 0F79 AC               lods AL
            goto L_0F97;                        // 0F7A EB1B             jmp 0F97

            // negative token loop @0F7C
        L_0F7C:
            m.R.CX = 0x0101;                       // 0F7C B90101         mov CX,0x0101
            m.R.CX = m.Sub16(m.R.CX, m.R.AX);   // 0F7F 2BC8           sub CX,AX
            m.R.SI = (ushort)(m.R.SI + 1);      // 0F81 46               inc SI
        L_0F82:
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);   // 0F82 2BE9           sub BP,CX
            if (!m.CarryFlag) goto L_0F59;       // 0F84 73D3             jae 0F59 (merge to lods)

            // negative exhausted @0F86
            m.R.AH = m.Xor8(m.R.AH, m.R.AH);   // 0F86 32E4           xor AH,AH
            m.R.CX = m.R.BP;                      // 0F88 8BCD           mov CX,BP
            m.R.CX = m.Sub16(0, m.R.CX);        // 0F8A F7D9           neg CX
            m.R.BP = m.Rd16(m.CS, 0x0E3D);   // 0F8C 2E8B2E3D0E       mov BP,word CS:[0E3D]
            m.FlagRegister16 = m.Pop16();          // 0F91 9D               popf
            if (!m.CarryFlag) goto L_0FAE;      // 0F92 731A             jae 0FAE
            m.R.AL = m.Rd8(m.DS, (ushort)(m.R.SI - 1)); // 0F94 8A44FF     mov AL,byte DS:[SI-1]

            // nibble emit @0F97
        L_0F97:
            m.R.AL = m.Shr8(m.R.AL, 4);         // 0F97 C0E804         shr AL,4
            if (m.ZeroFlag) goto L_0FA1;        // 0F9A 7405           je 0FA1
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 0F9C 02C6           add AL,DH
            m.Wr8(m.ES, m.R.DI, m.R.AL);         // 0F9E 268805         mov byte ES:[DI],AL
        L_0FA1:
            m.R.DI = m.Inc16(m.R.DI);          // 0FA1 47               inc DI
            m.R.CX = m.Dec16(m.R.CX);          // 0FA2 49               dec CX
            m.R.BP = m.Dec16(m.R.BP);          // 0FA3 4D               dec BP
            if (!m.ZeroFlag) goto L_0FAE;      // 0FA4 7508             jne 0FAE (INVERTED vs 0E9C je — REAL)
            m.R.BP = m.Rd16(m.CS, 0x0E39);   // 0FA6 2E8B2E390E       mov BP,word CS:[0E39]
            goto L_106A;                       // 0FAB E9BC00           jmp near 106A

            // head @0FAE (HAS pushf — unlike 0E9E/106A heads)
        L_0FAE:
            m.R.BP = m.Shr16(m.R.BP, 1);       // 0FAE D1ED           shr BP,1
            m.Push16(m.FlagRegister16);           // 0FB0 9C               pushf
            if (m.R.CX == 0) goto L_0FBA;      // 0FB1 E307             jcxz 0FBA
            m.Or8(m.R.DL, m.R.DL);                // 0FB3 0AD2           or DL,DL
            if (!m.SignFlag) goto L_0FC6;       // 0FB5 790F             jns 0FC6
            goto L_100C;                       // 0FB7 EB53             jmp 100C (negative inner)
            // 0FB9 90 nop
            // token loop (head path) @0FBA
        L_0FBA:
            m.R.AL = m.Lodsb();                 // 0FBA AC               lods AL
            m.R.AH = m.Xor8(m.R.AH, m.R.AH);   // 0FBB 32E4           xor AH,AH
            m.R.DL = m.R.AL;                      // 0FBD 8AD0           mov DL,AL
            m.Or8(m.R.AL, m.R.AL);                // 0FBF 0AC0           or AL,AL
            if (m.SignFlag) goto L_1006;        // 0FC1 7843             js 1006 (negative token)
            m.R.CX = m.R.AX;                      // 0FC3 8BC8           mov CX,AX
            m.R.CX = m.Inc16(m.R.CX);            // 0FC5 41               inc CX
        L_0FC6:
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);   // 0FC6 2BE9           sub BP,CX
            if (!m.CarryFlag) goto L_0FCE;      // 0FC8 7304             jae 0FCE (inner pixel loop)
            m.R.CX = m.Add16(m.R.CX, m.R.BP);   // 0FCA 03CD           add CX,BP
            if (m.ZeroFlag) goto L_0FE6;        // 0FCC 7418             je 0FE6

            // inner pixel loop @0FCE
        L_0FCE:
            m.R.AL = m.Lodsb();                 // 0FCE AC               lods AL
            m.R.AH = m.R.AL;                      // 0FCF 8AE0           mov AH,AL
            m.R.AL = m.And8(m.R.AL, 0x0F);     // 0FD1 240F           and AL,0x0F
            if (m.ZeroFlag) goto L_0FFC;        // 0FD3 7427             je 0FFC
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 0FD5 02C6           add AL,DH
            m.Stosb();                             // 0FD7 AA             stos ES:[DI],AL
            m.R.AH = m.Shr8(m.R.AH, 1);         // 0FD8 D0EC           shr AH,1
            L_0FDA:
            m.R.AH = m.Shr8(m.R.AH, 3);         // 0FDA C0EC03         shr AH,3
            if (m.ZeroFlag) goto L_1001;        // 0FDD 7422             je 1001
            m.R.AL = m.R.AH;                      // 0FDF 8AC4           mov AL,AH
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 0FE1 02C6           add AL,DH
            m.Stosb();                             // 0FE3 AA             stos ES:[DI],AL
            m.R.CX = (ushort)(m.R.CX - 1);     // 0FE4 E2E8           loop 0FCE
            if (m.R.CX != 0) goto L_0FCE;

            // funnel @0FE6
        L_0FE6:
            m.Or16(m.R.BP, m.R.BP);            // 0FE6 0BED           or BP,BP
            if (!m.SignFlag) goto L_0FBA;       // 0FE8 79D0             jns 0FBA (BP >= 0: next token)
            // row-end-ish @0FEA
            m.R.CX = m.R.BP;                      // 0FEA 8BCD           mov CX,BP
            m.R.CX = m.Sub16(0, m.R.CX);        // 0FEC F7D9           neg CX
            m.R.BP = m.Rd16(m.CS, 0x0E39);   // 0FEE 2E8B2E390E       mov BP,word CS:[0E39]
            m.R.AH = m.Xor8(m.R.AH, m.R.AH);   // 0FF3 32E4           xor AH,AH
            m.FlagRegister16 = m.Pop16();          // 0FF5 9D               popf
            if (!m.CarryFlag) goto L_106A;      // 0FF6 7372             jae 106A
            m.R.AL = m.Lodsb();                 // 0FF8 AC               lods AL
            goto L_105C;                        // 0FF9 EB61             jmp 105C
            // 0FFB 90 nop
            // skip @0FFC
        L_0FFC:
            m.R.DI = m.Inc16(m.R.DI);          // 0FFC 47               inc DI
            m.R.AH = m.Shr8(m.R.AH, 1);        // 0FFD D0EC           shr AH,1
            if (!m.ZeroFlag) goto L_0FDA;       // 0FFF 75D9             jne 0FDA (2nd shr of the pair)
            // falls into 1001
        L_1001:
            m.R.DI = m.Inc16(m.R.DI);          // 1001 47               inc DI
            m.R.CX = (ushort)(m.R.CX - 1);     // 1002 E2CA           loop 0FCE
            if (m.R.CX != 0) goto L_0FCE;
            goto L_0FE6;                        // 1004 EBE0             jmp 0FE6

            // negative fill @1006
        L_1006:
            m.R.CX = 0x0101;                       // 1006 B90101         mov CX,0x0101
            m.R.CX = m.Sub16(m.R.CX, m.R.AX);   // 1009 2BC8           sub CX,AX
            m.R.SI = (ushort)(m.R.SI + 1);      // 100B 46               inc SI
        L_100C:
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);   // 100C 2BE9           sub BP,CX
            if (!m.CarryFlag) goto L_1014;       // 100E 7304             jae 1014
            m.R.CX = m.Add16(m.R.CX, m.R.BP);   // 1010 03CD           add CX,BP
            if (m.ZeroFlag) goto L_1045;        // 1012 7431             je 1045
        L_1014:
            m.R.AL = m.Rd8(m.DS, (ushort)(m.R.SI - 1)); // 1014 8A44FF     mov AL,byte DS:[SI-1]
            m.R.AX = m.Shl16(m.R.AX, 1);         // 1017 D1E0           shl AX,1
            if (m.ZeroFlag) goto L_1031;        // 1019 7416             je 1031
            m.R.AX = m.Shl16(m.R.AX, 3);        // 101B C1E003         shl AX,3
            m.R.AL = m.Shr8(m.R.AL, 1);          // 101E D0E8           shr AL,1
            if (m.ZeroFlag) goto L_1037;        // 1020 7415             je 1037
            m.R.AL = m.Shr8(m.R.AL, 3);          // 1022 C0E803         shr AL,3
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 1025 02C6           add AL,DH
            m.Or8(m.R.AH, m.R.AH);               // 1027 0AE4           or AH,AH (flags only)
            if (m.ZeroFlag) goto L_1041;        // 1029 7416             je 1041
            m.R.AH = m.Add8(m.R.AH, m.R.DH);   // 102B 02E6           add AH,DH
            m.RepStosw();                          // 102D F3AB           rep stosw ES:[DI],AX
            goto L_1045;                        // 102F EB14             jmp 1045
            // neg skip @1031
        L_1031:
            m.R.CX = m.Shl16(m.R.CX, 1);       // 1031 D1E1           shl CX,1
            m.R.DI = m.Add16(m.R.DI, m.R.CX);   // 1033 03F9           add DI,CX
            goto L_1045;                        // 1035 EB0E             jmp 1045
            // neg skip @1037: backward fill loop
        L_1037:
            m.R.AL = m.R.AH;                      // 1037 8AC4           mov AL,AH
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 1039 02C6           add AL,DH
        L_103B:
            m.R.DI = m.Inc16(m.R.DI);          // 103B 47               inc DI
            m.Stosb();                             // 103C AA             stos ES:[DI],AL
            m.R.CX = (ushort)(m.R.CX - 1);     // 103D E2FC           loop 103B
            if (m.R.CX != 0) goto L_103B;
            goto L_1045;                        // 103F EB04             jmp 1045
            // neg skip @1041
        L_1041:
            m.Stosb();                             // 1041 AA             stos ES:[DI],AL
            m.R.DI = m.Inc16(m.R.DI);          // 1042 47               inc DI
            m.R.CX = (ushort)(m.R.CX - 1);     // 1043 E2FC           loop 1041
            if (m.R.CX != 0) goto L_1041;
            // falls into 1045
        L_1045:
            m.Or16(m.R.BP, m.R.BP);            // 1045 0BED           or BP,BP
            if (!m.SignFlag) goto L_0FBA;       // 1047 0F896FFF         jns near 0FBA
            // exhausted @104B
            m.R.AH = m.Xor8(m.R.AH, m.R.AH);   // 104B 32E4           xor AH,AH
            m.R.CX = m.R.BP;                      // 104D 8BCD           mov CX,BP
            m.R.CX = m.Sub16(0, m.R.CX);        // 104F F7D9           neg CX
            m.R.BP = m.Rd16(m.CS, 0x0E39);   // 1051 2E8B2E390E       mov BP,word CS:[0E39]
            m.FlagRegister16 = m.Pop16();          // 1056 9D               popf
            if (!m.CarryFlag) goto L_106A;      // 1057 7311             jae 106A
            m.R.AL = m.Rd8(m.DS, (ushort)(m.R.SI - 1)); // 1059 8A44FF     mov AL,byte DS:[SI-1] (does NOT advance SI)
            // nibble emit @105C
        L_105C:
            m.R.AL = m.And8(m.R.AL, 0x0F);     // 105C 240F           and AL,0x0F
            if (m.ZeroFlag) goto L_1065;        // 105E 7405           je 1065
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 1060 02C6           add AL,DH
            m.Wr8(m.ES, m.R.DI, m.R.AL);         // 1062 268805         mov byte ES:[DI],AL
        L_1065:
            m.R.DI = m.Inc16(m.R.DI);          // 1065 47               inc DI
            m.R.CX = m.Dec16(m.R.CX);          // 1066 49               dec CX
            m.R.BP = m.Dec16(m.R.BP);          // 1067 4D               dec BP
            if (m.ZeroFlag) goto L_10A0;        // 1068 7436             je 10A0 (row end)

            // head @106A (NO pushf)
        L_106A:
            m.R.BP = m.Shr16(m.R.BP, 1);       // 106A D1ED           shr BP,1
            if (m.R.CX == 0) goto L_1076;      // 106C E308             jcxz 1076
            m.Or8(m.R.DL, m.R.DL);                // 106E 0AD2           or DL,DL
            if (m.SignFlag) goto L_1096;        // 1070 7824             js 1096 (negative)
            goto L_1082;                       // 1072 EB0E             jmp 1082
            // token loop @1074
        L_1074:
            m.R.SI = m.Add16(m.R.SI, m.R.CX);   // 1074 03F1           add SI,CX
        L_1076:
            m.R.AL = m.Lodsb();                 // 1076 AC               lods AL
            m.R.AH = m.Xor8(m.R.AH, m.R.AH);   // 1077 32E4           xor AH,AH
            m.R.DL = m.R.AL;                      // 1079 8AD0           mov DL,AL
            m.Or8(m.R.AL, m.R.AL);                // 107B 0AC0           or AL,AL
            if (m.SignFlag) goto L_1090;        // 107D 7811             js 1090 (negative token)
            m.R.CX = m.R.AX;                      // 107F 8BC8           mov CX,AX
            m.R.CX = m.Inc16(m.R.CX);            // 1081 41               inc CX
        L_1082:
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);   // 1082 2BE9           sub BP,CX
            if (!m.CarryFlag) goto L_1074;      // 1084 73EE             jae 1074 (consume token)
            m.R.CX = m.Add16(m.R.CX, m.R.BP);   // 1086 03CD           add CX,BP
            m.R.SI = m.Add16(m.R.SI, m.R.CX);   // 1088 03F1           add SI,CX
            m.R.CX = m.R.BP;                      // 108A 8BCD           mov CX,BP
            m.R.CX = m.Sub16(0, m.R.CX);        // 108C F7D9           neg CX
            goto L_10A0;                        // 108E EB10             jmp 10A0 (row end)

            // negative token loop @1090
        L_1090:
            m.R.CX = 0x0101;                       // 1090 B90101         mov CX,0x0101
            m.R.CX = m.Sub16(m.R.CX, m.R.AX);   // 1093 2BC8           sub CX,AX
            m.R.SI = (ushort)(m.R.SI + 1);      // 1095 46               inc SI
        L_1096:
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);   // 1096 2BE9           sub BP,CX
            if (!m.CarryFlag) goto L_1076;       // 1098 73DC             jae 1076 (merge to lods)
            m.R.AH = m.Xor8(m.R.AH, m.R.AH);   // 109A 32E4           xor AH,AH
            m.R.CX = m.R.BP;                      // 109C 8BCD           mov CX,BP
            m.R.CX = m.Sub16(0, m.R.CX);        // 109E F7D9           neg CX
            // row end @10A0
        L_10A0:
            m.R.DI = m.Sub16(m.R.DI, m.Rd16(m.CS, 0x0E3D)); // 10A0 2E2B3E3D0E  sub DI,word CS:[0E3D]
            m.R.DI = m.Add16(m.R.DI, 0x0140);  // 10A5 81C74001       add DI,0x0140
            m.R.BX = m.Dec16(m.R.BX);            // 10A9 4B               dec BX
            if (!m.ZeroFlag) continue;           // 10AA 0F858DFE         jne near 0F3B (row loop -> prologue)
            return;                              // 10AE CB               ret far
        }
    }

    // ====================================================================
    // 1CFC:10AF — clip wrapper W1 (reached ONLY via 118B@118D js near).
    // Consumes the token stream to compute clip rectangles, then tails into
    // one of the RLE decoders (0BC7 / 0E3F / 0F3B) with the slot state set.
    // ====================================================================
    public static void ClipWrap10AF(Machine16 m)
    {
        m.R.AL = m.Rd8(m.DS, (ushort)(m.R.SI - 1)); // 10AF 8A44FF     mov AL,byte DS:[SI-1]
        m.Wr8(m.CS, 0x0193, m.R.AL);          // 10B2 2EA29301       mov byte CS:[0193],AL
        m.R.DI = m.And16(m.R.DI, 0x1FFF);   // 10B6 81E7FF1F       and DI,0x1FFF
        m.Wr16(m.CS, 0x12BD, m.R.DI);          // 10BA 2E893EBD12       mov word CS:[12BD],DI
        m.R.DI = m.Add16(m.R.DI, 3);            // 10BF 83C703         add DI,3
        m.R.DI = (ushort)(m.R.DI >> 2);         // 10C2 C1EF02         shr DI,2
        m.R.DI = m.Shl16(m.R.DI, 1);            // 10C5 D1E7           shl DI,1
        m.R.AX = m.Rd16(m.SS, m.R.BP + 2);   // 10C7 8B4602         mov AX,word SS:[BP+2]
        m.R.AX = m.Sub16(m.R.AX, m.R.BX);    // 10CA 2BC3           sub AX,BX
        if ((m.SignFlag != m.OverflowFlag) || m.ZeroFlag) goto L_10FA; // 10CC 7E2C     jle 10FA
        m.R.CX = m.Sub16(m.R.CX, m.R.AX);    // 10CE 2BC8           sub CX,AX
        if (m.CarryFlag || m.ZeroFlag) goto L_112D; // 10D0 765B       jbe 112D (ret far)
        m.R.BX = m.Add16(m.R.BX, m.R.AX);    // 10D2 03D8           add BX,AX
        m.Push16(m.R.DX);                       // 10D4 52             push DX
        m.Push16(m.R.CX);                       // 10D5 51             push CX
        m.Push16(m.R.BP);                       // 10D6 55             push BP
        // 10D7 F7E7 mul DI (16-bit): DX:AX = AX*DI; CF=OF=(DX!=0)
        {
            var (lo, hi) = Machine16.Mul16(m.R.AX, m.R.DI);
            m.R.AX = lo;
            m.R.DX = hi;
            m.CarryFlag = hi != 0;
            m.OverflowFlag = hi != 0;
        }
        m.R.BP = m.R.AX;                        // 10D9 8BE8           mov BP,AX
        m.R.AH = m.Xor8(m.R.AH, m.R.AH);      // 10DB 32E4           xor AH,AH

        // token consume loop @10DD
        for (;;)
        {
            m.R.AL = m.Lodsb();                 // 10DD AC               lods AL
            m.Or8(m.R.AL, m.R.AL);                // 10DE 0AC0           or AL,AL
            if (m.SignFlag) goto L_10ED;        // 10E0 780B             js 10ED (negative token)
            m.R.CX = m.R.AX;                      // 10E2 8BC8           mov CX,AX
            m.R.CX = m.Inc16(m.R.CX);            // 10E4 41               inc CX
            m.R.SI = m.Add16(m.R.SI, m.R.CX);   // 10E5 03F1           add SI,CX
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);   // 10E7 2BE9           sub BP,CX
            if (!m.ZeroFlag) continue;           // 10E9 75F2             jne 10DD (BP != 0)
            goto L_10F7;                        // 10EB EB0A             jmp 10F7
            // negative token @10ED
        L_10ED:
            m.R.CX = 0x0101;                       // 10ED B90101         mov CX,0x0101
            m.R.CX = m.Sub16(m.R.CX, m.R.AX);   // 10F0 2BC8           sub CX,AX
            m.R.SI = (ushort)(m.R.SI + 1);      // 10F2 46               inc SI
            m.R.BP = m.Sub16(m.R.BP, m.R.CX);   // 10F3 2BE9           sub BP,CX
            if (!m.ZeroFlag) continue;           // 10F5 75E6             jne 10DD (BP != 0)
        }
            // pops @10F7
        L_10F7:
            m.R.BP = m.Pop16();                   // 10F7 5D             pop BP
            m.R.CX = m.Pop16();                   // 10F8 59             pop CX
            m.R.DX = m.Pop16();                   // 10F9 5A             pop DX
            // clip check 1 @10FA
        L_10FA:
            m.R.AX = m.R.BX;                        // 10FA 8BC3           mov AX,BX
            m.R.AX = m.Add16(m.R.AX, m.R.CX);   // 10FC 03C1           add AX,CX
            m.R.AX = m.Sub16(m.R.AX, m.Rd16(m.SS, m.R.BP + 6)); // 10FE 2B4606  sub AX,word SS:[BP+6]
            if (m.CarryFlag || m.ZeroFlag) goto L_1107; // 1101 7604       jbe 1107
            m.R.CX = m.Sub16(m.R.CX, m.R.AX);    // 1103 2BC8           sub CX,AX
            if (m.CarryFlag || m.ZeroFlag) goto L_112D; // 1105 7626       jbe 112D (ret far)
            // clip check 2 @1107: AX = DX + DI + DI - SS:[BP+4]  (DI added TWICE)
        L_1107:
            m.R.AX = m.R.DX;                        // 1107 8BC2           mov AX,DX
            m.R.AX = m.Add16(m.R.AX, m.R.DI);   // 1109 03C7           add AX,DI
            m.R.AX = m.Add16(m.R.AX, m.R.DI);   // 110B 03C7           add AX,DI
            m.R.AX = m.Sub16(m.R.AX, m.Rd16(m.SS, m.R.BP + 4)); // 110D 2B4604  sub AX,word SS:[BP+4]
            if (m.SignFlag == m.OverflowFlag && !m.ZeroFlag) goto L_1155; // 1110 7F43  jg 1155
            // clip check 3 @1112: AX = SS:[BP] - DX
            m.R.AX = m.Rd16(m.SS, m.R.BP);       // 1112 8B4600         mov AX,word SS:[BP]
            m.R.AX = m.Sub16(m.R.AX, m.R.DX);    // 1115 2BC2           sub AX,DX
            if (m.SignFlag == m.OverflowFlag && !m.ZeroFlag) goto L_112E; // 1117 7F15  jg 112E

            // fallthrough @1119: plain RLE (0BBC family)
            m.Wr16(m.CS, 0x0BBD, m.R.DI);      // 1119 2E893EBD0B       mov word CS:[0BBD],DI
            m.R.BP = m.R.DI;                       // 111E 8BEF           mov BP,DI
            m.R.DI = ScreenOffsetFromCoords(m);  // 1120 E876FA         call 0B99 -> DI
            m.R.BX = m.R.CX;                        // 1123 8BD9           mov BX,CX
            m.R.DX = m.Rd16(m.CS, 0x0192);      // 1125 2E8B169201       mov DX,word CS:[0192]
            goto L_0BC7_ENTRY2;                     // 112A E99AFA         jmp near 0BC7 (token loop)
            // ret far @112D
        L_112D:
            return;                              // 112D CB               ret far

            // clip-tail @112E: 0E3F family
        L_112E:
            m.Sub16(m.R.AX, m.Rd16(m.CS, 0x12BD)); // 112E 2E3B06BD12   cmp AX,word CS:[12BD] (flags only)
            if (!m.CarryFlag) goto L_112D;       // 1133 73F8             jae 112D (ret far)
            m.R.BP = m.R.DI;                       // 1135 8BEF           mov BP,DI
            m.R.BP = m.Shl16(m.R.BP, 1);         // 1137 D1E5           shl BP,1
            m.R.BP = m.Sub16(m.R.BP, m.R.AX);    // 1139 2BE8           sub BP,AX
            m.Wr16(m.CS, 0x0E3D, m.R.BP);        // 113B 2E892E3D0E       mov word CS:[0E3D],BP
            m.Wr16(m.CS, 0x0E3B, m.R.AX);        // 1140 2EA33B0E         mov word CS:[0E3B],AX
            m.R.DX = m.Add16(m.R.DX, m.R.AX);    // 1144 03D0           add DX,AX
            m.R.DI = ScreenOffsetFromCoords(m);  // 1146 E850FA         call 0B99 -> DI
            m.R.DX = m.Rd16(m.CS, 0x0192);      // 1149 2E8B169201       mov DX,word CS:[0192]
            m.R.BX = m.R.CX;                        // 114E 8BD9           mov BX,CX
            m.R.CX = 0;                               // 1150 33C9           xor CX,CX
            goto L_0E3F_ENTRY;                       // 1152 E9EAFC         jmp near 0E3F
            // clip-tail @1155: 0F3B family
        L_1155:
            m.R.DI = m.Shl16(m.R.DI, 1);         // 1155 D1E7           shl DI,1
            m.R.DI = m.Sub16(m.R.DI, m.R.AX);    // 1157 2BF8           sub DI,AX
            if ((m.SignFlag != m.OverflowFlag) || m.ZeroFlag) goto L_112D; // 1159 7ED2     jle 112D (ret far)
            m.Wr16(m.CS, 0x0E39, m.R.AX);        // 115B 2EA3390E         mov word CS:[0E39],AX
            m.Wr16(m.CS, 0x0E3B, 0);            // 115F 2EC7063B0E0000  mov word CS:[0E3B],0
            m.R.AX = m.Rd16(m.SS, m.R.BP);       // 1166 8B4600         mov AX,word SS:[BP]
            m.R.AX = m.Sub16(m.R.AX, m.R.DX);    // 1169 2BC2           sub AX,DX
            if ((m.SignFlag != m.OverflowFlag) || m.ZeroFlag) goto L_1177; // 116B 7E0A     jle 1177
            m.Wr16(m.CS, 0x0E3B, m.R.AX);        // 116D 2EA33B0E         mov word CS:[0E3B],AX
            m.R.DI = m.Sub16(m.R.DI, m.R.AX);    // 1171 2BF8           sub DI,AX
            if ((m.SignFlag != m.OverflowFlag) || m.ZeroFlag) goto L_112D; // 1173 7EB8     jle 112D (ret far)
            m.R.DX = m.Add16(m.R.DX, m.R.AX);    // 1175 03D0           add DX,AX
            // tail @1177
        L_1177:
            m.Wr16(m.CS, 0x0E3D, m.R.DI);        // 1177 2E893E3D0E       mov word CS:[0E3D],DI
            m.R.DI = ScreenOffsetFromCoords(m);  // 117C E81AFA         call 0B99 -> DI
            m.R.DX = m.Rd16(m.CS, 0x0192);      // 117F 2E8B169201       mov DX,word CS:[0192]
            m.R.BX = m.R.CX;                        // 1184 8BD9           mov BX,CX
            m.R.CX = 0;                               // 1186 33C9           xor CX,CX
            goto L_0F3B_ENTRY;                       // 1188 E9B0FD         jmp near 0F3B

            // managed-call trampolines for the `jmp near` tails:
        L_0BC7_ENTRY2:
            Rle0BBC(m, 0x0BC7);
            return;
        L_0E3F_ENTRY:
            Rle0E3F(m);
            return;
        L_0F3B_ENTRY:
            Rle0F3B(m);
            return;
    }

    // ====================================================================
    // 1CFC:118B — clip wrapper W2 (veneer slot 0112). Same clip logic as
    // 10AF but tails into 12BC / 11EB / 122F / 125F dispatch blocks.
    // ====================================================================
    public static void ClipWrap118B(Machine16 m)
    {
        m.Or16(m.R.DI, m.R.DI);              // 118B 0BFF           or DI,DI
        if (m.SignFlag) { ClipWrap10AF(m); return; } // 118D 0F881EFF  js near 10AF

        m.R.AL = m.Rd8(m.DS, (ushort)(m.R.SI - 1)); // 1191 8A44FF     mov AL,byte DS:[SI-1]
        m.Wr8(m.CS, 0x0193, m.R.AL);          // 1194 2EA29301       mov byte CS:[0193],AL
        m.Wr16(m.CS, 0x12BD, m.R.DI);          // 1198 2E893EBD12       mov word CS:[12BD],DI (raw)
        m.R.DI = m.Add16(m.R.DI, 3);            // 119D 83C703         add DI,3
        m.R.DI = (ushort)(m.R.DI >> 2);         // 11A0 C1EF02         shr DI,2
        m.R.DI = m.Shl16(m.R.DI, 1);            // 11A3 D1E7           shl DI,1
        m.R.AX = m.Rd16(m.SS, m.R.BP + 2);   // 11A5 8B4602         mov AX,word SS:[BP+2]
        m.R.AX = m.Sub16(m.R.AX, m.R.BX);    // 11A8 2BC3           sub AX,BX
        if ((m.SignFlag != m.OverflowFlag) || m.ZeroFlag) goto L_11B7; // 11AA 7E0B     jle 11B7
        m.R.CX = m.Sub16(m.R.CX, m.R.AX);    // 11AC 2BC8           sub CX,AX
        if (m.CarryFlag || m.ZeroFlag) goto L_11EA; // 11AE 763A       jbe 11EA (ret far)
        m.R.BX = m.Add16(m.R.BX, m.R.AX);    // 11B0 03D8           add BX,AX
        // SI-advance loop @11B2
        for (;;)
        {
            m.R.SI = m.Add16(m.R.SI, m.R.DI);   // 11B2 03F7           add SI,DI
            m.R.AX = m.Dec16(m.R.AX);            // 11B4 48             dec AX
            if (!m.ZeroFlag) continue;           // 11B5 75FB             jne 11B2
            break;
        }
        // clip check 1 @11B7
    L_11B7:
        m.R.AX = m.R.BX;                        // 11B7 8BC3           mov AX,BX
        m.R.AX = m.Add16(m.R.AX, m.R.CX);   // 11B9 03C1           add AX,CX
        m.R.AX = m.Sub16(m.R.AX, m.Rd16(m.SS, m.R.BP + 6)); // 11BB 2B4606  sub AX,word SS:[BP+6]
        if (m.CarryFlag || m.ZeroFlag) goto L_11C4; // 11BE 7604       jbe 11C4
        m.R.CX = m.Sub16(m.R.CX, m.R.AX);    // 11C0 2BC8           sub CX,AX
        if (m.CarryFlag || m.ZeroFlag) goto L_11EA; // 11C2 7626       jbe 11EA (ret far)
        // clip check 2 @11C4: AX = DX + [12BD] - SS:[BP+4]
    L_11C4:
        m.R.AX = m.R.DX;                        // 11C4 8BC2           mov AX,DX
        m.R.AX = m.Add16(m.R.AX, m.Rd16(m.CS, 0x12BD)); // 11C6 2E0306BD12  add AX,word CS:[12BD]
        m.R.AX = m.Sub16(m.R.AX, m.Rd16(m.SS, m.R.BP + 4)); // 11CB 2B4604  sub AX,word SS:[BP+4]
        if (m.SignFlag == m.OverflowFlag && !m.ZeroFlag) goto L_122F; // 11CE 7F5F  jg 122F
        // clip check 3 @11D0: AX = SS:[BP] - DX
        m.R.AX = m.Rd16(m.SS, m.R.BP);       // 11D0 8B4600         mov AX,word SS:[BP]
        m.R.AX = m.Sub16(m.R.AX, m.R.DX);    // 11D3 2BC2           sub AX,DX
        if (m.SignFlag == m.OverflowFlag && !m.ZeroFlag) goto L_11EB; // 11D5 7F14  jg 11EB

        // fallthrough @11D7: plain RLE (12BC family)
        m.R.AX = m.R.DI;                        // 11D7 8BC7           mov AX,DI
        m.R.AX = (ushort)(m.R.AX >> 1);        // 11D9 D1E8           shr AX,1
        m.Wr16(m.CS, 0x12BD, m.R.AX);          // 11DB 2EA3BD12         mov word CS:[12BD],AX
        m.R.DI = ScreenOffsetFromCoords(m);    // 11DF E8B7F9         call 0B99 -> DI
        m.R.DX = m.Rd16(m.CS, 0x0192);      // 11E2 2E8B169201       mov DX,word CS:[0192]
        goto L_12BC_ENTRY2;                     // 11E7 E9D200         jmp near 12BC
        // ret far @11EA
    L_11EA:
        return;                              // 11EA CB               ret far

        // dispatch block @11EB (131F family)
    L_11EB:
        m.Wr16(m.CS, 0x12BD, m.Sub16(m.Rd16(m.CS, 0x12BD), m.R.AX)); // 11EB 2E2906BD12  sub word CS:[12BD],AX
        if ((m.SignFlag != m.OverflowFlag) || m.ZeroFlag) goto L_11EA; // 11F0 7EF8     jle 11EA (ret far)
        m.Push16(m.R.SI);                       // 11F2 56             push SI
        m.R.DX = m.Add16(m.R.DX, m.R.AX);    // 11F3 03D0           add DX,AX
        m.R.SI = m.R.AX;                        // 11F5 8BF0           mov SI,AX
        m.R.SI = (ushort)(m.R.SI & 3);        // 11F7 83E603         and SI,3
        m.R.SI = m.Shl16(m.R.SI, 1);            // 11FA D1E6           shl SI,1
        m.R.SI = m.Rd16(m.CS, m.R.SI + 0x1227); // 11FC 2E8BB42712   mov SI,word CS:[SI+1227] (table {131F,13A1,1395,1384})
        m.R.DI = (ushort)(m.R.DI >> 1);        // 1201 D1EF           shr DI,1
        m.R.AX = (ushort)(m.R.AX >> 1);        // 1203 D1E8           shr AX,1
        m.Wr8(m.CS, m.R.SI + 2, m.R.AL);       // 1205 2E884402       mov byte CS:[SI+2],AL (patch prelogue imm8)
        m.R.AX = (ushort)(m.R.AX >> 1);        // 1209 D1E8           shr AX,1
        m.R.DI = m.Sub16(m.R.DI, m.R.AX);    // 120B 2BF8           sub DI,AX
        m.Wr16(m.CS, m.R.SI + 4, m.R.DI);      // 120D 2E897C04       mov word CS:[SI+4],DI (patch prelogue imm16)
        m.R.DI = ScreenOffsetFromCoords(m);    // 1211 E885F9         call 0B99 -> DI
        m.R.BP = m.R.SI;                        // 1214 8BEE           mov BP,SI
        m.R.SI = m.Pop16();                      // 1216 5E             pop SI
        m.R.AX = m.R.BP;                        // 1217 8BC5           mov AX,BP
        m.R.AX = m.Sub16(m.R.AX, 0x1357);     // 1219 2D5713         sub AX,0x1357
        m.Wr8(m.CS, 0x1356, m.R.AL);           // 121C 2EA25613         mov byte CS:[1356],AL (row-loop rel8)
        m.R.DX = m.Rd16(m.CS, 0x0192);      // 1220 2E8B169201       mov DX,word CS:[0192]
        goto L_131F_DISPATCH;                    // 1225 FFE5             jmp near BP
        // dispatch block @122F (13B2 family)
    L_122F:
        m.Wr16(m.CS, 0x12BD, m.Sub16(m.Rd16(m.CS, 0x12BD), m.R.AX)); // 122F 2E(CS-prefix)2906BD12  sub word CS:[12BD],AX
        if ((m.SignFlag != m.OverflowFlag) || m.ZeroFlag) goto L_11EA; // 1234 7EB4     jle 11EA (ret far)
        // 1236: AX = SS:[BP] - DX
        m.R.AX = m.Rd16(m.SS, m.R.BP);       // 1236 8B4600         mov AX,word SS:[BP]
        m.R.AX = m.Sub16(m.R.AX, m.R.DX);    // 1239 2BC2           sub AX,DX
        if (m.SignFlag == m.OverflowFlag && !m.ZeroFlag) goto L_125F; // 123B 7F22  jg 125F
        // fallthrough @123D: 13B2 family
    L_123D:
        m.R.AX = m.Rd16(m.CS, 0x12BD);      // 123D 2EA1BD12         mov AX,word CS:[12BD]
        m.Wr16(m.CS, 0x13B6, m.R.AX);         // 1241 2EA3B613         mov word CS:[13B6],AX (patch 13B5 imm16)
        m.R.AX = m.Add16(m.R.AX, 3);            // 1245 050300         add AX,3
        m.R.AX = (ushort)(m.R.AX >> 1);        // 1248 D1E8           shr AX,1
        m.R.AL = m.And8(m.R.AL, 0xFE);       // 124A 24FE           and AL,0xFE
        m.R.DI = m.Sub16(m.R.DI, m.R.AX);    // 124C 2BF8           sub DI,AX
        m.R.AX = m.R.DI;                        // 124E 8BC7           mov AX,DI
        m.Wr8(m.CS, 0x13B4, m.R.AL);         // 1250 2EA2B413         mov byte CS:[13B4],AL (patch 13B2 imm8)
        m.R.DI = ScreenOffsetFromCoords(m);    // 1254 E842F9         call 0B99 -> DI
        m.R.DX = m.Rd16(m.CS, 0x0192);      // 1257 2E8B169201       mov DX,word CS:[0192]
        goto L_13B5_ENTRY;                     // 125C E95601         jmp near 13B5
        // dispatch block @125F (1425 family)
    L_125F:
        m.Wr16(m.CS, 0x12BD, m.Sub16(m.Rd16(m.CS, 0x12BD), m.R.AX)); // 125F 2E2906BD12  sub word CS:[12BD],AX
        if ((m.SignFlag != m.OverflowFlag) || m.ZeroFlag) goto L_11EA; // 1264 7E84     jle 11EA (ret far)
        m.Push16(m.R.CX);                       // 1266 51             push CX
        m.R.CX = m.R.AX;                        // 1267 8BC8           mov CX,AX
        m.R.CX = (ushort)(m.R.CX >> 1);        // 1269 D1E9           shr CX,1
        m.R.SI = m.Add16(m.R.SI, m.R.CX);    // 126B 03F1           add SI,CX
        m.Push16(m.R.SI);                       // 126D 56             push SI
        m.R.DX = m.Add16(m.R.DX, m.R.AX);    // 126E 03D0           add DX,AX
        m.R.SI = m.R.AX;                        // 1270 8BF0           mov SI,AX
        m.R.SI = (ushort)(m.R.SI & 3);        // 1272 83E603         and SI,3
        m.R.SI = m.Shl16(m.R.SI, 1);            // 1275 D1E6           shl SI,1
        m.R.SI = m.Rd16(m.CS, m.R.SI + 0x12B4); // 1277 2E8BB4B412   mov SI,word CS:[SI+12B4] (table {1425,14B9,14AB,1498})
        m.R.AX = m.Add16(m.R.AX, m.Rd16(m.CS, 0x12BD)); // 127C 2E0306BD12  add AX,word CS:[12BD]
        m.R.AX = m.Add16(m.R.AX, 3);            // 1281 050300         add AX,3
        m.R.AX = (ushort)(m.R.AX >> 1);        // 1284 D1E8           shr AX,1
        m.R.AL = m.And8(m.R.AL, 0xFE);       // 1286 24FE           and AL,0xFE
        m.R.DI = m.Sub16(m.R.DI, m.R.AX);    // 1288 2BF8           sub DI,AX
        m.R.AX = m.R.DI;                        // 128A 8BC7           mov AX,DI
        m.R.AX = m.Add16(m.R.AX, m.R.CX);    // 128C 03C1           add AX,CX
        m.Wr8(m.CS, m.R.SI + 2, m.R.AL);       // 128E 2E884402       mov byte CS:[SI+2],AL (patch prelogue imm8)
        m.R.AX = m.Rd16(m.CS, 0x12BD);      // 1292 2EA1BD12         mov AX,word CS:[12BD]
        m.Wr16(m.CS, m.R.SI + 4, m.R.AX);      // 1296 2E894404       mov word CS:[SI+4],AX (patch prelogue imm16)
        m.R.DI = ScreenOffsetFromCoords(m);    // 129A E8FCF8         call 0B99 -> DI
        m.R.BP = m.R.SI;                        // 129D 8BEE           mov BP,SI
        m.R.SI = m.Pop16();                      // 129F 5E             pop SI
        m.R.CX = m.Pop16();                      // 12A0 59             pop CX
        m.R.AX = m.R.BP;                        // 12A1 8BC5           mov AX,BP
        m.R.AX = m.Sub16(m.R.AX, 0x146C);     // 12A3 2D6C14         sub AX,0x146C
        m.Wr8(m.CS, 0x146B, m.R.AL);           // 12A6 2EA26B14         mov byte CS:[146B],AL (row-loop rel8)
        m.R.DX = m.Rd16(m.CS, 0x0192);      // 12AA 2E8B169201       mov DX,word CS:[0192]
        m.R.BP = m.Add16(m.R.BP, 3);            // 12AF 83C503         add BP,3
        goto L_1425_DISPATCH;                    // 12B2 FFE5             jmp near BP

        // managed-call trampolines for the `jmp near BP` dispatches:
    L_131F_DISPATCH:
        Rle131FFamily(m, m.R.BP);
        return;
    L_13B5_ENTRY:
        Rle13B2(m, 0x13B5);
        return;
    L_1425_DISPATCH:
        Rle1425Family(m, m.R.BP);
        return;
    L_12BC_ENTRY2:
        Rle12BC(m);
        return;
    }

    // ====================================================================
    // 1CFC:12BC — 4-nibble-per-word RLE decoder (BP = words/row from
    // slot [12BD]; static row loop `loop 12BC`).
    // ====================================================================
    public static void Rle12BC(Machine16 m)
    {
        // row loop: static target 12BC (rel8 byte @12F0 never patched)
        for (;;)
        {
            m.R.BP = m.Rd16(m.CS, 0x12BD);   // 12BC... prologue: mov BP,imm16 — imm field IS slot [12BD]
            // (the prologue instruction's imm field occupies 12BD-12BE)
            m.Push16(m.R.DI);                       // 12BF 57             push DI
            // row head @12C0
        L_12C0:
            m.R.AX = m.Lodsw();                  // 12C0 AD               lods AX
            m.R.BL = m.R.AL;                        // 12C1 8AD8           mov BL,AL
            m.R.AL = m.And8(m.R.AL, m.R.DL);                  // 12C3 22C2           and AL,DL
            if (m.ZeroFlag) goto L_12F2;           // 12C5 742B             je 12F2
            m.R.AL = m.Add8(m.R.AL, m.R.DH);      // 12C7 02C6           add AL,DH
            m.Stosb();                               // 12C9 AA             stos ES:[DI],AL
            m.R.BL = m.Shr8(m.R.BL, 4);          // 12CA C0EB04         shr BL,4
            if (m.ZeroFlag) goto L_12FC;           // 12CD 742D             je 12FC
            m.R.AL = m.R.BL;                        // 12CF 8AC3           mov AL,BL
            L_12D1:
            m.R.AL = m.Add8(m.R.AL, m.R.DH);      // 12D1 02C6           add AL,DH
            m.Stosb();                               // 12D3 AA             stos ES:[DI],AL
            m.R.AL = m.R.AH;                        // 12D4 8AC4           mov AL,AH
            L_12D6:
            m.R.AL = m.And8(m.R.AL, m.R.DL);                 // 12D6 22C2           and AL,DL
            if (m.ZeroFlag) goto L_1311;           // 12D8 7437             je 1311
            m.R.AL = m.Add8(m.R.AL, m.R.DH);      // 12DA 02C6           add AL,DH
            m.Stosb();                               // 12DC AA             stos ES:[DI],AL
            m.R.AH = m.Shr8(m.R.AH, 4);          // 12DD C0EC04         shr AH,4
            L_12E0:
            if (m.ZeroFlag) goto L_1319;           // 12E0 7437             je 1319
            m.R.AL = m.R.AH;                        // 12E2 8AC4           mov AL,AH
            m.R.AL = m.Add8(m.R.AL, m.R.DH);      // 12E4 02C6           add AL,DH
            m.Stosb();                               // 12E6 AA             stos ES:[DI],AL
            m.R.BP = m.Dec16(m.R.BP);               // 12E7 4D             dec BP
            if (!m.ZeroFlag) goto L_12C0;      // 12E8 75D6             jne 12C0 (next word)
            // row end @12EA
        L_1309:   // duplicate row-end copy @1309-1310 (pop DI; add DI,0x140; loop 12BC; ret) — identical code to L_12EA
        L_12EA:
            m.R.DI = m.Pop16();                      // 12EA 5F             pop DI
            m.R.DI = m.Add16(m.R.DI, 0x0140);     // 12EB 81C74001       add DI,0x0140
            m.R.CX = (ushort)(m.R.CX - 1);           // 12EF E2CB           loop 12BC (static row loop)
            if (m.R.CX != 0) continue;             // -> prologue (re-reads [12BD])
            return;                                   // 12F1 CB             ret far
            // skip @12F2
        L_12F2:
            m.R.DI = m.Inc16(m.R.DI);               // 12F2 47             inc DI
            m.Or8(m.R.AL, m.R.BL);                  // 12F3 0AC3           or AL,BL
            if (m.ZeroFlag) goto L_12FC;           // 12F5 7405             je 12FC
            m.R.AL = m.Shr8(m.R.AL, 4);          // 12F7 C0E804         shr AL,4
            goto L_12D1;                           // 12FA EBD5             jmp 12D1
            // skip @12FC
        L_12FC:
            m.R.DI = m.Inc16(m.R.DI);               // 12FC 47             inc DI
            m.R.AL = m.R.AH;                        // 12FD 8AC4           mov AL,AH
            m.Or8(m.R.AL, m.R.AL);                  // 12FF 0AC0           or AL,AL
            if (!m.ZeroFlag) goto L_12D6;           // 1301 75D3             jne 12D6
            L_1303:
            m.R.DI = m.Add16(m.R.DI, 2);          // 1303 83C702         add DI,2
            m.R.BP = m.Dec16(m.R.BP);               // 1306 4D             dec BP
            if (!m.ZeroFlag) goto L_12C0;      // 1307 75B7             jne 12C0
            goto L_1309;                            // falls into row end
            // skip @1311
        L_1311:
            m.R.AH = m.Shr8(m.R.AH, 4);          // 1311 C0EC04         shr AH,4
            if (m.ZeroFlag) goto L_1303;           // 1314 74ED             je 1303
            m.R.DI = m.Inc16(m.R.DI);               // 1316 47             inc DI
            goto L_12E0;                           // 1317 EBC7             jmp 12E0
            // skip @1319
        L_1319:
            m.R.DI = m.Inc16(m.R.DI);               // 1319 47             inc DI
            m.R.BP = m.Dec16(m.R.BP);               // 131A 4D             dec BP
            if (!m.ZeroFlag) goto L_12C0;      // 131B 75A3             jne 12C0
            goto L_1309;                            // 131D EBEA             jmp 1309 (row end)
        }
    }

    // ====================================================================
    // 1CFC:131F family — clipped 4-nibble decoder with DYNAMIC row loop:
    // the row-loop rel8 byte @[1356] is patched at runtime (11EB block) so
    // the loop re-enters one of four prelogues {131F,1384,1395,13A1}.
    // Each prelogue's imm fields ([E+2] add SI,imm8 / [E+4] mov BP,imm16)
    // are likewise patched in place by the 11EB block and read at run time.
    // ====================================================================
    public static void Rle131FFamily(Machine16 m, int entry)
    {
        for (;;)
        {
            switch (entry)
            {
                case 0x131F: goto L_131F;
                case 0x1384: goto L_1384;
                case 0x1395: goto L_1395;
                case 0x13A1: goto L_13A1;
                default: throw new NotSupportedException($"1CFC:131F RLE family: unknown entry {entry:X4}");
            }

            // --- prelogue 131F: add SI,imm8@[1321]; mov BP,imm16@[1323]; push DI; lods AX -> body
        L_131F:
            m.R.SI = m.Add16(m.R.SI, m.Rd8(m.CS, 0x1321)); // 131F 83C6xx  add SI,imm8 (imm8 byte patched by 11EB)
            m.R.BP = m.Rd16(m.CS, 0x1323);   // 1322 BDxxxx       mov BP,imm16 (imm field patched by 11EB)
            m.Push16(m.R.DI);                    // 1325 57             push DI
        L_1326_BODY:
            m.R.AX = m.Lodsw();               // 1326 AD               lods AX (body head)

            // --- shared body @1326 ---
            m.R.BL = m.R.AL;                      // 1327 8AD8           mov BL,AL
            m.R.AL = m.And8(m.R.AL, m.R.DL);               // 1329 22C2           and AL,DL
            if (m.ZeroFlag) goto L_1358;        // 132B 742B             je 1358
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 132D 02C6           add AL,DH
            m.Stosb();                             // 132F AA             stos ES:[DI],AL
            m.R.BL = m.Shr8(m.R.BL, 4);         // 1330 C0EB04         shr BL,4
            if (m.ZeroFlag) goto L_1362;        // 1333 742D             je 1362
            m.R.AL = m.R.BL;                      // 1335 8AC3           mov AL,BL
            L_1337:
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 1337 02C6           add AL,DH
            m.Stosb();                             // 1339 AA             stos ES:[DI],AL
            m.R.AL = m.R.AH;                      // 133A 8AC4           mov AL,AH
            L_133C:
            m.R.AL = m.And8(m.R.AL, m.R.DL);               // 133C 22C2           and AL,DL
            if (m.ZeroFlag) goto L_1376;        // 133E 7436             je 1376
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 1340 02C6           add AL,DH
            m.Stosb();                             // 1342 AA             stos ES:[DI],AL
            m.R.AH = m.Shr8(m.R.AH, 4);         // 1343 C0EC04         shr AH,4
            L_1346:
            if (m.ZeroFlag) goto L_137E;        // 1346 7436             je 137E
            m.R.AL = m.R.AH;                      // 1348 8AC4           mov AL,AH
            L_134A:
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 134A 02C6           add AL,DH
            m.Stosb();                             // 134C AA             stos ES:[DI],AL
            m.R.BP = m.Dec16(m.R.BP);              // 134D 4D             dec BP
            if (!m.ZeroFlag) goto L_1326_BODY;   // 134E 75D6             jne 1326 (next word)
            // row end @1350
            m.R.DI = m.Pop16();                    // 1350 5F             pop DI
            m.R.DI = m.Add16(m.R.DI, 0x0140);  // 1351 81C74001       add DI,0x0140
            m.R.CX = (ushort)(m.R.CX - 1);         // 1355 E2xx           loop -> [1356] (DYNAMIC row loop)
            if (m.R.CX != 0)
            {
                entry = 0x1357 + (sbyte)m.Rd8(m.CS, 0x1356); // patched rel8 target
                continue;                             // re-enter prelogue switch
            }
            return;                                   // 1357 CB             ret far

            // skip @1358
        L_1358:
            m.R.DI = m.Inc16(m.R.DI);               // 1358 47             inc DI
            m.Or8(m.R.AL, m.R.BL);                   // 1359 0AC3           or AL,BL
            if (m.ZeroFlag) goto L_1362;           // 135B 7405             je 1362
            m.R.AL = m.Shr8(m.R.AL, 4);          // 135D C0E804         shr AL,4
            goto L_1337;                           // 1360 EBD5             jmp 1337
            // skip @1362
        L_1362:
            m.R.DI = m.Inc16(m.R.DI);               // 1362 47             inc DI
            m.R.AL = m.R.AH;                        // 1363 8AC4           mov AL,AH
            m.Or8(m.R.AL, m.R.AL);                   // 1365 0AC0           or AL,AL
            if (!m.ZeroFlag) goto L_133C;          // 1367 75D3             jne 133C
            L_1369:
            m.R.DI = m.Add16(m.R.DI, 2);          // 1369 83C702         add DI,2
            m.R.BP = m.Dec16(m.R.BP);               // 136C 4D             dec BP
            if (!m.ZeroFlag) goto L_1326_BODY;    // 136D 75B7             jne 1326
            goto L_136F;                            // 136F 5F             pop DI (row end tail)
            // skip @1376
        L_1376:
            m.R.AH = m.Shr8(m.R.AH, 4);          // 1376 C0EC04         shr AH,4
            if (m.ZeroFlag) goto L_1369;           // 1379 74EE             je 1369
            m.R.DI = m.Inc16(m.R.DI);               // 137B 47             inc DI
            goto L_1346;                           // 137C EBC8             jmp 1346
            // skip @137E
        L_137E:
            m.R.DI = m.Inc16(m.R.DI);               // 137E 47             inc DI
            m.R.BP = m.Dec16(m.R.BP);               // 137F 4D             dec BP
            if (!m.ZeroFlag) goto L_1326_BODY;    // 1380 75A4             jne 1326
            goto L_136F;                            // 1382 EBEB             jmp 136F (row end tail)
        L_136F:
            m.R.DI = m.Pop16();                    // 136F 5F             pop DI
            m.R.DI = m.Add16(m.R.DI, 0x0140);  // 1370 81C74001       add DI,0x0140
            m.R.CX = (ushort)(m.R.CX - 1);         // 1374 -> row loop @1355
            if (m.R.CX != 0)
            {
                entry = 0x1357 + (sbyte)m.Rd8(m.CS, 0x1356);
                continue;
            }
            return;                                   // ret far
            // --- prelogue 1384: add SI,1; mov BP,3; push DI; lods AL; cmp AL,DL; jbe 137E; shr AL,4; jmp 134A
        L_1384:
            m.R.SI = m.Add16(m.R.SI, m.Rd8(m.CS, 0x1386)); // 1384 83C6xx  add SI,imm8
            m.R.BP = m.Rd16(m.CS, 0x1388);   // 1387 BDxxxx       mov BP,imm16
            m.Push16(m.R.DI);                    // 138A 57             push DI
            m.R.AL = m.Lodsb();                  // 138B AC             lods AL
            m.Sub8(m.R.AL, m.R.DL);               // 138C 3AC2           cmp AL,DL
            if (m.CarryFlag || m.ZeroFlag) goto L_137E; // 138E 76EE     jbe 137E
            m.R.AL = m.Shr8(m.R.AL, 4);         // 1390 C0E804         shr AL,4
            goto L_134A;                        // 1393 EBB5             jmp 134A
            // --- prelogue 1395: add SI,5; mov BP,1; push DI; lods AL; mov AH,AL; jmp 133C
        L_1395:
            m.R.SI = m.Add16(m.R.SI, m.Rd8(m.CS, 0x1397)); // 1395 83C6xx  add SI,imm8
            m.R.BP = m.Rd16(m.CS, 0x1399);   // 1398 BDxxxx       mov BP,imm16
            m.Push16(m.R.DI);                    // 139B 57             push DI
            m.R.AL = m.Lodsb();                  // 139C AC             lods AL
            m.R.AH = m.R.AL;                      // 139D 8AE0           mov AH,AL
            goto L_133C;                        // 139F EB9B             jmp 133C
            // --- prelogue 13A1: add SI,4; mov BP,1; push DI; lods AX; and AL,0xF0; je 1362; shr AL,4; jmp 1337
        L_13A1:
            m.R.SI = m.Add16(m.R.SI, m.Rd8(m.CS, 0x13A3)); // 13A1 83C6xx  add SI,imm8
            m.R.BP = m.Rd16(m.CS, 0x13A5);   // 13A4 BDxxxx       mov BP,imm16
            m.Push16(m.R.DI);                    // 13A7 57             push DI
            m.R.AX = m.Lodsw();               // 13A8 AD               lods AX
            m.R.AL = m.And8(m.R.AL, 0xF0);    // 13A9 24F0           and AL,0xF0
            if (m.ZeroFlag) goto L_1362;       // 13AB 74B5             je 1362
            m.R.AL = m.Shr8(m.R.AL, 4);        // 13AD C0E804         shr AL,4
            goto L_1337;                       // 13B0 EB85             jmp 1337
        }
    }

    // ====================================================================
    // 1CFC:13B2 family — clipped 4-nibble decoder with per-pixel clip check
    // (cmp DI,BP after every stos). Static row loop (loop 13B2, rel8 byte
    // @13F8 never patched). Entry 13B5 = 13B2+3 (skips add SI,imm8).
    // ====================================================================
    public static void Rle13B2(Machine16 m, int entry)
    {
        switch (entry)
        {
            case 0x13B2: goto L_13B2;
            case 0x13B5: goto L_13B5;
            default: throw new NotSupportedException($"1CFC:13B2 RLE family: unknown entry {entry:X4}");
        }

        // prelogue @13B2: add SI,imm8 (imm8 byte @13B4, patched by 122F block)
    L_13B2:
        m.R.SI = m.Add16(m.R.SI, m.Rd8(m.CS, 0x13B4)); // 13B2 83C6xx  add SI,imm8
        // 13B5: mov BP,imm16 (imm field @13B6, patched by 122F block)
    L_13B5:
        m.R.BP = m.Rd16(m.CS, 0x13B6);          // 13B5 BDxxxx       mov BP,imm16
        m.Push16(m.R.DI);                          // 13B8 57             push DI
        m.R.BP = m.Add16(m.R.BP, m.R.DI);       // 13B9 03EF           add BP,DI (clip boundary)

        // row loop: static target 13B2 (rel8 byte @13F8 never patched)
        for (;;)
        {
        L_13BB:
            m.R.AX = m.Lodsw();                  // 13BB AD               lods AX
            m.R.BL = m.R.AL;                      // 13BC 8AD8           mov BL,AL
            m.R.AL = m.And8(m.R.AL, m.R.DL);               // 13BE 22C2           and AL,DL
            if (m.ZeroFlag) goto L_13FA;        // 13C0 7438             je 13FA
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 13C2 02C6           add AL,DH
            m.Stosb();                             // 13C4 AA             stos ES:[DI],AL
            m.Sub16(m.R.DI, m.R.BP);               // 13C5 3BFD           cmp DI,BP
            if (!m.CarryFlag) goto L_13F2;       // 13C7 7329             jae 13F2 (clip reached)
            m.R.BL = m.Shr8(m.R.BL, 4);         // 13C9 C0EB04         shr BL,4
            if (m.ZeroFlag) goto L_1408;        // 13CC 743A             je 1408
            m.R.AL = m.R.BL;                      // 13CE 8AC3           mov AL,BL
            L_13D0:
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 13D0 02C6           add AL,DH
            m.Stosb();                             // 13D2 AA             stos ES:[DI],AL
            m.Sub16(m.R.DI, m.R.BP);               // 13D3 3BFD           cmp DI,BP
            if (!m.CarryFlag) goto L_13F2;       // 13D5 731B             jae 13F2
            m.R.AL = m.R.AH;                      // 13D7 8AC4           mov AL,AH
            L_13D9:
            m.R.AL = m.And8(m.R.AL, m.R.DL);               // 13D9 22C2           and AL,DL
            if (m.ZeroFlag) goto L_1418;        // 13DB 743B             je 1418
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 13DD 02C6           add AL,DH
            m.Stosb();                             // 13DF AA             stos ES:[DI],AL
            m.Sub16(m.R.DI, m.R.BP);               // 13E0 3BFD           cmp DI,BP
            if (!m.CarryFlag) goto L_13F2;       // 13E2 730E             jae 13F2
            m.R.AH = m.Shr8(m.R.AH, 4);         // 13E4 C0EC04         shr AH,4
            L_13E7:
            if (m.ZeroFlag) goto L_1422;        // 13E7 7439             je 1422
            m.R.AL = m.R.AH;                      // 13E9 8AC4           mov AL,AH
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 13EB 02C6           add AL,DH
            m.Stosb();                             // 13ED AA             stos ES:[DI],AL
            L_13EE:
            m.Sub16(m.R.DI, m.R.BP);               // 13EE 3BFD           cmp DI,BP
            if (m.CarryFlag) goto L_13BB;    // 13F0 72C9             jb 13BB (next word)
            // row end @13F2
        L_13F2:
            m.R.DI = m.Pop16();                    // 13F2 5F             pop DI
            m.R.DI = m.Add16(m.R.DI, 0x0140);  // 13F3 81C74001       add DI,0x0140
            m.R.CX = (ushort)(m.R.CX - 1);         // 13F7 E2B9           loop 13B2 (static row loop)
            if (m.R.CX != 0) goto L_13B2;        // -> prologue (re-reads imm slots)
            return;                                   // 13F9 CB             ret far

            // skip @13FA
        L_13FA:
            m.R.DI = m.Inc16(m.R.DI);               // 13FA 47             inc DI
            m.Sub16(m.R.DI, m.R.BP);               // 13FB 3BFD           cmp DI,BP
            if (!m.CarryFlag) goto L_13F2;       // 13FD 73F3             jae 13F2
            m.Or8(m.R.AL, m.R.BL);                  // 13FF 0AC3           or AL,BL
            if (m.ZeroFlag) goto L_1408;           // 1401 7405             je 1408
            m.R.AL = m.Shr8(m.R.AL, 4);          // 1403 C0E804         shr AL,4
            goto L_13D0;                           // 1406 EBC8             jmp 13D0
            // skip @1408
        L_1408:
            m.R.DI = m.Inc16(m.R.DI);               // 1408 47             inc DI
            m.Sub16(m.R.DI, m.R.BP);               // 1409 3BFD           cmp DI,BP
            if (!m.CarryFlag) goto L_13F2;       // 140B 73E5             jae 13F2
            m.R.AL = m.R.AH;                        // 140D 8AC4           mov AL,AH
            m.Or8(m.R.AL, m.R.AL);                  // 140F 0AC0           or AL,AL
            if (!m.ZeroFlag) goto L_13D9;          // 1411 75C6             jne 13D9
            m.R.DI = m.Add16(m.R.DI, 2);          // 1413 83C702         add DI,2
            goto L_13EE;                            // 1416 EBD6             jmp 13EE
            // skip @1418
        L_1418:
            m.R.DI = m.Inc16(m.R.DI);               // 1418 47             inc DI
            m.Sub16(m.R.DI, m.R.BP);               // 1419 3BFD           cmp DI,BP
            if (!m.CarryFlag) goto L_13F2;       // 141B 73D5             jae 13F2
            m.R.AH = m.Shr8(m.R.AH, 4);          // 141D C0EC04         shr AH,4
            if (!m.ZeroFlag) goto L_13E7;          // 1420 75C5             jne 13E7 (NOTE: jne here, je in 1425 family — REAL)
            // falls into 1422
        L_1422:
            m.R.DI = m.Inc16(m.R.DI);               // 1422 47             inc DI
            goto L_13EE;                            // 1423 EBC9             jmp 13EE
        }
    }

    // ====================================================================
    // 1CFC:1425 family — clipped 4-nibble decoder, sibling of 13B2.
    // Dynamic row loop: rel8 byte @[146B] patched by the 125F block so the
    // loop re-enters one of four prelogues {1425,1498,14AB,14B9}. Each
    // prelogue's imm fields ([E+2]/[E+4]) are patched in place by 125F.
    // Entries: prelogue+0 (full) and prelogue+3 (125F jumps to +3 after
    // doing its own add SI).
    // ====================================================================
    public static void Rle1425Family(Machine16 m, int entry)
    {
        for (;;)
        {
            switch (entry)
            {
                case 0x1425: goto L_1425;
                case 0x1428: goto L_1428;
                case 0x1498: goto L_1498;
                case 0x149B: goto L_149B;
                case 0x14AB: goto L_14AB;
                case 0x14AE: goto L_14AE;
                case 0x14B9: goto L_14B9;
                case 0x14BC: goto L_14BC;
                default: throw new NotSupportedException($"1CFC:1425 RLE family: unknown entry {entry:X4}");
            }

            // --- prelogue 1425 ---
        L_1425:
            m.R.SI = m.Add16(m.R.SI, m.Rd8(m.CS, 0x1427)); // 1425 83C6xx  add SI,imm8
        L_1428:
            m.R.BP = m.Rd16(m.CS, 0x1429);      // 1428 BDxxxx       mov BP,imm16
            m.Push16(m.R.DI);                       // 142B 57             push DI
            m.R.BP = m.Add16(m.R.BP, m.R.DI);    // 142C 03EF           add BP,DI
        L_142E:
            m.R.AX = m.Lodsw();                  // 142E AD               lods AX (body head)

            // --- shared body @142E ---
            m.R.BL = m.R.AL;                      // 142F 8AD8           mov BL,AL
            m.R.AL = m.And8(m.R.AL, m.R.DL);               // 1431 22C2           and AL,DL
            if (m.ZeroFlag) goto L_146D;        // 1433 7438             je 146D
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 1435 02C6           add AL,DH
            m.Stosb();                             // 1437 AA             stos ES:[DI],AL
            m.Sub16(m.R.DI, m.R.BP);               // 1438 3BFD           cmp DI,BP
            if (!m.CarryFlag) goto L_1465;       // 143A 7329             jae 1465
            m.R.BL = m.Shr8(m.R.BL, 4);         // 143C C0EB04         shr BL,4
            if (m.ZeroFlag) goto L_147B;        // 143F 743A             je 147B
            m.R.AL = m.R.BL;                      // 1441 8AC3           mov AL,BL
            L_1443:
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 1443 02C6           add AL,DH
            m.Stosb();                             // 1445 AA             stos ES:[DI],AL
            m.Sub16(m.R.DI, m.R.BP);               // 1446 3BFD           cmp DI,BP
            if (!m.CarryFlag) goto L_1465;       // 1448 731B             jae 1465
            m.R.AL = m.R.AH;                      // 144A 8AC4           mov AL,AH
            L_144C:
            m.R.AL = m.And8(m.R.AL, m.R.DL);               // 144C 22C2           and AL,DL
            if (m.ZeroFlag) goto L_148B;        // 144E 743B             je 148B
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 1450 02C6           add AL,DH
            m.Stosb();                             // 1452 AA             stos ES:[DI],AL
            m.Sub16(m.R.DI, m.R.BP);               // 1453 3BFD           cmp DI,BP
            if (!m.CarryFlag) goto L_1465;       // 1455 730E             jae 1465
            m.R.AH = m.Shr8(m.R.AH, 4);         // 1457 C0EC04         shr AH,4
            L_145A:
            if (m.ZeroFlag) goto L_1495;        // 145A 7439             je 1495 (NOTE: je here, jne in 13B2's 1420 — REAL)
            m.R.AL = m.R.AH;                      // 145C 8AC4           mov AL,AH
            L_145E:
            m.R.AL = m.Add8(m.R.AL, m.R.DH);   // 145E 02C6           add AL,DH
            m.Stosb();                             // 1460 AA             stos ES:[DI],AL
            L_1461:
            m.Sub16(m.R.DI, m.R.BP);               // 1461 3BFD           cmp DI,BP
            if (m.CarryFlag) goto L_142E;    // 1463 72C9             jb 142E (next word)
            // row end @1465
        L_1465:
            m.R.DI = m.Pop16();                    // 1465 5F             pop DI
            m.R.DI = m.Add16(m.R.DI, 0x0140);  // 1466 81C74001       add DI,0x0140
            m.R.CX = (ushort)(m.R.CX - 1);         // 146A E2xx           loop -> [146B] (DYNAMIC row loop)
            if (m.R.CX != 0)
            {
                entry = 0x146C + (sbyte)m.Rd8(m.CS, 0x146B); // patched rel8 target
                continue;                             // re-enter prelogue switch
            }
            return;                                   // 146C CB             ret far

            // skip @146D
        L_146D:
            m.R.DI = m.Inc16(m.R.DI);               // 146D 47             inc DI
            m.Sub16(m.R.DI, m.R.BP);               // 146E 3BFD           cmp DI,BP
            if (!m.CarryFlag) goto L_1465;       // 1470 73F3             jae 1465
            m.Or8(m.R.AL, m.R.BL);                  // 1472 0AC3           or AL,BL
            if (m.ZeroFlag) goto L_147B;           // 1474 7405             je 147B
            m.R.AL = m.Shr8(m.R.AL, 4);          // 1476 C0E804         shr AL,4
            goto L_1443;                           // 1479 EBC8             jmp 1443
            // skip @147B
        L_147B:
            m.R.DI = m.Inc16(m.R.DI);               // 147B 47             inc DI
            m.Sub16(m.R.DI, m.R.BP);               // 147C 3BFD           cmp DI,BP
            if (!m.CarryFlag) goto L_1465;       // 147E 73E5             jae 1465
            m.R.AL = m.R.AH;                        // 1480 8AC4           mov AL,AH
            m.Or8(m.R.AL, m.R.AL);                  // 1482 0AC0           or AL,AL
            if (!m.ZeroFlag) goto L_144C;          // 1484 75C6             jne 144C
            m.R.DI = m.Add16(m.R.DI, 2);          // 1486 83C702         add DI,2
            goto L_1461;                            // 1489 EBD6             jmp 1461
            // skip @148B
        L_148B:
            m.R.DI = m.Inc16(m.R.DI);               // 148B 47             inc DI
            m.Sub16(m.R.DI, m.R.BP);               // 148C 3BFD           cmp DI,BP
            if (!m.CarryFlag) goto L_1465;       // 148E 73D5             jae 1465
            m.R.AH = m.Shr8(m.R.AH, 4);          // 1490 C0EC04         shr AH,4
            if (m.ZeroFlag) goto L_145A;           // 1493 74C5             je 145A
            // falls into 1495
        L_1495:
            m.R.DI = m.Inc16(m.R.DI);               // 1495 47             inc DI
            goto L_1461;                            // 1496 EBC9             jmp 1461
            // --- prelogue 1498: lods AL; cmp AL,DL; jbe 1495; shr AL,4; jmp 145E
        L_1498:
            m.R.SI = m.Add16(m.R.SI, m.Rd8(m.CS, 0x149A)); // 1498 83C6xx  add SI,imm8
        L_149B:
            m.R.BP = m.Rd16(m.CS, 0x149C);      // 149B BDxxxx       mov BP,imm16
            m.Push16(m.R.DI);                       // 149E 57             push DI
            m.R.BP = m.Add16(m.R.BP, m.R.DI);    // 149F 03EF           add BP,DI
            m.R.AL = m.Lodsb();                     // 14A1 AC             lods AL
            m.Sub8(m.R.AL, m.R.DL);                 // 14A2 3AC2           cmp AL,DL
            if (m.CarryFlag || m.ZeroFlag) goto L_1495; // 14A4 76EF     jbe 1495
            m.R.AL = m.Shr8(m.R.AL, 4);         // 14A6 C0E804         shr AL,4
            goto L_145E;                          // 14A9 EBB3             jmp 145E
            // --- prelogue 14AB: lods AL; mov AH,AL; jmp 144C
        L_14AB:
            m.R.SI = m.Add16(m.R.SI, m.Rd8(m.CS, 0x14AD)); // 14AB 83C6xx  add SI,imm8
        L_14AE:
            m.R.BP = m.Rd16(m.CS, 0x14AF);      // 14AE BDxxxx       mov BP,imm16
            m.Push16(m.R.DI);                       // 14B1 57             push DI
            m.R.BP = m.Add16(m.R.BP, m.R.DI);    // 14B2 03EF           add BP,DI
            m.R.AL = m.Lodsb();                     // 14B4 AC             lods AL
            m.R.AH = m.R.AL;                        // 14B5 8AE0           mov AH,AL
            goto L_144C;                          // 14B7 EB93             jmp 144C
            // --- prelogue 14B9: lods AX; and AL,0xF0; je 147B; shr AL,4; jmp 1443
        L_14B9:
            m.R.SI = m.Add16(m.R.SI, m.Rd8(m.CS, 0x14BB)); // 14B9 83C6xx  add SI,imm8
        L_14BC:
            m.R.BP = m.Rd16(m.CS, 0x14BD);      // 14BC BDxxxx       mov BP,imm16
            m.Push16(m.R.DI);                       // 14BF 57             push DI
            m.R.BP = m.Add16(m.R.BP, m.R.DI);    // 14C0 03EF           add BP,DI
            m.R.AX = m.Lodsw();                  // 14C2 AD               lods AX
            m.R.AL = m.And8(m.R.AL, 0xF0);      // 14C3 24F0           and AL,0xF0
            if (m.ZeroFlag) goto L_147B;          // 14C5 74B4             je 147B
            m.R.AL = m.Shr8(m.R.AL, 4);          // 14C7 C0E804         shr AL,4
            goto L_1443;                          // 14CA E976FF         jmp near 1443
        }
    }
}
