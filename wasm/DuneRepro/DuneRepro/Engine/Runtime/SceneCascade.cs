using System;
using SInt16 = System.Int16;

namespace DuneRepro.Engine.Runtime;

/// <summary>
/// Scene-cascade family (017E:2C97..487C): the scene-change dispatcher
/// (2CFB), the scene pump (3F8B), the handler registration (400E/4075/409E),
/// the 411E..41E5 command ring, the 4220..42A8 flag/thunk cluster, the
/// placement-pattern generator (4563/45A9/461E/463D/46B0/46DB), the word
/// packer (4706), the placement sweep (4733) and its row scaler (479D).
/// Literal 16-bit transcription of the ndisasm dump; every instruction
/// carries its 017E:offset where known. Unported callees are marked with
/// Seam(name, addr) exactly as in the other tranche files.
/// </summary>
public sealed partial class SceneSystem
{
    // ------------------------------------------------------------------
    // Engine-clock hooks (3F8B spin loop). The target busy-spins reading the
    // PIT-driven clock word at 54BF; the model yields through these hooks
    // instead of burning a host thread.
    // ------------------------------------------------------------------

    /// <summary>Reads the engine clock the demo polls at 017E:54BF (3F8B).</summary>
    public Func<ushort>? EngineClockReader { get; set; }

    /// <summary>Yield hook invoked while the 3F8B spin loop waits for the clock.</summary>
    public Action<ushort>? EngineClockWaitHook { get; set; }

    // ------------------------------------------------------------------
    // 017E:2C97 — pure DX/BX setter (no memory writes).
    // ------------------------------------------------------------------

    /// <summary>017E:2C97..2CAA — Dx=0x95/Bx=0x39, or 0xB5/0x49 when B[0003]&gt;=0x20.</summary>
    private void Block2C97()
    {
        SceneSystem.HotSpot = "Block2C97";
        Dx = 0x95;                    // 2C97: mov dx,0x95
        Bx = 0x39;                    // 2C9A: mov bx,0x39
        if (Ds.B(0x0003) >= 0x20)    // 2C9D: cmp byte [0x3],0x20 / jc skip (unsigned)
        {
            Dx = 0xB5;                // 2CA4: mov dx,0xb5
            Bx = 0x49;                // 2CA7: mov bx,0x49
        }
    }

    // ------------------------------------------------------------------
    // 017E:2CFB — scene-change dispatcher (script cases 0x0B07 / 0x0B0F).
    // ------------------------------------------------------------------

    /// <summary>017E:2CFB..2D50 — dispatch a pending scene change.</summary>
    private void SceneChangeDispatch2CFB()
    {
        SceneSystem.HotSpot = "SceneChangeDispatch2CFB";
        if (((sbyte)Ds.B(0x53E6)) < 0) return;   // 2CFB: cmp byte [53e6],0 / js — flag high bit set
        Ax = Ds.W(0x53E2);                        // 2D02: mov ax,[53e2]
        if (AlByte == 0x0F)                        // 2D05: cmp al,0xf / jnz
        {
            AlByte = (byte)(AlByte + Ds.B(0x53B2)); // 2D09: add al,[53b2] — 8-bit add, only AL changes
        }
        Di = (ushort)(Ax * 4);                       // 2D0D..2D11: shl di,1 ×2
        Dx = Ds.W((Di + 0x5421) & 0xFFFF);     // 2D13: mov dx,[di+5421] — EA wraps mod 64K
        if ((SInt16)Dx < 0) return;                 // 2D17: or dx,dx / js
        ushort savedW5423 = Ds.W((Di + 0x5423) & 0xFFFF); // 2D1B: push word [di+5423]
        ushort savedDx = Dx;                            // 2D1F: push dx
        Ds.B(0x53E6, (byte)(Ds.B(0x53E6) | 0x80)); // 2D20: or byte [53e6],0x80
        ProcessSceneChange29F9();                        // 2D25: call 29f9
        Dx = savedDx;                                     // 2D28: pop dx
        Bx = savedW5423;                                   // 2D29: pop bx
        if ((ushort)Dx > 0xF0) Dx = 0xF0;      // 2D2A: cmp dx,0xf0 / jc — clamp
        if ((ushort)Bx > 0x71) Bx = 0x71;      // 2D33: cmp bx,0x71 / jc — clamp
        EsSeg = Ds.W(0x5FF4);                    // 2D3B: mov es,[5ff4] — BEFORE the DS switch
        ushort savedDs = Heap.DsSegment;
        Heap.DsSegment = Ds.W(0x5FF0);            // 2D40: mov ds,[5ff0] (push ds @2D3F)
        Bp = 6;                                       // 2D44: mov bp,6
        FarCall(0x4498);                               // 2D47: call far [ss:4498]
        Heap.DsSegment = savedDs;                  // 2D4C: pop ds
        BoxTest97A2();                                   // 2D4D: jmp 97a2 (tail)
    }

    // ------------------------------------------------------------------
    // 017E:323A — pattern-table search (called from 45BF).
    // ------------------------------------------------------------------

    /// <summary>017E:323A..324D — stride-walk the 0x1D-entry table looking for Di.</summary>
    private void SearchEntry323A()
    {
        SceneSystem.HotSpot = "SearchEntry323A";
        Si = 0xB8;                        // 323A-ish: table base
        while (true)
        {
            Si = (ushort)(Si + 0x1D);
            if (Ds.W(Si) == 0xFFFF) { Si = 0; return; }   // end sentinel
            if (Di == Ds.W((Si + 6) & 0xFFFF)) return;    // match
        }
        // Both exits leave ZF=1 on the target, so the caller's
        // `jnz 0x45EC` (45C2) is dead code — see PlacementSetup45A9.
    }

    // ------------------------------------------------------------------
    // 017E:3F8B — scene pump: one demo-loop iteration per clock tick.
    // ------------------------------------------------------------------

