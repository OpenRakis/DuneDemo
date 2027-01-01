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
//
// T2 item 2 batch B - the 7D37 cursor-render / 7E10 bbox cluster:
//
//   7D37  periodic cursor render:  [5410] sign gate; 0xFF-marker walk over
//                                 the glyph window; glyph pitch + zero-scan
//                                 advance; bbox recompute; scrollbox seams
//   7E10  bbox entry:             decode the run list; zero/seeded branch;
//                                 extent clamp; 97AA box test + 7F32 render
//   7E4E  run-list decoder:       glyph-window descriptor stream -> engine
//                                 0x5112 record array (count -> [5112])
//   7E91  extent seeds:           [5E53]=0x13F,[5E55]=0xC7; two 7EBC runs
//   7EBC  word-array compare:     outer n1 x inner n2 record scan; 7EE2 on
//                                 exhausted inner (no match)
//   7EE2  extent tracker:         row/col/byte record -> min/max pair in the
//                                 GLYPH window (never read back - faithful)
//   7F32  row renderer:           rep movsb record block; per-record far
//                                 blitter via SS:[441C] (registered blitter)
using System;

namespace DuneRepro.Engine.Runtime;

public sealed partial class SceneSystem
{
    // Live model of the target's DS register for the glyph-block window: the
    // 76FB tail's `lds si,[5fd7]` swaps DS to the window segment value [5FD9]
    // (oracle-observed 0x93A8/0x94AB/0x992B/0x9783 across score phases).
    // Reads performed while DS is swapped must resolve through this page
    // anchored at that segment - NOT through the fixed 0x0D48 engine page
    // (`Ds`), which would silently read engine globals instead of window words.
    private DsPage? _dsWindow;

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
        ushort winSeg = Ds.W(0x5FD9);
        Heap.DsSegment = winSeg; // 793B: lds - DS <- [DS:5FD9], the glyph block window
        // The target's DS now addresses the window; reads below resolve through
        // a page anchored at the live segment value (real-mode segments are
        // unaligned - never mask the base).
        if (_dsWindow is null) _dsWindow = new DsPage(Heap.Mem, winSeg);
        else _dsWindow.Rebase(winSeg);
        Bx = _dsWindow.W(Si);   // 793F: mov bx,[si] - glyph window
        Si = (ushort)(Si + _dsWindow.W((ushort)(Bx + Si - 2))); // 7941: add si,[bx+si-2]
        Si = (ushort)(Si + 4);  // 7944: add si,4
        Di = 0x33E9;            // 7947: mov di,0x33e9
        // 794A..794D: movsw x4 - ES:DI <- DS:SI (source = glyph window,
        // destination = the engine window ES points at). Read the source row
        // first, restore DS, then write the destination.
        ushort[] row = new ushort[4];
        for (int i = 0; i < 4; i++)
        {
            row[i] = _dsWindow.W(Si);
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
        Heap.DsSegment = winSeg; // re-enter the glyph window for 7957
        Si = (ushort)(Si + _dsWindow.W(Si)); // 7957: add si,[si] - glyph-window read
        Heap.DsSegment = savedDs;              // 795E: pop ds
        Ds.W(0x5409, Si);       // 7959: mov ss:[5409],si - engine window
    }

    // ------------------------------------------------------------------
    // 017E:7C6E..7E9A - cursor reset.
    // ------------------------------------------------------------------

