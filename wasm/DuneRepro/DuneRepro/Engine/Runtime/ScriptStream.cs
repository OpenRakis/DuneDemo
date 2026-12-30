// Faithful port of the 017E RunScript / script-stream subsystem (master plan
// T1). Every address below is a 017E segment offset; in asm-re the file offset
// is runtime + 0x200 (e.g. 2D51 -> file 2F51 in 02_tile.asm).
//
// Functions in this file (all model-verified against asm-re listings AND the
// live 1CFC/017E captures, 2026-12-30):
//   2D51 RunScript (ENTRY + the 2D7A HEAD loop)
//   2F09 SpecialInsert (the Di==1 HEAD branch)
//   2F26 InsertSortedEntity
//   129B ClampByte
//   76AC CursorFrame
//   965D PreserveBxDx (the existing Dispatch965D is the same function; this
//        named port keeps the tranche's address map explicit)
//   2F6D ResetScriptStack
//   2FDE FindSentinelAndStore
//   2FFD AddPointSample
//   3019 EntryA / 303C EntryB / 306A AppendToBuffer (the fixed-point sampler)
//   2DE0 FixedPointScriptStep (prologue, LOOP1/LOOP2, MID 3068 block,
//        LOOP3/LOOP4 with the std/cld bracket around FarCall(0x4494))
//
// Memory conventions (established by the prior tranches):
//   * DS=SS=0x0D48 on the target; the repro Ds page is base-0, so a DS offset
//     is the Ds index directly. The script stream, its 0x66F6 sample buffer
//     and the 0x54xx/0x3Axx state words all live in the Ds page.
//   * ES=DS string ops inside the sampler/stack code therefore write the Ds
//     page DIRECTLY (never EsStore). Only the two far calls stage ES to
//     [5FF0]=0x30D4: 0x4450 (16EE scaled run) and 0x4494 (39AE LFSR fill);
//     those handlers run in VideoFarBridge and write through EsStore.
//   * 16-bit wrap is explicit everywhere; the 8086 DF is modelled by the
//     shared CsGlobals.DirectionFlag (only LOOP4 sets it, around 0x4494).
using System;
using DuneRepro.Engine.Video;

namespace DuneRepro.Engine.Runtime;

public sealed partial class SceneSystem
{
    /// <summary>The 1CFC globals owned by VideoFarBridge. Wired once by the
    /// bridge constructor so the 017E std/cld bracket in LOOP4 drives the same
    /// DF flag the 39AE LFSR handler reads. Null only in isolated tests.</summary>
    public CsGlobals? VideoGlobals { get; set; }

    /// <summary>The emulated DF flag (shared with the 1CFC ports). At rest it is
    /// false; only the LOOP4 bracket around FarCall(0x4494) sets it true.</summary>
    private bool CpuDf
    {
        get => VideoGlobals?.DirectionFlag ?? false;
        set { if (VideoGlobals is not null) VideoGlobals.DirectionFlag = value; }
    }

    // ------------------------------------------------------------------
    // DS-relative string helpers for the script stream. Every LODS in this
    // subsystem executes at DF=0 (the only std is LOOP4's, which brackets the
    // far 4494 call and contains no DS lods), so these always advance forward.
    // ------------------------------------------------------------------

    private byte ScriptLodsb()
    {
        byte v = Ds.B(Si & 0xFFFF);
        Si = (ushort)((Si + 1) & 0xFFFF);
        return v;
    }

    private ushort ScriptLodsw()
    {
        ushort v = Ds.W(Si & 0xFFFF);
        Si = (ushort)((Si + 2) & 0xFFFF);
        return v;
    }

    /// <summary>Plain 16-bit two's-complement negation (the 8086 NEG r/m16):
    /// neg(0)=0, neg(0x8000)=0x8000.</summary>
    private static ushort Neg16(ushort v) => (ushort)((0 - v) & 0xFFFF);

