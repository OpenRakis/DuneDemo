using System;
using SInt16 = System.Int16;

namespace DuneRepro.Engine.Runtime;

/// <summary>Verified 017E scene-cascade callees ported from the target image.</summary>
public sealed partial class SceneSystem
{
    // ------------------------------------------------------------------
    // 017E:503F — ring-coordinate initialization.
    // ------------------------------------------------------------------

    private void Port503F()
    {
        SceneSystem.HotSpot = "Port503F";
        CountFamily("503F");
        Seed321E();                                      // 503F: call 321E
        Ds.W(0x2032, Bx);                               // 5042: mov [2032],bx
        Bx = (ushort)(Bx << 1);                         // 5045: shl bx,1
        if ((SInt16)Bx < 0) Bx = (ushort)(0 - Bx);     // 5047..504A: abs BX
        // DS:6316 is a runtime-built table; its load-time image is zero here.
        Ax = Ds.W((Bx + 0x6316) & 0xFFFF);             // 504C: mov ax,[bx+6316]
        Ax = (ushort)(Ax << 2);                         // 5050: shl ax,1 x2
        Dx = (ushort)(Dx + Ax);                         // 5054: add dx,ax
        Ds.W(0x2030, Dx);                               // 5056: mov [2030],dx
    }

    // ------------------------------------------------------------------
    // 017E:505B — four-call table walk.
    // ------------------------------------------------------------------

    private void Port505B()
    {
        SceneSystem.HotSpot = "Port505B";
        CountFamily("505B");
        Si = 0x51EA;                                    // 505B: mov si,51EA
        AlByte = 0xFC;                                  // 505E: mov al,0FC
        Dx = Ds.W(Si);                                  // 5060: lodsw-equivalent
        Bx = Ds.W((Si + 2) & 0xFFFF);
        Di = Ds.W((Si + 4) & 0xFFFF);
        Cx = Ds.W((Si + 6) & 0xFFFF);
        Bp = 4;                                         // 506A: mov bp,4
        do
        {
            Dx = (ushort)(Dx - 1);
            Bx = (ushort)(Bx - 1);
            Seam("98AE", 0x98AE);                       // 5070: call 98AE
            Di = (ushort)(Di + 1);
            Cx = (ushort)(Cx + 1);
            AlByte = (byte)(AlByte - 2);
            Bp = (ushort)(Bp - 1);
        } while (Bp != 0);
    }

    // ------------------------------------------------------------------
    // 017E:5085 — fixed projection copy.
    // ------------------------------------------------------------------

    private void Port5085()
    {
        SceneSystem.HotSpot = "Port5085";
        CountFamily("5085");
        Di = 0x5E53;                                    // 5085: mov di,5E53
        Si = 0x51EA;                                    // 5088: mov si,51EA
        CopyWordsSameWindow508B();                      // 508B: jmp 508B
    }

    // ------------------------------------------------------------------
    // 017E:2C75 — repeated offset adjustment and block dispatch.
    // ------------------------------------------------------------------

    private void Port2C75()
    {
        SceneSystem.HotSpot = "Port2C75";
        CountFamily("2C75");
        while (true)
        {
            Dx = (ushort)(Dx + 0x46);                  // 2C75: add dx,46
            Bx = (ushort)(Bx + 0x0A);                  // 2C79: add bx,0A
            Cx = (ushort)(Cx - 1);                     // 2C7D: loop count
            if (Cx == 0) break;

            // 2C80 shields these three registers around Block2CAB.
            ushort savedCx = Cx, savedDx = Dx, savedBx = Bx;
            Block2CAB();
            Cx = savedCx;
            Dx = savedDx;
            Bx = savedBx;
        }
    }

    // ------------------------------------------------------------------
    // 017E:2B41 — scene-pump timer dispatch.
    // ------------------------------------------------------------------

    private void Port2B41()
    {
        SceneSystem.HotSpot = "Port2B41";
        CountFamily("2B41");
        if (Ds.B(0x11D7) != 0)
        {
            Tick2B48();
            return;
        }

        Ds.B(0x51E1, 0);
        Si = 0x2B41;
        SchedulerRemoveScenePump();
    }

