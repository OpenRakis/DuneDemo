// T2 item 2 batch A - projection-copy thunks, the cursor score/refresh family,
// and the teardown chain. Addresses are segment offsets (file offset = segment
// + 0x200 for the 017E segment); ground truth read from asm-re tiles 01/05/07/08.
//
//   508B  same-window word copy:   push ds; pop es; movsw x4; ret
//   5092  projection copy A:       si=0x1440; di=0x5E5B; jmp 508B
//   509A  projection copy B:       si=0x1440; di=0x5E53; jmp 508B
//   76AC  scancode glyph classify: AL=input -> [540F]=glyph column, ret AL
//   76F8  cursor score preload:    ax=[53E2]; falls into 76FB
//   76FB  cursor score body:       glyph->score compare, 7C6E reset on change,
//                                   lds/movsw window copy into the 0x33E9 slot
//   7C6E  cursor reset:            clears 504A/5407/33F1/33FF, seams 97AA/9849,
//                                   jmp teardown tail
//   7C9B  teardown:                six word clears, jmp teardown tail
//   7DF2  teardown tail:           [540D]=0; [5410]&=0x7F; xchg [5405],ax;
//                                   fallthrough 7E00: or ax,ax/je ret, else
//                                   si=0x7D37; jmp A5CA (scheduler removal, seamed)
//   7CB9  cursor refresh:          ES=[5FD9]; glyph pitch; ES:[BP+SI] advance;
//                                   zero scan; re-registers the 0x7D37 timer
//   7D00  glyph pitch:             [540F]==0 -> masked RNG; else (v-1)*2
//   7D1D  zero scan:               DS<-ES; walk ES:SI counting 0x20 zero bytes
//   129B  key probe:               CF = (AL==4) && [26] in [0x15,0x20)
//   7E0B  score entry thunk:       push si; call 76F8; pop si; falls into 7E10
using System;

namespace DuneRepro.Engine.Runtime;

public sealed partial class SceneSystem
{
    // ------------------------------------------------------------------
    // 017E:508B..5091 - same-window word copy (movsw x4 with ES=DS).
    // ------------------------------------------------------------------

    /// <summary>017E:508B..5091 - push ds; pop es makes the movsw run
    /// DS:SI -> ES:DI a same-window copy; SI/DI advance by 2 per word.</summary>
    private void CopyWordsSameWindow508B()
    {
        EsSeg = Heap.DsSegment;   // 508B: push ds; 508C: pop es - ES <- DS
        for (int i = 0; i < 4; i++)
        {
            ushort w = Ds.W(Si);  // 508D..5090: movsw x4
            Ds.W(Di, w);
            Si = (ushort)(Si + 2);
            Di = (ushort)(Di + 2);
        }
    }

    /// <summary>017E:5092..5098 - projection copy A: 0x1440 -> 0x5E5B
    /// (four words, i.e. one set-element slot pair).</summary>
    private void ProjectionCopy5092()
    {
        SceneSystem.HotSpot = "ProjectionCopy5092";
        Si = 0x1440;              // 5092: mov si,0x1440
        Di = 0x5E5B;             // 5095: mov di,0x5e5b
        CopyWordsSameWindow508B(); // 5098: jmp 508B
    }

    /// <summary>017E:509A..50A0 - projection copy B: 0x1440 -> 0x5E53.</summary>
    private void ProjectionCopy509A()
    {
        SceneSystem.HotSpot = "ProjectionCopy509A";
        Si = 0x1440;              // 509A: mov si,0x1440
        Di = 0x5E53;             // 509D: mov di,0x5e53
        CopyWordsSameWindow508B(); // 50A0: jmp 508B
    }

    // ------------------------------------------------------------------
    // 017E:76AC..78F7 - scancode glyph classifier.
    // ------------------------------------------------------------------

