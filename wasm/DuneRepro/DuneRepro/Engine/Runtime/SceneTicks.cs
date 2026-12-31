using SInt16 = System.Int16;

namespace DuneRepro.Engine.Runtime;

/// <summary>
/// Region A/B scheduler-tick ports: the 09F1 / 0C4F / 0D5A tick callbacks,
/// the 9559 ring-slot resolver, the 47CA entity table (insert/delete/merge),
/// and the 0D5A walk loop they feed. Literal 16-bit transcription of the
/// 81 dumps in the session workspace; every instruction carries its
/// 017E:offset. The 8086 register file (Ax..Bp, EsSeg, Carry) is modelled
/// with real 16-bit wrap; byte-register writes are AL/AH/BL/BH/DL/DH-only
/// partial writes so stale-high-byte behaviour transcribes exactly.
/// </summary>
public sealed partial class SceneSystem
{
    // ------------------------------------------------------------------
    // State
    // ------------------------------------------------------------------

    /// <summary>
    /// The 94A4 stub is `mov AX,imm16` (B8 25 00) falling through into 94A7
    /// (FetchSetElement). Case 0x0CF2 self-modifies CS:94A5 (`mov byte
    /// cs:[94A5],0x2B` at 0CF8), turning the immediate into 0x2B. Modelled
    /// as this field: init 0x25, case 0x0CF2 sets 0x2B.
    /// </summary>
    private ushort _fetchSetElementForcedId = 0x25;

    /// <summary>
    /// Shared LCG (DemoRandom): the 5E43/5E45/5E47 state words live in the
    /// Ds window at W[0000:046C]; DemoRuntime wires Scenes.Random = Random.
    /// </summary>
    public Engine.Core.DemoRandom Random { get; set; } = null!;

    // ------------------------------------------------------------------
    // Byte-register partial-write helpers (the target's register file has
    // independent AL/AH/BL/BH/DL/DH halves; the model keeps one word per
    // pair, so every byte write masks the untouched half).
    // ------------------------------------------------------------------

    private byte AlByte { get => (byte)(Ax & 0xFF); set => Ax = (ushort)((Ax & 0xFF00) | value); }
    private byte AhByte { get => (byte)((Ax >> 8) & 0xFF); set => Ax = (ushort)((Ax & 0x00FF) | (value << 8)); }
    private byte BlByte { get => (byte)(Bx & 0xFF); set => Bx = (ushort)((Bx & 0xFF00) | value); }
    private byte BhByte { get => (byte)((Bx >> 8) & 0xFF); set => Bx = (ushort)((Bx & 0x00FF) | (value << 8)); }
    private byte DlByte { get => (byte)(Dx & 0xFF); set => Dx = (ushort)((Dx & 0xFF00) | value); }
    private byte DhByte { get => (byte)((Dx >> 8) & 0xFF); set => Dx = (ushort)((Dx & 0x00FF) | (value << 8)); }

    // ------------------------------------------------------------------
    // 017E:9559 — ring-slot resolver. `les SI,[5FD7]` loads SI←W[5FD7] and
    // ES←W[5FD9]; then SI += ES:[(AX<<1)+SI]. The EA sum BX+SI is an
    // UNMASKED 16-bit add on the target: when it exceeds 0xFFFF the physical
    // address bleeds into the next segment (literal 8086 behaviour), so the
    // sum is passed to EsPage.W as an int without masking.
    // ------------------------------------------------------------------

    /// <summary>017E:9559..9566 — SI = W[5FD7] + ES:[(AX&lt;&lt;1)+W[5FD7]].</summary>
    private void RingSlot9559()
    {
        SceneSystem.HotSpot = "RingSlot9559";
        // 9559: push BX
        EsSeg = Ds.W(0x5FD9);            // 955A: les SI,[5FD7] — ES←W[5FD9]
        ushort si = Ds.W(0x5FD7);        // 955A: les SI,[5FD7] — SI←W[5FD7]
        int sum = (Ax << 1) + si;        // 955E/9560: mov BX,AX; shl BX,1; 9562: add SI,ES:[BX+SI]
        Si = (ushort)(si + EsPage.W(sum)); // 9562: add SI,es:[bx+si] — SI wraps 16-bit, EA sum does not
        // 9564: pop BX — BX preserved (model never wrote it)
    }

    // ------------------------------------------------------------------
    // 017E:9567 — centre DX/BX on the ring slot addressed by AX (the entity
    // id). Transparent over AX/SI; writes Dx/Bx and stages EsSeg.
    // ------------------------------------------------------------------

    /// <summary>017E:9567..9578 — DX -= ring[AX]&gt;&gt;1; BX -= (sbyte)ring-byte&gt;&gt;1.</summary>
    private void CenterDXBX9567()
    {
        SceneSystem.HotSpot = "CenterDXBX9567";
        // 9567: push AX / 9568: push SI — transparent (model restores both)
        ushort savedAx = Ax, savedSi = Si;
        RingSlot9559();                  // 9569: call 9559 — AX = id indexes the ring
        Ax = EsPage.W(Si); Si = (ushort)(Si + 2);   // 956A: lodsw ES:[SI] — Ax = W[Si]; Si += 2
        Ax = (ushort)(Ax & 0x0FFF);                   // 956C: and AH,0x0F
        Ax >>= 1;                                      // 956F: shr AX,1
        Dx = (ushort)(Dx - Ax);                         // 9570: sub DX,AX
        AlByte = EsPage.B(Si); Si = (ushort)(Si + 1);   // 9572: lodsb ES:[SI]
        AlByte = (byte)(AlByte >> 1);                    // 9573: shr AL,1
        // 9575: cbw — AL sign-extends into AH; only AL feeds BX below, and
        // cbw's effect on AH is unobserved (AH is restored by pop AX).
        Bx = (ushort)(Bx - (sbyte)AlByte);               // 9576: sub BX,AX — AX = (sbyte)AL
        Ax = savedAx; Si = savedSi;                      // 9577/9578: pop SI / pop AX
        // EsSeg stays staged (the target leaves ES = W[5FD9]).
    }

    // ------------------------------------------------------------------
    // 017E:9959 — InsertEntity. Appends an entity at 0x47CA + count*0x11,
    // centres it via 9567, then folds the ring's own DX/BX into +4/+6.
    // ------------------------------------------------------------------

