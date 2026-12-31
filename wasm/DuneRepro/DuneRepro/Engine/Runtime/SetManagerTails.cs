using DuneRepro.Engine.Core;

namespace DuneRepro.Engine.Runtime;

/// <summary>
/// The ten set-manager tails that drive scene-set content lifecycle:
/// 017E:9691 (word-list iterator), 96D4 (box-blit driver), 9B88 (string
/// draw dispatcher), 9BDC (char-cell renderer), 9C83 (scene setup pair),
/// A8D6/AAD6 (WaitForInputActivity — modelled in TimingCore), AFA0 (tick
/// wait), BA15 (resource load — HeapManager.LoadResourceEntry), 83C7 and
/// 04E3 (camera-refresh scene setup), plus their callees 20D3 (script-block
/// select) and 52AF (char-class depth). Literal 16-bit transcription of the
/// ndisasm dump; every instruction carries its 017E:offset where known.
/// Unported callees are marked with Seam(name, addr) as in the other
/// tranche files.
/// </summary>
public sealed partial class SceneSystem
{
    /// <summary>
    /// Timing core, needed by the AFA0/AAD6 tails (WaitForInputActivity,
    /// ConsumeEsc, last-key slot). Wired once by DemoRuntime.
    /// </summary>
    public TimingCore Timing { get; set; } = null!;

    // ------------------------------------------------------------------
    // 017E:9691..96A4 — word-list iterator.
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:9691 — iterates the caller's word list at Si (preset 0x154C by
    /// the 0856 site) in (w0,w1,w2) triples until the 0xFFFF sentinel,
    /// dispatching each triple through 966D. On sentinel exit Ax=0xFFFF,
    /// Bx/Dx keep the last completed iteration's values and Si points past
    /// the sentinel — exactly what the target leaves behind.
    /// </summary>
    private void WordListIterate9691()
    {
        SceneSystem.HotSpot = "WordListIterate9691";
        CountFamily("9691");
        while (true)
        {
            Ax = Ds.W(Si);                        // 9691: lodsw
            Si = (ushort)((Si + 2) & 0xFFFF);
            if (Ax == 0xFFFF) break;        // 9692: cmp ax,0xFFFF; je -> ret (segment 9690)
            Bx = Ax;                            // 9697: mov bx,ax (w0)
            Dx = Ds.W(Si);                   // 9699: lodsw (w1)
            Si = (ushort)((Si + 2) & 0xFFFF);
            Ax = Ds.W(Si);                   // 969C: lodsw (w2)
            Si = (ushort)((Si + 2) & 0xFFFF);
            (Ax, Bx) = (Bx, Ax);                 // 969D: xchg bx,ax -> Ax=w0, Bx=w2
            ushort savedSi = Si;             // 969E: push si
            Dispatch966D();                       // 969F: call 966D (DriverSeams) — sets
            // EsSeg/Si/Bp/Ax/Di/Cx but NOT Bx/Dx; its FarCall(0x441C)
            // is unregistered -> auto-seam.
            Si = savedSi;                      // 96A2: pop si
        }
    }