    /// <summary>017E:76AC..78F7 - classify an input code (AL) into the glyph
    /// column byte stored at [540F]. AL&lt;0x0D passes through with AH=0;
    /// AL=0x0D reads the [10BE] table; AL&gt;0x0D indexes the 539D/53B2
    /// tables, divides by 3 (the SHL carry can put 1 in AH first), folds the
    /// quotient mod 0x0F/0x11, and swaps the halves. Returns AX with AH=0
    /// (AL = final glyph value). Clobbers Si always and Di on the 0x0D path;
    /// Dx is preserved by the target's push/pop.</summary>
    private ushort ScancodeGlyph76AC()
    {
        SceneSystem.HotSpot = "ScancodeGlyph76AC";
        byte al = (byte)(Ax & 0xFF); // 76AC entry: the input is AL only
        Ax = al;                     // 78AC: xor ah,ah
        byte ah;
        if (al < 0x0D)               // 78B0: jb 78F1 - pass-through
        {
            ah = 0;
        }
        else if (al == 0x0D)         // 78B2: jne 78C0 - falls through when equal
        {
            Di = Ds.W(0x10BE);       // 78B4: mov di,[10be]
            ah = Ds.B(Di);           // 78B8: mov ah,[di]
            ah = (byte)(ah >> 1);    // 78BA: shr ah,1
            ah = (byte)(ah + 1);     // 78BC: inc ah - 8-bit wrap
        }
        else
        {
            Si = Ds.W(0x539D);       // 78C0: mov si,[539d]
            if (al != 0x0E)          // 78C6: je 78D3 - common tail
            {
                al = Ds.B(0x53B2);   // 78C8: mov al,[53b2]
                Ax = (ushort)(al * 2); // 78CB: shl ax,1 - AH takes bit 8 when al>=0x80
                Si = Ax;             // 78CD: mov si,ax - the full 16-bit Ax, carry included
                Si = Ds.W((ushort)(Si + 0x539F)); // 78CF: jump-table word read
            }
            // Common tail 78D3: divide, fold, store.
            al = Ds.B(Si);           // 78D3: mov al,[si] - glyph byte
            ushort savedDx = Dx;      // 78D5: push dx
            Dx = (ushort)((Dx & 0xFF00) | 0x03); // 78D6: mov dl,3 - DH preserved
            int dividend = Ax;        // 78D8: div dl - AL=quot, AH=rem (AX/3, no #DIV: max 0x1FF/3)
            int quot = dividend / 3;
            int rem = dividend % 3;
            Ax = (ushort)((rem << 8) | quot); // DIV result: AL=quot, AH=rem
            byte dl = (rem != 0) ? (byte)0x11 : (byte)0x0F; // 78DA..78E0: dl=0x0F; or ah,ah; je; dl=0x11
            byte folded = (byte)quot;
            while (folded >= dl) folded = (byte)(folded - dl); // 78E2: cmp al,dl/jb; sub al,dl; jmp
            Dx = savedDx;             // 78EA: pop dx
            // 78EB: xchg ah,al - AL=rem, AH=folded; 78ED: add al,0x0E; 78EF: inc ah
            ah = (byte)(folded + 1); // becomes AH after the xchg
            al = (byte)(rem + 0x0E); // becomes AL after the xchg + add
        }
        Ds.B(0x540F, ah); // 78F1: mov [540f],ah
        Ax = al;           // 78F5: xor ah,ah - returns AL, AH=0
        return Ax;
    }

    // ------------------------------------------------------------------
    // 017E:76F8..795F - cursor score update.
    // ------------------------------------------------------------------

    /// <summary>017E:76F8..76FA - preload entry: AX=[53E2], then falls into
    /// the 76FB body. Called by 7E0B (and, in batch B, the 7D37 timer).</summary>
    public void CursorScoreUpdate76F8()
    {
        SceneSystem.HotSpot = "CursorScoreUpdate76F8";
        Ax = Ds.W(0x53E2); // 76F8: mov ax,[53e2]
        CursorScoreUpdate76FB();
    }