    // ==================================================================
    // 017E:2D51 — RunScript. ENTRY (2D51..2D77) then the HEAD loop (2D7A..).
    // Called from the 2C27 site in Region2_2BF1 with AX = the scene word
    // (the 0x81 special AL rewrite at 2C23/2C25 has already been applied by
    // the caller, exactly as the target falls through to the call).
    // ==================================================================
    public void RunScript2D51(ushort axIn)
    {
        HotSpot = "RunScript2D51";

        // 2D51 sub sp,0x18; 2D54 mov [541F],sp. The model has no SP register;
        // 0x47A8 is the live SS:SP at this call (oracle-verified) and is also
        // the ctor seed. The 23-byte script-stack template lives at [541F].
        Ds.W(0x541F, 0x47A8);

        // 2D58 xor ah,ah; 2D5A dec ax -> dec1 = (low byte of AX) - 1 (16-bit).
        ushort dec1 = (ushort)((axIn & 0x00FF) - 1);

        // 2D5B push ax (dec1); four shr ax,1; add ax,0x13; call 94A7.
        // The FetchSetElement result AX is discarded by the 2D6A pop, but its
        // side effects (element swap/table staging/far 4454) all run.
        ushort setId = (ushort)(((dec1 >> 4) + 0x13) & 0xFFFF);
        FetchSetElement(setId);
        Ax = dec1; // 2D6A pop ax

        // 2D6B and ax,0xF; 2D6E shl ax,1 -> word index into the E97C pointer table.
        ushort tableIndex = (ushort)((dec1 & 0x000F) << 1);
        // 2D70 mov si,0xE97C; 2D73 add si,ax; 2D75 mov si,[si]
        Si = Ds.W((0xE97C + tableIndex) & 0xFFFF);

        // 2D77 call 2F6D — reset the 23-byte script stack and consume the
        // stream's leading byte.
        ResetScriptStack2F6D();

        // ---- HEAD loop: 2D7A lodsw; ...; 2FAD/2FDE/2FC1 jmp 2D7A ----
        int headIterations = 0;
        while (true)
        {
            // A real stream is a few hundred words at most; this backstop only
            // fires on a transcription/data divergence (never on captured data).
            if (++headIterations > 2_000_000)
            {
                throw new InvalidOperationException(
                    $"RunScript2D51 HEAD flood: si={Si:X4} ax={Ax:X4} [541F]={Ds.W(0x541F):X4}");
            }

            ushort word = ScriptLodsw(); // 2D7A
            Ax = word;

            // 2D7B cmp ax,0xFFFF; 2D7E je 2FAF — the ONLY terminator.
            if (word == 0xFFFF)
            {
                // 2FAF mov byte cs:[957F],0; 2FB5 add sp,0x18; 2FB8 ret
                FlagByte957F = 0;
                return;
            }

            // The target's `js` after `cmp ax,0xFFFF` is taken for the whole
            // range [0x7FFF,0xFFFE] (0x7FFF itself is "negative" — the quirk
            // comes from testing (word-0xFFFF)'s sign bit). Model literally.
            bool negative = ((word - 0xFFFF) & 0x8000) != 0;

            if (!negative)
            {
                // ---------------- POSITIVE WORD (2F82..2FAD) ----------------
                Di = word;                                  // 2F82 mov di,ax
                int bit9 = (word >> 9) & 1;                 // 2F84 shr ah,1; 2F86 and ah,1

                byte b0 = ScriptLodsb();                    // 2F89 lodsb
                Dx = (ushort)((bit9 << 8) | b0);            // 2F8A mov dx,ax (AH=bit9, AL=b0)

                byte b1 = ScriptLodsb();                    // 2F8C lodsb
                Bx = b1;                                    // 2F8D xor ah,ah; 2F8F mov bx,ax

                byte b2 = ScriptLodsb();                    // 2F91 lodsb
                ushort streamCursor = Si;                   // 2F92 push si (cursor save)

                FlagByte957F = b2;                          // 2F93 mov cs:[957F],al

                Ax = word;                                  // 2F97 mov ax,di
                ushort keyed = (ushort)((Ax & 0xFDFF) - 1); // 2F99 and ax,0xFDFF; 2F9C dec ax
                Ax = keyed;                                 // AX at the 9594/2F09 branch
                Di = (ushort)(word & 0x01FF);               // 2F9D and di,0x1FF

                if (Di != 1)                                // 2FA1 cmp di,1; 2FA4 jne 2FA9
                {
                    DispatchWordListPair();                 // 2FA9 call 9594 (clobbers Si)
                }
                else
                {
                    SpecialInsert2F09(keyed);               // 2FA6 jmp 3109
                }

                Si = streamCursor;                          // 2FAC / 3122 pop si
                // 2FAD / 3123 jmp 2D7A
            }
            else
            {
                // ---------------- NEGATIVE WORD (2FB9..) ----------------
                byte high = (byte)((word >> 8) & 0xFF);     // AH of the negative word
                if (high == 0xC0)                           // 2FB9 cmp ah,0xC0; 2FBC je 2FC3
                {
                    RunFillRunFar2FC3(word);
                }
                else
                {
                    FixedPointScriptStep2DE0();             // 2FBE call 2FE0
                }
                // Both paths jmp 2D7A (the FAR path restores its own pushed SI;
                // the FPS returns with SI at the next script word).
            }
        }
    }

    // ==================================================================
    // 017E:2FC3 — the AH==0xC0 fill-run FAR path. Reads four coordinate
    // words [y0,x0,y1,x1], then far 4450 -> 1CFC:16EE scaled run.
    // ==================================================================
    private void RunFillRunFar2FC3(ushort negativeWord)
    {
        HotSpot = "RunFillRunFar2FC3";
        // 2FC3 push ax (the negative opcode word; its AL is the fill byte)
        EsSeg = Ds.W(0x5FF0);                               // 2FC4 mov es,[5FF0]

        Dx = ScriptLodsw();                                 // 2FC8/2FC9 y0 (W1)
        Bx = ScriptLodsw();                                 // 2FCB/2FCC x0 (W2)
        Di = ScriptLodsw();                                 // 2FCE/2FCF y1 (W3)
        Cx = ScriptLodsw();                                 // 2FD1/2FD2 x1 (W4)

        Ax = negativeWord;                                  // 2FD4 pop ax
        ushort streamCursor = Si;                           // 2FD5 push si
        Bp = 0xFFFF;                                        // 2FD6 mov bp,0xFFFF (mask seed)
        FarCall(0x4450);                                    // 2FD9 call far [4450] -> 16EE
        Si = streamCursor;                                  // 2FDD pop si
        // 2FDE jmp 2D7A
    }

    // ==================================================================
    // 017E:2F09 (file 3109) — SpecialInsert: the Di==1 HEAD branch. Pops one
    // byte off the script stack ([541F]) and inserts it as an entity when it
    // is not the 0xFF empty marker. The shared `pop si` back to HEAD is owned
    // by RunScript2D51 (the target's pop at 3122 balances HEAD's push at 2F92).
    // ==================================================================
    private void SpecialInsert2F09(ushort keyed)
    {
        HotSpot = "SpecialInsert2F09";
        // 3109 test byte [53E6],0x81; 310E jne 3122 (skip)
        if ((Ds.B(0x53E6) & 0x81) != 0)
        {
            return;
        }

        ushort stackPtr = Ds.W(0x541F);                     // 3110 mov di,[541F]
        Di = stackPtr;
        Ds.W(0x541F, (ushort)(stackPtr - 1));               // 3114 dec word [541F]

        if (Ds.B(stackPtr) == 0xFF)                         // 3118 cmp byte [di],0xFF; 311B je 3122
        {
            return;
        }

        // 311D mov al,[di] only rewrites AL; AH = keyed>>8 persists.
        Ax = (ushort)((keyed & 0xFF00) | Ds.B(stackPtr));
        InsertSortedEntity2F26();                           // 311F call 3126
    }