    /// <summary>017E:7C6E..7E9A - cursor reset: clears [504A], masks
    /// [5410] with 0x3F, and takes the [5407] scene pointer. When the taken
    /// pointer was non-zero it clears the 0x33E9 slot words, runs the two
    /// drivers (97AA box test and 9849 record body - both ported in batch B),
    /// and falls into the shared teardown tail. When it was zero: bare ret.</summary>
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
        BoxTest97AA();                      // 7C8E: call 99AA(file) -> segment 97AA - box test (batch B)
        Si = 0x33E9;                       // 7C91: mov si,0x33e9 (reload)
        RecordStridedCopy9849();            // 7C94: call 9A49(file) -> segment 9849 - record body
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
            SchedulerRemoveScenePump();      // 7E07: jmp A5CA — ported as Scheduler.RemoveById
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
    /// pop si. Falls through into 7E10 - the bbox cluster (7E4E run-list
    /// decode, 7E91/7EBC/7EE2 extents, 7F32 row render), ported in batch B.</summary>
    private void ScoreEntry7E0B()
    {
        SceneSystem.HotSpot = "ScoreEntry7E0B";
        ushort savedSi = Si;         // 7E0B (file 800B): push si
        CursorScoreUpdate76F8();     // 7E0C: call 78F8(file) -> segment 76F8
        Si = savedSi;                // 7E0F: pop si
        ComputeBbox7E10();            // fall-through (file 8010) -> segment 7E10
    }

    // ------------------------------------------------------------------
    // 017E:7D37..7FBF - periodic cursor render (file 7F37..7FBF).
    // ------------------------------------------------------------------