    /// <summary>017E:76FB..795F - cursor score body. Entry: AX = current
    /// score (the caller's residual - 76F8 preloads [53E2], the 7BAC call site
    /// passes whatever Ax holds). Clears the [53E4] pitch offset (0xA for the
    /// 0x0C/special-key case), classifies through 76AC, and on a change vs
    /// [3A98] resets the cursor via 7C6E, re-registers the set element, and
    /// copies the glyph slot row into the 0x33E9 window through the
    /// lds/movsw tail.</summary>
    private void CursorScoreUpdate76FB()
    {
        SceneSystem.HotSpot = "CursorScoreUpdate76FB";
        Ds.W(0x53E4, 0); // 76FB: mov word [53e4],0
        if (Ax == 0x000C && (Ds.B(0x1017) & 0x10) != 0)
        {
            Ds.W(0x53E4, 0xA); // 7901..790D: cmp ax,0xc / test byte [1017],0x10
        }
        Ax = ScancodeGlyph76AC(); // 7913: call 76AC - returns with AH=0
        if (Ax == Ds.W(0x3A98)) // 7916: cmp ax,[3a98] / je 7760
        {
            Ax = (ushort)(Ax + 2); // 7760: add ax,2
            FetchSetElement(Ax);   // jmp 94A7 - tail; returns to the caller
            return;
        }
        ushort savedAx = Ax;       // 791C: push ax
        CursorReset7C6E();         // 791D: call 7C6E (file 7E6E -> segment 7C6E)
        Ax = savedAx;              // 7920: pop ax
        Ds.W(0x3A98, Ax);  // 7921: mov [3a98],ax
        Si = Ax;                // 7924: mov si,ax
        Ax = (ushort)(Ax + 2);      // 7760: add ax,2 (via the call at 7926)
        FetchSetElement(Ax);         // 7926: call 7760 -> jmp 94A7; Si survives
        Ax = Ds.B((ushort)(Si + 0x3A9A)); // 7929+792D: mov al,[si+3a9a]; xor ah,ah
        Ds.W(0x391D, Ax);  // 792F: mov [391d],ax
        Ds.W(0x3925, Ax);  // 7932: mov [3925],ax
        Ds.W(0x392D, Ax);  // 7935: mov [392d],ax
        // 7938..795F - the lds/movsw window-copy tail.
        ushort savedDs = Heap.DsSegment;
        EsSeg = savedDs;         // 7938..793A: push ds; push ds; pop es - ES <- DS
        Si = Ds.W(0x5FD7);      // 793B: lds si,[5fd7] - SI <- [DS:5FD7]
        Heap.DsSegment = Ds.W(0x5FD9); // 793B: lds - DS <- [DS:5FD9], the glyph block window
        Bx = Ds.W(Si);          // 793F: mov bx,[si] - glyph window
        Si = (ushort)(Si + Ds.W((ushort)(Bx + Si - 2))); // 7941: add si,[bx+si-2]
        Si = (ushort)(Si + 4);  // 7944: add si,4
        Di = 0x33E9;            // 7947: mov di,0x33e9
        // 794A..794D: movsw x4 - ES:DI <- DS:SI (source = glyph window,
        // destination = the engine window ES points at). Read the source row
        // first, restore DS, then write the destination.
        ushort[] row = new ushort[4];
        for (int i = 0; i < 4; i++)
        {
            row[i] = Ds.W(Si);
            Si = (ushort)(Si + 2);
        }
        Heap.DsSegment = savedDs;
        for (int i = 0; i < 4; i++)
        {
            Ds.W(Di, row[i]);
            Di = (ushort)(Di + 2);
        }
        Ax = (ushort)(Si + 2);  // 794E: mov ax,si; add ax,2
        Ds.W(0x540B, Ax);       // 7953: mov ss:[540b],ax - SS==DS: engine window
        Heap.DsSegment = Ds.W(0x5FD9); // re-enter the glyph window for 7957
        Si = (ushort)(Si + Ds.W(Si)); // 7957: add si,[si] - glyph-window read
        Heap.DsSegment = savedDs;
        Ds.W(0x5409, Si);       // 7959: mov ss:[5409],si - engine window
        // 795E: pop ds - the model's DS never left, so nothing to restore.
    }