    // ==================================================================
    // 017E:2F26 (file 3126) — InsertSortedEntity. Stores the incoming BX/DX
    // coordinate pair into the 0x5421 stride-4 entity table (indexed by the
    // low byte of AX), refreshes element 0x26, runs the cursor/clamp chain,
    // dispatches the pair, then tail-jumps FetchSetElement(oldFirst).
    // ==================================================================
    private void InsertSortedEntity2F26()
    {
        HotSpot = "InsertSortedEntity2F26";

        ushort oldFirst = Ds.W(0x3E0C);                     // 3126 push word [3E0C]
        ushort input = Ax;                                  // 312A push ax

        Ax = (ushort)(Ax & 0x00FF);                         // 312B xor ah,ah
        Di = (ushort)((Ax << 2) & 0xFFFF);                  // 312D mov di,ax; 312F/3131 shl di,1 x2
        Ds.W((Di + 0x5421) & 0xFFFF, Dx);                  // 3133 mov [di+5421],dx
        Ds.W((Di + 0x5423) & 0xFFFF, Bx);                  // 3137 mov [di+5423],bx

        FetchSetElement(0x26);                              // 313B mov ax,0x26; 313E call 94A7

        Ax = input;                                         // 3141 pop ax
        byte ch = (byte)((input >> 8) & 0xFF);              // 3142 mov ch,ah

        // 3144 cmp al,0xF; 3146 jb 314F
        if ((input & 0x00FF) >= 0x0F)
        {
            // 3148 sub al,0xF; 314A mov [53B2],al
            Ds.B(0x53B2, (byte)((input & 0xFF) - 0x0F));
            Ax = (ushort)((Ax & 0xFF00) | 0x000F);          // 314D mov al,0xF
        }

        CursorFrame76AC();                                  // 314F call 78AC
        ClampByte129B();                                    // 3152 call 149B -> Carry

        // 3155 jae 315C skips when CF=0.
        if (Carry)
        {
            Ax = (ushort)((Ax & 0xFF00) | 0x0011);          // 3157 mov al,0x11
            // 3159 add bx,0x35. The established model note calls this dead at
            // the RunScript boundary (HEAD reloads BX from the stream); it is
            // transcribed because the instruction executes and the value does
            // ride into the second 9594 via 965D's push/pop.
            Bx = (ushort)(Bx + 0x35);
        }

        // 315C mov ah,ch; 315E shl al,1 (8-bit shift of AL only)
        byte shiftedAl = (byte)(((Ax & 0x00FF) << 1) & 0xFF);
        Ax = (ushort)((ch << 8) | shiftedAl);

        ushort savedAx = Ax;                                // 3160 push ax
        PreserveBxDx965D();                                 // 3161 call 985D
        Ax = savedAx;                                       // 3164 pop ax

        Ax = (ushort)(Ax + 1);                              // 3165 inc ax
        DispatchWordListPair();                             // 3166 call 9794

        Ax = oldFirst;                                      // 3169 pop ax
        FetchSetElement(oldFirst);                          // 316A jmp near 94A7 (tail)
    }

    // ==================================================================
    // 017E:129B (file 0149B) — ClampByte. Returns CF=1 exactly when AL==4 and
    // byte [26] is in [0x15,0x1F] (unsigned). AX is unchanged. The target's
    // final `cmp byte [26],0x20; ret` supplies CF directly (no explicit stc).
    // ==================================================================
    private void ClampByte129B()
    {
        byte al = (byte)(Ax & 0xFF);
        byte v26 = Ds.B(0x26);
        Carry = al == 4 && v26 >= 0x15 && v26 < 0x20;
    }

    // ==================================================================
    // 017E:76AC (file 078AC) — CursorFrame. Three paths:
    //   AL < 0xD : [540F]=0, return AX=AL unchanged.
    //   AL == 0xD: AH = ([ [10BE] ] >> 1) + 1; [540F]=AH; return AX=0xD.
    //   AL >= 0xE: table lookup at [539D]/[539F], 8-bit div-by-3 of the full
    //              AX (entry `xor ah,ah` means AH=0 on the ==0xE path and
    //              AH=bit7([53B2]) on the !=0xE path), modulo 0xF or 0x11
    //              subtraction loop, then xchg/add/inc; [540F]=AH;
    //              return AX = (remainder + 0xE) & 0xFF.
    // DX is preserved (the target pushes/pops it on the table path).
    // ==================================================================
    private ushort CursorFrame76AC()
    {
        HotSpot = "CursorFrame76AC";
        ushort savedDx = Dx;
        byte al = (byte)(Ax & 0xFF);

        if (al < 0x0D)                                      // 78B0 jb 78F1
        {
            Ds.B(0x540F, 0);                                // AH=0 at entry (xor ah,ah)
            Ax = (ushort)(Ax & 0x00FF);
            Dx = savedDx;
            return Ax;
        }

        if (al == 0x0D)                                     // 78B2 jne 78C0
        {
            ushort ptr = Ds.W(0x10BE);                      // 78B4 mov di,[10BE]
            byte ah = (byte)((Ds.B(ptr) >> 1) + 1);         // 78B8 mov ah,[di]; shr ah,1; inc ah
            Ds.B(0x540F, ah);                               // 78F1
            Ax = 0x000D;                                    // 78F5 xor ah,ah (AL stays 0xD)
            Dx = savedDx;
            return Ax;
        }

        // AL >= 0xE.
        ushort si = Ds.W(0x539D);                           // 78C0 mov si,[539D]
        ushort ahAtDiv = 0;                                     // 78AC xor ah, ah (entry)
        if (al != 0x0E)                                     // 78C4 cmp al,0xE; 78C6 je 78D3
        {
            al = Ds.B(0x53B2);                              // 78C8 mov al,[53B2]
            // 78CB shl ax,1 — 16-bit shift of AX=(0<<8)|[53B2]: the bit shifted
            // out of AL lands in AH and survives to the div below.
            ahAtDiv = (ushort)((al >> 7) & 1);
            ushort shifted = (ushort)((al << 1) & 0xFFFF);
            si = shifted;                                   // 78CD mov si,ax
            si = Ds.W((si + 0x539F) & 0xFFFF);              // 78CF mov si,[si+539F]
        }

        al = Ds.B(si);                                      // 78D3 mov al,[si]

        // 78D5 push dx; 78D6 mov dl,3; 78D8 div dl — AX / 3 (8-bit): AL=q, AH=r.
        // The dividend is the full AX, never the caller's entry AH (the target
        // zeroed it at 78AC): AH=0 on the ==0xE path, AH=bit7([53B2]) otherwise.
        ushort dividend = (ushort)((ahAtDiv << 8) | al);
        byte q = (byte)(dividend / 3);
        byte r = (byte)(dividend % 3);

        byte dl = 0x0F;                                     // 78DA mov dl,0xF
        if (r != 0)                                         // 78DC or ah,ah; 78DE je 78E2
        {
            dl = 0x11;                                      // 78E0 mov dl,0x11
        }

        // 78E2 cmp al,dl; 78E4 jb 78EA; 78E6 sub al,dl; 78E8 jmp 78E2
        while (q >= dl)
        {
            q = (byte)(q - dl);
        }

        // 78EA pop dx; 78EB xchg ah,al -> AH=reduced quotient, AL=remainder.
        Dx = savedDx;
        byte returnAl = (byte)((r + 0x0E) & 0xFF);          // 78ED add al,0xE (AL currently r)
        byte storeAh = (byte)(q + 1);                       // 78EF inc ah (AH currently q)
        Ds.B(0x540F, storeAh);                              // 78F1 mov [540F],ah
        Ax = returnAl;                                      // 78F5 xor ah,ah; ret
        return Ax;
    }