    /// <summary>017E:7D37..7FBF (file 7F37..7FBF) - the periodic cursor
    /// routine the 7CFC/7CF9 scheduler registration drives (id 0x7D37, period
    /// 0x10). Flow (labels mirror the target's jump structure): score update;
    /// [5410] sign gate; 0xFF-marker walk over the glyph window; glyph-pitch +
    /// zero-scan advance; bbox recompute via 7E10; scrollbox driver seams
    /// A6E2/A6D5 when the extent seed moved.</summary>
    private void SceneRender7D37()
    {
        SceneSystem.HotSpot = "SceneRender7D37";
        byte al;
        CursorScoreUpdate76F8();                 // 7D37: call 78F8(file) -> segment 76F8
        al = Ds.B(0x5410);              // 7D3A: mov al,[5410]
        if ((sbyte)al >= 0) return;      // 7D3D..7D3F: or al,al / jns 7F76(file) - signed gate
        if ((al & 0x10) != 0) goto Block7D9A; // 7D41..7D43: test al,0x10 / jne 7F9A(file)
        // ---- MainTest (file 7F45) ----
        Si = Ds.W(0x5405);               // 7D45: mov si,[5405]
        EsSeg = Ds.W(0x5FD9);             // 7D49: mov es,[5fd9]
        // ---- LoopHead (file 7F4D) ----
      LoopHead:
        if (EsPage.B(Si) == 0xFF) goto Block7D77; // 7D4D..7D51: cmp byte es:[si],0ff / je 7F77(file)
        // ---- DecBlock (file 7F53) ----
      DecBlock:
        Ds.W(0x540D, (ushort)(Ds.W(0x540D) - 1)); // 7D53: dec word [540d]
        Ds.W(0x5407, Si);                // 7D57: mov [5407],si
        ComputeBbox7E10();                // 7D5B: call 8010(file) -> segment 7E10
        Ds.W(0x5405, Si);                // 7D5E: mov [5405],si
        if (Ds.W(0x5E53) == 0x13F) return; // 7D62..7D68: cmp word [5e53],0x13f / je 7F76(file) - ret
        Si = 0x5E53;                     // 7D6A: mov si,0x5e53
        ScrollboxDriverA6E2();              // 7D6D: call A8E2(file) -> segment A6E2 - scrollbox driver
        RecordStridedCopy9849();           // 7D70: call 9A49(file) -> segment 9849 - record body
        ScrollboxTailA6D5();                // 7D73: jmp A8D5(file) -> segment A6D5 - scrollbox tail
        // ---- Block7D77 (file 7F77) ----
      Block7D77:
        if ((short)Ds.W(0x540D) < 0)     // 7D77..7D7C: cmp word [540d],0 / js 7F95(file) - WORD signed
        {
            Ds.B(0x5410, (byte)(Ds.B(0x5410) | 0x10)); // 7D95: or byte [5410],0x10
            goto Block7D9A;                // 7D95 falls into 7F9A(file)
        }
        Si = Ds.W(0x5409);                // 7D7E: mov si,[5409]
        EsSeg = Ds.W(0x5FD9);              // 7D82: mov es,[5fd9]
        GlyphPitch7D00();                  // 7D86: call 7F00(file) -> segment 7D00 - sets Bp (and Ax)
        Si = (ushort)(Si + EsPage.W((ushort)(Bp + Si))); // 7D89: add si,es:[bp+si]
        SkipZeros7D1D();                   // 7D8C: call 7F1D(file) -> segment 7D1D
        Ds.W(0x5405, Si);                 // 7D8F: mov [5405],si
        goto LoopHead;                     // 7D93: jmp 7F4D(file)
        // ---- Block7D9A (file 7F9A) ----
      Block7D9A:
        Si = Ds.W(0x5405);                // 7D9A: mov si,[5405]
        EsSeg = Ds.W(0x5FD9);              // 7D9E: mov es,[5fd9]
        if ((short)Ds.W(0x540D) > 0) goto DecBlock; // 7FA2..7FA7: cmp word [540d],0 / jg 7F53(file) - SIGNED
        al = Ds.B(0x540F);                // 7FA9: mov al,[540f]
        Bx = 0xF18;                       // 7FAC: mov bx,0xf18
        if (al != 0) goto Block7DB8;      // 7FAF..7FB1: or al,al / jne 7FB8(file)
        al = 5;                            // 7FB3: mov al,5
        Bx = 0xF38;                        // 7FB5: mov bx,0xf38
        // ---- Block7DB8 (file 7FB8) ----
      Block7DB8:
        al = (byte)(al - 1);              // 7FB8: dec al - 8-bit wrap
        Ax = (ushort)(al * 2);            // 7FBA..7FBC: xor ah,ah; shl ax,1 - AH takes bit 8 when al>=0x80
        Bp = (ushort)(Ax + Ds.W(0x53E4)); // 7FBE..7FC0: mov bp,ax; add bp,[53e4]
        Si = Ds.W(0x5409);                // 7FC4: mov si,[5409]
        EsSeg = Ds.W(0x5FD9);              // 7FC8: mov es,[5fd9]
        Si = (ushort)(Si + EsPage.W((ushort)(Bp + Si))); // 7FCC: add si,es:[bp+si]
        Ax = NextMasked(Bx);               // 7FCF: call B1DD(file) -> masked LCG output
        Cx = Ax;                           // 7FD2: mov cx,ax - the scan counter below mirrors CX
        if ((Ax & 0xFF00) != 0) return;  // 7FD4..7FD6: or ah,ah / jne 7F76(file) - data-dependent (RNG high nibble)
        if (Cx == 0) goto ScanEnd;         // 7FD8: jcxz 7FE5(file)
        // Scan: each zero byte consumed decrements CX (the target's `loop`);
        // non-zero bytes are skipped without decrementing. DS<-ES (7FDA..7FDC)
        // is invisible - the model's DS never moves, EsPage is the ES window.
        do
        {
            while (EsPage.B(Si) != 0) Si = (ushort)(Si + 1); // 7FDE..7FE1: lodsb / or al,al / jne - skip non-zero
            Si = (ushort)(Si + 1);         // 7FDE: lodsb consumed the zero - SI points past it
        } while (--Cx != 0);                // 7FE3: loop 7FDE(file) - CX churn, ushort wrap preserved
        // ---- ScanEnd (file 7FE5) ----
      ScanEnd:
        Ds.W(0x540D, 8);                   // 7FE9: mov word [540d],8 - DS<-SS (7FE5..7FE7) invisible
        goto DecBlock;                       // 7FEF: jmp 7F53(file)
    }