    /// <summary>017E:3F8B..400D — pump scenes until the 537B counter reaches 0x20.</summary>
    private void ScenePumpDispatch3F8B()
    {
        SceneSystem.HotSpot = "ScenePumpDispatch3F8B";
        Seam("5092", 0x5092);                  // 3F8B: call 5092 — unported
        Ds.B(0x537B, 0);                   // 3F8E: mov byte [537b],0
        Cx = (ushort)((Cx & 0xFF00) | 1);  // 3F93: mov cl,1 — ONCE, before the loop
        while (true)
        {
            // 3F95: push word [54bf] — the target stacks the clock word;
            // 3F99: push cx — the model captures both as locals.
            ushort clockAtHead = EngineClockReader!();
            ushort cxCSaved = Cx;
            BoxTest97A2();                              // 3F9A: call 97a2
            FetchSetElement(0x2A);                 // 3F9D..3FA0: mov ax,0x2a / call 94a7
            SceneDsJuggle();                                 // 3FA3: call 93e7 — W[5FF0]←W[5FEC]
            Block2C97();                                       // 3FA6: call 2c97
            AlByte = (byte)(Ds.B(0x537B) - 0x0E);     // 3FA9..3FAC: mov al,[537b] / sub al,0xe
            if (Ds.B(0x537B) > 0x0E)                  // 3FAE: jna 3fc9 — taken when <=0x0E
            {
                // 3FB0: pop cx / 3FB1: push cx — balanced no-op
                // 3FB2: or cl,cl (CL=1 ⇒ SF=0); 3FB4: mov cx,5; 3FB7: jns — always taken,
                // so 3FB9 `neg cx` is dead code. Cx=5 in the inner loop.
                AhByte = AlByte;                       // 3FBB: mov ah,al
                do
                {
                    Dx = (ushort)(Dx - Cx);         // 3FBD: sub dx,cx
                    AhByte = (byte)(AhByte - 1);   // 3FBF: dec ah
                } while (AhByte != 0);                     // 3FC1: jnz 3fbd
                Ax = (ushort)(AlByte * AlByte);     // 3FC3: mul al — Ax=AL*AL (16-bit product)
                Ax = (ushort)((SInt16)Ax >> 1);     // 3FC5: sar ax,1 — signed
                Bx = (ushort)(Bx - Ax);              // 3FC7: sub bx,ax — FAITHFULLY DEAD:
                // Block2C97 (3FCC) overwrites Bx, then `pop bx` (3FF5)
                // overwrites it with the clock word before any read.
            }
            Block2CAB();                                       // 3FC9: call 2cab
            Block2C97();                                       // 3FCC: call 2c97
            Cx = Ds.B(0x52F4);                   // 3FCF..3FD3: mov cl,[52f4] / xor ch,ch — zero-extended
            if (Cx != 0)                             // 3FD5: jcxz 3fe7
            {
                ushort savedFlag = Ds.B(0x537B); // 3FD7..3FDA: mov al,[537b] / push ax
                Ds.B(0x537B, 0);                   // 3FDB: mov byte [537b],0
                Seam("2C75", 0x2C75);               // 3FE0: call 2c75 — unported
                Ds.B(0x537B, (byte)savedFlag);  // 3FE3..3FE4: pop ax / mov [537b],al
            }
            DriverCall9836();                               // 3FE7: call 9836
            if (Ds.B(0x51E1) != 0) Seam("2B41", 0x2B41); // 3FEA..3FF1: cmp byte [51e1],0 / jz / call 2b41
            Cx = cxCSaved;                                   // 3FF4: pop cx
            Bx = clockAtHead;                                  // 3FF5: pop bx
            Ds.B(0x537B, (byte)(Ds.B(0x537B) + 1)); // 3FF6: add [537b],cl — CL=1 always
            if ((ushort)Ds.B(0x537B) >= 0x20) return; // 3FFA..3FFF: cmp byte [537b],0x20 / jnc — done
            // 4001..4009: spin — `mov ax,[54bf]; sub ax,bx; cmp ax,0x14; jc`.
            // DEVIATION: the target busy-spins; the model yields via the hook.
            while ((ushort)(EngineClockReader!() - Bx) < 0x14)
            {
                EngineClockWaitHook?.Invoke(EngineClockReader!());
            }
            // 400B: jmp 3f95 — loop
        }
    }

    // ------------------------------------------------------------------
    // 017E:400E — register the scene-handler word list (script case 0x08BB).
    // ------------------------------------------------------------------

    /// <summary>017E:400E..4057 — install the 54A9 walk cursor and copy the handler blob.</summary>
    private void RegisterSceneHandlers400E()
    {
        SceneSystem.HotSpot = "RegisterSceneHandlers400E";
        Ds.B(0x54A7, 0);                            // 400E: mov byte [54a7],0
        Block2AA3();                                            // 4013: call 2aa3
        FetchSetElement(0x37);                           // 4016..4019: mov ax,0x37 / call 94a7
        byte old = Ds.B(0x54A8);                    // 401C..401E: mov al,1 / xchg al,[54a8]
        Ds.B(0x54A8, 1);                             //      (xchg: memory←1, AL←old)
        AlByte = old;
        if (old == 0)                                   // 4022..4024: or al,al / jnz 4030
        {
            EsSeg = Ds.W(0x53F0);                    // 4026: les di,[53ee] — ES←W[53F0], DI←W[53EE]
            Di = Ds.W(0x53EE);
            Si = 0x40;                                       // 402A: mov si,0x40 — FAITHFULLY OVERWRITTEN below
            Heap.LoadResourceEntry(Si);               // 402D: call ba15 — ported (HeapManager.cs)
        }
        Ax = 0x2D;                                          // 4030: mov ax,0x2d
        RingSlot9559();                                       // 4033: call 9559 — clobbers EsSeg←W[5FD9] AND Si
        // (the 402A `mov si,0x40` and the les-loaded EsSeg are overwritten by
        //  RingSlot9559 exactly as in the target — transcribed literally.)
        Si = (ushort)(Si + 2);                      // 4036: add si,2
        Ax = EsPage.W(Si);                                // 4039: es lodsw — Ax=ES:[SI], SI+=2
        Si = (ushort)(Si + 2);                                //      (lodsw auto-increment)
        Cx = Ax;                                              // 403B: mov cx,ax — copy count
        Di = 0x66F6;                                      // 403D: mov di,0x66f6
        Ds.W(0x54A9, Di);                             // 4040: mov [54a9],di
        // 4044..4048: push ds; push ds; push es; pop ds; pop es — the DS/ES
        // juggle makes DS=EsSeg (source) and ES=scene (dest) for the rep movsb.
        // Model: no-op juggle; the copy side effects are written out explicitly.
        ushort count = Cx;
        for (int i = 0; i < count; i++)
        {
            Ds.B((ushort)(0x66F6 + i), EsPage.B((ushort)(Si + i))); // 4049: rep movsb
        }
        Cx = 0;                                                 // 4049: rep movsb leaves CX=0
        Si = (ushort)(Si + count);                      //      SI+=count
        Di = (ushort)(Di + count);                      //      DI+=count
        Ax = 0x2C;                                          // 404C: mov ax,0x2c
        Dx = 0;                                                 // 404F: xor dx,dx
        Bx = 0x4A;                                          // 4051: mov bx,0x4a
        DispatchWordListPair();                             // 4054: call 9594
        DriverCall9776();                                     // 4057: jmp 9776 (tail)
    }

    // ------------------------------------------------------------------
    // 017E:4075 / 409E — handler-word-list walker (port-unwired; reached
    // only from the unported 97AA/9849 side).
    // ------------------------------------------------------------------