    /// <summary>017E:9959..99A5 — insert entity; AX = id on entry.</summary>
    private void InsertEntity9959()
    {
        SceneSystem.HotSpot = "InsertEntity9959";
        FetchSetElement(_fetchSetElementForcedId); // 9959: call 94A4 — forced-id stub (self-mod patched)
        CenterDXBX9567();                  // 9962: call 9567 — centres DX/BX on the ring slot for id=AX
        // 9961: push SI — caller's SI preserved by the target (pop at 9998)
        ushort savedSi = Si;
        // 9965: mov BP,AX — BP = id; 996F: xchg BP,AX — BP = count_low*0x11.
        // The target leaves BP = count_low*0x11 after 9959 returns; model it.
        ushort countOld = Ds.W(0x47C8);    // 9967: mov AX,[DI] — count
        Ds.W(0x47C8, (ushort)(countOld + 1)); // 9969: inc word [47C8]
        ushort countLow = (ushort)(countOld & 0xFF); // 8-bit `mul AH` uses AL only
        Bp = (ushort)(countLow * 0x11);   // 996B/996D/996F: AH=0x11; mul AH; xchg BP,AX
        ushort base_ = (ushort)(0x47CA + countLow * 0x11); // 9970: lea DI,[BP+DI+2]
        Ds.W(base_, Dx);                   // W[DI+0] = DX
        Ds.W((base_ + 2) & 0xFFFF, Bx);   // W[DI+2] = BX
        Ds.W((base_ + 8) & 0xFFFF, Ax);   // W[DI+8] = id (AX)
        Ds.W((base_ + 0xA) & 0xFFFF, savedSi); // W[DI+0xA] = caller SI
        Ds.B((base_ + 0xC) & 0xFFFF, 0);  // byte[DI+0xC] = 0 — flags
        // 998F-ish: call 9559 with AX = id; lodsw ES:[SI]; and AH,0x0F;
        // Dx += AX; then the 8-bit ring fold into BL/BH.
        RingSlot9559();                     // Ax = id still; SI = ring slot
        ushort ringWord = EsPage.W(Si);     // 9985: lods AX,ES:[SI] — Ax = W[Si]
        Si = (ushort)(Si + 2);               // 9985: lodsw advances SI by 2
        ringWord = (ushort)(ringWord & 0x0FFF); // 9987: and AH,0x0F
        Dx = (ushort)(Dx + ringWord);       // 998A: add DX,AX
        // 998C: add BL,ES:[SI] — 8-bit add of the ring WORD's low byte, read
        // at the POST-lodsw SI (the word above's high-byte neighbour slot).
        // 998F: adc BH,0 — carry from the 8-bit add propagates into BH.
        byte blSum = (byte)(BlByte + EsPage.B(Si));
        bool carry = blSum < BlByte;        // 8-bit add carry (unsigned overflow)
        BlByte = blSum;
        BhByte = (byte)(BhByte + (carry ? 1 : 0));
        Ds.W((base_ + 4) & 0xFFFF, Dx);    // W[DI+4] = DX
        Ds.W((base_ + 6) & 0xFFFF, Bx);   // W[DI+6] = BX
        Si = savedSi;                       // 99A4: pop SI
        // AX: the target's last AX write was inside 9559/lodsw chain — the
        // port leaves Ax as RingSlot9559+lodsw left it; callers re-establish
        // their own AX (0D5A does `mov AX,[DI+8]` right after).
    }

    // ------------------------------------------------------------------
    // 017E:98D8 — DeleteEntity. Compacts the entity table down by one slot
    // (rep movsb of (count-i-1)*0x11 bytes) and fixups the 0x5395 pointer
    // table. DI = entity pointer on entry.
    // ------------------------------------------------------------------

    /// <summary>017E:98D8..9958 — delete entity at DI; compact; fixup refs.</summary>
    private void DeleteEntity98D8()
    {
        SceneSystem.HotSpot = "DeleteEntity98D8";
        FetchSetElement(_fetchSetElementForcedId); // 98D8: call 94A4 — forced-id stub
        ushort count = Ds.W(0x47C8);      // 98DB-ish: mov SI,0x47C8; lodsw — count
        if (count == 0) return;            // test/jz ret path
        ushort countLow = (ushort)(count & 0xFF);
        ushort base_ = (ushort)(0x47CA + countLow * 0x11); // entity base = last slot
        // The target walks from the LAST slot (SI = base) towards DI; the
        // `cmp DI,SI; jae ret` guard means deletion proceeds only when the
        // target entity is strictly before the last slot.
        if (Di >= base_) return;            // 98E9/98EB: cmp DI,SI; jae 991C (bare ret)
        Ds.B((Di + 0xC) & 0xFFFF, (byte)(Ds.B((Di + 0xC) & 0xFFFF) | 0x80)); // 98ED: or byte[DI+0xC],0x80
        // 98F1: push SI; 98F2: push DI; 98F3: mov SI,DI; 98F5: call 99FB —
        // Seam cascade (99FB reads SI = entity pointer; unported, reports only).
        Si = Di;
        Seam("99FB", 0x99FB);
        // 98F9: pop CX — INTENTIONAL: pops the pushed SI (entity base) into
        // CX. CX = base = 0x47CA + count_low*0x11.
        ushort cx = base_;
        // push DI; lea SI,[DI+0x11]; sub CX,SI → CX = (count-i-1)*0x11 —
        // the compaction byte count. je skips the move when zero.
        int compact = (cx - ((Di + 0x11) & 0xFFFF)) & 0xFFFF;
        if (compact != 0)
        {
            // rep movsb CX bytes DS:SI → ES:DI (DS=ES here; same page).
            for (int i = 0; i < compact; i++)
            {
                Ds.B((Di + i) & 0xFFFF, Ds.B((Di + 0x11 + i) & 0xFFFF));
            }
        }
        Ds.W(0x47C8, (ushort)(count - 1)); // dec word [47C8]
        // 991D-ish fixup table @0x5395: 4 words; each W ≥ DI gets W -= 0x11.
        for (int i = 0; i < 4; i++)
        {
            int addr = (0x5395 + 2 * i) & 0xFFFF;
            ushort v = Ds.W(addr);
            if (v >= Di) Ds.W(addr, (ushort)(v - 0x11));
        }
        // pop DI — model never wrote Di; preserved.
    }

    // ------------------------------------------------------------------
    // 017E:99AF — MergeEntity. Adds (DX,BX) deltas into the entity at DI,
    // then sign-selects words back through an 8-byte stack frame before the
    // 99FB seam. The target's frame lives on the machine stack; the model
    // uses a local buffer (the frame is dead space otherwise — only 99FB,
    // itself a seam, could observe it).
    // ------------------------------------------------------------------

    /// <summary>017E:99AF..99FA — merge deltas (DX,BX) into entity at DI.</summary>
    private void MergeEntity99AF()
    {
        SceneSystem.HotSpot = "MergeEntity99AF";
        FetchSetElement(_fetchSetElementForcedId); // 99AF: call 94A4 — forced-id stub
        // 99B2: mov SI,DI — SI = entity pointer; 99B4: sub SP,8; 99B7: mov DI,SP
        // The 4 `movs` at 99BB..99BE copy entity words 0,2,4,6 onto the frame.
        ushort[] frame = new ushort[4];
        for (int i = 0; i < 4; i++) frame[i] = Ds.W((Di + 2 * i) & 0xFFFF);
        // 99BF: sub SI,8 → SI back to the entity; 99C2: sub DI,8 → DI = frame.
        // 99C5..99CD: entity += (DX,BX,DX,BX) — the frame holds the OLD words.
        Ds.W(Di, (ushort)(Ds.W(Di) + Dx));                       // add [SI],DX
        Ds.W((Di + 2) & 0xFFFF, (ushort)(Ds.W((Di + 2) & 0xFFFF) + Bx)); // add [SI+2],BX
        Ds.W((Di + 4) & 0xFFFF, (ushort)(Ds.W((Di + 4) & 0xFFFF) + Dx)); // add [SI+4],DX
        Ds.W((Di + 6) & 0xFFFF, (ushort)(Ds.W((Di + 6) & 0xFFFF) + Bx)); // add [SI+6],BX
        // 99D0..99EF: sign-selected copy-back frame ← entity:
        //   DX < 0 (signed): frame[0] ← entity[0]      (js 99DC path)
        //   DX ≥ 0:           frame[2] ← entity[4]      (fall-through 99D4)
        //   BX < 0:           frame[1] ← entity[2]      (js 99EC path)
        //   BX ≥ 0:           frame[3] ← entity[6]      (fall-through 99E4)
        if ((SInt16)Dx < 0) frame[0] = Ds.W(Di); else frame[2] = Ds.W((Di + 4) & 0xFFFF);
        if ((SInt16)Bx < 0) frame[1] = Ds.W((Di + 2) & 0xFFFF); else frame[3] = Ds.W((Di + 6) & 0xFFFF);
        // 99F2: mov SI,DI → SI = frame; 99F4: call 99FB — Seam (unported
        // cascade; reads the frame via SI, gates on 600F/600D/600B).
        Seam("99FB", 0x99FB);
        // 99F7: add SP,8 — frame dies; nothing outside 99FB can observe it.
        _ = frame;
    }