    // ------------------------------------------------------------------
    // 017E:8AA6 — ring scaling, row selection, and blitter setup.
    // ------------------------------------------------------------------

    private void Port8AA6()
    {
        SceneSystem.HotSpot = "Port8AA6";
        CountFamily("8AA6");
        if ((Ds.B(0x51F2) & 0x80) != 0)
        {
            // The high-bit branch is unreachable in the observed demo, but is
            // retained from the disassembly. Its push DS has no matching pop.
            EsSeg = Heap.DsSegment;                     // 8AAD..8AAE: push ds/pop es
            Ds.W(0x60BF, 0x00A0);
            Ds.W(0x60C1, 0x004C);
            Cx = 0x12;
            Bx = 0x4B;
            Ax = Ds.W(0x2032);
            Dx = Ax;
            if ((SInt16)Ax < 0) Ax = (ushort)(0 - Ax);
            if (Ax >= Bx)
            {
                Ax = Bx;
                if ((SInt16)Dx < 0) Ax = (ushort)(0 - Ax); // target tests DX sign
                Ds.W(0x2032, Ax);
            }

            Bp = 0x63DE;
            Dx = Ds.W(0x2030);
            Ax = (ushort)(Ds.W(0x2032) - Cx);
            EsSeg = Ds.W(0x60C9);
            Di = Ds.W(0x60C7);
            Si = 0x66F6;
            Bx = Ds.W(0x5FF0);
            FarCall(0x4478);
            return;
        }

        Di = 0x66F6;                                    // 8AF7: mov di,66F6
        Ax = (ushort)(Ds.W(0x51EE) - Ds.W(0x51EA));
        Dx = (ushort)((Ax >> 1) + Ds.W(0x51EA));
        Ds.W(0x60BF, Dx);
        Ds.W(0x60BB, Ax);
        Ax = (ushort)(Ds.W(0x51F0) - Ds.W(0x51EC));
        Ax = (ushort)(Ax - 1);
        Bx = (ushort)(Ax >> 1);
        Bx = (ushort)(Bx + Ds.W(0x51EC));
        Ds.W(0x60C1, Bx);
        Ax = (ushort)(Ax + 1);
        Ds.W(0x60BD, Ax);
        Ax = (ushort)(Ax - 1);
        Ax = (ushort)(Ax >> 1);
        Cx = Ax;
        Bx = (ushort)(0x56 - Ax);

        Ax = Ds.W(0x2032);
        Dx = Ax;
        if ((SInt16)Ax < 0) Ax = (ushort)(0 - Ax);
        if (Ax >= Bx)
        {
            Ax = Bx;
            if ((SInt16)Dx < 0) Ax = (ushort)(0 - Ax); // target tests DX sign
            Ds.W(0x2032, Ax);
        }

        Port8AA6Rows();
    }

    private void Port8AA6Rows()
    {
        // DS:63DE is another runtime-built row table not yet seeded by the
        // resource-loading tranche; keep the target's indexed walk intact.
        Bp = 0x63DE;                                    // 8B4C: mov bp,63DE
        Dx = Ds.W(0x2030);
        Ax = (ushort)(Ds.W(0x2032) - Cx);
        ushort savedAx = Ax;                            // 8B58: push ax
        ushort rows = Ds.W(0x60BD);
        Ax = (ushort)(Ax << 3);
        bool upMode = (SInt16)Ax >= 0;
        if (!upMode)
        {
            Ax = (ushort)(0 - Ax);
            Bp = (ushort)(Bp + Ax);
        }
        else
        {
            Bp = (ushort)(Bp + Ax);
        }

        ushort remaining = rows;
        while (remaining != 0)
        {
            Cx = Ds.W(Bp);
            Bx = Ds.W((Bp + 2) & 0xFFFF);
            if (!upMode)
            {
                Cx = (ushort)(0 - Cx);
                if (Cx == 0) upMode = true;             // 8B72: escape into 8B88
            }

            Block8BB5();
            if (upMode) Bp = (ushort)(Bp + 8);
            else Bp = (ushort)(Bp - 8);
            remaining = (ushort)(remaining - 1);        // pop CX; LOOP
        }

        EsSeg = Ds.W(0x5FF0);                            // 8B91: mov es,[5FF0]
        Di = Ds.W(0x60BB);
        Cx = Ds.W(0x60BD);
        Dx = Ds.W(0x51EA);
        Bx = Ds.W(0x51EC);
        Si = 0x66F6;
        Ax = savedAx;                                    // 8BA8: pop ax
        if ((Ds.B(0x51F2) & 0x40) == 0) FarCall(0x445C);
    }