    // ------------------------------------------------------------------
    // 017E:96D4..9776 — box-blit driver.
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:96D4 — stages the caller's four word-list words at Si, hops
    /// through the block table via [5FD7]+[BP+SI], loads the two RLE header
    /// words, calls the registered RLE dispatch (4418), then runs the two
    /// row loops. The target keeps its loop counters and frame cells in the
    /// machine stack (push ds/dx/cx ... / bp=sp re-framing); the model uses
    /// locals with the same 16-bit wrap. Frame cells at the loop head:
    /// [bp+4]=slot4 (w0&amp;0x1FF), [bp+6]=slot6 (w1&amp;0xFF),
    /// [bp+0x10]=fw3-fw1 (Loop2 init), [bp+0x12]=fw2-fw0 (Loop1 init).
    /// </summary>
    private void BoxBlitDriver96D4()
    {
        SceneSystem.HotSpot = "BoxBlitDriver96D4";
        CountFamily("96D4");

        // 96D4..96DE: push ds,ds,ax,si / call far ss:[4428] / pop si,ax /
        // pop ds. The target protects AX and SI across the blitter call; the
        // model mirrors the same protection (the DS juggle is invisible —
        // decision (j), as documented in DriverSeams.Dispatch966D).
        ushort savedAx = Ax;
        ushort savedSi = Si;
        FarCall(0x4428);
        Ax = savedAx;
        Si = savedSi;

        // 96DF..96F1: stage the caller's four word-list words.
        ushort fw0 = Ds.W(Si);                    // 96DF: mov dx,[si]
        Dx = fw0;
        ushort fw1 = Ds.W((Si + 2) & 0xFFFF); // 96E2: mov bx,[si+2]
        Bx = fw1;
        ushort fw2 = Ds.W((Si + 4) & 0xFFFF); // 96E6: mov cx,[si+4]
        ushort span20 = (ushort)(fw2 - fw0); // 96E9: sub cx,dx — pushed at 96EB;
        // seeds Loop1 via [bp+0x12]. The CX register copy is
        // overwritten at 96EC before any read, so only the pushed
        // value is observable.
        ushort fw3 = Ds.W((Si + 6) & 0xFFFF); // 96EC: mov cx,[si+6]
        Cx = (ushort)(fw3 - fw1);     // 96EF: sub cx,bx — Cx field at return
        // (the two row loops never touch CX).

        // 96F2: lds si,[5FD7] — DS swap invisible in the model (decision (j)).
        Si = Ds.W(0x5FD7);
        // 96F6/96F8: BP = AX<<1 — no mask (unlike 9594's 0x1FF);
        // AX = caller-set 2 or 3.
        Bp = (ushort)(Ax << 1);
        // 96FA: SI += [BP+SI] — 16-bit hop through the block table.
        Si = (ushort)((Si + Ds.W((ushort)((Bp + Si) & 0xFFFF))) & 0xFFFF);

        // 96FD/96FE: w0 = lodsw; DI = w0.
        ushort w0 = Ds.W(Si);
        Si = (ushort)((Si + 2) & 0xFFFF);
        Ax = w0;                          // lodsw -> AX
        Di = w0;                        // 96FE: mov di,ax
        // 9700/9703: slot4 = w0 & 0x1FF (pushed frame cell).
        Ax = (ushort)(w0 & 0x1FF);
        ushort slot4Cell = (ushort)(w0 & 0x1FF);
        // 9704..9709: w1 = lodsw; CX = w1; slot6 = w1 & 0xFF (pushed).
        ushort w1 = Ds.W(Si);
        Si = (ushort)((Si + 2) & 0xFFFF);
        Ax = w1;                          // lodsw -> AX
        Cx = w1;                        // 9705: mov cx,ax (full word)
        Ax = (ushort)(w1 & 0xFF);               // 9707: xor ah,ah
        ushort slot6Cell = (ushort)(w1 & 0xFF);
        // 970A: call far ss:[4418] — registered RLE dispatch (0D99 family);
        // it reads the staged register fields and clobbers them per its port.
        FarCall(0x4418);
        // 970F..9722: re-frame (push es/pop ds invisible; bp=sp twice) and
        // re-load Dx/Bx from the frame — same values as above, no observable
        // change; modelled as the locals below.
        ushort eAccum = fw0;   // dead frame cell [bp+8], kept per convention
        ushort fAccum = fw1;   // dead frame cell [bp+0xA], kept per convention

        // ---- Loop1 (9725..9742): the slot4 row loop; do-while, always
        // runs at least once. dx = (fw2-fw0) - slot4cell. ----
        Dx = (ushort)((ushort)(fw2 - fw0) - slot4Cell); // 9725/9728: dx=[bp+0x12]-[bp+4]
        while (true)
        {
            Ax = slot4Cell;                        // 972B: mov ax,[bp+4]
            eAccum = (ushort)(eAccum + Ax); // 972E: add [bp+8],ax — dead accumulator
            Dx = (ushort)(Dx - Ax);             // 9731: sub dx,ax
            if (Dx < Ax)                       // 9733: jae skip — unsigned borrow
            {
                slot4Cell = (ushort)(slot4Cell + Dx); // 9735: add [bp+4],dx
            }
            FarCall(0x4480);                      // 9739: call far ss:[4480] — unregistered
            // -> auto-seam. Push/pop dx at 9738/973E is stack net-zero.
            if ((short)Dx <= 0) break;     // 973F/9742: cmp dx,0; jg loop head
        }

        // 9744..974D: unconditional dead writes (cells never read again)
        // plus the Ax staging for the Loop2-skipped return path.
        slot4Cell = (ushort)(fw2 - fw0);   // 9747: mov [bp+4],ax — dead
        eAccum = fw0;                   // 974D: mov [bp+8],ax — dead
        Ax = fw0;                     // 974A: mov ax,[bp] — Ax at return when
        // Loop2 is skipped; the loop head overwrites it otherwise.

        // ---- Loop2 (9750..976F): the slot6 row loop; skipped entirely
        // when its counter starts at zero (9756: je 9771).
        // bx = (fw3-fw1) - slot6cell. ----
        Bx = (ushort)((ushort)(fw3 - fw1) - slot6Cell); // 9750/9753: bx=[bp+0x10]-[bp+6]
        if (Bx != 0)                                   // 9756: je 9771 — skip Loop2
        {
            while (true)
            {
                Ax = slot6Cell;                      // 9758: mov ax,[bp+6]
                fAccum = (ushort)(fAccum + Ax); // 975B: add [bp+0xA],ax — dead accumulator
                Bx = (ushort)(Bx - Ax);           // 975E: sub bx,ax
                if (Bx < Ax)                      // 9760: jae skip
                {
                    slot6Cell = (ushort)(slot6Cell + Bx); // 9762: add [bp+6],bx
                }
                FarCall(0x4480);                      // 9766: call far ss:[4480] again
                if ((short)Bx <= 0) break;     // 976C/976F: cmp bx,0; jg loop head
            }
        }
        // Return register fields: Ax = last Loop2 head read if Loop2 ran,
        // else fw0 (974A); Bx = last Loop2 counter if ran, else fw1 (96E2);
        // Dx = last Loop1 counter (Loop1 always runs >= 1); Cx = fw3-fw1
        // (96EF); Di = w0; Si = hop value + 4 (not restored).
    }