    // ------------------------------------------------------------------
    // 017E:0D5A — the walk tick (scheduler period 3). Phase 1 drives the
    // fixed scene record at 0x547F (countdowns, RNG reseeds, entity spawns
    // via 9959); phase 2 walks the entity table from 0x47CA, mutating ids
    // and merging deltas, deleting out-of-range entities via 98D8.
    // ------------------------------------------------------------------

    /// <summary>017E:0D5A..0E46 — walk tick; SI record base 0x547F.</summary>
    private void Walk0D5A()
    {
        SceneSystem.HotSpot = "Walk0D5A";
        ushort si = 0x547F;                  // 0D5A: mov SI,0x547F — fixed record
        // ---- Phase 1: the 0x547F record ----
        Ds.B((si + 7) & 0xFFFF, (byte)(Ds.B((si + 7) & 0xFFFF) - 1)); // 0D5D: dec byte[SI+7]
        byte bl = Ds.B((si + 7) & 0xFFFF);  // 0D60: mov BL,[SI+7]
        bool blit = bl <= 0x10;              // 0D63: cmp BL,0x10 — JA skips when BL>0x10
        if (blit)
        {
            // 0D68: push SI; 0D69: call 0F27; 0D6C: pop SI — SI preserved.
            // 0F27's `je 0F40` branches on the CALLER's flags: ZF = (BL==0x10)
            // from the cmp at 0D63. Push/pop don't touch flags.
            Blit0F27(entryZF: bl == 0x10);
        }
        Ds.W((si + 4) & 0xFFFF, (ushort)(Ds.W((si + 4) & 0xFFFF) - 1)); // 0D6D: dec word[SI+4]
        if ((SInt16)Ds.W((si + 4) & 0xFFFF) < 0) // 0D70: jns 0DB9 — skip reseed when ≥ 0
        {
            Ds.B((si + 6) & 0xFFFF, (byte)(Ds.B((si + 6) & 0xFFFF) - 1)); // 0D72: dec byte[SI+6]
            if ((sbyte)Ds.B((si + 6) & 0xFFFF) >= 0) // 0D75: jns 0D88
            {
                SpawnBlock0D88();
            }
            else
            {
                // 0D77: call AFF2 (NextRaw); and AL,0x7F; [SI+6]=AL;
                // AL=AH; AH=0; [SI+4]=AX — reseed the word from the raw output.
                Ax = NextRawAff2();           // AFF2: AX = LCG output window (5E45 state)
                AlByte = (byte)(AlByte & 0x7F);
                Ds.B((si + 6) & 0xFFFF, AlByte);
                AlByte = AhByte;              // 0D7F: mov AL,AH
                AhByte = 0;                    // 0D81: xor AH,AH
                Ds.W((si + 4) & 0xFFFF, Ax); // 0D83: mov [SI+4],AX
            }
        }
        // ---- 0DB9..0DBE: phase-1 tail — every path above converges here ----
        Ds.B(si, (byte)(Ds.B(si) - 1));          // 0DB9: dec byte[SI]
        if ((sbyte)Ds.B(si) < 0) Respawn0E47();   // 0DBB: jns 0DC0; 0DBD: call 0E47
        // 0DC0: entity-table walk — always runs (0E46 jcxz when count==0).
        Phase2Walk0D5A();
    }

    /// <summary>017E:0D88..0DB8 — RNG-gated entity spawn. Rejects fall through to 0DB9.</summary>
    private void SpawnBlock0D88()
    {
        SceneSystem.HotSpot = "SpawnBlock0D88";
        Ax = NextRawAff2();            // 0D88: call AFF2 — raw LCG window (5E45)
        Bx = Ax;                           // 0D8B: mov BX,AX
        Dx = Ax;                           // 0D8D: mov DX,AX
        Bx = (ushort)(Bx & 0x7F);      // 0D8F: and BX,0x7F — BL = raw & 0x7F
        if (BlByte >= 0x60) return;    // 0D92/0D95: cmp BL,0x60; jae 0DB9 — reject
        if (BlByte < 0x30) return;      // 0D97/0D9A: cmp BL,0x30; jb 0DB9 — reject
        byte dl = DlByte, dh = DhByte;   // 0D9C: xchg DL,DH
        DlByte = dh; DhByte = dl;
        DhByte = (byte)((DhByte << 1) | (DhByte >> 7)); // 0D9E: rol DH,1
        Dx = (ushort)(Dx & 0x1FF);      // 0DA0: and DX,0x1FF
        if (Dx >= 0x140) return;         // 0DA4/0DA8: cmp DX,0x140; jae 0DB9 — reject
        Ax = (ushort)(BlByte & 7);       // 0DAA/0DAC: mov AX,BX; and AX,7
        Ax = (ushort)(Ax + 0x1C);        // 0DAF: add AX,0x1C — entity id 0x1C..0x23
        ushort saveSi = Si;                // 0DB2: push SI
        Si = 0;                            // 0DB3: xor SI,SI
        InsertEntity9959();                  // 0DB5: call 9959 — SI=0 selects slot 0
        Si = saveSi;                         // 0DB8: pop SI
    }