    // ------------------------------------------------------------------
    // 017E:7E10..7E4D - bbox entry (file 8010..804D).
    // ------------------------------------------------------------------

    /// <summary>017E:7E10..7E4D (file 8010..804D) - bbox entry: decode the
    /// run list (7E4E); when engine [504A]==0 copy the four seed words and
    /// stamp [33F1]=0x80; else seed the extents (7E91) and - because 7E91
    /// always leaves engine [5E53]=0x13F - return immediately (the shared tail
    /// with the 97AA box test and 7F32 render is reachable only from the zero
    /// branch). Faithful quirk, kept.</summary>
    private void ComputeBbox7E10()
    {
        SceneSystem.HotSpot = "ComputeBbox7E10";
        DecodeRunListToWindow7E4E();     // 7E10: call 804E(file) -> segment 7E4E
        ushort savedSi = Si;              // 7E13: push si
        if (Ds.W(0x504A) == 0)           // 7E14..7E19: cmp word [504a],0 / jne 802C(file)
        {
            Si = 0x33E9;                 // 7E1B: mov si,0x33e9
            Di = 0x5E53;                 // 7E1E: mov di,0x5e53
            for (int i = 0; i < 4; i++)  // 7E21..7E24: movsw x4 - engine->engine (ES=DS mirror from 7E4E)
            {
                ushort w = Ds.W((ushort)Si);
                Si = (ushort)(Si + 2);
                Ds.W((ushort)Di, w);
                Di = (ushort)(Di + 2);
            }
            Ds.W(0x33F1, 0x80);          // 7E25: mov word [si],0x80 - SI=0x33F1 after the four movsw
        }
        else
        {
            FindExtremeRowExtent7E91();  // 7E2C: call 8091(file) -> segment 7E91
            if (Ds.W(0x5E53) == 0x13F)  // 7E2F..7E35: cmp word [5e53],0x13f / je 804C(file)
            {
                Si = savedSi;              // 7E4C: pop si - ALWAYS taken: 7E91 seeds [5E53]=0x13F
                return;                    // 7E4D: ret
            }
        }
        // ---- Block7E37 (file 8037) - shared tail ----
        Si = 0x5E53;                     // 7E37: mov si,0x5e53
        if (Ds.W((ushort)(Si + 6)) < 0x98) // 7E3A..7E3F: cmp word [si+6],0x98 / jb - unsigned
        {
            Ds.W((ushort)(Si + 6), 0x98);   // 7E41: mov word [si+6],0x98
        }
        BoxTest97AA();                    // 7E46: call 99AA(file) -> segment 97AA - box test
        RenderSetRows7F32();             // 7E49: call 8132(file) -> segment 7F32 - row render
        Si = savedSi;                     // 7E4C: pop si
    }

    // ------------------------------------------------------------------
    // 017E:7E4E..7E90 - run-list decoder (file 804E..8090).
    // ------------------------------------------------------------------