    /// <summary>017E:4075..409B — advance the 54A9 cursor and dispatch the word list.</summary>
    private void Func4075()
    {
        SceneSystem.HotSpot = "Func4075";
        Si = Ds.W(0x54A9);                            // 4075: mov si,[54a9]
        Ds.W(0x54A9, (ushort)(Ds.W(0x54A9) + 8)); // 4079: add word [54a9],8
        ushort savedSi = Si;                        // 407E: push si
        BoxTest97AA();                          // 407F: call 97aa — unported
        Func409E();                                              // 4082: call 409e — UNCONDITIONAL first
        byte al = Ds.B(0x54A7);                      // 4085: mov al,[54a7]
        if ((ushort)al < 0x16)                        // 4088: cmp al,0x16 / jc — total 1 call
        {
        }
        else if (al < 0x18 || al >= 0x25)        // 408C..4092: 0x16..0x17 or >=0x25 — total 2
        {
            Func409E();                                     // 4097: call 409e
        }
        else
        {
            Func409E();                                     // 4094: call 409e — total 3 (0x18..0x24)
            Func409E();                                     // 4097: call 409e
        }
        Si = savedSi;                                    // 409A: pop si
        RecordStridedCopy9849();                        // 409B: jmp 9849 (tail)
    }

    /// <summary>017E:409E.. — fetch one word-list triple from the 54A9 cursor.</summary>
    private void Func409E()
    {
        SceneSystem.HotSpot = "Func409E";
        ushort saved5FD7 = Ds.W(0x5FD7);      // 409E: push word [5fd7]
        ushort saved5FD9 = Ds.W(0x5FD9);      // 40A2: push word [5fd9]
        Si = Ds.W(0x54A9);                            // 40A6: mov si,[54a9]
        Ax = Ds.W(Si);                                       // 40AA: lodsw — Ax=W[54A9], SI+=2
        Si = (ushort)(Si + 2);                                //      (lodsw auto-increment)
        if ((ushort)Ax >= 0x2C)                        // 40AB..40AE: cmp ax,0x2c / jc 40c3
        {
            Ds.W(0x5FD7, (ushort)(Ds.W(0x53EE) + 2));
            Ds.W(0x5FD9, Ds.W(0x53F0));
            AlByte = (byte)(AlByte - 0x2D);          // sub AL,0x2D — ONLY on this path
        }
        Bx = Ax;                                              // xchg ax,bx region
        Ax = Ds.W(Si);                                       // lodsw
        Si = (ushort)(Si + 2);
        Dx = Ax;                                              // (Ax,Dx pair)
        Ax = Ds.W(Si);                                       // lodsw
        Si = (ushort)(Si + 2);
        (Ax, Bx) = (Bx, Ax);                     // xchg ax,bx
        Ds.W(0x54A9, Si);                             // W[54A9]=Si
        DispatchWordListPair();                             // call 9594
        Ds.W(0x5FD9, saved5FD9);            // pop restores
        Ds.W(0x5FD7, saved5FD7);
    }

    // ------------------------------------------------------------------
    // 017E:411E..41E5 — command ring (411E init, 4136 entry, 4168..4183
    // thunks, 419A push, 41B4 pop, 41E5 drain).
    // ------------------------------------------------------------------

    /// <summary>017E:411E..4135 — ring init; falls into Entry4136.</summary>
    private void RingInit411E()
    {
        SceneSystem.HotSpot = "RingInit411E";
        Ds.W(0x52F1, 0);                            // 411E-ish: W[52F1]=0
        Seam("503F", 0x503F);                          // call 503f — unported
        Si = 0x145A;                                     // mov si,0x145a
        Di = 0x51EA;                                     // mov di,0x51ea
        Seam("508B", 0x508B);                          // call 508b — unported
        Ds.W(0x51F4, 0x4136);                  // 4130-ish: W[51F4]=entry offset
        Entry4136();                                   // falls through into 4136
    }

    /// <summary>017E:4136.. — the ring entry body (also reached via 416D/4183).</summary>
    private void Entry4136()
    {
        SceneSystem.HotSpot = "Entry4136";
        SceneDsJuggle();                                          // call 93e7
        Seam("505B", 0x505B);                          // call 505b — unported
        Seam("5085", 0x5085);                          // call 5085 — unported
        Ds.B(0x51F2, 1);                             // mov byte [51f2],1
        Seam("8AA6", 0x8AA6);                          // call 8aa6 — unported
        FetchSetElement(0);                                     // call 94a7 (Ax=0 implicit)
        Seam("5247", 0x5247);                          // call 5247 — unported
        Si = Ds.W(0x11CE);                            // mov si,[11ce]
        if (Si != 0)
        {
            Seam("5625", 0x5625);                          // call 5625 — unported
            Carry = false; // DEVIATION: unported 5625 may leave Carry set
            Bx = (ushort)(Bx - 1);                   // dec bx
            Dx = (ushort)(Dx - 1);                   // dec dx
            Ax = 0x2E;                                          // mov ax,0x2e
            DispatchWordListPair();                             // call 9594
        }
        Ds.B(0x51F2, 0);                             // mov byte [51f2],0
    }

    /// <summary>017E:4168 — ring thunk: init + 4177 body.</summary>
    private void RingThunk4168()
    {
        SceneSystem.HotSpot = "RingThunk4168";
        RingInit411E();
        RingThunk4177();
    }

    /// <summary>017E:416D — ring thunk: flag-gated entry dispatch.</summary>
    private void RingThunk416D()
    {
        SceneSystem.HotSpot = "RingThunk416D";
        if (((sbyte)Ds.B(0x51F2)) < 0) RingThunk4183();
        else Entry4136();
    }

    /// <summary>017E:4177 — ring thunk: 146A seam + strided copy + drain.</summary>
    private void RingThunk4177()
    {
        SceneSystem.HotSpot = "RingThunk4177";
        Si = 0x146A;                                     // mov si,0x146a
        ScrollboxDriverA6E2();                          // call a6e2 — scrollbox driver
        RecordStridedCopy9849();                        // call 9849
        RingDrain41E5();
    }

    /// <summary>017E:4183 — ring thunk: 51F4 indirect entry.</summary>
    private void RingThunk4183()
    {
        SceneSystem.HotSpot = "RingThunk4183";
        if (Ds.W(0x51F4) == 0x4136) Entry4136();
        else Seam("51F4", Ds.W(0x51F4));       // indirect through the 51F4 offset word
    }

    /// <summary>017E:4187 — clear the 5313..5376 ring window to the 0x0800 sentinel.</summary>
    private void Thunk4187()
    {
        SceneSystem.HotSpot = "Thunk4187";
        Ds.B(0x530F, 0);                            // mov byte [530f],0
        Di = 0x5313;
        for (int k = 0; k <= 0x31; k++)          // 0x32 words
        {
            Ds.W(Di, 0x0800);
            Di = (ushort)(Di + 2);
        }
    }

    /// <summary>017E:419A — push a (Dx,Bx) pair onto the 5313 ring.</summary>
    private void RingPush419A()
    {
        SceneSystem.HotSpot = "RingPush419A";
        Di = Ds.W(0x1472);                            // mov di,[1472] — write cursor
        Ds.W(Di, Dx);
        Di = (ushort)(Di + 2);
        Ds.W(Di, Bx);
        Di = (ushort)(Di + 2);
        if ((ushort)Di >= 0x5377) Di = 0x5313; // wrap at the end sentinel
        Ds.W(0x1472, Di);                            // mov [1472],di
    }