    /// <summary>017E:0DC0..0E44 — the entity-table walk (phase 2 of 0D5A).</summary>
    private void Phase2Walk0D5A()
    {
        Di = 0x47CA;                          // 0DC0: mov DI,0x47CA — first entity slot
        ushort count = Ds.W(0x47C8);            // 0DC3: mov CX,[DI-2] — count
        if (count == 0) return;                 // 0DC6: jcxz 0E46 — empty table
        for (ushort i = 0; i < count; i++)
        {
            // 0DC8: mov AX,[DI+8] — entity id
            Ax = Ds.W((Di + 8) & 0xFFFF);
            Dx = Ds.W((Di + 0xA) & 0xFFFF);    // 0DCB: mov DX,[DI+0x0A] — saved SI field
            byte id = AlByte;
            if (id < 0x14)                      // 0DCF: cmp AL,0x14; jb 0E05 — shift path
            {
                Ax = (ushort)(Ax >> 1);          // 0E05: shr AX,1
                Ax = (ushort)(Ax >> 1);          // 0E07: shr AX,1 — AX >>= 2
                // 0E09..0E13: rol word[0],1 / rcl AX,1 ×2 — the memory word's
                // shifted-out bits feed AX through CF:
                //   AX = (AX<<2) | (M_old_bit15<<1) | M_old_bit14, M = W[0].
                ushort m = Ds.W(0);
                int mBit15 = (m >> 15) & 1;
                int mBit14 = (m >> 14) & 1;
                Ds.W(0, (ushort)((m << 1) | (m >> 15))); // 0E09: rol word[0],1
                Ds.W(0, (ushort)((Ds.W(0) << 1) | (Ds.W(0) >> 15))); // 0E0E: rol word[0],1 (second)
                Ax = (ushort)(((Ax << 1) | mBit15) << 1 | mBit14);   // rcl AX,1 ×2 with those CFs
                // NOTE: the rcl chain uses CF set by each rol; the first rcl
                // takes CF = M_old_bit15, the second CF = M1_bit15 = M_old_bit14.
                // AX's own MSB flows into CF between them but the next rol
                // overwrites CF, so it is unobserved. ✓
            }
            else if (id < 0x1C)                 // 0DD3: cmp AL,0x1C; jb 0DDE — Mix path
            {
                Bx = Ds.W((Di + 0xD) & 0xFFFF); // 0DDE: mov BX,[DI+0x0D]
                Mix0EED();                       // 0DE1: call 0EED — mixes DL/BL
                BhByte = BlByte; BlByte = BhByte; // 0DE4: xchg BL,BH
                DhByte = DlByte; DlByte = DhByte; // 0DE6: xchg DL,DH
                Mix0EED();                         // 0DE8: call 0EED (swapped halves)
                BhByte = BlByte; BlByte = BhByte; // 0DEB: xchg BL,BH
                DhByte = DlByte; DlByte = DhByte; // 0DED: xchg DL,DH
                Ds.W((Di + 0xD) & 0xFFFF, Bx);   // 0DEF: mov [DI+0x0D],BX
                ushort m = Ds.W(0);                // 0DF2: mov AX,[0]
                for (int r = 0; r < 3; r++) m = (ushort)((m << 1) | (m >> 15)); // 3× rol AX,1
                Ds.W(0, m);                         // 0DF2-ish: mov [0],AX
                Ax = (ushort)(m & 7);                 // 0DFE: and AX,7
                AlByte = (byte)(AlByte + 0x14);       // 0E00-ish: add AL,0x14
            }
            else                                  // 0DD7: inc AX; cmp AL,0x2D; jbe 0E15 / jmp 0E3B
            {
                Ax = (ushort)(Ax + 1);              // 0DD7: inc AX
                if ((byte)AlByte <= 0x2D)           // 0DD8: cmp AL,0x2D; jbe 0E15 — keep
                {
                    // fall into 0E15 below
                }
                else
                {
                    DeleteGate0E3B();               // 0E3B: push DI; call 98D8; pop DI
                    // After deletion the walk continues: 0E40 pop CX / 0E41
                    // add DI,0x11 / 0E44 loop — the deleted slot is gone and
                    // the loop countCX still steps.
                    Di = (ushort)(Di + 0x11);       // 0E41: add DI,0x11
                    continue;
                }
            }
            // 0E15: merge point — store id, sign-extend the coord bytes, merge.
            Ds.W((Di + 8) & 0xFFFF, Ax);   // 0E15: mov [DI+8],AX
            BlByte = DhByte;                   // 0E18: mov BL,DH
            Ax = Bx;                          // 0E1A: mov AX,BX
            Ax = (ushort)(sbyte)AlByte;         // 0E1C: cbw — AX = (sbyte)AL = (sbyte)DH
            Bx = Ax;                           // 0E1D: mov BX,AX
            Ax = Dx;                            // 0E1F: mov AX,DX
            Ax = (ushort)(sbyte)AlByte;         // 0E21: cbw — AX = (sbyte)DL
            Dx = Ax;                            // 0E22: mov DX,AX
            MergeEntity99AF();                   // 0E25: call 99AF — DI = entity, deltas (DX,BX)
            // 0E28: pop DI — model never wrote Di.
            // 0E2D delete gate: entity[0] ≥ 0x140 (unsigned) OR entity[4] < 0
            // OR entity[6] < 0 → DeleteEntity98D8.
            if (Ds.W(Di) >= 0x140 || (SInt16)Ds.W((Di + 4) & 0xFFFF) < 0 || (SInt16)Ds.W((Di + 6) & 0xFFFF) < 0)
            {
                DeleteEntity98D8();           // 0E3C: call 98D8
                // NOTE: the target's loop decrements CX each iteration; a
                // deletion shrinks the table by one while CX still counts the
                // old size — the last iteration then walks one slot past the
                // new end. That is the target's literal behaviour; the model
                // loop bound (count at entry) reproduces it exactly.
            }
            Di = (ushort)(Di + 0x11);          // 0E41: add DI,0x11
        }
        // 0E44: loop → exits when CX=0 → 0E46 (bare ret region).
    }

    /// <summary>017E:0E3B..0E3F — push DI; call 98D8; pop DI (delete gate body).</summary>
    private void DeleteGate0E3B()
    {
        DeleteEntity98D8();
    }

    // ------------------------------------------------------------------
    // 017E:0F27 — blit dispatcher. Branches on the CALLER's entry ZF
    // (`je 0F40` at 0F32 reads flags set before the call — from 0D5A's
    // `cmp BL,0x10` at 0D63). AL = BL on entry.
    // ------------------------------------------------------------------

    /// <summary>017E:0F27..0F50 — blit dispatcher; entryZF = caller's ZF at call.</summary>
    private void Blit0F27(bool entryZF)
    {
        SceneSystem.HotSpot = "Blit0F27";
        AlByte = BlByte;                    // 0F27: mov AL,BL
        Bx = 0x180;                          // 0F29: mov BX,0x180
        Cx = 0x54;                           // 0F2C: mov CX,0x54
        Dx = 0x3A30;                          // 0F2F: mov DX,0x3A30
        if (entryZF) goto target0F40;          // 0F32: je 0F40 — caller ZF
        Dx = 0x39DC;                          // 0F34: mov DX,0x39DC
        if (AlByte == 0x0A) goto target0F40;  // 0F37: cmp AL,0x0A; je 0F40
        FarCall(0x44A0);                       // 0F3B: call far [44A0] — unregistered → auto-seam
        return;
    target0F40:
        EsSeg = (ushort)Ds.BaseSegment;        // 0F40/0F41: push DS; pop ES — ES = DS
        FarCall(0x440C);                       // 0F42: call far [440C]
        Seam("9439", 0x9439);                   // 0F46: call 9439 — unported callee
        Dx = 0x3988;                          // 0F49: mov DX,0x3988
        FarCall(0x449C);                       // 0F4C: call far [449C]
    }

    // ------------------------------------------------------------------
    // 017E:0EED — Mix. Mixes DL and BL through a 5×rotate-left / 3×shift-right
    // chain; the negative-DL path adds a final 8-bit NEG of AL.
    // ------------------------------------------------------------------

    /// <summary>017E:0EED..0F26 — Mix(DL,BL) → (DL,BL).</summary>
    private void Mix0EED()
    {
        SceneSystem.HotSpot = "Mix0EED";
        Ax = AlByte;                         // 0EED/0EEF: xor AX,AX; mov AL,DL — AX = DL, AH = 0
        bool negative = (AlByte & 0x80) != 0; // 0EF1/0EF3: or AL,AL; js 0F0C — DL ≥ 0x80
        if (!negative)
        {
            AlByte = (byte)(AlByte + BlByte); // 0EF5: add AL,BL
            Ax = (ushort)((Ax << 5) | (Ax >> 11)); // 0EF7..0EFF: 5× ror AX,1 = rotr by 5
            AhByte = (byte)(AhByte >> 3);     // 0F01..0F05: 3× shr AH,1
            BlByte = AhByte;                   // 0F07: mov BL,AH
            DlByte = AlByte;                   // 0F09: mov DL,AL
            return;
        }
        AlByte = (byte)(0 - AlByte);          // 0F0C: neg AL (8-bit)
        AlByte = (byte)(AlByte + BlByte);     // 0F0E: add AL,BL
        Ax = (ushort)((Ax << 5) | (Ax >> 11)); // 5× ror AX,1
        AhByte = (byte)(AhByte >> 3);          // 3× shr AH,1
        BlByte = AhByte;                       // 0F20: mov BL,AH
        AlByte = (byte)(0 - AlByte);          // 0F22: neg AL
        DlByte = AlByte;                       // 0F24: mov DL,AL
    }

    // ------------------------------------------------------------------
    // 017E:0E47 — Respawn. Re-arms the 0x547F record's countdowns and
    // spawns one entity through 9959. SI = 0x547F on entry (set by 0D5A).
    // ------------------------------------------------------------------