    // 017E:8BB5 — copy a scaled row from the heap-backed source window.
    private void Block8BB5()
    {
        ushort savedDx = Dx, savedDi = Di;
        EsSeg = Heap.DsSegment;                          // 8BBC..8BBE: mov es,ss
        Si = Ds.W(0x60C7);                              // 8BB8: LDS SI,[60C7]
        Si = (ushort)(Si + Cx);                          // 8BC0: add si,cx
        Bx = (ushort)(Bx << 1);                          // 8BC2: add bx,bx
        uint product = (uint)Dx * Bx;                    // 8BC4..8BC8: mul bx
        Ax = (ushort)product;
        Dx = (ushort)(product >> 16);
        Ds.W((Bp + 6) & 0xFFFF, Dx);                     // 8BC8: SS:[BP+6]
        Ax = Dx;
        Dx = Ds.W(0x60BB);                               // 8BCD: SS:[60BB]
        if (Bx < Dx)
        {
            Cx = (ushort)(Dx - Bx);
            Cx = (ushort)(Cx >> 1);
            Di = (ushort)(Di + Cx);                      // in-call adjustment
            Dx = Bx;
        }

        Cx = (ushort)(Dx >> 1);
        Ax = (ushort)(Ax - Cx);
        if ((SInt16)Ax < 0) Ax = (ushort)(Ax + Bx);     // 8BE8: add ax,bx
        Cx = Dx;
        Bx = (ushort)(Bx - Ax);
        Cx = (ushort)(Cx - Bx);
        if ((SInt16)Cx < 0)
        {
            Cx = (ushort)(Cx + Bx);
            Si = (ushort)(Si + Ax);
            RepMovsb();
        }
        else
        {
            ushort savedSi = Si;
            Cx = Bx;
            Si = (ushort)(Si + Ax);
            RepMovsb();
            Si = savedSi;
            Cx = (ushort)(Dx - Bx);
            RepMovsb();
        }

        Di = savedDi;
        Dx = savedDx;
        Di = (ushort)(Di + 0x00C8);                      // 8C07: persistent row stride
    }

    private void RepMovsb()
    {
        while (Cx != 0)
        {
            Ds.B(Di, BufferPage.B(Si));                  // source DS:SI, destination ES:DI=SS:DI
            Si = (ushort)(Si + 1);
            Di = (ushort)(Di + 1);
            Cx = (ushort)(Cx - 1);
        }
    }

    // 017E:8A19 — clamp and scale the ring coordinates.
    private void ClampScale8A19()
    {
        ushort savedSi = Si;
        Cx = (Ds.B(0x51F2) & 0x80) != 0 ? (ushort)2 : (ushort)0;
        Ax = Bx;
        Bx = (ushort)(Bx - Ds.W(0x2032));
        Bx = (ushort)(Bx << Cx);
        Bx = (ushort)(Bx + Ds.W(0x60C1));
        Ax = (ushort)(Ax << 3);
        if ((SInt16)Ax < 0) Ax = (ushort)(0 - Ax);
        Si = Ax;
        Ax = Ds.W((Si + 0x63E0) & 0xFFFF);
        Ax = (ushort)(Ax << 1);
        Bp = Ax;
        uint product = (uint)Bp * Dx;
        Ax = (ushort)product;
        Dx = (ushort)(product >> 16);
        Dx = (ushort)(Dx - Ds.W((Si + (Cx != 0 ? 0x63E2 : 0x63E4)) & 0xFFFF));
        ClampScale8A66((SInt16)Dx < 0);

        // The scale count is held in CX across the clamp helper.
        Cx = (Ds.B(0x51F2) & 0x80) != 0 ? (ushort)2 : (ushort)0;
        while (Cx != 0)
        {
            bool carry = (Ax & 0x8000) != 0;
            Ax = (ushort)(Ax << 1);
            Dx = (ushort)((Dx << 1) | (carry ? 1 : 0));
            Cx = (ushort)(Cx - 1);                     // 8A5E: LOOP
        }

        uint sum = (uint)Dx + Ds.W(0x60BF);
        Dx = (ushort)sum;
        Carry = sum > 0xFFFF;
        Si = savedSi;
    }

