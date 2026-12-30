// Faithful port of 1CFC:39AE — the LFSR textured fill run reached through far
// table slot 0x4494 (the 017E FixedPointScriptStep LOOP3/LOOP4 passes).
//
// Live capstone disassembly of live_1cfc.bin (file offset == 1CFC offset),
// re-verified 2026-12-30:
//
//   39AE push ax            ; save seed
//   39AF push di            ; save stride
//   39B0 call 0BB3          ; DI = ScreenOffsetFromCoords(BX=x, DX=y, [0198])
//   39B3 pop  bx            ; BX = stride (the pushed DI)
//   39B4 mov  dx, ax        ; dxAcc = seed (0BB3 preserves AX)
//   39B6 shr  bp, 1         ; loop top: CF = old bit0 of the mask
//   39B8 jae  39BC          ;   bit0==0 -> skip the tap XOR
//   39BA xor  bp, si        ;   LFSR tap
//   39BC mov  ax, bp
//   39BE and  ax, 3
//   39C1 dec  ax            ; (bp&3)-1 (16-bit: 0 -> 0xFFFF)
//   39C2 add  al, dh        ; + high byte of the value accumulator
//   39C4 stosb es:[di], al  ; store; DI += DF? -1 : +1
//   39C5 add  dx, bx        ; dxAcc += stride
//   39C7 loop 39B6          ; literal 8086 LOOP: body; dec cx; jnz
//   39C9 pop  ax            ; AX = seed
//   39CA retf
//
// The body executes exactly CX times for CX in 1..65535 (CX=0 would run
// 65536 times under literal LOOP; the 017E callers skip the call whenever the
// span arithmetic yields 0, so that case is unreachable from the demo).
//
// ES is staged to [5FF0]=0x30D4 by the caller, so stores route through
// EsStore into the heap window — NOT the VGA plane.
using System;
using DuneRepro.Engine.Runtime;

namespace DuneRepro.Engine.Video;

/// <summary>Exit register state of a 39AE LFSR run (for the bridge to write
/// back into the scene register file).</summary>
public readonly struct LfsrResult
{
    public readonly ushort Ax, Bx, Cx, Dx, Di, Bp;
    public LfsrResult(ushort ax, ushort bx, ushort cx, ushort dx, ushort di, ushort bp)
    {
        Ax = ax; Bx = bx; Cx = cx; Dx = dx; Di = di; Bp = bp;
    }
}

public static class LfsrFill
{
    /// <summary>
    /// Run 1CFC:39AE.
    /// </summary>
    /// <param name="store">ES:[DI] store sink (resolves the live ES segment).</param>
    /// <param name="g">1CFC globals: reads <see cref="CsGlobals.Word0198"/> and
    /// <see cref="CsGlobals.DirectionFlag"/>.</param>
    /// <param name="seed">Entry AX (also the initial DX value accumulator).</param>
    /// <param name="x">Entry BX = W2+i (column coordinate for 0BB3).</param>
    /// <param name="y">Entry DX = the ordered min/max buffer word (row coord).</param>
    /// <param name="count">Entry CX = span+1 (literal LOOP count).</param>
    /// <param name="tap">Entry SI = the LFSR tap mask ([3AD1]).</param>
    /// <param name="stride">Entry DI = the value-accumulator stride ([3ACD]).</param>
    /// <param name="maskSeed">Entry BP = the initial LFSR mask (0 or 1); the
    /// evolved final mask is returned in <see cref="LfsrResult.Bp"/>.</param>
    public static LfsrResult Run(EsStore store, CsGlobals g,
        ushort seed, ushort x, ushort y, ushort count,
        ushort tap, ushort stride, ushort maskSeed)
    {
        // 39B0 call 0BB3 — the start offset is computed ONCE from the entry
        // coordinates and the CS:[0198] screen base.
        int di = Blitter.ScreenOffsetFromCoords(x, y, g.Word0198) & 0xFFFF;

        ushort bp = maskSeed;
        ushort dx = seed;                 // 39B4 mov dx,ax
        int cx = count & 0xFFFF;

        while (true)
        {
            bool oldBit0 = (bp & 0x0001) != 0;   // 39B6 shr bp,1 (CF=old bit0)
            bp = (ushort)(bp >> 1);
            if (oldBit0)                          // 39B8 jae skips only the XOR
            {
                bp = (ushort)(bp ^ tap);          // 39BA xor bp,si
            }

            int ax = (bp & 0x0003);
            ax = (ax - 1) & 0xFFFF;               // 39C1 dec ax (16-bit)
            byte dh = (byte)((dx >> 8) & 0xFF);
            byte fill = (byte)(((ax & 0x00FF) + dh) & 0xFF); // 39C2 add al,dh

            store.Store(di, fill);                // 39C4 stosb ES:[DI]
            di = (di + (g.DirectionFlag ? -1 : 1)) & 0xFFFF;

            dx = (ushort)((dx + stride) & 0xFFFF); // 39C5 add dx,bx (BX=stride)

            cx = (cx - 1) & 0xFFFF;               // 39C7 loop
            if (cx == 0) break;
        }

        // 39C9 pop ax restores the seed; BX=stride; CX=0; DX=seed+n*stride;
        // DI=start+n*(±1); BP=final mask.
        return new LfsrResult(seed, stride, 0, dx, (ushort)di, bp);
    }
}