    /// <summary>017E:7E4E..7E90 (file 804E..8090) - run-list decoder: walks
    /// the glyph-window descriptor stream at SI; each descriptor byte B: B==0
    /// ends; B==1 consumes a second byte and yields Ax=0x0100|B2; else Ax=B
    /// (zero-extended). The pitch table at engine [540B] indexes into the
    /// glyph window (DS was switched to it at entry); the inner loop copies row
    /// byte + word pairs from the glyph window into the engine 0x5114 record
    /// array; the total inner count lands in engine [5112]. CX is a plain
    /// counter here (no loop-wrap observable).</summary>
    private void DecodeRunListToWindow7E4E()
    {
        SceneSystem.HotSpot = "DecodeRunListToWindow7E4E";
        ushort cxCount = 0;              // 7E4E: xor cx,cx
        EsSeg = Heap.DsSegment;          // 7E50..7E52: mov ax,ds; mov es,ax - ES<-DS mirror
        // 7E54: mov ds,word ss:[5fd9] - DS<-glyph window; the model's Ds
        // window never moves, so glyph reads go through BlockPage below.
        Di = 0x5114;                    // 7E59: mov di,0x5114 - engine destination
        // ---- Outer (file 805C) ----
        while (true)
        {
            byte b = BlockPage.B(Si);   // 7E5C: lodsb - DS:SI (glyph)
            Si = (ushort)(Si + 1);
            if (b == 0) break;            // 7E5D..7E61: xor ah,ah; or al,al / je 8087(file) - end
            ushort ax;
            if (b == 1)                   // 7E63..7E65: cmp al,1 / jne 806A(file)
            {
                ax = 0x0100;               // 7E67: mov ah,al - AH=1
                ax = (ushort)(ax | BlockPage.B(Si)); // 7E69: lodsb - AL<-B2; AX=0x0100|B2
                Si = (ushort)(Si + 1);
            }
            else
            {
                ax = b;                    // 7E5D: xor ah,ah - AX=B zero-extended
            }
            ushort savedSi2 = Si;        // 7E6A: push si
            ushort pitch = (ushort)(ax - 2); // 7E6B: sub ax,2 - 16-bit
            pitch = (ushort)(pitch << 1);    // 7E6E: shl ax,1 - 16-bit
            Bp = pitch;                   // 7E70: mov bp,ax
            Si = Ds.W(0x540B);           // 7E72: mov si,word ss:[540b] - engine (SS override)
            Si = (ushort)(Si + BlockPage.W((ushort)(Bp + Si))); // 7E77: add si,ds:[bp+si] - DS=glyph
            // ---- Inner (file 807A) ----
            while (true)
            {
                byte b2 = BlockPage.B(Si); // 7E7A: lodsb - DS:SI (glyph)
                Si = (ushort)(Si + 1);
                if (b2 == 0) break;         // 7E7B..7E7D: or al,al / je 8084(file) - inner end
                Ds.B((ushort)Di, b2);      // 7E7F: stosb - ES:DI (engine)
                Di = (ushort)(Di + 1);
                ushort w = BlockPage.W(Si); // 7E80: movsw - DS:SI -> ES:DI (glyph->engine)
                Si = (ushort)(Si + 2);
                Ds.W((ushort)Di, w);
                Di = (ushort)(Di + 2);
                cxCount++;                 // 7E81: inc cx
            }
            Si = savedSi2;                // 7E84: pop si - back to the descriptor stream
            // 7E85: jmp 805C(file) - outer continues
        }
        // ---- End (file 8087) ----
        Ds.W(0x5112, cxCount);           // 7E87: mov word ss:[5112],cx - engine count
        // 7E8C..7E8E: mov ax,ss; mov ds,ax - DS<-SS (invisible in the model).
    }

    // ------------------------------------------------------------------
    // 017E:7E91..7EBA - extent seeds (file 8091..80BB).
    // ------------------------------------------------------------------

    /// <summary>017E:7E91..7EBA (file 8091..80BB) - extent seeds: the engine
    /// 5E53 extent block gets [5E53]=0x13F, [5E55]=0xC7, [5E57]=0, [5E59]=0;
    /// then the 7EBC word-array compare runs twice (engine 504A vs 5112 and
    /// back). The second run falls into 7EBC and its ret returns to 7E10.</summary>
    private void FindExtremeRowExtent7E91()
    {
        SceneSystem.HotSpot = "FindExtremeRowExtent7E91";
        Ds.W(0x5E53, 0x13F);          // 7E91: mov word [5e53],0x13f - engine
        Ds.W(0x5E55, 0xC7);           // 7E97: mov word [5e55],0xc7
        Ds.W(0x5E57, 0);              // 7E9D: mov word [5e57],0
        Ds.W(0x5E59, 0);              // 7EA3: mov word [5e59],0
        EsSeg = Heap.DsSegment;        // 7EA9..7EAB: mov ax,ds; mov es,ax - ES<-DS mirror
        Si = 0x504A;                  // 7EAD: mov si,0x504a
        Di = 0x5112;                  // 7EB0: mov di,0x5112
        CompareWordArrays7EBC();       // 7EB3: call 80BC(file) -> segment 7EBC
        Si = 0x5112;                  // 7EB6: mov si,0x5112
        Di = 0x504A;                  // 7EB9: mov di,0x504a
        CompareWordArrays7EBC();       // 7EBC: fall-through - its ret returns to 7E10
    }