    // ------------------------------------------------------------------
    // 017E:9B88..9DA4 — string draw dispatcher.
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:9B88 — dispatches the string table selected by the word at
    /// 0x3A98: index &lt; 0x11 selects the entry, ORs its two timing words,
    /// and walks the NUL-terminated string at 0x3E19 drawing each char
    /// through 9BDC; bytes &gt;= 0x80 pause for 0x12C engine-clock ticks
    /// (AFC4); the NUL tail calls 9836.
    /// </summary>
    private void StringDrawDispatcher9B88()
    {
        SceneSystem.HotSpot = "StringDrawDispatcher9B88";
        CountFamily("9B88");
        Si = Ds.W(0x3A98);                 // 9B88: mov si,[3A98]
        if (Si >= 0x11) return;     // 9B8C/9B90: cmp si,0x11; jae ret (unsigned)
        Si = (ushort)(Si << 2);          // 9B92/9B94: shl si,1 x2
        Dx = Ds.W((Si + 0x3E3D) & 0xFFFF); // 9B96: mov dx,[si+3E3D]
        Bx = Ds.W((Si + 0x3E3F) & 0xFFFF); // 9B9A: mov bx,[si+3E3F]
        Ax = (ushort)(Bx | Dx);             // 9B9E/9BA0: mov ax,bx; or ax,dx
        if (Ax == 0) return;         // 9BA2: je ret
        Si = 0x3E19;                   // 9BA4: mov si,3E19
        // 9BA7: cmp byte [3977],0 — gate. Live the gate is permanently
        // non-zero, so the zero-gate branch below is dead live but is
        // implemented faithfully (AFDD thunk: state*0xE56D+1, mask by BX).
        if (Ds.B(0x3977) == 0)
        {
            ushort savedBx = Bx;
            Bx = 1;
            ushort masked = NextMasked(1);   // AFDD thunk (11_tile.asm:422)
            Bx = savedBx;
            Si = masked == 0 ? (ushort)0x3E10 : (ushort)0x3E15;
        }
        // Head loop (9DBE..9DD6).
        while (true)
        {
            AlByte = Ds.B(Si);                  // 9DBE: lodsb
            Si = (ushort)((Si + 1) & 0xFFFF);
            if (AlByte == 0)              // 9DBF/9DC1: or al,al; je -> 9836; ret
            {
                DriverCall9836();
                return;
            }
            if (AlByte >= 0x80)            // 9DC3: jns -> char path when < 0x80
            {
                Ax = 0x12C;               // 9DC5: mov ax,0x12C
                TickWaitAFC4();            // 9DC8: call AFC4
                continue;
            }
            // Char path (9DCD..9DD6): push si; xor ah,ah; mov bp,ax;
            // call 9BDC; pop si.
            ushort savedSi = Si;
            Ax = AlByte;                   // xor ah,ah -> Ax = AlByte
            Bp = Ax;                    // 9DD0: mov bp,ax
            CharCellRenderer9BDC();           // 9DD2: call 9BDC
            Si = savedSi;                  // 9DD5: pop si
        }
    }