    /// <summary>017E:41B4 — pop a (Dx,Bx) pair; does NOT write back W[1472].</summary>
    private void RingPop41B4()
    {
        SceneSystem.HotSpot = "RingPop41B4";
        Si = Ds.W(0x1472);                            // mov si,[1472] — read cursor
        if (Si == 0x5313) Si = 0x5377;      // empty-head special case
        Si = (ushort)(Si - 4);
        Dx = Ds.W(Si);
        Si = (ushort)(Si + 2);
        Bx = Ds.W(Si);
        Si = (ushort)(Si + 2);
        AhByte = (byte)(AhByte - 1);           // dec ah — the ring counter lives in AH
        if (((sbyte)AhByte) >= 0) return;      // counter still non-negative — done
        Seam("5632", 0x5632);                          // call 5632 — unported
        Carry = false; // DEVIATION: unported 5632 may leave Carry set
        Bx = (ushort)(Bx - 1);
        Dx = (ushort)(Dx - 1);
        FetchSetElement(0);
        Ax = 0x2F;                                          // mov ax,0x2f
        Ds.W(0x5FF0, Ds.W(0x5FEE));           // 93F0 inline: W[5FF0]←W[5FEE]
        DispatchWordListPair();                             // call 9594
        SceneDsJuggle();                                      // call 93e7
    }

    /// <summary>017E:41E5.. — drain the ring until the cursor wraps back to the head.</summary>
    private void RingDrain41E5()
    {
        SceneSystem.HotSpot = "RingDrain41E5";
        FetchSetElement(0);
        ushort savedFlag = Ds.W(0x5FF0);
        Ds.W(0x5FF0, Ds.W(0x5FEE));            // 93F0 inline: W[5FF0]←W[5FEE]
        Si = Ds.W(0x1472);
        while (true)
        {
            Dx = Ds.W(Si);
            Si = (ushort)(Si + 2);
            Bx = Ds.W(Si);
            Si = (ushort)(Si + 2);
            AhByte = (byte)(AhByte - 1);        // dec ah
            if (((sbyte)AhByte) < 0)
            {
                ushort savedSi = Si;
                Seam("5632", 0x5632);                  // call 5632 — unported
                Carry = false; // DEVIATION: unported 5632 may leave Carry set
                Bx = (ushort)(Bx - 1);
                Dx = (ushort)(Dx - 1);
                Ax = 0x2F;
                DispatchWordListPair();
                Si = savedSi;
            }
            if ((ushort)Si >= 0x5377) Si = 0x5313; // wrap
            if (Si == Ds.W(0x1472)) break;             // head read fresh each iteration
        }
        Ds.W(0x5FF0, savedFlag);
    }

    // ------------------------------------------------------------------
    // 017E:4220..42A8 — flag/thunk cluster around the 11D1..11D3 flags.
    // ------------------------------------------------------------------

    /// <summary>017E:4220 — set B[530E]=0xFF (port-unwired).</summary>
    private void Thunk4220()
    {
        SceneSystem.HotSpot = "Thunk4220";
        Ds.B(0x530E, 0xFF);
    }

    /// <summary>017E:4226 — clear B[11D3] (port-unwired).</summary>
    private void Thunk4226()
    {
        SceneSystem.HotSpot = "Thunk4226";
        Ds.B(0x11D3, 0);
    }

    /// <summary>017E:422C — set B[11D3]=1 then seam 21D0 (port-unwired).</summary>
    private void Thunk422C()
    {
        SceneSystem.HotSpot = "Thunk422C";
        SetFlag11D3_4232();
        Seam("21D0", 0x21D0);
    }

    /// <summary>017E:4232 — B[11D3]=1 (wired from DriverSeams 7B9E site).</summary>
    private void SetFlag11D3_4232()
    {
        SceneSystem.HotSpot = "SetFlag11D3_4232";
        Ds.B(0x11D3, 1);
    }

    /// <summary>017E:4238 — mirror then flag-tail (port-unwired).</summary>
    private void Thunk4238()
    {
        SceneSystem.HotSpot = "Thunk4238";
        Mirror46DB();
        AhByte = 0xFC;
        Tail4244();
    }

    /// <summary>017E:423F — squeeze then flag-tail (port-unwired).</summary>
    private void Thunk423F()
    {
        SceneSystem.HotSpot = "Thunk423F";
        Squeeze46B0();
        AhByte = 4;
        Tail4244();
    }

    /// <summary>017E:4244 — shift AL right; on carry raise 11D1 and seam 4A79.</summary>
    private void Tail4244()
    {
        SceneSystem.HotSpot = "Tail4244";
        Carry = (AlByte & 1) != 0;
        AlByte = (byte)(AlByte >> 1);        // shr al,1
        if (!Carry) return;                        // jnc — done when the shifted-out bit was 0
        Ds.B(0x11D1, 1);
        AlByte = AhByte;                                // mov al,ah
        Seam("4A79", 0x4A79);
    }

    /// <summary>017E:4253 — full blit cascade (port-unwired).</summary>
    private void Blit4253()
    {
        SceneSystem.HotSpot = "Blit4253";
        Ds.B(0x1FC1, 0x1E);
        FetchSetElement(0x24);
        Ds.W(0xC416, 0);
        ushort old = Ds.W(0x3AD3);
        Ds.W(0x3AD3, (ushort)((old >> 1) | (old << 15))); // ror word [3ad3],1
        Carry = (old & 1) != 0;
        if (Carry) Ds.W(0xC416, 1);
        if (Ds.W(0xC416) != 0)
        {
            Ax = Ds.W(0x1FB7);
            PatternStep463D();
        }
        Blit4530();
        PlacementSweep4733();
        FetchSetElement(0x39);
        Seam("449E", 0x449E);
        Blit4540();
    }

    /// <summary>017E:4290 — 11D2-gated blit dispatch (port-unwired).</summary>
    private void Thunk4290()
    {
        SceneSystem.HotSpot = "Thunk4290";
        AlByte = Ds.B(0x11D2);
        AlByte = (byte)(AlByte & 3);
        AlByte = (byte)(AlByte - 1);
        if (AlByte != 0)
        {
            Blit4253();
            return;
        }
        Ds.W(0xC416, 1);
        FetchSetElement(0x24);
        Body4521();
    }

    /// <summary>017E:42A8 — bump the 5311 counter; periodically reseed (port-unwired).</summary>
    private void Thunk42A8()
    {
        SceneSystem.HotSpot = "Thunk42A8";
        Ds.W(0x5311, (ushort)(Ds.W(0x5311) + 1));
        if ((Ds.W(0x5311) & 0xF) == 0)
        {
            Cx = 1;
            Seam("1254", 0x1254);
        }
        Seed321E();
        Accum4B66();
        Seam("3263", 0x3263);
        Ds.W(0x0002, Dx);
        Ds.W(0x0004, Bx);
    }

    // ------------------------------------------------------------------
    // 017E:42CC — the four-way coordinate clamp (port-unwired).
    // ------------------------------------------------------------------