    // ------------------------------------------------------------------
    // 017E:7EBC..7EE1 - word-array compare (file 80BC..80E1).
    // ------------------------------------------------------------------

    /// <summary>017E:7EBC..7EE1 (file 80BC..80E1) - word-array compare:
    /// lodsw seeds the outer count (engine [SI]); each outer iteration re-reads
    /// the target count word [DI] and scans it against the source record at SI
    /// with cmpsw+cmpsb. Mismatch rewinds SI -3 (the same source record is
    /// re-compared against the next target record); a match breaks the inner
    /// scan; inner exhaustion runs 7EE2 and advances SI +3. Net: SI advances
    /// exactly +3 per outer iteration on every path. The target's CX churn
    /// (push/pop around `loop`) is unobservable - modelled with ushort locals
    /// so the 16-bit wrap (n==0 -&gt; 65536 iterations) is preserved.</summary>
    private void CompareWordArrays7EBC()
    {
        SceneSystem.HotSpot = "CompareWordArrays7EBC";
        Ax = Ds.W(Si);                  // 7EBC: lodsw - DS:SI (engine)
        Si = (ushort)(Si + 2);
        ushort outer = Ax;              // 7EBD: mov cx,ax
        ushort di0 = Di;                // 7EC0: push di - the target group base (DI never persists across outer iterations)
        do
        {
            // 7EBF..7EC0 (push cx / push di) - the outer `loop` re-enters here
            ushort inner = Ds.W((ushort)di0); // 7EC1: mov cx,[di] - same word re-read each iteration
            ushort di = (ushort)(di0 + 2);   // 7EC3: add di,2
            bool matched = false;
            do
            {
                // 7EC6..7EC8: cmpsw + cmpsb - engine:SI vs engine:DI (ES=DS mirror)
                bool wordEq = Ds.W((ushort)Si) == Ds.W((ushort)di);
                Si = (ushort)(Si + 2);
                di = (ushort)(di + 2);
                bool byteEq = Ds.B((ushort)Si) == Ds.B((ushort)di);
                Si = (ushort)(Si + 1);
                di = (ushort)(di + 1);
                if (wordEq && byteEq)
                {
                    matched = true;
                    break;              // 7ECF..7ED0: test al,0x40 / jne 80DD(file) - match: next outer iteration
                }
                Si = (ushort)(Si - 3);  // 7ED2: sub si,3 - mismatch: rewind, re-scan vs next target record
            } while (--inner != 0);      // 7ED5: loop 80C6(file)
            if (!matched)
            {
                TrackExtents7EE2();     // 7ED7: call 80E2(file) -> segment 7EE2
                Si = (ushort)(Si + 3);  // 7EDA: add si,3
            }
        } while (--outer != 0);          // 7EDF: loop 80BF(file)
    }

    // ------------------------------------------------------------------
    // 017E:7EE2..7F31 - extent tracker (file 80E2..8131).
    // ------------------------------------------------------------------