    // ==================================================================
    // 017E:965D (file 0985D) — push bx; push dx; call 9594; pop dx; pop bx;
    // ret. The existing Dispatch965D is the same port; this named method is
    // the ScriptStream-tranche entry point.
    // ==================================================================
    private void PreserveBxDx965D()
    {
        HotSpot = "PreserveBxDx965D";
        ushort savedBx = Bx, savedDx = Dx;
        DispatchWordListPair();
        Dx = savedDx;
        Bx = savedBx;
    }

    // ==================================================================
    // 017E:2F6D (file 316D) — ResetScriptStack. Fills the 23-byte template at
    // [541F] with 0xFF (DF-aware), runs the PRNG-driven sentinel selection
    // (PATH-B; PATH-A at 3186 is dead live because [53BA]==0), then consumes
    // the stream's leading byte and folds it into [541F].
    // ==================================================================
    private void ResetScriptStack2F6D()
    {
        HotSpot = "ResetScriptStack2F6D";

        // 316D push ds; 316E pop es — ES=DS; the Ds page is written directly.
        ushort di = Ds.W(0x541F);                           // 3175 mov di,[541F]
        // 316F mov ax,0xFFFF; 3172 mov cx,0x17; 3179 rep stosb — 23 x 0xFF.
        for (int i = 0; i < 0x17; i++)
        {
            Ds.B(di, 0xFF);
            di = (ushort)((di + (CpuDf ? -1 : 1)) & 0xFFFF);
        }

        di = Ds.W(0x541F);                                  // 317B mov di,[541F] (reload)

        // 317F cmp byte [53BA],0; 3184 je 319A. PATH-A (3186..3198:
        // mov ax,[53BE]; or ax,ax; je; push si; mov si,ax; lodsb; mov cl,al;
        // rep movsb; pop si; jmp 31CF) is DEAD on the live target ([53BA]==0
        // and [53BE] path never taken) — comment-only per the verified model.
        if (Ds.B(0x53BA) != 0)
        {
            // Faithful PATH-A transcription would go here if a live capture
            // ever shows [53BA]!=0; the established model leaves it dead.
        }

        // ---- PATH-B (319A) ----
        ushort dx = (ushort)(Ds.W(0x0010) ^ Ds.W(0x000E));  // 319A/319E xor dx,[000E]

        byte cl = Ds.B(Si);                                 // 31A2 mov cl,[si] — PEEK (no advance)
        if (cl != 0)                                        // 31A4 or cl,cl; 31A6 je 31CF
        {
            byte ch = (byte)(Ds.B(0x0094) & 0x0F);          // 31A8/31AC mov ch,[94]; and ch,0xF (live 5)

            // 31AF mov ax,0xFFFF; bit loop 31B2..31BC.
            ushort ax = 0xFFFF;
            while (true)
            {
                ax = (ushort)(ax + 1);                      // 31B2 inc ax (first -> 0)
                bool carry = (dx & 0x0001) != 0;            // 31B3 shr dx,1 — CF = old bit0
                dx = (ushort)(dx >> 1);
                if (carry)
                {
                    FindSentinel2FDE(ax, ch, cl, di);       // 31B7 call 31DE
                }
                if (dx == 0) break;                         // 31BA or dx,dx; 31BC jne 31B2
            }

            // 31BE mov dl,[53B1] (DX high byte is 0 after the loop); 31C2 dec dx.
            dx = Ds.B(0x53B1);
            dx = (ushort)(dx - 1);
            // 31C3 jle 31CF — signed <=0 skips the pad loop. Thus the pad loop
            // runs ([53B1]-1) times iff [53B1] >= 2 (live [53B1]=0 -> skip).
            if ((short)dx > 0)
            {
                ax = 0x000F;                                // 31C5 mov ax,0xF
                while (true)
                {
                    ax = (ushort)(ax + 1);                  // 31C8 inc ax (first -> 0x10)
                    FindSentinel2FDE(ax, ch, cl, di);       // 31C9 call 31DE
                    dx = (ushort)(dx - 1);                  // 31CC dec dx
                    if (dx == 0) break;                     // 31CD jne 31C8
                }
            }
        }

        // ---- TAIL (31CF) ----
        byte consumed = ScriptLodsb();                      // 31CF lodsb (Si += 1 ALWAYS)
        ushort tailDi = Ds.W(0x541F);                       // 31D2 mov di,[541F]
        ushort adjusted = (ushort)(consumed - 1);           // 31D6 dec ax (xor ah,ah at 31D0)
        tailDi = (ushort)((tailDi + adjusted) & 0xFFFF);    // 31D7 add di,ax
        Ds.W(0x541F, tailDi);                               // 31D9 mov [541F],di
        // 31DD ret
    }