    // ------------------------------------------------------------------
    // 017E:9BDC..9E14 — char-cell renderer.
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:9BDC — renders the char cell selected by BP: clamps Dx/Bx
    /// against the per-char timing words, calls the registered 4498 far
    /// handler, then spins until the engine clock advances past the entry
    /// value by at least the byte at 0x5FFC. The target keeps the entry
    /// clock as a stack variable (push [54BF] -> pop bx as spin base);
    /// the model uses a local.
    /// </summary>
    private void CharCellRenderer9BDC()
    {
        SceneSystem.HotSpot = "CharCellRenderer9BDC";
        CountFamily("9BDC");
        ushort clockAtEntry = EngineClockReader!();   // 9DDE: push word [54BF]
        ushort savedBx = Bx;                  // 9BDC: push bx
        ushort savedDx = Dx;                  // 9DDD: push dx
        Si = (ushort)(Bp << 2);            // 9DE2..9DE6: Si = BP*4
        // 9DE8..9DF6: saturating clamp of Dx/Bx against the timing words.
        ushort t = Ds.W((Si + 0x3E1D) & 0xFFFF);
        Dx = Dx >= t ? (ushort)(Dx - t) : (ushort)0;
        t = Ds.W((Si + 0x3E1F) & 0xFFFF);
        Bx = Bx >= t ? (ushort)(Bx - t) : (ushort)0;
        // 9DF8..9E01: push ds; ES=[5FEE]; DS=[5FEC]; call far ss:[4498];
        // pop ds. The DS juggle is invisible in the model (decision (j)).
        FarCall(0x4498);
        // 9E06..9E11: spin until the clock advances past the entry value.
        ushort axVal;
        while (true)
        {
            axVal = (ushort)(EngineClockReader!() - clockAtEntry);
            if ((byte)axVal >= Ds.B(0x5FFC)) break; // 9E0D/9E11: cmp al,[5FFC]; jb spin
            EngineClockWaitHook?.Invoke(EngineClockReader!());
        }
        Ax = axVal;                     // 9E08..9E0B: Ax = clock - clockAtEntry
        Bx = savedBx;                    // 9E14: pop bx
        Dx = savedDx;                    // 9E13: pop dx
        // Si field left at BP*4 — the caller (9B88) restores Si via push/pop.
    }