    /// <summary>017E:42CC..4325 — signed-clamp Dx/Ax/Bx against the Si-relative bounds table.</summary>
    private void Clamp42CC()
    {
        SceneSystem.HotSpot = "Clamp42CC";
        // (a) Dx += W[54A3], clamp to [W[Si], W[Si+4]] signed
        Ax = (ushort)(Dx + Ds.W(0x54A3));
        if ((SInt16)Dx < (SInt16)Ds.W(Si)) Dx = Ds.W(Si);
        if ((SInt16)Dx > (SInt16)Ds.W((Si + 4) & 0xFFFF)) Dx = Ds.W((Si + 4) & 0xFFFF);
        Ds.W(0x5489, Dx);
        // (b) clamp Ax to the same [W[Si], W[Si+4]] bounds
        if ((SInt16)Ax < (SInt16)Ds.W(Si)) Ax = Ds.W(Si);
        if ((SInt16)Ax > (SInt16)Ds.W((Si + 4) & 0xFFFF)) Ax = Ds.W((Si + 4) & 0xFFFF);
        Ds.W(0x548D, Ax);
        // (c) Ax += W[54A5], clamp Bx to [W[Si+2], W[Si+6]] signed
        Ax = (ushort)(Bx + Ds.W(0x54A5));
        if ((SInt16)Bx < (SInt16)Ds.W((Si + 2) & 0xFFFF)) Bx = Ds.W((Si + 2) & 0xFFFF);
        if ((SInt16)Bx > (SInt16)Ds.W((Si + 6) & 0xFFFF)) Bx = Ds.W((Si + 6) & 0xFFFF);
        Ds.W(0x548B, Bx);
        // (d) clamp Ax to the same [W[Si+2], W[Si+6]] bounds
        if ((SInt16)Ax < (SInt16)Ds.W((Si + 2) & 0xFFFF)) Ax = Ds.W((Si + 2) & 0xFFFF);
        if ((SInt16)Ax > (SInt16)Ds.W((Si + 6) & 0xFFFF)) Ax = Ds.W((Si + 6) & 0xFFFF);
        Ds.W(0x548F, Ax);
    }

    // ------------------------------------------------------------------
    // 017E:4465..446C — scheduler removal / thunks.
    // ------------------------------------------------------------------

    /// <summary>017E:4465 — scheduler removal hook (wired from DriverSeams 29F9 site).</summary>
    private void SchedulerRemove4465()
    {
        SceneSystem.HotSpot = "SchedulerRemove4465";
        Si = 0x4326;                                    // mov si,0x4326
        SchedulerRemoveHook?.Invoke(Si);
        // 4468: jmp A5CA — the removal completes inside the hook.
    }

    /// <summary>017E:446B — empty thunk (wired from DriverSeams 2A45 site).</summary>
    private void Thunk446B()
    {
        SceneSystem.HotSpot = "Thunk446B";
        // 446B: ret — empty.
    }

    /// <summary>017E:446C — scheduler registration thunk (port-unwired).</summary>
    private void Thunk446C()
    {
        SceneSystem.HotSpot = "Thunk446C";
        Di = Ds.W(0x10C0);
        Dx = Ds.W((Di + 2) & 0xFFFF);
        Bx = Ds.W((Di + 4) & 0xFFFF);
        BhByte = 1;
        if (Dx != Ds.W(0x0002)) return;
        if (Bx != Ds.W(0x0004)) return;
        Ax = 0x31;
        Dx = 5;
        Bx = 0x29;
        Bp = 0;
        Cx = 0;
        Seam("43F7", 0x43F7);
        Si = 0x4326;
        Bp = 0x10;
        SchedulerRegisterHook?.Invoke(Si, Bp);
    }

    // ------------------------------------------------------------------
    // 017E:4563..461D — placement-pattern initialisation.
    // ------------------------------------------------------------------

    /// <summary>017E:4563..45A8 — zero the 185B table, then either setup or the 5-iteration row loop.</summary>
    private void PlacementInit4563()
    {
        SceneSystem.HotSpot = "PlacementInit4563";
        Di = 0x185B;
        Ds.W(0x1FC2, Di);                         // 4566: mov [1fc2],di — staging cursor
        Cx = 0x384;                                     // 456A: mov cx,0x384
        // 456D..4571: push ds/pop es (model no-op) + rep stosw — zero 0x384 words
        for (int k = 0; k < 0x384; k++) Ds.W((ushort)(0x185B + 2 * k), 0);
        Ds.B(0x1FC8, 0);                            // 4573: mov [1fc8],al — AL=0 from xor ax,ax
        Ds.W(0x1FC6, 0);                            // 4576: mov [1fc6],ax
        Ds.W(0x1FC4, 0);                            // 4579: mov [1fc4],ax
        Seed321E();                                           // 457C: call 321e
        if (Ds.B(0x1FC1) == 0x14)             // 457F..4584: cmp byte [1fc1],0x14 / jz
        {
            PlacementSetup45A9();
            return;
        }
        Cx = 1;                                                 // 4586: mov cx,1
        Ax = 5;                                                  // 4589: mov ax,5
        ushort saved11D5 = Ds.W(0x11D5);      // 458C: push word [11d5] — ONCE, before the loop
        while (true)
        {
            // 4590..4593: push ax/cx/dx/bx — per-iteration register save
            ushort iterAx = Ax, iterCx = Cx, iterDx = Dx, iterBx = Bx;
            PatternRow461E();                             // 4594: call 461e
            Bx = iterBx;                                     // 4597: pop bx — BX/DX pops BEFORE Accum4B66
            Dx = iterDx;                                     // 4598: pop dx
            Accum4B66();                                          // 4599: call 4b66
            Cx = iterCx;                                     // 459C: pop cx
            Ax = iterAx;                                     // 459D: pop ax
            Cx = (ushort)(Cx + 8);                     // 459E: add cx,8
            Ax = (ushort)(Ax - 1);                           // 45A1: dec ax
            if (Ax == 0) break;                         // 45A2: jnz 4590 — 5 iterations (Ax=5..1)
        }
        Ds.W(0x11D5, saved11D5);                  // 45A4: pop word [11d5] — restore
    }