    /// <summary>017E:7EE2..7F31 (file 80E2..8131) - extent tracker: reads the
    /// 3-byte record at engine SI (row, col, byte), maps it through the glyph
    /// window pitch table, and folds it into the min/max pair at the GLYPH
    /// window 5E53 block (never read back by 7E10/7D37 - the engine slots stay
    /// untouched; faithful quirk). The LDS switches DS to the glyph window; the
    /// closing DS&lt;-SS is invisible. SI is restored by the push/pop pair.</summary>
    private void TrackExtents7EE2()
    {
        SceneSystem.HotSpot = "TrackExtents7EE2";
        ushort savedSi = Si;             // 7EE2: push si
        // Engine reads (DS never moved yet):
        byte row = Ds.B(Si);            // 7EE6: lodsb - zero-extended into AX (7EE4: xor ah,ah)
        Si = (ushort)(Si + 1);
        Bp = row;                       // 7EE7: mov bp,ax
        Bp = (ushort)(Bp - 1);          // 7EE9: dec bp
        byte col = Ds.B(Si);            // 7EEA: lodsb
        Si = (ushort)(Si + 1);
        Dx = col;                        // 7EEB: mov dx,ax
        Dx = (ushort)(Dx + Ds.W(0x33E9)); // 7EED: add dx,[33e9] - engine
        byte val = Ds.B(Si);            // 7EF1: lodsb
        Si = (ushort)(Si + 1);
        Bx = val;                        // 7EF2: mov bx,ax
        Bx = (ushort)(Bx + Ds.W(0x33EB)); // 7EF4: add bx,[33eb] - engine
        Si = Ds.W(0x5FD7);              // 7EF8: lds si,[5fd7] - DS<-glyph window
        Bp = (ushort)(Bp << 1);          // 7EFC: shl bp,1
        Si = (ushort)(Si + BlockPage.W((ushort)(Bp + Si))); // 7EFE: add si,ds:[bp+si] - DS=glyph
        Bp = 0x5E53;                    // 7F01: mov bp,0x5e53
        // MIN pair (glyph window slots - unsigned): write only when the slot is
        // >= the incoming value (the jb/jae skips keep the smaller/larger).
        if (BlockPage.W(Bp) >= Dx) BlockPage.W(Bp, Dx); // 7F04..7F09: cmp [bp],dx / jb / mov [bp],dx
        if (BlockPage.W((ushort)(Bp + 2)) >= Bx) BlockPage.W((ushort)(Bp + 2), Bx); // 7F0C..7F11: cmp [bp+2],bx / jb / mov
        // lodsw x2 (DS=glyph): first masked 0x1FF -> Dx, second masked 0xFF -> Bx.
        Ax = BlockPage.W(Si); Si = (ushort)(Si + 2); Ax = (ushort)(Ax & 0x1FF); Dx = (ushort)(Dx + Ax); // 7F14..7F18: lodsw / and ax,0x1ff / add dx,ax
        Ax = BlockPage.W(Si); Si = (ushort)(Si + 2); Ax = (ushort)(Ax & 0xFF); Bx = (ushort)(Bx + Ax); // 7F1A..7F1D: lodsw / xor ah,ah / add bx,ax
        // MAX pair: write only when the slot is < the incoming value.
        if (BlockPage.W((ushort)(Bp + 4)) < Dx) BlockPage.W((ushort)(Bp + 4), Dx); // 7F1F..7F24: cmp [bp+4],dx / jae / mov
        if (BlockPage.W((ushort)(Bp + 6)) < Bx) BlockPage.W((ushort)(Bp + 6), Bx); // 7F27..7F2C: cmp [bp+6],bx / jae / mov
        // 7F2F: pop ds - DS<-SS (invisible in the model).
        Si = savedSi;                    // 7EE2/8130: push si / pop si - SI restored
    }

    // ------------------------------------------------------------------
    // 017E:7F32..7F89 - row renderer (file 8132..8189).
    // ------------------------------------------------------------------