    // ------------------------------------------------------------------
    // 017E:7C6E..7E9A - cursor reset.
    // ------------------------------------------------------------------

    /// <summary>017E:7C6E..7E9A - cursor reset: clears [504A], masks
    /// [5410] with 0x3F, and takes the [5407] scene pointer. When the taken
    /// pointer was non-zero it clears the 0x33E9 slot words, seams the two
    /// unported drivers (97AA, and 9849 - mid-entry of the ported 9836), and
    /// falls into the shared teardown tail. When it was zero: bare ret.</summary>
    private void CursorReset7C6E()
    {
        SceneSystem.HotSpot = "CursorReset7C6E";
        Ax = 0;                          // 7C6E: xor ax,ax (file 7E6E)
        Ds.W(0x504A, 0);                  // 7C70: mov [504a],ax
        Ds.B(0x5410, (byte)(Ds.B(0x5410) & 0x3F)); // 7C73: and byte [5410],0x3f
        ushort old5407 = Ds.W(0x5407);    // 7C78: xchg [5407],ax
        Ds.W(0x5407, 0);
        Ax = old5407;
        if (old5407 == 0) return;          // 7C7E: je 7C9A - bare ret
        Si = 0x33E9;                       // 7C80: mov si,0x33e9
        Ds.W((ushort)(Si + 8), 0);   // 7C83: mov word [si+8],0 - 0x33F1
        Ds.W(0x33FF, 0);                  // 7C88: mov [33ff],ax... word clear
        Seam("97AA", 0x97AA);               // 7C8E: call 99AA(file) -> segment 97AA - unported
        Si = 0x33E9;                       // 7C91: mov si,0x33e9 (reload)
        Seam("9849", 0x9849);               // 7C94: call 9A49(file) -> segment 9849 - mid-entry of ported 9836
        TeardownTail7DF2();                  // 7C97: jmp 7FF2(file) - teardown tail
    }

    // ------------------------------------------------------------------
    // 017E:7C9B..7EAF + 7DF2..7E0A - teardown.
    // ------------------------------------------------------------------

    /// <summary>017E:7C9B..7EAF - teardown: six word clears, then the shared
    /// tail.</summary>
    private void Teardown7C9B()
    {
        SceneSystem.HotSpot = "Teardown7C9B";
        Ax = 0;                  // 7C9B: xor ax,ax
        Ds.W(0x5407, 0);         // 7C9D
        Ds.W(0x53EC, 0);         // 7CA0
        Ds.W(0x33F1, 0);         // 7CA3
        Ds.W(0x33FF, 0);         // 7CA6
        Ds.W(0x33E3, 0);         // 7CA9
        Ds.W(0x53DC, 0);         // 7CAC
        TeardownTail7DF2();      // 7CAF: jmp 7FF2(file) - teardown tail
    }