    private void ClampScale8A66(bool sign)
    {
        if (!sign)
        {
            Bp = (ushort)(0 - (ushort)(Bp - Dx));
        }
        else
        {
            (Dx, Bp) = (Bp, Dx);
            Dx = (ushort)(Dx + Bp);
        }

        Cx = (ushort)(0 - Bp);
        if (Cx < Dx) Dx = Bp;
    }

    // ------------------------------------------------------------------
    // 017E:5625 / 5632 — visibility bounds checks.
    // ------------------------------------------------------------------

    private bool Check5625()
    {
        SceneSystem.HotSpot = "Check5625";
        CountFamily("5625");
        if (Ds.B(0x51F2) < 1) return Carry = true;
        Dx = Ds.W((Si + 2) & 0xFFFF);
        Bx = Ds.W((Si + 4) & 0xFFFF);
        return Check5632();
    }

    private bool Check5632()
    {
        SceneSystem.HotSpot = "Check5632";
        CountFamily("5632");
        ClampScale8A19();
        Carry = Dx < Ds.W(0x51EA);
        if (Carry) return true;
        Carry = Dx >= Ds.W(0x51EE);
        if (Carry) return true;
        Carry = Bx < Ds.W(0x51EC);
        if (Carry) return true;
        Carry = Bx >= Ds.W(0x51F0);
        return Carry;
    }

    // ------------------------------------------------------------------
    // 017E:21D0 — scene-update thunk.
    // ------------------------------------------------------------------

    private void Port21D0()
    {
        SceneSystem.HotSpot = "Port21D0";
        CountFamily("21D0");
        if (Ds.B(0x53BA) != 0)
        {
            Seam("22DE", 0x22DE);
            Seam("7C9B", 0x7C9B);
            Bp = 0x36ED;
            Bx = 0x121C;
            Seam("9F40", 0x9F40);
            return;
        }

        Di = Ds.W(0x10BE);
        Seam("21BC", 0x21BC);
        Seam("2218", 0x2218);
        if (Ds.B(0x11D2) == 0) Seam("2354", 0x2354);
        Ax = Ds.W(0x6001);
        if (Ax >= 0x88)
        {
            Ax = 0xA738;
            // 2205 pushes AX and the callee's return path owns the stack slot.
            HelperA720();
        }
        Seam("22CD", 0x22CD);
        Seam("A30F", 0xA30F);
        Bp = 0x3659;
        Bx = 0x121C;
        Seam("9F40", 0x9F40);
    }

    // ------------------------------------------------------------------
    // 017E:4A79 — increment the scene event byte.
    // ------------------------------------------------------------------

    private void Port4A79()
    {
        SceneSystem.HotSpot = "Port4A79";
        CountFamily("4A79");
        byte old = Ds.B(0x11D0);
        uint sum = (uint)old + AlByte;
        Ds.B(0x11D0, (byte)sum);
        Carry = sum > 0xFF;
        Ds.W(0x11D5, 0x0080);
    }

    // ------------------------------------------------------------------
    // 017E:449E — CS-relative byte stream walk.
    // ------------------------------------------------------------------