    // ==================================================================
    // 017E:2FDE (file 31DE) — FindSentinelAndStore. Selects a slot in the
    // 23-byte script-stack template and writes AL into the first 0xFF slot.
    //   entry AX = the PRNG value; CH/CL = caller's count bytes; DI = template
    //   base ([541F]). CH/CL/DI are not modified by this routine.
    // ==================================================================
    private void FindSentinel2FDE(ushort axIn, byte ch, byte cl, ushort baseDi)
    {
        HotSpot = "FindSentinel2FDE";
        byte al = (byte)(axIn & 0xFF);

        // 31DE mov bx,ax — BH = AX>>8 persists through the initial probe.
        ushort bx = axIn;
        byte bl = (byte)(bx & 0xFF);

        // 31E0 add bl,ch; then the 31E2 sub/31E4 jae loop computes
        // BL = ((BL + CH) mod CL) literally (CL==0 would spin forever, but the
        // sole caller guards cl==0 -> TAIL, so it is unreachable).
        bl = (byte)(bl + ch);
        while (true)
        {
            byte before = bl;
            bl = (byte)(bl - cl);                           // 31E2 sub bl,cl
            if (before < cl) break;                         // borrow (CF=1) -> jae not taken
            // 31E4 jae 31E2 — no borrow: subtract again.
        }
        bl = (byte)(bl + cl);                               // 31E6 add bl,cl (the remainder)
        bx = (ushort)((axIn & 0xFF00) | bl);

        // 31E8 cmp byte [bx+di],0xFF; 31EB je 31FA (store)
        if (Ds.B((bx + baseDi) & 0xFFFF) == 0xFF)
        {
            Ds.B((bx + baseDi) & 0xFFFF, al);               // 31FA mov [bx+di],al
            return;
        }

        // 31ED mov bx,0xFFFF; 31F0 inc bx -> first scan BX = 0 (BH=0).
        bx = 0xFFFF;
        while (true)
        {
            bx = (ushort)(bx + 1);                          // 31F0 inc bx
            // 31F1 cmp bl,cl; 31F3 jae 31FC — scanned CL slots with no 0xFF.
            if ((bx & 0x00FF) >= cl)
            {
                return;
            }
            // 31F5 cmp byte [bx+di],0xFF; 31F8 jne 31F0
            if (Ds.B((bx + baseDi) & 0xFFFF) == 0xFF)
            {
                Ds.B((bx + baseDi) & 0xFFFF, al);           // 31FA
                return;
            }
        }
    }

    // ==================================================================
    // 017E:2FFD (file 31FD) — AddPointSample. Register-neutral point-to-point
    // delta setup: stores the old point (DX,BX) into [5411]/[5413], computes
    // the signed deltas to the new point (DI,CX) and calls AppendToBuffer.
    // ==================================================================
    private void AddPointSample2FFD()
    {
        HotSpot = "AddPointSample2FFD";
        ushort savedBx = Bx, savedCx = Cx, savedDx = Dx, savedDi = Di;

        Ds.W(0x5411, Dx);                                   // 3201 mov [5411],dx
        Ds.W(0x5413, Bx);                                   // 3205 mov [5413],bx

        // 3209 sub bx,cx; 320D neg bx -> bxArg = -(oldBx - newCx) = newCx-oldBx
        ushort bxArg = Neg16((ushort)(Bx - Cx));
        // 320B sub dx,di; 320F neg dx -> dxArg = -(oldDx - newDi) = newDi-oldDx
        ushort dxArg = Neg16((ushort)(Dx - Di));

        AppendToBuffer306A(bxArg, dxArg);                   // 3211 call 326A

        Di = savedDi; Dx = savedDx; Cx = savedCx; Bx = savedBx; // 3214-3217 pops
    }

    // ==================================================================
    // 017E:3019 (file 3219) — EntryA: the bxArg==0 tail of AppendToBuffer
    // (a vertical segment). Writes ONE Y word through the [3ACB] buffer
    // cursor. The carry quirk at 3227 decides whether DX keeps the OLD Y.
    // ==================================================================
    private void AppendEntryA3019(ushort dxArg)
    {
        // 3219 mov bx,[5413] — dead read (BX is not used below); mirrored.
        _ = Ds.W(0x5413);

        ushort cx = dxArg;                                  // 321D mov cx,dx (raw delta)
        ushort oldY = Ds.W(0x5411);                         // 321F mov dx,[5411]
        ushort stored = (ushort)((oldY + cx) & 0xFFFF);
        bool carry = (oldY + cx) > 0xFFFF;                  // CF of the 16-bit add
        Ds.W(0x5411, stored);                               // 3223 add word [5411],cx

        // 3227 jae 322B skips `add dx,cx` when CF=0 -> DX stays OLD (quirk:
        // the stored memory word is the new sum, but the buffered AX is old).
        ushort dxOut = carry ? stored : oldY;

        ushort bufDi = Ds.W(0x3ACB);                        // 322B mov di,[3ACB]
        Ds.W(bufDi, dxOut);                                 // 3231 stosw (ES=DS)
        bufDi = (ushort)((bufDi + (CpuDf ? -2 : 2)) & 0xFFFF); // STOSW auto-advance
        bufDi = (ushort)((bufDi + 2) & 0xFFFF);             // 3232 add di,2 (record stride 4)
        Ds.W(0x3ACB, bufDi);                                // 3235
        // 3239 pop si; 323A pop di; 323B ret — frame owned by the caller.
    }