    /// <summary>017E:7DF2..7E0A (file 7FF2..800A) - shared teardown tail:
    /// clears [540D], masks [5410] with 0x7F, and takes the [5405] pointer.
    /// The fall-through 7E00 `or ax,ax / je 7E0A` exits (ret) when the taken
    /// pointer was 0; otherwise SI=0x7D37 and jmp A5CA - the scheduler
    /// slot-removal scan (batch B material; seamed for now).</summary>
    private void TeardownTail7DF2()
    {
        SceneSystem.HotSpot = "TeardownTail7DF2";
        Ax = 0;                          // 7DF2: xor ax,ax (file 7FF2)
        Ds.W(0x540D, 0);                  // 7DF4: mov [540d],ax
        Ds.B(0x5410, (byte)(Ds.B(0x5410) & 0x7F)); // 7DF7: and byte [5410],0x7f
        ushort old5405 = Ds.W(0x5405);    // 7DFC: xchg [5405],ax
        Ds.W(0x5405, 0);
        Ax = old5405;
        if (Ax != 0)                       // 7E00: or ax,ax / je 7E0A
        {
            Si = 0x7D37;                // 7E04: mov si,0x7d37
            Seam("A5CA", 0xA5CA);           // 7E07: jmp A5CA - scheduler removal scan (batch B)
        }
        // else: 7E0A - bare ret.
    }

    // ------------------------------------------------------------------
    // 017E:7CB9..7EFF - cursor refresh.
    // ------------------------------------------------------------------

    /// <summary>017E:7CB9..7EFF - cursor refresh: SI=[5409]; ES=[5FD9];
    /// glyph pitch through 7D00; [5410]=0xC0; [540D]=4*[53CA]; advance SI by
    /// the ES:[BP+SI] pitch word; zero-scan through 7D1D; publish SI to
    /// [5407] and take [5405]. When the taken [5405] was 0, the keyboard
    /// status gate ([B6] signed &gt; 0) and the 129B key probe decide whether
    /// the 0x7D37 periodic cursor routine gets (re-)registered.</summary>
    private void CursorRefresh7CB9()
    {
        SceneSystem.HotSpot = "CursorRefresh7CB9";
        Si = Ds.W(0x5409);       // 7CB9: mov si,[5409]
        EsSeg = Ds.W(0x5FD9);    // 7CBD: mov es,[5fd9]
        GlyphPitch7D00();         // 7CC1: call 7D00 - sets Bp (and Ax)
        Ds.B(0x5410, 0xC0);      // 7CC4: mov byte [5410],0xc0
        byte al = Ds.B(0x53CA);  // 7CC9: mov al,[53ca]
        Ax = (ushort)(al * 4);   // 7CCC..7CD0: xor ah,ah; shl ax,1 x2
        Ds.W(0x540D, Ax);        // 7CD2: mov [540d],ax
        Si = (ushort)(Si + EsPage.W((ushort)(Bp + Si))); // 7CD5: add si,es:[bp+si]
        SkipZeros7D1D();          // 7CD8: call 7D1D - advances Si over the zero run
        Ds.W(0x5407, Si);        // 7CDB: mov [5407],si
        ushort old5405 = Ds.W(0x5405); // 7CDF: xchg [5405],si
        Ds.W(0x5405, Si);
        Si = old5405;
        if (Si != 0) return;     // 7CE3: jne 7CFF - ret
        if ((sbyte)Ds.B(0x00B6) > 0) return; // 7CE7: cmp byte [b6],0 / jg - signed
        Ax = Ds.W(0x53E2);       // 7CEE: mov ax,[53e2]
        Carry = ProbeKey129B();  // 7CF1: call 129B - CF result
        if (Carry) return;       // 7CF4: jb 7CFF
        Si = 0x7D37;             // 7CF6: mov si,0x7d37
        Bp = 0x10;               // 7CF9: mov bp,0x10
        SchedulerRegisterHook?.Invoke(Si, Bp); // 7CFC: call A590 - register the cursor timer
    }

    // ------------------------------------------------------------------
    // 017E:7D00..7D1C - glyph pitch.
    // ------------------------------------------------------------------