    private void Port449E()
    {
        SceneSystem.HotSpot = "Port449E";
        CountFamily("449E");
        Si = Ds.W(0xC414);
        if (CsPage.B(Si) == 0xFF)
        {
            Si = CsPage.W(0x3420);
            Si = (ushort)(Si + CsPage.W(Si));
            Ds.W(0xC414, Si);
        }

        while (true)
        {
            AlByte = CsPage.B(Si);
            Si = (ushort)(Si + 1);
            AhByte = 0;
            if (AlByte == 0) break;
            if (AlByte == 1)
            {
                AhByte = 1;                             // 44B8: dead in this model
                AlByte = CsPage.B(Si);
                Si = (ushort)(Si + 1);
            }
            Seam("44D4", 0x44D4);
        }
        Ds.W(0xC414, Si);
    }

    // ------------------------------------------------------------------
    // 017E:1254 — repeat the 16F8 scene operation CX times.
    // ------------------------------------------------------------------

    private void Port1254()
    {
        SceneSystem.HotSpot = "Port1254";
        CountFamily("1254");
        while ((SInt16)Cx > 0)
        {
            ushort savedCx = Cx;
            Ax = Ds.W(0x143E);
            Ds.W(0x51E4, Ax);
            if (Ds.B(0x51E6) != 0) Seam("16F8", 0x16F8);
            Ds.W(0x00CF, (ushort)(Ds.W(0x00CF) + 1));
            Ds.B(0x51E6, 1);
            Seam("16F8", 0x16F8);
            Cx = (ushort)(savedCx - 1);
        }
    }

    // ------------------------------------------------------------------
    // 017E:3263 / 290C / 3269 — scan and update the 16-slot table.
    // ------------------------------------------------------------------

    private void Port3263()
    {
        SceneSystem.HotSpot = "Port3263";
        CountFamily("3263");
        Bp = 0x3269;
        Dispatcher290C();
    }

    private void Dispatcher290C()
    {
        ushort entryBx = Bx, entryDx = Dx;
        Si = 0x0F48;
        Cx = 0x10;
        Bx = Ds.W(4);
        Dx = Ds.W(2);
        while (Cx != 0)
        {
            if (Bx == Ds.W((Si + 2) & 0xFFFF) && Dx == Ds.W(Si))
            {
                Bx = entryBx;
                Dx = entryDx;
                Checker3269();
                Bx = Ds.W(4);
                Dx = Ds.W(2);
            }
            Si = (ushort)(Si + 0x10);
            Cx = (ushort)(Cx - 1);
        }
        Bx = entryBx;
        Dx = entryDx;
    }

    private void Checker3269()
    {
        if ((Ds.B((Si + 0x0F) & 0xFFFF) & 0x40) != 0 ||
            (Ds.B((Si + 0x0E) & 0xFFFF) == 3 && Ds.B(0x00B1) != 0))
        {
            Ds.W(Si, Dx);
            Ds.W((Si + 2) & 0xFFFF, Bx);
        }
    }

    // ------------------------------------------------------------------
    // 017E:43F7 — parse the selected block's placement header.
    // ------------------------------------------------------------------

    private void Port43F7()
    {
        SceneSystem.HotSpot = "Port43F7";
        CountFamily("43F7");
        Ax = (ushort)(Ax & 0x00FF);
        Ds.W(0x5487, Ax);
        Ds.W(0x5497, Dx);
        Ds.W(0x5499, Bx);
        Ds.W(0x549B, Bp);
        Ds.W(0x549D, Cx);
        Ds.W(0x549F, 0);
        Ds.W(0x54A1, 0);
        FetchSetElement(Ax);
        EsSeg = Heap.DsSegment;

        Si = Ds.W(0x5FD7);
        Bx = BlockPage.W(Si);
        Si = (ushort)(Si + BlockPage.W((Bx + Si - 2) & 0xFFFF));
        Di = 0x5489;                                    // set but unused by target
        Si = (ushort)(Si + 4);
        Dx = BlockPage.W(Si);
        Si = (ushort)(Si + 2);
        Bx = BlockPage.W(Si);
        Si = (ushort)(Si + 2);
        Ax = (ushort)(BlockPage.W(Si) - Dx);
        Si = (ushort)(Si + 2);
        Ds.W(0x54A3, Ax);
        Ax = (ushort)(BlockPage.W(Si) - Bx);
        Si = (ushort)(Si + 2);
        Ds.W(0x54A5, Ax);
        Ds.W(0x5495, (ushort)(Si + 2));
        Si = (ushort)(Si + BlockPage.W(Si));
        Ax = 0x0031;
        AlByte = AhByte;                                // 43??: mov al,ah
        AhByte = 0;
        Ax = (ushort)(Ax << 1);
        Bp = Ax;
        Si = (ushort)(Si + BlockPage.W((Bp + Si) & 0xFFFF));
        Ds.W(0x5491, Si);
        Ds.W(0x5493, Si);                               // target stores the same value twice
    }