    /// <summary>017E:45A9..461D — placement setup: XOR-fold the W[4] key, then the 29-step loop.</summary>
    private void PlacementSetup45A9()
    {
        SceneSystem.HotSpot = "PlacementSetup45A9";
        Ax = (ushort)(Ds.W(0x0004) ^ Dx);          // 45A9..45AC: mov ax,[4] / xor ax,dx
        Ds.W(0x1FB9, Ax);                            // 45AE: mov [1fb9],ax
        Seam("8904", 0x8904);                          // 45B1: call 8904 — unported
        ushort savedAx = Ax;                        // 45B4: push ax
        Seam("48AB", 0x48AB);                          // 45B5: call 48ab — unported
        Bp = 0;                                                 // 45B8: xor bp,bp
        Ax = savedAx;                                    // 45BA: pop ax
        if ((AlByte & 0x40) != 0)                  // 45BB..45BD: test al,0x40 / jz 45ec
        {
            SearchEntry323A();                                   // 45BF: call 323a
            // 45C2: jnz 45ec — DEAD: SearchEntry323A always exits ZF=1.
            Ax = (ushort)(Ds.W((Si + 2) & 0xFFFF) - Dx + 4); // 45C4..45C9: mov ax,[si+2] / sub ax,dx / add ax,4
            if ((ushort)Ax < 8)                          // 45CC..45CF: cmp ax,8 / jnc 45ec (unsigned)
            {
                (AlByte, AhByte) = (AhByte, AlByte); // 45D1: xchg al,ah
                AhByte = (byte)(AhByte - 4);              // 45D3: sub ah,4
                Ax = (ushort)(Ax << 1);                   // 45D6: shl ax,1
                Ds.W(0x1FC6, Ax);                         // 45D8: mov [1fc6],ax
                Ax = 0;                                                // 45DB: xor ax,ax
                Seam("52AF", 0x52AF);                          // 45DD: call 52af — unported
                Bx = 0x2009;                                    // 45E0: mov bx,0x2009
                AlByte = Ds.B(0x2009);           // 45E3: xlatb — AL=DS:[BX+AL]; AL=0 ⇒ EA=0x2009; BX unmodified
                Bp = Ax;                                                // 45E4: mov bp,ax
                Ds.W(0x202E, 0x48BA);                    // 45E6: mov word [202e],0x48ba — dispatch pointer
            }
        }
        Ax = 1;                                                 // 45EC: mov ax,1
        Bx = Ds.W(0x0004);                               // 45EF: mov bx,[4]
        if (BlByte == 0x80) Bp = 0;             // 45F3..45F8: cmp bl,0x80 / jnz / xor bp,bp
        while (true)
        {
            // 45FA..45FB: push bx / push bp — per-iteration save
            ushort savedBx = Bx, savedBp = Bp;
            Bx = (ushort)(Bx ^ Ds.W(0x0002));       // 45FC: xor bx,[2]
            Bx = (ushort)(Bx + 0x301);              // 4600: add bx,0x301
            Ds.W(0x1FB9, Bx);                            // 4604: mov [1fb9],bx
            PatternStep463D();                                   // 4608: call 463d
            Bp = savedBp;                                   // 460B: pop bp
            Bx = savedBx;                                     // 460C: pop bx
            Ax = (ushort)(Ax + 1);                           // 460D: inc ax
            BhByte = (byte)(BhByte - 1);              // 460E: dec bh
            if (BhByte == 0)                         // 4610: jnz 4618 — when BH hits 0:
            {
                Ds.W(0x1FC4, Bp);                         // 4612: mov [1fc4],bp
                Bp = 0;                                                // 4616: xor bp,bp
            }
            if ((ushort)Ax < 0x1E) continue;      // 4618..461B: cmp ax,0x1e / jc — 29 iterations
            break;
        }
    }

    /// <summary>017E:461E.. — one pattern row: 8 steps of PatternStep463D.</summary>
    private void PatternRow461E()
    {
        SceneSystem.HotSpot = "PatternRow461E";
        Ax = (ushort)(Bx ^ Dx);                    // 461E-ish: xor ax,bx... (Ax=Bx^Dx)
        Ds.W(0x1FB9, Ax);
        Seam("8904", 0x8904);
        Seam("48AB", 0x48AB);
        Seam("3369", 0x3369);
        Ax = Cx;                                              // Ax=Cx — the row seed
        Dx = 8;
        do
        {
            PatternStep463D();
            Ax = (ushort)(Ax + 1);
            Dx = (ushort)(Dx - 1);
        } while (Dx != 0);
    }

    /// <summary>017E:463D.. — the pattern-step core: 4 stored words per call.</summary>
    private void PatternStep463D()
    {
        SceneSystem.HotSpot = "PatternStep463D";
        Cx = 4;
        Di = Ds.W(0x1FC2);                            // Di=W[1FC2] — staging cursor
        ushort savedAx = Ax;                        // 4646: push ax — caller's Ax
        Seam("48BA", 0x48BA);
        Ax = Ds.W(0x1FB9);                            // mov ax,[1fb9]
        AlByte = AhByte;                                // mov al,ah — copy AH into AL
        Ax = (ushort)(Ax & 0x38);                // and ax,0x38 — extracts the copied AH bits
        Si = (ushort)(0x1FC9 + Ax);                 // pattern-table row pointer
        Ax = savedAx;                                    // 4657: pop ax — caller's Ax, ONCE before the loop
        while (true)
        {
            // per-iteration `push ax` / `pop ax` — balanced no-op
            Ds.W(Di, Ax);                       // stosw — stores the caller's Ax (CONSTANT)
            Di = (ushort)(Di + 2);
            Ds.W(Di, Ds.W(Si));                 // movsw — ES==DS in the model
            Si = (ushort)(Si + 2);
            Di = (ushort)(Di + 2);
            if (Cx == 2)                             // fires on the 3rd iteration
            {
                Ax = Ds.W(0x1FC4);
                if (Ax != 0)
                {
                    Ds.W(0x1FC4, 0);
                    ushort savedAx2 = Ax;
                    Ax = Ds.W(0x1FC6);
                    Ds.W((ushort)(Di - 2), Ax); // overwrites the movsw word just stored
                    Ax = savedAx2;
                }
            }
            ushort fn = Ds.W(0x202E);
            switch (fn)
            {
                case 0x48BA: Seam("48BA", 0x48BA); break;
                case 0x48CD: Seam("48CD", 0x48CD); break;
                case 0x48E2: Seam("48E2", 0x48E2); break;
                default: Seam("202E", fn); break;  // 4678: call word near [202e]
            }
            Ds.W(Di, Ax);                       // 467C: stosw — same constant Ax
            Di = (ushort)(Di + 2);
            // 467D: jmp 469E — skips the dead 467F..469D block
            if (Di == 0x1F63) Di = 0x185B; // wrap into the table base
            Cx = (ushort)(Cx - 1);
            if (Cx == 0) break;
        }
        Ds.W(0x1FC2, Di);                            // W[1FC2]=Di
    }

    /// <summary>017E:46B0.. — squeeze the 185B table: Bx=W[Si]*4 folded against W[Si+2].</summary>
    private void Squeeze46B0()
    {
        SceneSystem.HotSpot = "Squeeze46B0";
        ushort savedAx = Ax;
        Si = 0x185B;
        for (int k = 0; k < 0x12C; k++)
        {
            Bx = Ds.W(Si);
            if (Bx != 0)
            {
                Ax = (ushort)(Bx * 4);
                Bx = (ushort)(Ds.W((Si + 2) & 0xFFFF) - Ax);
                if ((SInt16)Bx <= unchecked((SInt16)0xFAEC)) Bx = 0x514;
                Ds.W((Si + 2) & 0xFFFF, Bx);
            }
            Si = (ushort)(Si + 6);
        }
        Ax = savedAx;
    }