    /// <summary>017E:7D00..7D1C - glyph pitch: [540F]==0 -> Bp = masked RNG
    /// + [53E4]; else Bp = ([540F]-1)*2 (16-bit; the SHL carry can set AH
    /// when the decremented byte is >= 0x80). Leaves the pitch in Ax and Bp
    /// (path 1: Bp = Ax + [53E4]; path 2: Bp = Ax).</summary>
    private void GlyphPitch7D00()
    {
        SceneSystem.HotSpot = "GlyphPitch7D00";
        byte al = Ds.B(0x540F); // 7D00: mov al,[540f]
        if (al == 0)
        {
            Bx = 6;                  // 7D07: mov bx,6
            Ax = NextMasked(Bx);     // 7D0A: call AFDD - masked LCG output
            Bp = (ushort)(Ax + Ds.W(0x53E4)); // 7D0D..7D0F: mov bp,ax; add bp,[53e4]
        }
        else
        {
            al = (byte)(al - 1);     // 7D14: dec al - 8-bit wrap
            Ax = (ushort)(al * 2);   // 7D16..7D18: xor ah,ah; shl ax,1 - AH takes bit 8 when al>=0x80
            Bp = Ax;                 // 7D1A: mov bp,ax
        }
    }

    // ------------------------------------------------------------------
    // 017E:7D1D..7D36 - zero-byte scan.
    // ------------------------------------------------------------------

    /// <summary>017E:7D1D..7D36 - zero scan: DS<-ES, then walk ES:SI with
    /// LODSB; each zero byte decrements CX (seeded 0x20), non-zero bytes are
    /// skipped without decrementing - fewer than 0x20 zeros in the window
    /// loops forever, exactly as the target. The closing DS<-SS is invisible
    /// (the model's DS never moves).</summary>
    private void SkipZeros7D1D()
    {
        SceneSystem.HotSpot = "SkipZeros7D1D";
        if (Ds.B(0x540F) == 0) return; // 7D1D: cmp byte [540f],0 / je 7D36 - ret
        int cx = 0x20;                  // 7D24: mov cx,0x20
        // 7D27: mov ax,es; mov ds,ax - the scan window is the ES page
        // (EsSeg tracks the register live, so EsPage is the ES window).
        while (true)
        {
            byte al = EsPage.B(Si); // 7D2B: lodsb - AL <- [ES:SI], SI++
            Si = (ushort)(Si + 1);
            if (al != 0) continue; // 7D2E: jne - non-zero: retry, CX untouched
            cx--;                   // 7D30: loop - zero: decrement CX
            if (cx == 0) break;
        }
        // 7D32: mov ax,ss; mov ds,ax - DS <- SS (invisible in the model).
    }

    // ------------------------------------------------------------------
    // 017E:129B..14AD - key probe.
    // ------------------------------------------------------------------

    /// <summary>017E:129B..14AD - key probe: CF=1 iff AL==4 and the
    /// keyboard status byte [26] is in [0x15,0x20). The jne/jb exits go
    /// through clc (CF=0); the fall-through ret keeps the last cmp's CF.</summary>
    private bool ProbeKey129B()
    {
        SceneSystem.HotSpot = "ProbeKey129B";
        // 129B: cmp al,4 / jne clc; cmp byte [26],0x15 / jb clc;
        //       cmp byte [26],0x20; ret
        return (Ax & 0xFF) == 4 && Ds.B(0x0026) >= 0x15 && Ds.B(0x0026) < 0x20;
    }

    // ------------------------------------------------------------------
    // 017E:7E0B..7E0F - score entry thunk.
    // ------------------------------------------------------------------

    /// <summary>017E:7E0B..7E0F - score entry thunk: push si; call 76F8;
    /// pop si. Falls through into 7E10 - the unported score-display cluster
    /// (7E4E scan, 7E91, the 7D37 body tail); seamed for batch B.</summary>
    private void ScoreEntry7E0B()
    {
        SceneSystem.HotSpot = "ScoreEntry7E0B";
        ushort savedSi = Si;         // 7E0B (file 800B): push si
        CursorScoreUpdate76F8();     // 7E0C: call 78F8(file) -> segment 76F8
        Si = savedSi;                // 7E0F: pop si
        Seam("7E10", 0x7E10);        // fall-through - unported cluster (batch B)
    }
}