    // ------------------------------------------------------------------
    // 017E:8904 / 48AB — pattern placement helpers.
    // ------------------------------------------------------------------

    private void Port8904()
    {
        SceneSystem.HotSpot = "Port8904";
        CountFamily("8904");
        ushort savedDx = Dx;
        ResolveOffset895D();
        Dx = savedDx;                                   // caller consumes DI, not MUL's DX
        AlByte = EsPage.B(Di);
    }

    private void Port48AB()
    {
        SceneSystem.HotSpot = "Port48AB";
        CountFamily("48AB");
        Ax = (ushort)((Ax & 0x000F) << 1);
        Bx = Ax;
        Ax = Ds.W((Bx + 0x200E) & 0xFFFF);
        Ds.W(0x202E, Ax);
    }

    // ------------------------------------------------------------------
    // 017E:3369 / 3392 — block-selection gate.
    // ------------------------------------------------------------------

    private void Port3369()
    {
        SceneSystem.HotSpot = "Port3369";
        CountFamily("3369");
        if (Ds.B(0x1FC8) != 0)
        {
            Ds.B(0x1FC8, (byte)(Ds.B(0x1FC8) - 1));
            Carry = false;
            return;                                     // 336E -> 3363
        }

        AlByte = (byte)(Ds.B(0x11D0) + 0x20);
        bool highBit = (AlByte & 0x40) != 0;
        Cx = 1;
        Ax = 8;
        if (highBit)
        {
            (Ax, Cx) = (Cx, Ax);                        // 337F: xchg ax,cx
        }
        Seam("893E", 0x893E);

        Cx = 8;
        while (Cx != 0)
        {
            AlByte = Ds.B(Si);
            Si = (ushort)(Si + 1);
            if ((AlByte & 0x40) != 0)
            {
                if (BlockB3392())
                {
                    Carry = true;
                    return;
                }
                Si = (ushort)(Si + 2);                  // 33DF..33E1 -> 338B
            }
            else
            {
                Si = (ushort)(Si + 2);                  // 338B: add si,2
            }
            Cx = (ushort)(Cx - 1);
        }
        Carry = false;
    }

    private bool BlockB3392()
    {
        ushort savedSi = Si, savedCx = Cx;
        Di = Ds.W(Si);                                  // 3392: mov di,[si]
        SearchEntry323A();
        // SearchEntry323A leaves ZF=1 on both exits; the target's JNZ is dead.
        if ((Ds.B((Si + 0x0A) & 0xFFFF) & 0x80) != 0)
        {
            AlByte = Ds.B(0x0026);
            if (AlByte < Ds.B((Si + 0x0B) & 0xFFFF)) return BlockBFail(savedSi, savedCx);
        }

        Di = Si;
        Div4A84();
        if (Carry) return BlockBFail(savedSi, savedCx);
        AlByte = (byte)(AlByte - Ds.B(0x11D0));
        AlByte = (byte)(AlByte + 0x20);
        if (AlByte >= 0x40) return BlockBFail(savedSi, savedCx);
        AlByte = (byte)(AlByte - 0x20);
        Ax = (ushort)(SInt16)(sbyte)AlByte;              // 33BC: cbw
        Ax = (ushort)(Ax << 5);
        Ds.W(0x1FC6, Ax);
        Ax = 0;
        CharClassDepth52AF();
        Bx = 0x2009;
        AlByte = Ds.B((Bx + AlByte) & 0xFFFF);          // 33D2: xlatb
        Ds.W(0x1FC4, Ax);
        Si = savedSi;
        Cx = savedCx;
        Ds.B(0x1FC8, 6);
        Carry = true;
        return true;
    }