    /// <summary>017E:7F32..7F89 (file 8132..8189) - row renderer: copies the
    /// engine 504A&lt;-5112 record block forward (rep movsb, len = n*3+2), then
    /// per record: far-blits through the registered SS:[441C] handler (the RLE
    /// blitter) with Si/Di/Bx/Cx/Dx staged from the record + glyph pitch
    /// table.</summary>
    private void RenderSetRows7F32()
    {
        SceneSystem.HotSpot = "RenderSetRows7F32";
        EsSeg = Heap.DsSegment;        // 7F32..7F34: mov ax,ds; mov es,ax - ES<-DS mirror
        Di = 0x504A;                   // 7F36: mov di,0x504a - engine destination
        Si = 0x5112;                   // 7F39: mov si,0x5112 - engine source
        ushort n = Ds.W(Si);           // 7F3C: mov cx,[si] - engine[5112] = record count
        // 7F3E: push si; 7F3F..7F45: len = n*3+2 (16-bit: shl cx,1 / add cx,ax / add cx,2)
        ushort len = (ushort)(n * 3 + 2);
        // 7F48: rep movsb - ES:DI <- DS:SI forward, len bytes (engine->engine;
        // dest < src so the forward copy never reads an overwritten source byte).
        for (int i = 0; i < len; i++)
        {
            Ds.B((ushort)((Di + i) & 0xFFFF), Ds.B((ushort)((Si + i) & 0xFFFF)));
        }
        Si = 0x5112;                   // 7F4A: pop si
        Ax = Ds.W(Si);                 // 7F4B: lodsw - AX <- engine[5112]; SI -> 0x5114
        Si = (ushort)(Si + 2);
        ushort count = Ax;             // 7F4C: mov cx,ax - per-record loop count (ushort: n==0 -> 65536)
        do
        {
            // 7F4E..7F52: row byte -> Bp (zero-extended)
            byte row = Ds.B(Si);       // 7F4F: lodsb
            Si = (ushort)(Si + 1);
            Bp = row;                   // 7F52: mov bp,ax - row, zero-extended
            byte col = Ds.B(Si);       // 7F54: lodsb
            Si = (ushort)(Si + 1);
            Dx = col;                   // 7F55: mov dx,ax - col
            Dx = (ushort)(Dx + Ds.W(0x33E9)); // 7F5A: add dx,[33e9]
            byte val = Ds.B(Si);       // 7F57: lodsb
            Si = (ushort)(Si + 1);
            Bx = val;                   // 7F58: mov bx,ax
            Bx = (ushort)(Bx + Ds.W(0x33EB)); // 7F5E: add bx,[33eb]
            ushort savedSi2 = Si;       // 7F62: push si
            Bp = (ushort)(Bp - 1);     // 7F63: dec bp
            EsSeg = Ds.W(0x5FF0);      // 7F64: mov es,[5ff0] - REAL ES load (blitter's ES window)
            Si = Ds.W(0x5FD7);         // 7F68: lds si,[5fd7] - DS<-glyph window
            Bp = (ushort)(Bp << 1);    // 7F6C: shl bp,1
            Si = (ushort)(Si + BlockPage.W((ushort)(Bp + Si))); // 7F6E: add si,ds:[bp+si]
            Ax = BlockPage.W(Si);      // 7F71: lodsw - DS:SI (glyph)
            Si = (ushort)(Si + 2);
            Di = Ax;                    // 7F72: mov di,ax
            Ax = BlockPage.W(Si);      // 7F74: lodsw
            Si = (ushort)(Si + 2);
            Cx = (ushort)(Ax & 0xFF); // 7F75..7F77: xor ah,ah; mov cx,ax - Cx FIELD: OnRle11DE reads it
            Bp = 0x5E53;               // 7F79: mov bp,0x5e53
            FarCall(0x441C);            // 7F7C: call far ss:[441c] -> OnRle11DE (registered blitter)
            // 7F81..7F83: mov ax,ss; mov ds,ax - DS<-SS (invisible in the model)
            Si = savedSi2;              // 7F85: pop si
        } while (--count != 0);          // 7F87: loop 814E(file)
    }
}