    /// <summary>017E:46DB.. — mirror the 185B table: Bx=W[Si]+Ax folded against W[Si+2].</summary>
    private void Mirror46DB()
    {
        SceneSystem.HotSpot = "Mirror46DB";
        ushort savedAx = Ax;
        Si = 0x185B;
        for (int k = 0; k < 0x12C; k++)
        {
            Bx = Ds.W(Si);
            if (Bx != 0)
            {
                Ax = (ushort)(Bx * 4);
                Bx = (ushort)(Ds.W((Si + 2) & 0xFFFF) + Ax);
                if ((SInt16)Bx > (SInt16)0x514) Bx = (ushort)0xFAEC;
                Ds.W((Si + 2) & 0xFFFF, Bx);
            }
            Si = (ushort)(Si + 6);
        }
        Ax = savedAx;
    }

    // ------------------------------------------------------------------
    // 017E:4706 / 4733 / 479D — word packer, placement sweep, row scaler.
    // ------------------------------------------------------------------

    /// <summary>017E:4706..4732 — pack the 1FBB pattern into 40 words at 1F65.</summary>
    private void PackPatternWords4706()
    {
        SceneSystem.HotSpot = "PackPatternWords4706";
        Di = 0x1F65;
        // 4709..470A: push ds / pop es — model no-op (ES already tracks the scene)
        for (int c = 1; c <= 0x28; c++)        // 40 iterations, Cx=1..0x28
        {
            Ax = (ushort)c;                                // mov ax,cx
            Bx = Ds.W(0x1FBB);                       // mov bx,[1fbb] — divisor source
            uint product = (uint)Ax * Bx;      // mul bx — DX:AX = product
            Dx = (ushort)(product >> 16);       //      DX=hi, AX=lo
            Bx = (ushort)product;                       // divisor = low word
            Ax = Ds.W(0x1FBF);                       // mov ax,[1fbf] — RELOAD; DX keeps product-hi!
            Div32By(Bx);                                   // first div: dividend=(hi<<16)|W[1FBF]
            ushort q1 = Ax;                        // Ax=quotient1
            Bp = q1;
            Ax = 0;
            Div32By(Bx);                                   // second div: dividend=r1<<16
            DlByte = AhByte;                     // mov dl,ah — DL=(q2>>8)&0xFF
            Ax = Bp;
            DhByte = AlByte;                     // mov dh,al — DH=q1&0xFF
            Ax = Dx;                               // mov ax,dx — final: ((q1&0xFF)<<8)|((q2>>8)&0xFF)
            // (r2 fully discarded; DL survives the later DH write)
            Ds.W(Di, Ax);
            Di = (ushort)(Di + 2);
        }
    }

    /// <summary>017E:4733..4799 — placement sweep: 300 rows of scale-and-store.</summary>
    private void PlacementSweep4733()
    {
        SceneSystem.HotSpot = "PlacementSweep4733";
        Si = (ushort)(Ds.W(0x1FC2) - 6);
        if ((ushort)Si < 0x185B) Si = 0x1F5D; // head guard: walk backwards from the staging cursor
        Cx = 0x12C;                                     // 300 iterations
        while (true)
        {
            Ax = Ds.W(Si);
            if (Ax != 0)
            {
                Bx = (ushort)(0x1F63 + (Ax << 1));
                Bp = Ds.W(Bx);
                Ax = (ushort)(Ds.B(0x1FC1) << 8);
                uint product = (uint)Ax * Bp;      // mul bp
                Dx = (ushort)((product >> 16) + Ds.W(0x1FBD)); // add dx,[1fbd]
                ushort savedDx = Dx;                 // 4761: push dx
                Ax = Ds.W((Si + 2) & 0xFFFF);
                ImulSigned(Bp);                               // imul bp — signed
                IdivSigned(0x100);                             // idiv bx — Ax=q, Dx=r
                Ax = (ushort)(Ax + 0xA0);
                ushort savedAx = Ax;                 // 476F: push ax
                Dx = 1;
                Ax = 0;
                Div32By(Bp);                               // 0x10000 / Bp
                Bp = Ax;
                Dx = savedAx;                              // 4779: pop dx — CROSSED POPS
                Bx = savedDx;                              // 477A: pop bx — (dx←quot+0xA0, bx←remainder)
                Ax = Ds.W((Si + 4) & 0xFFFF);
                ushort savedCx = Cx;
                ushort savedSi = Si;
                ScaleRow479D();
                Si = savedSi;
                Cx = savedCx;
                Ax = Ds.W(0xC416);                  // 4785: mov ax,[ss:c416] — SS-prefix → Ds window
                Ds.W(Si, (ushort)(Ds.W(Si) - Ax)); // 4789: sub [si],ax
            }
            // advance (478B..4794): identical to the head guard
            Si = (ushort)(Si - 6);
            if ((ushort)Si < 0x185B) Si = 0x1F5D;
            Cx = (ushort)(Cx - 1);
            if (Cx == 0) break;
        }
        // 4799: ret
    }