    /// <summary>017E:0E47..0EEC — respawn the walk record; SI = record base.</summary>
    private void Respawn0E47()
    {
        SceneSystem.HotSpot = "Respawn0E47";
        ushort si = Si;                       // record base 0x547F (0D5A keeps SI)
        Ds.B((si + 1) & 0xFFFF, (byte)(Ds.B((si + 1) & 0xFFFF) - 1)); // 0E47: dec byte[SI+1]
        if ((sbyte)Ds.B((si + 1) & 0xFFFF) >= 0) // 0E4A: jns 0E7C — skip re-init
        {
            goto tail0E7C;
        }
        {
            // 0E4C..0E60: re-arm byte[SI+7] from W[0] bit tests.
            if ((Ds.W(0) & 3) == 0) Ds.B((si + 7) & 0xFFFF, 0x0B); // 0E4C/0E54: test [0],3 / mov byte[SI+7],0x0B
            if ((Ds.W(0) & 0x000C) == 0) Ds.B((si + 7) & 0xFFFF, 0x11); // 0E58/0E60: test [0],0x000C / mov byte[SI+7],0x11
            Ax = NextRawAff2();                 // 0E64: call AFF2 — CX = raw window
            Cx = Ax;
            Bx = 7;                             // 0E69: mov BX,7 — mask
            Ax = NextMasked(7);                   // 0E6C: call AFDD — AX = output & 7
            Ds.B((si + 1) & 0xFFFF, AlByte);     // 0E6F: mov [SI+1],AL
            if (AlByte >= 4) Cx = (ushort)((Cx & 0x00FF) | ((byte)(ChOf(Cx) | 0x40) << 8)); // 0E72/0E76: cmp AL,4 / or CH,0x40
            Ds.W((si + 2) & 0xFFFF, Cx);         // 0E79: mov [SI+2],CX
        }
    tail0E7C:
        Ds.B(si, 8);                           // 0E7C: mov byte[SI],8 — re-arm countdown
        AlByte = Ds.B((si + 2) & 0xFFFF);       // 0E7F: mov AL,[SI+2] — AH stays STALE (literal)
        Di = Ax;                                 // 0E82: mov DI,AX — AH is whatever preceded
        BlByte = Ds.B((si + 3) & 0xFFFF);       // 0E84: mov BL,[SI+3]
        Ax = (ushort)(Ax & 0x0010);              // 0E87: and AX,0x0010 — tests bit 4 of [SI+2]
        if (AlByte != 0)                          // 0E8A: jne 0E9B — bit 4 set
        {
            // 0E9B..0ECA: the clamp/normalize path.
            AlByte = Ds.B((si + 3) & 0xFFFF);   // 0E9B: mov AL,[SI+3]
            AhByte = AlByte;                       // 0E9E: mov AH,AL
            Ax = (ushort)(Ax & 0xC03F);             // 0EA0: and AX,0xC03F
            if ((AhByte & 0x40) != 0)               // 0EA3: test AH,0x40; je 0ECD
            {
                ushort mOld = Ds.W(0);
                Ds.W(0, (ushort)((mOld << 1) | (mOld >> 15))); // 0EA8: rol word[0],1 — CF = old bit15
                if (((mOld >> 15) & 1) == 0) goto skip0ECD; // 0EAC: jae 0ECD — CF=0 (old bit15=0) → skip clamp
                // CF=1 path: 0EAE..0ECA
                byte cl = 0x0A;                          // 0EAE: mov CL,0x0A
                if ((sbyte)AhByte < 0) cl = (byte)(0 - cl); // 0EB0..0EB4: or AH,AH / jns / neg CL
                AlByte = (byte)(AlByte + cl);             // 0EB6: add AL,CL
                if ((sbyte)AlByte < 0)                    // 0EB8: jns 0EBF
                {
                    AhByte = (byte)(AhByte ^ 0x80);      // 0EBA: xor AH,0x80
                    AlByte = 0;                            // 0EBD: xor AL,AL
                }
                if (AlByte >= 0x40)                      // 0EBF: cmp AL,0x40; jb 0EC8
                {
                    AlByte = 0x3F;                        // 0EC3: mov AL,0x3F
                    AhByte = (byte)(AhByte ^ 0x80);      // 0EC5: xor AH,0x80
                }
                AhByte = (byte)(AhByte | AlByte);         // 0EC8: or AH,AL
                Ds.B((si + 3) & 0xFFFF, AhByte);          // 0ECA: mov [SI+3],AH — AH write; AL discarded
            }
        skip0ECD:
            AlByte = (byte)(AlByte + 0xE0);          // 0ECD: add AL,0xE0
            Fold4AF8();                                // 0ECF: call 4AF8 — BL += 0x20 fold
            DhByte = BlByte;                           // 0ED2: mov DH,BL
            Si = Dx;                                     // 0ED4: mov SI,DX — STALE DX flows into the entity's +0xA field
            Ax = 0x14;                                   // 0ED6: mov AX,0x14 — the 0E87..0E97 id math is OVERWRITTEN (dead)
        }
        else
        {
            // 0E8C..0E99: the bit-4-clear path.
            Bx = (ushort)(Bx & 0x0006);             // 0E8C: and BX,6 — FULL BX (stale BH bit 1 leaks in)
            Si = Ds.W((Bx + 0x15A8) & 0xFFFF);    // 0E8F: mov SI,[BX+15A8] — table-indexed record
            Bx = (ushort)(Bx + Bx);                  // 0E93: add BX,BX
            Ax = (ushort)(Ax + Bx);                  // 0E95: add AX,BX
            AlByte = (byte)(AlByte + 4);            // 0E97: add AL,4
            // 0E99: jmp 0ED9 — falls into the shared spawn tail below.
        }
        // 0ED9..0EE7: spawn through 9959.
        Di = (ushort)(Di & 0x000C);                      // 0ED9: and DI,0x000C → {0,4,8,C}
        Bx = Ds.W((Di + 0x159A) & 0xFFFF);              // 0EDC: mov BX,[DI+0x159A]
        Dx = Ds.W((Di + 0x1598) & 0xFFFF);              // 0EE0: mov DX,[DI+0x1598]
        InsertEntity9959();                               // 0EE4: call 9959 — AX = 0x14 id
        Ds.W((Di + 0x0D) & 0xFFFF, 0);                  // 0EE7: mov word[DI+0x0D],0
        // 0EEC: ret (no-op). SI left clobbered by the 0E8F table load on one
        // path / by 0ED4 on the other — the caller (0D5A @0DBD) never reads
        // SI after the call. ✓
    }

    private static byte ChOf(ushort cx) => (byte)((cx >> 8) & 0xFF);

    // ------------------------------------------------------------------
    // 017E:4AF8 — fold. Two exit conventions: BH≥0x40 path returns the
    // folded value in BX (DX = ±0x20); BH<0x40 path returns it in DX (BX
    // clobbered to 0xFFE0/0x0020). Callers rely on whichever register the
    // path lands in.
    // ------------------------------------------------------------------

    /// <summary>017E:4AF8..4B2A — BL += 0x20 fold; BH≥0x40 path returns it
    /// in BX (DX = ±0x20); BH&lt;0x40 path returns it in DX (BX = 0xFFE0/0x0020).</summary>
    private void Fold4AF8()
    {
        SceneSystem.HotSpot = "Fold4AF8";
        Bx = Ax;                             // 4AF8: mov BX,AX
        BlByte = (byte)(BlByte + 0x20);       // 4AFA: add BL,0x20
        BhByte = (byte)(BlByte & 0x7F);       // 4AFD/4AFF: mov BH,BL; and BH,0x7F
        if (BhByte < 0x40) goto lowPath4B1A; // 4B02/4B05: cmp BH,0x40; jb 4B1A
        {
            // 4B07..4B19: high path — result in BX, DX = ±0x20.
            Dx = 0x20;                         // 4B07: mov DX,0x20
            AlByte = (byte)(AlByte - 0x40);    // 4B0A: sub AL,0x40
            if ((sbyte)BlByte >= 0)             // 4B0C/4B0E: or BL,BL; jns 4B16
            {
                // nothing
            }
            else
            {
                Dx = (ushort)(0 - Dx);          // 4B10: neg DX
                AlByte = (byte)(AlByte - 0x80); // 4B12: sub AL,0x80
                AlByte = (byte)(0 - AlByte);    // 4B14: neg AL
            }
            Ax = (ushort)(sbyte)AlByte;         // 4B16: cbw
            Bx = Ax;                             // 4B17: mov BX,AX — DX = ±0x20 on this path
            return;
        }
    lowPath4B1A:
        // 4B1A..4B2A: low path — result in DX, BX clobbered to 0xFFE0/0x0020.
        bool blNeg = (sbyte)BlByte < 0;         // 4B1A: or BL,BL — tests the FOLDED BL
        Bx = 0xFFE0;                              // 4B1C: mov BX,0xFFE0 — clobbers BL; mov leaves flags intact
        if (!blNeg)                              // 4B1F: jns 4B27
        {
            // nothing
        }
        else
        {
            AlByte = (byte)(AlByte - 0x80);    // 4B21: sub AL,0x80
            AlByte = (byte)(0 - AlByte);        // 4B23: neg AL
            Bx = (ushort)(0 - Bx);               // 4B25: neg BX — 0xFFE0 → 0x0020
        }
        Ax = (ushort)(sbyte)AlByte;             // 4B27: cbw
        Dx = Ax;                                 // 4B28: mov DX,AX — BX left clobbered on this path
    }