    // ==================================================================
    // 017E:303C (file 323C) — EntryB: the dxArg==0 tail (a horizontal
    // segment). Updates the X accumulator [5413] by |bxArg|, then writes the
    // SAME old Y word |bxArg|+1 times through the buffer cursor.
    // ==================================================================
    private void AppendEntryB303C(ushort absBx, int signBx)
    {
        ushort cx = absBx;                                  // 323C mov cx,bx
        ushort oldX = Ds.W(0x5413);                         // 323E mov bx,[5413]
        ushort oldY = Ds.W(0x5411);                         // 3242 mov dx,[5411]

        // 3246 or ax,ax; 3248 jns 3252 — AX carries signBX (+1 / -1).
        if (signBx >= 0)
        {
            Ds.W(0x5413, (ushort)(oldX + cx));              // 3252 add [5413],cx
        }
        else
        {
            Ds.W(0x5413, (ushort)(oldX - cx));              // 324A sub [5413],cx
            // 324E sub bx,cx — dead (BX not read afterward); omitted effect.
        }

        cx = (ushort)(cx + 1);                              // 3256 inc cx -> count = |dx|+1

        ushort bufDi = Ds.W(0x3ACB);                        // 3257 mov di,[3ACB]
        ushort ax = oldY;                                   // 325B mov ax,dx (set ONCE)

        // 325D stosw; 325E add di,2; 3261 loop 325D — same word, count times.
        while (true)
        {
            Ds.W(bufDi, ax);
            bufDi = (ushort)((bufDi + (CpuDf ? -2 : 2)) & 0xFFFF); // STOSW
            bufDi = (ushort)((bufDi + 2) & 0xFFFF);                // explicit add
            cx = (ushort)(cx - 1);
            if (cx == 0) break;
        }

        Ds.W(0x3ACB, bufDi);                                // 3263
        // 3267 pop si; 3268 pop di; 3269 ret
    }

    // ==================================================================
    // 017E:306A (file 326A) — AppendToBuffer: the fixed-point line walker that
    // rasterizes one segment into the 0x66F6 sample buffer. The four frame
    // slots [bp+0/2/4/6] hold {signY, signX, signY, signX}; the dominant axis
    // seeds the error at dominant>>1 and the LOOP count. Only an X step of +1
    // emits a word (the 32C4 cmp bx,1 gate); the Y accumulator [5411] is
    // updated AFTER the store (which reads the OLD value).
    // ==================================================================
    private void AppendToBuffer306A(ushort bxArg, ushort dxArg)
    {
        HotSpot = "AppendToBuffer306A";

        // 326C or bx,bx; 326E je 3219 — bxArg==0 -> EntryA (checked first).
        if (bxArg == 0)
        {
            AppendEntryA3019(dxArg);
            return;
        }

        // 3270 mov ax,1; 3273 jns 3279 (flags still from `or bx,bx`);
        // negative: 3275 neg bx; 3277 neg ax (AX -> 0xFFFF).
        int signX;
        ushort absX;
        if ((bxArg & 0x8000) == 0) { signX = 1; absX = bxArg; }
        else { absX = Neg16(bxArg); signX = -1; }

        // 3279 or dx,dx; 327B je 323C — dxArg==0 -> EntryB (after X sign only).
        if (dxArg == 0)
        {
            AppendEntryB303C(absX, signX);
            return;
        }

        // 327D mov cx,1; 3280 jns 3286; negative: 3282 neg cx; 3284 neg dx.
        int signY;
        ushort absY;
        if ((dxArg & 0x8000) == 0) { signY = 1; absY = dxArg; }
        else { absY = Neg16(dxArg); signY = -1; }

        // Frame slots (modelled as locals):
        //   [bp+0]=signY, [bp+2]=signX, [bp+4]=signY, [bp+6]=signX.
        int bp0 = signY, bp2 = signX, bp4 = signY, bp6 = signX;

        int si = absX;                                      // 328C mov si,bx
        int di = absY;                                      // 328E mov di,dx

        // 3290 xor ax,ax; 3292 cmp dx,bx (|dy| vs |dx|); 3294 jbe 329B shallow.
        if (absY <= absX)
        {
            // Shallow (|dy| <= |dx|): dead `or bx,bx; je 32E2` at 329B;
            // 329F xchg si,di -> SI=minor=|dy|, DI=major=|dx|; 32A1 [bp+0]=0.
            si = absY;
            di = absX;
            bp0 = 0;
        }
        else
        {
            // Steep: 3296 mov [bp+2],ax (AX=0) -> X frozen below threshold.
            bp2 = 0;
        }

        int axAcc = (di >> 1) & 0xFFFF;                     // 32A4 mov ax,di; 32A8 shr ax,1
        int cx = di & 0xFFFF;                               // 32A6 mov cx,di (LOOP count = major)

        // 32AA loop top; 32E0 loop 32AA.
        while (true)
        {
            axAcc = (axAcc + si) & 0xFFFF;                  // 32AA add ax,si

            int dxStep, bxStep;
            // 32AC cmp ax,di; 32AE jb 32BA (unsigned below).
            if ((ushort)axAcc < (ushort)di)
            {
                dxStep = bp0;                               // 32BA mov dx,[bp+0]
                bxStep = bp2;                               // 32BD mov bx,[bp+2]
            }
            else
            {
                axAcc = (axAcc - di) & 0xFFFF;              // 32B0 sub ax,di
                dxStep = bp4;                               // 32B2 mov dx,[bp+4]
                bxStep = bp6;                               // 32B5 mov bx,[bp+6]
            }

            // 32C0 add dx,[5411] — the new Y accumulator value.
            int yNew = (dxStep + Ds.W(0x5411)) & 0xFFFF;

            // 32C4 cmp bx,1; 32C7 jne 32DC — only an X step of exactly +1 emits.
            if (bxStep == 1)
            {
                int savedMajorDi = di;                      // 32C9 push di
                int savedAx = axAcc;                        // 32CA push ax
                int bufDi = Ds.W(0x3ACB);                   // 32CB mov di,[3ACB]
                ushort oldY = Ds.W(0x5411);                 // 32CF mov ax,[5411] (OLD, pre-update)
                Ds.W(bufDi, oldY);                          // 32D2 stosw
                bufDi = (bufDi + (CpuDf ? -2 : 2)) & 0xFFFF;
                bufDi = (bufDi + 2) & 0xFFFF;               // 32D3 add di,2
                Ds.W(0x3ACB, (ushort)bufDi);                // 32D6
                axAcc = savedAx;                            // 32DA pop ax
                di = savedMajorDi;                          // 32DB pop di
            }

            Ds.W(0x5411, (ushort)yNew);                     // 32DC mov [5411],dx (NEW after store)

            cx = (cx - 1) & 0xFFFF;                         // 32E0 loop
            if (cx == 0) break;
        }
        // 32E2 add sp,8; 32E5 pop si; 32E6 pop di; 32E7 ret — frame locals.
    }