    private bool BlockBFail(ushort savedSi, ushort savedCx)
    {
        Si = savedSi;
        Cx = savedCx;
        return false;
    }

    // ------------------------------------------------------------------
    // 017E:5247 / 52A2 — ring-entry walk and depth accumulator.
    // ------------------------------------------------------------------

    private void Port5247()
    {
        SceneSystem.HotSpot = "Port5247";
        CountFamily("5247");
        AlByte = Ds.B(0x51F2);
        if ((sbyte)AlByte < 0)
        {
            ushort savedAx = Ax;
            Seam("567E", 0x567E);
            Ax = savedAx;
        }
        Di = 0x5201;
        AlByte = (byte)(AlByte & 0x40);
        if ((AlByte & 0x40) != 0)
        {
            Di = (ushort)(Di - 6);
            while (true)
            {
                Di = (ushort)(Di + 6);
                if (Ds.W(Di) == 0) break;
                if ((Ds.B((Di + 5) & 0xFFFF) & AlByte) != 0) break;
            }
        }

        Si = 0x00D5;
        while (true)
        {
            if (Ds.W(Si) == 0xFFFF)
            {
                Ds.W(Di, 0);
                return;
            }
            if ((Ds.B((Si + 0x0A) & 0xFFFF) & 0x80) != 0)
            {
                Si = (ushort)(Si + 0x1D);
                continue;
            }

            Carry = Check5625();
            if (Carry)
            {
                Si = (ushort)(Si + 0x1D);
                continue;
            }
            Ds.W(Di, Si);
            Ds.W((Di + 2) & 0xFFFF, Dx);
            BhByte = Ds.B(0x51F2);
            Ds.W((Di + 4) & 0xFFFF, Bx);
            BhByte = 0;                                 // 017E:5289 xor BH,BH
            SeamFn52A2();
            ushort savedSi = Si, savedDi = Di;
            Dispatch96A5();                             // 017E:5290 call 017E:96A5
            Di = savedDi;                              // 017E:5293 pop DI
            Si = savedSi;                              // 017E:5294 pop SI
            Di = (ushort)(Di + 6);
            Si = (ushort)(Si + 0x1D);
        }
    }

    private void SeamFn52A2()
    {
        Ax = 0x39;
        if ((Ds.B(0x51F2) & 0x80) != 0) Ax = 0x7A;
        CharClassDepth52AF();
    }

    // ------------------------------------------------------------------
    // 017E:48BA / 48CD / 48E2 — LCG-based placement choices.
    // ------------------------------------------------------------------

    private void Lcg48BA()
    {
        SceneSystem.HotSpot = "Lcg48BA";
        CountFamily("48BA");
        LcgStep();
        Ax = (ushort)(Ax & 0x0007);
    }

    private void Lcg48CD()
    {
        SceneSystem.HotSpot = "Lcg48CD";
        CountFamily("48CD");
        LcgStep();
        Ax = (ushort)(Ax & 0x0003);
        AlByte = (byte)(AlByte + 8);
    }

    private void Lcg48E2()
    {
        SceneSystem.HotSpot = "Lcg48E2";
        CountFamily("48E2");
        do
        {
            LcgStep();
            Ax = (ushort)(Ax & 0x000F);
        } while (AlByte > 0x0B);
    }

    private void LcgStep()
    {
        uint product = 0xE56D * (uint)Ds.W(0x1FB9);
        Ax = (ushort)(product + 1);
        Ds.W(0x1FB9, Ax);
        AlByte = AhByte;
    }
}