    // ------------------------------------------------------------------
    // 017E:4B2B — gate + [11D0] update. Reads/writes the 0x11D0..0x11D4
    // state bytes; may call 4A84 (which seeds via 321E and divides via 4A93).
    // ------------------------------------------------------------------

    /// <summary>017E:4B2B..4B65 — gate; update [11D0]; optional 4A84 call.</summary>
    private void Gate4B2B()
    {
        SceneSystem.HotSpot = "Gate4B2B";
        if (Ds.B(0x11D4) != 0) goto rangeGate;   // 4B2B/4B2D: cmp byte[11D4],0; jne 4B39
        if (Ds.B(0x11D1) == 0) goto path4A84; // 4B32/4B34: cmp byte[11D1],0; je 4B55
        // [11D1] != 0 → je not taken → falls into 4B39 carrying cmp flags
        // (unobserved — every consumer re-derives flags).
        goto rangeGate;
    rangeGate:
        // 4B39: cmp BX,-77; jl 4B43 / 4B3E: cmp BX,0x4D; jle 4B65 (bare ret)
        if ((SInt16)Bx >= -77 && (SInt16)Bx <= 0x4D) return; // 4B65: bare ret — NO store
        Gate4B43();                          // 4B43..4B53: sign test + [11D0] store
        return;
    path4A84:
        // 4B55: mov DI,[11CE]; push BX; push DX; call 4A84; pop DX; pop BX; jb 4B65
        Di = Ds.W(0x11CE);
        ushort savedBx = Bx, savedDx = Dx;
        Div4A84();                              // 4B5B: call 4A84
        Dx = savedDx;                          // 4B5E: pop DX
        Bx = savedBx;                              // 4B5F: pop BX
        if (Carry) return;                      // 4B60: jb 4B65 — bare ret (CF from 4A84's tail leaks)
        Ds.B(0x11D0, AlByte);              // 4B62: mov [11D0],AL — AL = 4A84's return
    }

    /// <summary>017E:4B43..4B53 — [11D0] sign-test update.</summary>
    private void Gate4B43()
    {
        AlByte = Ds.B(0x11D0);           // 4B43: mov AL,[11D0]
        AhByte = AlByte;                  // 4B46: mov AH,AL
        AhByte = (byte)(AhByte - 0x40);  // 4B48: sub AH,0x40
        AhByte = (byte)(AhByte ^ BhByte); // 4B4B: xor AH,BH
        if ((sbyte)AhByte < 0) return;    // 4B4D: js 4B65 — bare ret, NO store
        AlByte = (byte)(AlByte & 0x80); // 4B4F: and AL,0x80
        AlByte = (byte)(AlByte | 0x40); // 4B51: or AL,0x40
        Ds.B(0x11D0, AlByte);        // 4B62: mov [11D0],AL (via 4B53 jmp)
    }

    // ------------------------------------------------------------------
    // 017E:4B66 — accumulator. Seeds via 4B2B, folds, divides by the
    // 0x6316 table, updates [11D5], accumulates into the caller's DX/BX.
    // ------------------------------------------------------------------

    /// <summary>017E:4B66.. — accumulate RNG-driven delta into DX/BX.</summary>
    private void Accum4B66()
    {
        SceneSystem.HotSpot = "Accum4B66";
        Gate4B2B();                       // 4B66: call 4B2B
        AlByte = Ds.B(0x11D0);             // 4B69: mov AL,[11D0] — AH STALE
        // 4B6C/4B6D: push DX / push BX — the target preserves the caller's
        // DX/BX across the divide chain and restores them at 4BBD/4BBE.
        ushort savedDx = Dx, savedBx = Bx;
        Bx = (ushort)((Bx << 1) & 0xFFFF); // 4B6E: shl BX,1
        if ((SInt16)Bx < 0) Bx = (ushort)(0 - Bx); // 4B70/4B72: jns / neg BX — |BX|
        Bp = Ds.W((Bx + 0x6316) & 0xFFFF); // 4B74: mov BP,[BX+6316] — table read (zero until 0F8E init lands)
        Fold4AF8();                          // 4B78: call 4AF8 — result in DX (low) or BX (high)
        Cx = 0x20;                           // 4B7B: mov CX,0x20
        Ax = Bp;                               // 4B7E: mov AX,BP
        ImulSigned(Dx);                         // 4B80: imul DX — DX:AX = BP * DX (signed)
        IdivSigned(Cx);                          // 4B82: idiv CX — Ax=q1, Dx=r1
        // 4B84: xchg BX,AX → BX=q1, AX=old BX (the |BX| value V)
        ushort bxSwap = Bx; Bx = Ax; Ax = bxSwap;
        ImulSigned(Bp);                        // 4B85: imul BP — DX:AX = V * BP
        IdivSigned(Cx);                          // 4B87: idiv CX — Ax=q2, Dx=r2
        Dx = Bx;                                  // 4B89: mov DX,BX — DX = q1
        Bx = Ax;                                  // 4B8B: mov BX,AX — BX = q2
        // 4B8D..4B91: AX = |s16 AX| (or AX,AX / jns / neg AX)
        if ((SInt16)Ax < 0) Ax = (ushort)(0 - Ax);
        Ax = (ushort)(Ax + Ds.W(0x11D5));      // 4B93: add AX,[11D5]
        if (AhByte > 1)                          // 4B97/4B9A: cmp AH,1; jbe 4BAE — block when AH > 1
        {
            Cx = Ax;                              // 4B9C: mov CX,AX — divisor = |q2|+W[11D5]
            Ax = Dx;                                // 4B9E: mov AX,DX — AX = q1
            Dx = (ushort)(((SInt16)Ax < 0) ? 0xFFFF : 0x0000); // 4BA0: cwd
            DlByte = AhByte;                          // 4BA1: mov DL,AH
            AhByte = AlByte;                          // 4BA3: mov AH,AL
            AlByte = 0;                                // 4BA5: xor AL,AL — ⇒ DX:AX = q1*256 exactly
            IdivSigned(Cx);                          // 4BA7: idiv CX — Ax=q3, Dx=r3
            Dx = Ax;                                  // 4BA9: mov DX,AX — DX = q3
            Ax = 0x100;                                // 4BAB: mov AX,0x0100
        }
        Ds.B(0x11D5, AlByte);                  // 4BAE: mov [11D5],AL — 0 (block) or low of |q2|+W[11D5]
        AlByte = AhByte;                          // 4BB1: mov AL,AH
        Ax = (ushort)(sbyte)AlByte;                 // 4BB3: cbw — AX = (sbyte)AL
        // 4BB4..4BB8: QUIRK — the branch tests BX's sign (q2) but negates AX.
        if ((SInt16)Bx < 0) Ax = (ushort)(0 - Ax); // 4BB6: jns 4BBA / 4BB8: neg AX
        Bx = savedBx;                              // 4BBA: pop BX
        Bx = (ushort)(Bx + Ax);                  // 4BBB: add BX,AX — BX = callerBX + Ax
        Ax = savedDx;                              // 4BBD: pop AX — the caller's DX lands in AX!
        Dx = (ushort)(Dx + Ax);                  // 4BBE: add DX,AX — DX = callerDX + Ax
        Ax = Bx;                                  // 4BC0: mov AX,BX
        Ax = (ushort)(Ax + 0x60);                  // 4BC2: add AX,0x60
        if ((ushort)Ax < 0x00C0) return;      // 4BC5: cmp AX,0xC0; jb 4BD3 (ret)
        Ds.B(0x11D0, (byte)(Ds.B(0x11D0) + 0x80)); // 4BCA: add byte[11D0],0x80
        Dx = (ushort)(Dx + 0x8000);                  // 4BCF: add DX,0x8000
        // 4BD3: ret
    }