    // ==================================================================
    // 017E:2DE0 (file 2FE0) — FixedPointScriptStep. Consumes one negative
    // non-C0 script word's fixed-point payload: two nibble-shifted strides,
    // two point polylines (LOOP1 exits on bit14; LOOP2 on bit15) rasterized
    // into the 0x66F6 buffer, a closing segment, then the LOOP3/LOOP4 fill
    // passes that read consecutive (min,max) word pairs and call far 4494
    // (1CFC:39AE LFSR fill) for each span.
    // ==================================================================
    private void FixedPointScriptStep2DE0()
    {
        HotSpot = "FixedPointScriptStep2DE0";

        // ---- PROLOGUE (2FE0..3018) ----
        Ds.W(0x3ACB, 0x66F6);                               // 2FE0 mov [3ACB],0x66F6
        // 2FE6 push ds; 2FE7 pop es — ES=DS; all sampler stores hit the Ds page.

        Ds.B(0x5416, Ds.B((Si - 2) & 0xFFFF));              // 2FE8 [5416] = neg word LOW
        Ds.B(0x5415, Ds.B((Si - 1) & 0xFFFF));              // 2FEE [5415] = neg word HIGH

        sbyte strideByte0 = (sbyte)ScriptLodsb();           // 2FF4 lodsb; 2FF5 CBW
        Ds.W(0x3ACD, (ushort)((strideByte0 << 4) & 0xFFFF)); // 2FF6-2FFC four shl; 2FFE mov [3ACD]

        sbyte strideByte1 = (sbyte)ScriptLodsb();           // 3001 lodsb; CBW
        Ds.W(0x3ACF, (ushort)((strideByte1 << 4) & 0xFFFF)); // 300B mov [3ACF]

        Dx = ScriptLodsw();                                 // 300E lodsw; 300F mov dx,ax (W1)
        Bx = ScriptLodsw();                                 // 3011 lodsw; 3012 mov bx,ax (W2)
        Ds.W(0x5417, Dx);                                   // 3014
        Ds.W(0x5419, Bx);                                   // 3018

        // ---- LOOP1 (301C..3031): exits when the popped word has bit14 set. ----
        ushort lastWord = 0;
        int loopGuard = 0;
        while (true)
        {
            if (++loopGuard > 2_000_000)
                throw new InvalidOperationException("FPS LOOP1 flood");

            ushort w = ScriptLodsw();                       // 301C
            lastWord = w;                                   // 301D push ax
            Di = (ushort)(w & 0x3FFF);                      // 301E and ax,0x3FFF; 3021 mov di,ax
            Cx = ScriptLodsw();                             // 3023/3024 (new point's second word)
            AddPointSample2FFD();                           // 3026
            Dx = Di;                                        // 3029
            Bx = Cx;                                        // 302B
            // 302D pop ax (w)
            if ((w & 0x4000) != 0) break;                   // 302E test; 3031 je 301C
        }

        // ---- MID (3033..304C) ----
        Ds.W(0x541B, Di);                                   // 3033
        Ds.W(0x541D, Cx);                                   // 3037
        Dx = Ds.W(0x5417);                                  // 303B reload FIRST point
        Bx = Ds.W(0x5419);                                  // 303F
        Ds.W(0x3ACB, 0x66F8);                               // 3043 cursor reset -> interleaved array

        // ---- LOOP2 GATE (3049 test bit15; 304C jne 3068) ----
        if ((lastWord & 0x8000) == 0)
        {
            // ---- LOOP2 (304E..3062): same body, exits on bit15 (SF set). ----
            loopGuard = 0;
            while (true)
            {
                if (++loopGuard > 2_000_000)
                    throw new InvalidOperationException("FPS LOOP2 flood");

                ushort w = ScriptLodsw();                   // 304E
                lastWord = w;
                Di = (ushort)(w & 0x3FFF);                   // 3050/3053
                Cx = ScriptLodsw();                          // 3055/3056
                AddPointSample2FFD();                       // 3058
                Dx = Di;                                    // 305B
                Bx = Cx;                                    // 305D
                // 305F pop ax; 3060 or ax,ax; 3062 jns 304E (loop while bit15 clear)
                if ((w & 0x8000) != 0) break;
            }
            // 3064 mov dx,di; 3066 mov bx,cx — last LOOP2 point feeds 3068.
            Dx = Di;
            Bx = Cx;
        }

        // ---- 3068 block: closing segment + fill-pass setup ----
        Di = Ds.W(0x541B);                                  // 3068
        Cx = Ds.W(0x541D);                                  // 306C
        AddPointSample2FFD();                               // 3070 closing segment

        EsSeg = Ds.W(0x5FF0);                               // 3073 mov es,[5FF0] -> 0x30D4 (heap)
        ushort streamCursor = Si;                           // 3077 push si (post-polyline stream cursor)

        ushort bxStart = Ds.W(0x5419);                      // 3078 mov bx,[5419] (W2)
        Bx = bxStart;
        ushort outerCount = (ushort)(Ds.W(0x541D) - Bx);    // 307C mov bp,[541D]; 3080 sub bp,bx
        Si = 0x66F6;                                        // 3082 lea si,[66F6] (sample buffer)
        Cx = outerCount;                                    // 3086 mov cx,bp (BEFORE bp is zeroed)

        Bp = 0;                                             // 3088 mov bp,0
        byte maskAh = (byte)(Ds.B(0x5415) & 0x3E);          // 308B mov ah,[5415]; 308F and ah,0x3E
        if (maskAh != 0) Bp = 1;                            // 3092 je 3097; 3094 mov bp,1 (mask seed)

        // 3097 mov al,2; 3099 mov [3AD1],ax — AH still = maskAh.
        Ds.W(0x3AD1, (ushort)((maskAh << 8) | 0x0002));

        // 309C mov ah,[5416]; 30A0 xor al,al -> seed = [5416] << 8.
        ushort seed = (ushort)(Ds.B(0x5416) << 8);
        Ax = seed;

        bool odd = (Ds.B(0x5415) & 0x01) != 0;              // 30A2 test byte [5415],1; 30A7 jne 30D7
        RunFpsFillLoops(odd, outerCount, bxStart, seed);

        Si = streamCursor;                                  // 30D5/3107 pop si
        // 30D6/3108 ret
    }

