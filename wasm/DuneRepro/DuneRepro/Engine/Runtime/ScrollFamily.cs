// Scrollbox / parallax family — the scrolling text effects inside scene blocks.
//
// Ground truth (asm-re\10_tile.asm; addresses are 017E segment offsets, file
// offset = segment + 0x200):
//
//   A5CA  scheduler removal scan — ALREADY ported as Scheduler.RemoveById
//         (Core\Scheduler.cs); callers go through SchedulerRemoveHook, so the
//         last stale Seam("A5CA") call site (SceneCursor TeardownTail7DF2)
//         now dispatches SchedulerRemoveScenePump().
//   A6D5  scrollbox tail: if byte[6010] >= 0 bare ret; else inc byte[6010]
//         and tail-jmp into A738.
//   A6E2  scrollbox driver: rate-gated box test against the scroll descriptor
//         at DS:SI; on "still inside" advances and feeds A91A -> A720.
//   A720  rate limiter — already ported as HelperA720 (SceneSystem.cs); the
//         only new caller is A6E2's A91A path.
//   A738  guarded dispatch: byte[600F] gate; body runs only when the pre-inc
//         byte was 0xFF; publishes 5FFF/6001 into 600B/600D, SI=[3C12],
//         call far [4410]; pushes restore every GPR around it.
//
// Far slots resolved via the live Spice86 MCP oracle (2026-12 segment):
//   0x4410 -> 1CFC veneer 0109 -> impl 1CFC:156F (scroll-window clamp:
//            DX -= [SI+0], BX -= [SI+2], both clamped at 0; CX = 0x10 or
//            0xC8-BX clamped; publishes CS:[0181..0189] window params, then
//            a per-row masked word copy out of the ES=0xA000 video page).
//   0x4414 -> 1CFC veneer 010C -> impl 1CFC:1627 (push all; BP=CS:[0181],
//            BX=CS:[0183], DX=CS:[0185]; ES=DS=0xA000, SI=0xFA00, DI=BP,
//            CX=BX; rep movsb; row stride 0x140, DX rows; pop all; ret far).
//   Both stay honest far seams this tranche (Seam("far", slot) counts and
//   continues); the real ports land with the ES=0xA000 memory-model tranche.
//
// Memory-map convention: the 0x5FFF..0x6010 globals live in the DS window
// (DsPage), same as every other runtime global.
using System;

namespace DuneRepro.Engine.Runtime;

public sealed partial class SceneSystem
{
    /// <summary>Segment 0xA6D5 (file 0xA8D5) — scrollbox tail.</summary>
    private void ScrollboxTailA6D5()
    {
        SceneSystem.HotSpot = "ScrollboxTailA6D5";
        if ((sbyte)Ds.B(0x6010) >= 0) return;          // A6D5..A6D9: cmp byte [6010],0 / jns — bare ret (A919)
        Ds.B(0x6010, (byte)(Ds.B(0x6010) + 1));        // A6DC: inc byte [6010] — 8-bit wrap
        GuardedDispatchA738();                           // A6E0: jmp A738
    }

    /// <summary>Segment 0xA6E2 (file 0xA8E2) — scrollbox driver.</summary>
    private void ScrollboxDriverA6E2()
    {
        SceneSystem.HotSpot = "ScrollboxDriverA6E2";
        if ((sbyte)Ds.B(0x600F) < 0) return;            // A6E2..A6E7: cmp byte [600f],0 / js — bare ret, nothing pushed yet
        // A6E9/A6EA: push bx; push dx — both exits net-restore BX/DX.
        ushort p = Ds.W(0x3C12);                          // A6EB: mov bx,[3c12] — descriptor pointer
        // A6EF/A6F3: mov dx,[600b]; sub dx,[bx]
        ushort dx = (ushort)(Ds.W(0x600B) - Ds.W(p));
        // A6F5/A6F8/A6FA: mov bx,[bx+2]; neg bx; add bx,[600d]
        ushort bx = (ushort)(Ds.W(0x600D) - Ds.W((ushort)(p + 2)));
        // Box test vs the scroll descriptor at DS:SI (all SIGNED, jge/jle).
        if ((short)dx >= (short)Ds.W((ushort)(Si + 4))) return;   // A6FE..A901: cmp dx,[si+4] / jge A917
        if ((short)bx >= (short)Ds.W((ushort)(Si + 6))) return;   // A903..A906: cmp bx,[si+6] / jge A917
        dx = (ushort)(dx + 0x10);                             // A908: add dx,0x10
        if ((short)dx <= (short)Ds.W(Si)) return;                // A90B..A90D: cmp dx,[si] / jle A917
        bx = (ushort)(bx + 0x10);                             // A90F: add bx,0x10
        if ((short)bx > (short)Ds.W((ushort)(Si + 2)))            // A912..A915: cmp bx,[si+2] / jg A91A
        {
            // A91A: pop dx; pop bx; dec byte [6010] — falls into A720.
            Ds.B(0x6010, (byte)(Ds.B(0x6010) - 1));
            HelperA720();
        }
        // else / A917: pop dx; pop bx; ret — BX/DX net-restored.
    }

    /// <summary>Segment 0xA738 (file 0xA938) — guarded dispatch around far [4410].</summary>
    private void GuardedDispatchA738()
    {
        SceneSystem.HotSpot = "GuardedDispatchA738";
        Ds.B(0x600F, (byte)(Ds.B(0x600F) + 1));        // A938: inc byte [600f] — 8-bit wrap
        byte now = Ds.B(0x600F);
        if ((sbyte)now < 0) return;                      // A93C: js A966 — ret, byte stays incremented
        if (now != 0)                                     // A93E: jne A967 — result != 0: restore + ret
        {
            Ds.B(0x600F, (byte)(now - 1)); // A967: dec byte [600f]
            return;
        }
        // Body runs only when the pre-inc byte was 0xFF (inc wrapped to 0).
        // A940..A946: push ax; push bx; push cx; push dx; push si; push di; push bp
        // A947/A94B: mov dx,[5fff]; mov bx,[6001]
        ushort savedAx = Ax, savedBx = Bx, savedCx = Cx, savedDx = Dx;
        ushort savedSi = Si, savedDi = Di, savedBp = Bp;
        Dx = Ds.W(0x5FFF);
        Bx = Ds.W(0x6001);
        Ds.W(0x600B, Dx);                             // A94F: mov [600b],dx
        Ds.W(0x600D, Bx);                             // A953: mov [600d],bx
        Si = Ds.W(0x3C12);                            // A957: mov si,[3c12]
        FarCall(0x4410);                                 // A95B: call far [4410] -> 1CFC:0109 -> 1CFC:156F
        // A95F..A965: pop bp; pop di; pop si; pop dx; pop cx; pop bx; pop ax
        Bp = savedBp; Di = savedDi; Si = savedSi; Dx = savedDx; Cx = savedCx; Bx = savedBx; Ax = savedAx;
        // A966: ret — every GPR net-restored at the boundary.
    }
}