    // ------------------------------------------------------------------
    // Signed 16-bit multiply/divide helpers. C# integer division truncates
    // toward zero and the remainder takes the dividend's sign — matching the
    // 8086 idiv exactly. #DE (divisor 0 / quotient overflow) uses the lenient
    // Div16 convention: leave the register file untouched.
    // ------------------------------------------------------------------

    private void ImulSigned(ushort src)
    {
        int prod = (SInt16)Ax * (SInt16)src;
        Dx = (ushort)(prod >> 16);
        Ax = (ushort)prod;
    }

    private void IdivSigned(ushort divisor)
    {
        int dividend = (int)(((uint)Dx << 16) | (uint)Ax);
        int divisorS = (SInt16)divisor;
        if (divisorS == 0) return; // #DE guard — lenient (Div16 precedent)
        int q = dividend / divisorS;
        if (q < short.MinValue || q > short.MaxValue) return; // #DE guard
        Ax = (ushort)q;
        Dx = (ushort)(dividend % divisorS);
    }

    /// <summary>017E:4A84..4A92 — seed via 321E; divide via 4A93; DI preserved.</summary>
    private void Div4A84()
    {
        SceneSystem.HotSpot = "Div4A84";
        ushort savedDi = Di;                 // 4A84: push DI
        Seed321E();                                // 4A85: call 321E — DX/BX seed
        Cx = Ds.W((Di + 4) & 0xFFFF);         // 4A88: mov CX,[DI+4]
        Di = Ds.W((Di + 2) & 0xFFFF);         // 4A8B: mov DI,[DI+2]
        Div4A93();                                  // 4A8E: call 4A93
        Di = savedDi;                              // 4A91: pop DI
    }

    /// <summary>017E:4A93..4ADF — signed coordinate-delta divider.</summary>
    private void Div4A93()
    {
        SceneSystem.HotSpot = "Div4A93";
        Bx = (ushort)(Cx - Bx);   // 4A93/4A95: sub BX,CX; neg BX — net BX = CX-BX
        Dx = (ushort)(Di - Dx);   // 4A97/4A99: sub DX,DI; neg DX — net DX = DI-DX
        // 4A9B..4AA8: range gate — halve both deltas when BX is outside [-128,127].
        if ((SInt16)Bx < -128 || (SInt16)Bx >= 0x80) // 4A9B/4A9E + 4AA0/4AA4
        {
            Bx = (ushort)(((SInt16)Bx) >> 1);   // 4AA6: sar BX,1
            Dx = (ushort)(((SInt16)Dx) >> 1);   // 4AA8: sar DX,1
        }
        BhByte = BlByte;           // 4AAA: mov BH,BL
        BlByte = 0;                 // 4AAC: xor BL,BL — BX = BL<<8
        // 4AAE..4AB4: AX = |s16 BX| (or BX,BX / jns / neg AX)
        Ax = (SInt16)Bx >= 0 ? Bx : (ushort)(0 - Bx);
        Di = Dx;                              // 4AB8: mov DI,DX
        Cx = (SInt16)Dx >= 0 ? Dx : (ushort)(0 - Dx); // 4AB6..4ABE: CX = |s16 DX|
        if ((ushort)Cx < (ushort)Ax)            // 4AC0: cmp CX,AX; jb 4AE0
        {
            Div4AE0();
            return;
        }
        if (Cx == 0)                            // 4AC4/4AC7: cmp CX,1; jb 4ADF — BARE RET
        {
            Carry = true;                          // 4ADF: ret — CF=1 from the cmp leaks to the caller
            return;
        }
        Ax = 0x20;                              // 4AC9: mov AX,0x20
        Cx = Dx;                                  // 4ACC: mov CX,DX — SIGNED divisor (not |DX|)
        ImulSigned(Bx);                          // 4ACE: imul BX — DX:AX = 0x20 * BX
        IdivSigned(Cx);                          // 4AD0: idiv CX — Ax=q, Dx=r
        Dx = Di;                                  // 4AD2: mov DX,DI
        if ((SInt16)Cx < 0)                       // 4AD4..4AD6: or CX,CX; js 4ADC
        {
            AlByte = (byte)(AlByte + 0xC0);       // 4ADC: add AL,0xC0
        }
        else
        {
            AlByte = (byte)(AlByte + 0x40);       // 4AD8: add AL,0x40
        }
        Carry = false;                              // 4ADA/4ADE: clc
    }

    /// <summary>017E:4AE0..4AF7 — the CX&lt;AX alternative divider.</summary>
    private void Div4AE0()
    {
        SceneSystem.HotSpot = "Div4AE0";
        // 4AE0/4AE3: cmp AX,1; jb 4ADF — DEAD guard: entry guarantees CX<AX
        // unsigned with CX≥0, so AX≥1 here; the jb can never fire.
        Ax = 0x20;                              // 4AE5: mov AX,0x20
        ImulSigned(Dx);                          // 4AE8: imul DX — DX:AX = 0x20 * DX
        IdivSigned(Bx);                          // 4AEA: idiv BX — divisor is BX
        Dx = Di;                                  // 4AEC: mov DX,DI
        if ((SInt16)Bx >= 0) AlByte = (byte)(AlByte - 0x80); // 4AEE..4AF2: or BX,BX; jns; sub AL,0x80
        AlByte = (byte)(0 - AlByte);                // 4AF4: neg AL — ALWAYS (both paths)
        Carry = false;                              // 4AF6: clc
    }

    // ------------------------------------------------------------------
    // RNG wrappers (DemoRandom is the single source of the LCG states)
    // ------------------------------------------------------------------

    private ushort NextRawAff2() => Random.NextRaw(); // AFF2: 5E45 state, mult 0xCBD1
    private ushort NextMasked(ushort mask) => Random.NextMasked(mask); // AFDD: 5E43 state, mult 0xE56D

    // ------------------------------------------------------------------
    // 017E:09F1 — the pattern tick (scheduler period 0x0D).
    // ------------------------------------------------------------------