    // ==================================================================
    // The LOOP3 (even, 30A9..30D5) / LOOP4 (odd, 30D7..3107) fill passes.
    // Each outer iteration reads one consecutive (w1,w2) pair from the 0x66F6
    // buffer, orders them into a span, and calls far 4494 (39AE LFSR). The
    // only differences are the min/max ordering, the count arithmetic and
    // LOOP4's std/cld bracket. The BP mask evolves across calls (the target
    // never reinitialises BP inside the loop — the LFSR continues its state).
    // ==================================================================
    private void RunFpsFillLoops(bool odd, ushort outerCount, ushort bxStart, ushort seedIn)
    {
        ushort tap = Ds.W(0x3AD1);
        ushort stride = Ds.W(0x3ACD);
        ushort seed = seedIn;
        ushort bxOuter = bxStart;
        int outer = outerCount & 0xFFFF;
        // The 0x66F6 buffer cursor. The target keeps it in SI; each iteration's
        // `push si`/`pop si` around the far call preserves it across the
        // `mov si,tap` setup, so it is a local here (the Si field is borrowed
        // for the tap during the call).
        ushort bufSi = 0x66F6;

        while (true)
        {
            // 30A9/30D7 push cx (outer count) — kept in `outer`; the body's CX
            // is the span count below. 30AA/30D8 push ax (seed) — `seed`.

            // Two consecutive buffer words (the interleaved pair).
            Si = bufSi;
            ushort w1 = ScriptLodsw();                      // 30AB/30D9
            ushort w2 = ScriptLodsw();                      // 30AE/30DC
            bufSi = Si;                                     // post-lodsw buffer cursor

            ushort ensured;
            ushort spanCount;

            if (!odd)
            {
                // LOOP3: ensure DX=min, CX=max. cmp dx,cx; jb skip; xchg.
                ushort dx = w1, cx = w2;
                if (dx >= cx) { (dx, cx) = (cx, dx); }
                ensured = dx;
                // 30B8 inc cx; 30B9 sub cx,dx -> max+1-min = span+1.
                spanCount = (ushort)(((cx + 1) & 0xFFFF) - dx);
            }
            else
            {
                // LOOP4: INVERTED ensure — DX=max, CX=min. cmp dx,cx; jae skip; xchg.
                ushort dx = w1, cx = w2;
                if (dx < cx) { (dx, cx) = (cx, dx); }
                ensured = dx;
                // 30E6 dec cx; 30E7 sub cx,dx -> min-1-max = -(span+1).
                ushort negCount = (ushort)((((cx - 1) & 0xFFFF) - dx) & 0xFFFF);
                // 30E9 je 30FF skips when zero; 30EB neg cx -> span+1.
                spanCount = negCount == 0 ? (ushort)0 : Neg16(negCount);
            }

            // The `je` skip (30BB even / 30E9 odd) bypasses ONLY the far call
            // (and LOOP4's neg); the seed/BX advancement below runs either way.
            if (spanCount != 0)
            {
                Si = tap;                                   // 30BF/30EF mov si,[3AD1]
                Di = stride;                                // 30C3/30F3 mov di,[3ACD]
                Bx = bxOuter;                               // entry BX = W2+i
                Cx = spanCount;                             // entry CX = span+1
                Dx = ensured;                               // entry DX = ordered word
                Ax = seed;                                  // entry AX = current seed
                // Bp holds the persistent mask (initialised to 0/1 by caller;
                // the 4494 handler writes back the evolved final mask).

                if (odd) CpuDf = true;                      // 30F7 std (LOOP4 only)
                FarCall(0x4494);                            // 30C7/30F8 call far [4494]
                if (odd) CpuDf = false;                     // 30FE cld

                // 30CC/30FD pop si — restore the buffer cursor (the handler
                // borrowed the Si field for the tap).
                Si = bufSi;
                // The handler's exit BP is the continued LFSR mask; it stays in
                // the Bp field for the next iteration (no reset here).
            }

            // 30CD/30FF add ax,[3ACF]; 30D1/3103 inc bx — run on every iteration.
            seed = (ushort)((seed + Ds.W(0x3ACF)) & 0xFFFF);
            Ax = seed;
            bxOuter = (ushort)(bxOuter + 1);

            // 30D2/3104 pop cx (outer counter); 30D3/3105 loop top.
            outer = (outer - 1) & 0xFFFF;
            if (outer == 0) break;
        }
        // 30D5/3107 pop si (the stream cursor is restored by the caller);
        // 30D6/3108 ret.
    }
}