    // ------------------------------------------------------------------
    // 017E:AFA0..B1C3 — tick wait (AFA0) and tick burst (AFC4).
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:AFA0 — waits for the engine clock to advance by `seed` ticks
    /// (Ax at entry), dispatching `call BP` once on entry (0B1A5). Loop
    /// head: Esc pending -> CF=1 (stc); a key slot -> clear it and CF=0;
    /// else spin until elapsed &gt;= seed -> CF=0. The target computes the
    /// elapsed delta in AX, so the Ax field is set for faithfulness.
    /// </summary>
    private void TickWaitAFA0()
    {
        SceneSystem.HotSpot = "TickWaitAFA0";
        CountFamily("AFA0");
        ushort seed = Ax;                     // AFA0: push ax (seed)
        ushort clockAtEntry = EngineClockReader!(); // push word [54BF]
        NearCallByAddress(Bp);          // 0B1A5: call BP
        // 0B1A7/0B1A8: pop bx (=clock-at-entry), pop bp (=seed) —
        // stack-as-variable; the model restores the fields directly.
        Bx = clockAtEntry;
        Bp = seed;
        while (true)
        {
            if (Timing.ConsumeEsc())
            {
                Carry = true;           // B1AE: stc — Esc pending
                return;
            }
            if (Timing.LastKeySlot != 0)
            {
                Timing.ClearLastKeySlot(); // jmp A983 tail: clear slot, CF=0
                Carry = false;
                return;
            }
            ushort elapsed = (ushort)(EngineClockReader!() - clockAtEntry);
            Ax = elapsed;                     // 0B1BD: sub ax,bx — Ax = elapsed
            if (elapsed < seed)          // 0B1BF/0B1C1: cmp ax,bp; jb loop head
            {
                EngineClockWaitHook?.Invoke(EngineClockReader!());
                continue;
            }
            Carry = false;              // 0B1C3: ret — CF=0 from the final cmp
            return;
        }
    }

    /// <summary>
    /// 017E:AFC4 — busy-waits for `count` engine-clock tick boundaries
    /// (Ax at entry; count==0 returns immediately). Only caller: 9B88
    /// with Ax=0x12C. Ax is push/pop-neutral in the target, so the model
    /// leaves the Ax field untouched.
    /// </summary>
    private void TickWaitAFC4()
    {
        SceneSystem.HotSpot = "TickWaitAFC4";
        CountFamily("AFC4");
        ushort count = Ax;
        if (count == 0) return;         // AFC8: jcxz exit
        for (int i = 0; i < count; i++)
        {
            ushort last = EngineClockReader!();
            while (EngineClockReader!() == last)
            {
                EngineClockWaitHook?.Invoke(EngineClockReader!());
            }
        }
    }

    /// <summary>
    /// Dispatches AFA0's `call BP` (0B1A5). The two live BP values are
    /// 0x4075 (handler registration, SceneCascade) and 0x0915 (projection
    /// math); anything else is an unported callee and seams.
    /// </summary>
    private void NearCallByAddress(ushort target)
    {
        SceneSystem.HotSpot = "NearCallByAddress";
        CountFamily("AFA0");
        switch (target)
        {
            case 0x4075:
                Func4075();          // SceneCascade.cs — handler registration
                break;
            case 0x0915:
                ProjectionMath0915(); // SceneSystem.cs:1489 — projection math
                break;
            default:
                Seam(target.ToString("X4"), target);
                break;
        }
    }

    // ------------------------------------------------------------------
    // 017E:9C83, 04E3, 20D3, 52AF — scene setup cluster.
    // ------------------------------------------------------------------

    /// <summary>
    /// 017E:9C83..9C8F — scene setup: writes the two magic words
    /// [3BF0]=0x9D39 and [53DE]=0x55AD. (The adjacent 9E76 writes
    /// 0x9CA4/0x552D belong to a different function.)
    /// </summary>
    private void SceneSetup9C83()
    {
        SceneSystem.HotSpot = "SceneSetup9C83";
        CountFamily("9C83");
        Ds.W(0x3BF0, 0x9D39);         // 9C83: mov word [3BF0],0x9D39
        Ds.W(0x53DE, 0x55AD);         // 9C89: mov word [53DE],0x55AD
    }