    /// <summary>017E:479D..487C — scale one placement row; error exits set Carry.</summary>
    private void ScaleRow479D()
    {
        SceneSystem.HotSpot = "ScaleRow479D";
        // 479D..47AE: three-way guard — the -0x100 fold needs ALL of:
        // Ax>=0x10 (unsigned), B[1FC1]==0x14, Bp>0x100 (unsigned).
        if ((ushort)Ax >= 0x10 && Ds.B(0x1FC1) == 0x14 && (ushort)Bp > 0x100)
        {
            Bp = (ushort)(Bp - 0x100);       // 47B0: sub bp,0x100
        }
        // 47B4: push ds — model no-op
        Cx = Ax;                                       // 47B5: mov cx,ax
        ushort savedBp = Bp;                     // 47B7: push bp
        Si = Ds.W(0x5FD7);                 // 47B8: lds si,[5fd7] — DS becomes W[5FD9] (BlockPage)
        Bp = (ushort)((Ax & 0x1FF) << 1);  // 47BC..47C2: and bp,0x1ff / shl bp,1
        Si = (ushort)(Si + BlockPage.W((ushort)((Bp + Si) & 0xFFFF))); // 47C4: add si,[ds:bp+si] — masked EA
        Bp = savedBp;                                    // 47C7: pop bp
        Ax = BlockPage.W(Si);                             // 47C8: lodsw
        Si = (ushort)(Si + 2);                                   //      lodsw auto-increment
        Ax = (ushort)((Ax + 3) & 0x1FC);             // 47C9..47CC: add ax,3 / and ax,0x1fc
        ushort savedDx = Dx;                          // 47CF: push dx
        (AlByte, AhByte) = (AhByte, AlByte);      // 47D0: xchg ah,al
        Dx = 0;                                                 // 47D2: xor dx,dx
        Div16();                                                 // 47D4: div bp — Ax=q, Dx=r
        Ds.W(0x1857, Ax);                             // 47D6: mov [ss:1857],ax — FIRST store
        Dx = savedDx;                                    // 47DA: pop dx
        Di = 0;                                                 // 47DB: xor di,di
        if ((SInt16)Dx < 0)                        // 47DD..47DF: or dx,dx / jns 47fe
        {
            Di = Dx;                                       // 47E1: mov di,dx
            Dx = (ushort)(Dx + Ax);                   // 47E3: add dx,ax
            if ((SInt16)Dx <= 0)                    // 47E5: jng 479a — error trampoline
            {
                Carry = true;                          // 479A: pop ds / stc / ret
                return;
            }
            Ds.W(0x1857, Dx);                 // 47E7: mov [ss:1857],dx — SECOND store, ONLY this path
        }
        Ax = Di;                                       // 47EC: mov ax,di
        Ax = (ushort)(0 - Ax);                          // 47EE: neg ax
        (AlByte, AhByte) = (AhByte, AlByte);      // 47F0: xchg ah,al
        uint prod = (uint)Ax * Bp;                 // 47F2: mul bp — DX:AX product
        Dx = (ushort)(prod >> 16);
        Dx = (ushort)(Dx >> 1);                          // 47F4: shr dx,1 — logical
        Di = Dx;                                       // 47F6: mov di,dx
        Dx = 0;                                                 // 47F8: xor dx,dx
        Ax = Ds.W(0x1857);                 // 47FA: mov ax,[ss:1857] — SS-prefix → Ds window
        if ((ushort)Dx >= 0x140)                 // 47FE..4802: cmp dx,0x140 / jnc 479a
        {
            Carry = true;
            return;
        }
        Ax = (ushort)(Ax + Dx);                       // 4804: add ax,dx
        if ((ushort)Ax >= 0x140)                 // 4806..4809: cmp ax,0x140 / jc 4814
        {
            Ax = (ushort)(0x140 - Dx);                // 480B..480E
            Ds.W(0x1857, Ax);                            // 4810: mov [ss:1857],ax
        }
        // 4814 block — second divide, result parked at 1859
        Ax = BlockPage.W(Si);                             // 4814: lodsw
        Si = (ushort)(Si + 2);                                   //      lodsw auto-increment
        ushort savedDx2 = Dx;                          // 4815: push dx
        Ax = (ushort)((AlByte << 8) & 0xFF00); // 4816..4818: xor ah,ah + xchg ah,al → net Ax=(AL<<8)
        Dx = 0;                                                 // 481A: xor dx,dx
        Div16();                                                 // 481C: div bp — Ax=q
        Ds.W(0x1859, Ax);                            // 481E: mov [ss:1859],ax
        Ax = BlockPage.W(Si);                             // 4822: lodsw
        Si = (ushort)(Si + 2);                                   //      lodsw auto-increment
        (AhByte, AlByte) = (AlByte, AhByte);      // 4823: xchg ah,al — byte swap
        Dx = 0;                                                 // 4825: xor dx,dx
        Div16();                                                 // 4827: div bp
        Dx = savedDx2;                                    // 4829: pop dx
        Bx = (ushort)(Bx - Ax);                           // 482A: sub bx,ax
        if ((SInt16)Bx < 0) Bx = 0;              // 482C..482E: jns / mov bx,0 — clamp
        if ((ushort)Bx >= 0x96)                    // 4831..4835: cmp bx,0x96 / jnc 487a
        {
            Carry = true;
            return;
        }
        Ax = Ds.W(0x1859);                            // 4837: mov ax,[ss:1859]
        Ax = (ushort)(Ax + Bx);                          // 483B: add ax,bx
        if ((ushort)Ax >= 0x96)                    // 483D..4840: cmp ax,0x96 / jc 484d
        {
            Ax = (ushort)(0x96 - Bx);                 // 4842..4845
            if (Ax == 0)                               // 4847: jz 487a
            {
                Carry = true;
                return;
            }
            Ds.W(0x1859, Ax);                            // 4849: mov [ss:1859],ax
        }
        Cx = (ushort)(Cx & 0x61FF);                // 484D: and cx,0x61ff — low byte survives into the far call
        Si = (ushort)(Si - 6);                            // 4851: sub si,6
        Ax = (ushort)(BlockPage.W(Si) & 0x1FF); // 4854..4855: lodsw + and ax,0x1ff
        Si = (ushort)(Si + 2);                                   //      lodsw auto-increment
        Si = (ushort)(Si + 1);                                   // 4858: inc si
        ushort savedAx = Ax;                           // 4859: push ax
        AlByte = BlockPage.B(Si);                      // 485A: lodsb
        Si = (ushort)(Si + 1);                                   //      lodsb auto-increment
        Si = (ushort)(Si + 2);                                   // 485B: add si,2
        Cx = (ushort)((Cx & 0x00FF) | (AlByte << 8)); // 485E: mov ch,al — CH←AL
        Ax = savedAx;                                          // 4860: pop ax
        Si = (ushort)(Si + Di);                             // 4861: add si,di
        Di = Ax;                                             // 4863: mov di,ax
        Ax = Ds.W(0x1857);                            // 4865: mov ax,[ss:1857] — SS→Ds window
        Cx = (ushort)((Cx & 0xFF00) | Ds.B(0x1859)); // 4869: mov cl,[ss:1859] — CL←byte
        if ((Cx & 0xFF) == 0)                       // 486E..4870: or cl,cl / jz 487a
        {
            Carry = true;
            return;
        }
        FarCall(0x4490);                               // 4872: call far [ss:4490]
        Carry = false;                             // 4877: pop ds / clc / ret — normal exit
    }

    // ------------------------------------------------------------------
    // 017E:4521 / 4540 / 4553 — blit cascade helpers.
    // ------------------------------------------------------------------

    /// <summary>017E:4521.. — the plain blit body (port-unwired).</summary>
    private void Body4521()
    {
        SceneSystem.HotSpot = "Body4521";
        Ax = Ds.W(0x1FB7);
        PatternStep463D();
        Blit4530();
        PlacementSweep4733();
        Blit4540();
    }

    /// <summary>017E:4540.. — range-gated helper dispatch (port-unwired).</summary>
    private void Blit4540()
    {
        SceneSystem.HotSpot = "Blit4540";
        Ax = Ds.W(0x6001);
        if (!((ushort)Ax >= 0x98 || (ushort)Ax < 0x30)) HelperA720();
        Helper146D();
        Blit4553();
    }

    /// <summary>017E:4553.. — ES/DS swap around the 444C far call (port-unwired).</summary>
    private void Blit4553()
    {
        SceneSystem.HotSpot = "Blit4553";
        EsSeg = Ds.W(0x5FEE);
        ushort savedDs = Heap.DsSegment;
        Heap.DsSegment = Ds.W(0x5FEC);
        FarCall(0x444C);
        Heap.DsSegment = savedDs;
    }

    // ------------------------------------------------------------------
    // Shared helper
    // ------------------------------------------------------------------

    /// <summary>DH:DX / DX 32-bit unsigned divide (div instruction semantics).</summary>
    private void Div32By(ushort divisor)
    {
        if (divisor == 0) return;
        uint dividend = ((uint)Dx << 16) | Ax;
        uint q = dividend / divisor;
        if (q > 0xFFFF) return;  // #DE on the target; model swallows it
        Ax = (ushort)q;
        Dx = (ushort)(dividend % divisor);
    }
}