    /// <summary>017E:09F1..0A1F — pattern tick.</summary>
    private void Tick09F1()
    {
        SceneSystem.HotSpot = "Tick09F1";
        if (Ds.B(0x51E1) != 0)                // 09F1: cmp byte[51E1],0; jne 0A18
        {
            Tick2B48();                        // 0A18: call 2B48
            return;                             // 0A1B: ret — hmm: 0A18 falls into 0A1B ret ✓
        }
        AlByte = Ds.B(0x51E0);                 // 09F8: mov AL,[51E0] — AH STALE
        Ax = (ushort)(Ax + 1);                  // 09FB: inc AX — 16-bit inc (AH stale but unobserved: 0A04/0A0A overwrite AH before any use)
        if (AlByte == 0x0B)                    // 09FC: cmp AL,0x0B; je 0A1C
        {
            Ax = 9;                              // 0A1C: mov AX,9
            FetchSetElement(Ax);                  // 0A1F: jmp 94A7 (tail)
            return;
        }
        if (AlByte == 0x0E) return;              // 0A00/0A02: cmp AL,0x0E; je 0A1B (ret)
        byte ah = 0x0A;                         // 0A04: mov AH,0x0A
        if (AlByte != 0x0D) ah = 0x1E;           // 0A06/0A08: cmp AL,0x0D; je 0A0C / 0A0A: mov AH,0x1E
        Ds.B(0x51E1, ah);                        // 0A0C: mov [51E1],AH
        BlByte = AlByte;                         // 0A10: mov BL,AL
        Tick09EB();                               // 0A12: call 09EB — AX=0x2E; tail 2B97
        Block2BCB();                               // 0A15: call 2BCB
        Tick2B48();                                // 0A18: call 2B48 (fall-through)
    }

    /// <summary>017E:09EB..09EE — AX=0x2E; tail-jmp 2B97.</summary>
    private void Tick09EB()
    {
        Ax = 0x2E;                                // 09EB: mov AX,0x2E
        Block2B97(Ax);                              // 09EE: jmp 2B97 (tail)
    }

    // ------------------------------------------------------------------
    // 017E:2B97 — stage the element, record the pattern byte, resolve the
    // ring slot, point DX at SI+6. Parameterised: Block2B94() → 0x28,
    // TailJump2B97/09EB → caller AX.
    // ------------------------------------------------------------------

    /// <summary>017E:2B97..2BAA — element stage + ring resolve for element AX.</summary>
    private void Block2B97(ushort ax)
    {
        SceneSystem.HotSpot = "Block2B97";
        Ax = ax;                                   // 2B94-family entry: AX = element id
        Ds.B(0x5FDB, AlByte);                  // 2B97: mov byte[5FDB],AL
        FetchSetElement(Ax);                        // 2B9A: call 94A7 — preserves BX/SI
        Ax = BlByte;                         // 2B9D: mov AL,BL; 2B9F: xor AH,AH — Ax = BL zero-extended
        Ds.B(0x51E0, AlByte);                  // 2BA1: mov byte[51E0],AL
        RingSlot9559();                               // 2BA4: call 9559 — SI = ring slot for Ax
        Dx = (ushort)(Si + 6);                     // 2BA7: lea DX,[SI+6]
    }

    // ------------------------------------------------------------------
    // 017E:2B48 — the 0x44A0 blit pair, parameterised by AL = [51E1],
    // then the [51E1] countdown with self-removal at zero.
    // ------------------------------------------------------------------

    /// <summary>017E:2B48..2B7E — 44A0 blit pair + [51E1] countdown.</summary>
    private void Tick2B48()
    {
        SceneSystem.HotSpot = "Tick2B48";
        Cx = 0xF0;                              // 2B48: mov CX,0xF0
        Bx = 0x180;                                // 2B4B: mov BX,0x180
        AlByte = Ds.B(0x51E1);                 // 2B4E: mov AL,[51E1] — blit parameter
        FarCall(0x44A0);                           // 2B51: call far [44A0] — unregistered → auto-seam
        if (Ds.B(0x3977) != 0) return;          // 2B55: cmp byte[3977],0; jne 2B6D
        Dx = (ushort)(Dx + 0xF0);                 // 2B5C: add DX,0xF0
        Cx = 0x2D;                              // 2B60: mov CX,0x2D
        Bx = 0x2D0;                                // 2B63: mov BX,0x2D0
        AlByte = Ds.B(0x51E1);                 // 2B66: mov AL,[51E1]
        FarCall(0x44A0);                           // 2B69: call far [44A0]
        // 2B6D: dec byte[51E1]; jne 2B7E (ret)
        Ds.B(0x51E1, (byte)(Ds.B(0x51E1) - 1));
        if (Ds.B(0x51E1) != 0) return;          // 2B71: jne 2B7E: ret
        Ds.B(0x51E1, 0);                         // 2B73: mov byte[51E1],0 — already 0 after the dec wrapped... literal: store 0
        Si = 0x2B41;                               // 2B78: mov SI,0x2B41
        SchedulerRemoveScenePump();                  // 2B7B: jmp A5CA (tail) — RemoveScenePumpCallback(SI)
    }

    /// <summary>017E:A5CA — RemoveById: remove the scheduler record whose routine is SI.</summary>
    private void SchedulerRemoveScenePump()
    {
        // A5CA is the scheduler's remove-by-id tail: SI = routine offset.
        SchedulerRemoveHook?.Invoke(Si);
    }

    // ------------------------------------------------------------------
    // 017E:0C4F — the scenery tick (scheduler period 0x10).
    // ------------------------------------------------------------------

    /// <summary>017E:0C4F..0C84 — scenery tick.</summary>
    private void Tick0C4F()
    {
        SceneSystem.HotSpot = "Tick0C4F";
        Ds.W(0xC416, 1);                       // 0C4F: mov word[C416],1
        FetchSetElement(0x24);                   // 0C55/0C58: mov AX,0x24; call 94A7
        Ax = Ds.W(0x1FB7);                     // 0C5B: mov AX,[1FB7] — RNG seed word
        PatternStep463D();                       // 0C5E: call 463D — ported (SceneCascade.cs)
        Blit4530();                               // 0C61: call 4530 — ported (far veneer)
        PlacementSweep4733();                      // 0C64: call 4733 — ported (SceneCascade.cs)
        Blit4553();                               // 0C67: call 4553 — ported (SceneCascade.cs)
        Ds.B(0x5310, (byte)(Ds.B(0x5310) - 1)); // 0C6A: dec byte[5310]
        if ((sbyte)Ds.B(0x5310) >= 0) { Carry = false; return; } // 0C6E: jns 0C83 — clc; ret
        Ds.B(0x5310, 7);                         // 0C70: mov byte[5310],7
        Seed321E();                                // 0C75: call 321E — PENDING port
        Accum4B66();                               // 0C78: call 4B66 — accumulates into DX/BX
        Ds.W(2, Dx);                          // 0C7B: mov [2],DX
        Ds.W(4, Bx);                          // 0C7F: mov [4],BX
        // 0C83: clc; ret — Carry = false (the clc is observable to later
        // flag-consuming code; the model's Carry field tracks it).
        Carry = false;
    }

    // 017E:4530 — row blit through the far-pointer veneer (017E:4448 → 1CFC).
    // PatternStep463D/Blit4553 moved to SceneCascade.cs with the cascade port.
    private void Blit4530() { EsSeg = Ds.W(0x5FEC); ushort savedDs = Heap.DsSegment; Heap.DsSegment = Ds.W(0x5FF4); FarCall(0x4448); Heap.DsSegment = savedDs; }
    private void Seed321E()
    {
        SceneSystem.HotSpot = "Seed321E";
        Dx = Ds.W(2);                          // 321E: mov DX,[2]
        Bx = Ds.W(4);                          // 3222: mov BX,[4]
        if (BlByte == 0x80)                      // 3226/3229: cmp BL,0x80; jne 3236
        {
            Si = Ds.W(0x10BE);                // 322B: mov SI,[10BE] — SI persists (no restore)
            Dx = Ds.W((Si + 2) & 0xFFFF);      // 322F: mov DX,[SI+2]
            Bx = Ds.W((Si + 4) & 0xFFFF);      // 3232: mov BX,[SI+4]
            return;                                // 3235: ret
        }
        // 3236..3238: xchg BX,AX; cbw; xchg BX,AX — the two xchg cancel for
        // AX: net effect is AX UNCHANGED, BX = (sbyte)BL sign-extended.
        Bx = (ushort)(sbyte)BlByte;
    }
}