    /// <summary>
    /// 017E:04E3..0505 — camera-refresh scene setup: clears [53E6] and
    /// [11D7], stores Dx/Bx into the globals at 0002/0004/0006, computes
    /// [10BE] = 0x1D*BH + 0xB8, and runs the script-block select (20D3).
    /// </summary>
    private void SceneSetup04E3()
    {
        SceneSystem.HotSpot = "SceneSetup04E3";
        CountFamily("04E3");
        Ds.B(0x53E6, 0);                  // 04E5: mov [53E6],al (al=0)
        Ds.B(0x11D7, 0);                  // 04E8: mov [11D7],al
        Ds.W(0x0002, Dx);             // 04ED: mov [2],dx
        Ds.W(0x0004, Bx);             // 04F1: mov [4],bx
        Ds.B(0x0006, (byte)(Dx >> 8)); // 04F5: mov [6],dh
        Ax = (ushort)(0x1D * ((Bx >> 8) & 0xFF)); // 04F9/04FB: mov al,0x1D; mul bh
        Ax = (ushort)(Ax + 0xB8);            // 04FD: add ax,0xB8
        Ds.W(0x10BE, Ax);                 // 0500: mov [10BE],ax
        ScriptBlockSelect20D3();              // 0503: call 20D3
    }

    /// <summary>
    /// 017E:20D3..2302 — script-block select: reads the word-list pointer
    /// at [10BE], computes the char-class depth (52AF), clamps 4->3, and
    /// if changed stores it at [141C], loads resource (depth+0x41) through
    /// BA15 and runs the pointer fixup loop (10D2).
    /// </summary>
    private void ScriptBlockSelect20D3()
    {
        SceneSystem.HotSpot = "ScriptBlockSelect20D3";
        CountFamily("20D3");
        Si = Ds.W(0x10BE);            // 022D3: mov si,[10BE]
        if (Si < 0xD5) return;     // 022D7/022DB: cmp si,0xD5; jb ret
        Ax = 0;                         // 022DD: xor ax,ax
        Ax = CharClassDepth52AF();        // 022DF: call 52AF — reads Ds.B((Si+8)&0xFFFF)
        if (Ax > 4) return;         // 022E2/022E5: cmp ax,4; ja ret
        if (Ax == 4) Ax = 3;         // 022E7/022E9: jne/dec ax
        if (Ds.B(0x141C) == (byte)Ax) return; // 022EA/022EE: cmp [141C],al; je ret
        Ds.B(0x141C, (byte)Ax);           // 022F0: mov [141C],al
        Ax = (ushort)(Ax + 0x41);           // 022F3: add ax,0x41
        Di = 0xE97C;                    // 022F8: mov di,0xE97C
        Si = Ax;                         // 022FB: mov si,ax
        Heap.LoadResourceEntry(Ax);        // 022FD: call BA15
        PointerFixupLoop10D2();             // 02300: call 10D2
    }

    /// <summary>
    /// 017E:52AF..52C8 — char-class depth: counts how many of the
    /// thresholds {0x20,0x21,0x28,0x30} the class byte at [Si+8] is
    /// >= . The target counts with `inc ax` on the caller's Ax (the only
    /// caller, 20D3, zeroes Ax first), so the entry Ax is architecturally
    /// zero.
    /// </summary>
    private ushort CharClassDepth52AF()
    {
        SceneSystem.HotSpot = "CharClassDepth52AF";
        CountFamily("52AF");
        byte cl = Ds.B((Si + 8) & 0xFFFF); // 054AF: mov cl,[si+8]
        ushort ax = 0;
        foreach (ushort threshold in new ushort[] { 0x20, 0x21, 0x28, 0x30 })
        {
            if (cl >= threshold) ax++; // jb skips the inc per threshold
        }
        return ax;
    }
}