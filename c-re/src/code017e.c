/* code017e.c - tranche 1: target region 017E:0749-0x0A2C.
 *
 * This file ports the 24 Ghidra-listed functions of the main-loop cluster
 * (unknown_017E_0749 ... unknown_017E_0A22) plus the shared fall-through
 * blocks Ghidra marks with labels (0762, 0773, 07AC, 07CD, 0835, 0858,
 * 08AB, 08D5, 08FE, 0912, 0976, 09C6, 0A0C, 0A18, 0A1B, 0A1C).
 *
 * Conventions (see memmap.h):
 *  - f_017E_<offset> names match the target addresses exactly.
 *  - The target calls through far-pointer tables (DS:44xx) and passes
 *    arguments in registers (AX/BX/CX/DX/SI/BP). In this all-C
 *    reconstruction those become ordinary C calls; the register state at
 *    each call is recorded in the per-call comments.
 *  - Fall-through between target "functions" becomes an ordinary C call
 *    (behaviourally identical; the target's tail-jmp stack unwinding is
 *    not reproduced - noted where it matters).
 *  - Flag tests (je/jb/js/jae on callee-set flags) cannot be expressed in
 *    C; each such site carries a "finalise when <callee> is ported" note.
 */
#include "memmap.h"
#include "funcs.h"

/* ------------------------------------------------------------------ */
/* 017E:0749-07E6 - main demo event loop (unknown_017E_0749).        */
/*                                                                     */
/* Target flow per iteration:                                          */
/*   074C  AX=0x18; call far [4488]     ; dispatch (video/input init?) */
/*   0750  call A989; 0753 je 07CD      ; quit poll -> exit path        */
/*   0755  call far [44A8]               ; dispatch (no register setup) */
/*   0759  call 8499                                                 */
/*   075C  SI=0567; call 0810          ; point cursor at action table  */
/*   0762  call 080A; BX=AX; inc AX; jne 0773 ; 0xFFFF = end sentinel: */
/*         076A test [3EBF],0x40 -> jne exit, else jmp 0749 (restart)  */
/*   0773  call A92D; jb 07CD            ; keyboard poll -> exit path   */
/*   0778  call 07E7                     ; subsystem update             */
/*   077B  call far [44A8]                                              */
/*   077F  call 080A; BP=AX                                              */
/*   0784  call 93F9; [5410]&=0x7F; call 2BEB; call 080A; BX=AX;        */
/*   0794  call A92D; jb 07CD                                                 */
/*   0799  call 080A; or AX,AX; js 07AC  ; signed test skips next block      */
/*   07A0  BP=121C; call 944D; call 9439; call 2C7E                          */
/*   07AC  call 93E7; [5410]|=0x80; call A989; je 07CD                       */
/*   07B9  call 080A; clc; call AX       ; indirect near call through word */
/*   07BF  jb 07CD                                                                       */
/*   07C1  call 080A; or AX,AX; je 0762; call A924; jae 0762              */
/* Exit path 07CD: ES=[5FEE]; call far [4424]; falls into 07E7.            */
/*                                                                     */
/* Reconstruction notes:                                                */
/*  - The target's `call AX` at 07BD calls a NEAR routine whose CS offset */
/*    was fetched from the action table; here the table holds C function */
/*    pointers and the cast performs the same indirect call.              */
/*  - BX values fetched at 0765/0792 are live for callees in the target */
/*    (register convention); they are not passed here - restore fidelity */
/*    when 93F9/2BEB/A92D are ported with true signatures.               */
/* ------------------------------------------------------------------ */
void f_017E_0749(void)
{
loop_top:                           /* 0749 */
    fp_4488();                       /* 074C: target AX=0x18 before call */
    if (f_017E_A989(0, 0, 0))         /* 0750; target tests ZF (je 07CD) */
        goto exit_path;                /* 0753 */
    fp_44A8();                        /* 0755 */
    f_017E_8499(0, 0, 0);             /* 0759 */
    /* 075C: SI=0x0567 (target CS action-table offset) -> set cursor. */
    f_017E_0810((int)(unsigned)(void *)tbl_017E_0567);

sentinel:                              /* 0762 (Ghidra label) */
    {
        unsigned w = (unsigned)f_017E_080A();  /* 0762: fetch action word */
        /* 0765: mov BX,AX - BX live for callees at 0784/078C (convention;
         * not passed here, see file header). */
        /* 0767: inc AX; jne 0773 - the 0xFFFF end-of-table sentinel: */
        if ((w & 0xFFFFu) == 0xFFFFu) {
            if (g_3EBF & 0x40)            /* 076A: test byte [3EBF],0x40 */
                goto exit_path;            /* 076F: jne 07CD */
            goto loop_top;                 /* 0771: jmp 0749 (restart) */
        }
    }
    if (f_017E_A92D(0, 0, 0))         /* 0773; target tests CF (jb 07CD) */
        goto exit_path;                /* 0776 */
    f_017E_07E7();                     /* 0778: subsystem update (below) */
    fp_44A8();                          /* 077B */
    {
        unsigned w = (unsigned)f_017E_080A();  /* 077F */
        /* 0782: mov BP,AX - BP dead until overwritten at 07A0. */
        f_017E_93F9(0, 0, 0);                /* 0784 */
        g_5410 &= 0x7F;                       /* 0787: and byte [5410],0x7F */
        f_017E_2BEB(0, 0, 0);                  /* 078C */
        w = (unsigned)f_017E_080A();   /* 078F: second fetch */
        /* 0792: mov BX,AX - see 0765 note. */
        if (f_017E_A92D(0, 0, 0))     /* 0794; target tests CF (jb 07CD) */
            goto exit_path;            /* 0797 */
        /* 0799: fetch; 079C or AX,AX; 079E js 07AC - signed test:
         * negative word skips the BP=0x121C block. */
        if ((w & 0x8000u) == 0) {
            /* 07A0: target BP=0x121C (data address, register convention) */
            f_017E_944D(0x121C, 0, 0);  /* 07A3 */
            f_017E_9439(0, 0, 0);        /* 07A6 */
            f_017E_2C7E(0, 0, 0);         /* 07A9 */
        }
    }
    f_017E_93E7(0, 0, 0);             /* 07AC */
    g_5410 |= 0x80;                    /* 07AF: or byte [5410],0x80 */
    if (f_017E_A989(0, 0, 0))         /* 07B4; target tests ZF (je 07CD) */
        goto exit_path;                /* 07B7 */
    {
        unsigned w = (unsigned)f_017E_080A();  /* 07B9 */
        /* 07BC: clc; 07BD: call AX - target makes an indirect NEAR call
         * through the fetched table word. Here the table holds C function
         * pointers; the cast performs the same call. The target then tests
         * CF (jb 07CD) - finalise when the callee is ported. */
        {
            slot_fn fn = (slot_fn)(unsigned)w;
            fn();
        }
    }
    {
        unsigned w = (unsigned)f_017E_080A();  /* 07C1 */
        /* 07C4: or AX,AX; 07C6: je 0762 - zero word re-enters sentinel. */
        if (w == 0)
            goto sentinel;
        f_017E_A924(0, 0, 0);           /* 07C8 */
        /* 07CB: jae 0762 - target: CF clear -> refetch at sentinel;
         * CF set -> fall through to exit path. Flag test not expressible
         * in C; finalise when f_017E_A924 is ported. */
        goto sentinel;
    }

exit_path:                           /* 07CD (Ghidra label) */
    /* 07CD: mov ES,[5FEE]; call far [4424]. The ES load has no C
     * equivalent here (the slot stub aborts anyway); the real handler
     * tranche must reproduce the ES override. */
    fp_4424();
    /* 07E7 falls through from 07CD in the target; here an ordinary call.
     * Target: 07E7 ends in a tail jmp to A5CA which unwinds this frame -
     * f_017E_07E7 below calls the A5CA stub (which exits). */
    f_017E_07E7();
}

/* ------------------------------------------------------------------ */
/* 017E:07E7-0809 - subsystem update + callback registration.          */
/*   07E7 call 2BEB; 07EA call 8D11; 07ED call 0D47; 07F0 call 7C9B; */
/*   07F3 [51E1]=0; 07F8 SI=0896; call A5CA; 07FE SI=0C4F; call A5CA; */
/*   0804 SI=09F1; tail jmp A5CA (0807).                               */
/* The three SI values are callback addresses registered via A5CA:       */
/* 0896/0C4F/09F1 are target CS offsets; here they are C function       */
/* pointers (0C4F is unported -> its stub's address is registered).      */
/* ------------------------------------------------------------------ */
void f_017E_07E7(void)
{
    f_017E_2BEB(0, 0, 0);               /* 07E7 */
    f_017E_8D11(0, 0, 0);               /* 07EA */
    f_017E_0D47(0, 0, 0);               /* 07ED */
    f_017E_7C9B(0, 0, 0);               /* 07F0 */
    g_51E1 = 0;                          /* 07F3 */
    /* 07F8/07FB: target SI=0x0896 (callback address) -> A5CA. */
    f_017E_A5CA((int)CSOFF(f_017E_0896), 0, 0);
    /* 07FE/0801: target SI=0x0C4F. */
    f_017E_A5CA((int)CSOFF(f_017E_0C4F), 0, 0);
    /* 0804/0807: target SI=0x09F1; tail jmp A5CA (unwinds this frame). */
    f_017E_A5CA((int)CSOFF(f_017E_09F1), 0, 0);
}

/* ------------------------------------------------------------------ */
/* 017E:080A - fetch a word from the table the cursor points at, and   */
/* advance the cursor. Target: mov SI,[547D]; lods AX,word ptr CS:[SI] */
/* (lods advances SI by 2); falls through into 0810 which stores the    */
/* advanced cursor. Here the cursor (g_547D) holds a near pointer value */
/* instead of a CS offset.                                              */
/* ------------------------------------------------------------------ */
int f_017E_080A(void)
{
    unsigned short off = g_547D;
    g_547D = (unsigned short)(off + 2);   /* lods: SI += 2 */
    return *(const unsigned short *)(const void *)(unsigned short)off;
}

/* ------------------------------------------------------------------ */
/* 017E:0810 - set the table cursor (target: mov [547D],SI; ret).     */
/* Called with SI = target CS table offset (e.g. 0x0567); here the      */
/* argument is the near pointer value of the table.                      */
/* ------------------------------------------------------------------ */
void f_017E_0810(int off)
{
    g_547D = (unsigned short)off;
}

/* ------------------------------------------------------------------ */
/* 017E:0858 (Ghidra label, shared block) - AX=0x2D; call 94A7;      */
/* tail jmp 9580. Reached by fall-through from 0847 (SI=0x14B4) and    */
/* 084F (SI=0x14C2); the SI value is the argument 9580 sees (register  */
/* convention) - passed here as stub arg a1.                            */
/* ------------------------------------------------------------------ */
static void scene_0858_tail(int si)
{
    f_017E_94A7(0x2D, 0, 0);            /* 0858 */
    f_017E_9580(si, 0, 0);              /* 085E: tail jmp */
}

/* 017E:081B-0829 - scene helper: 940F; 94A7(0x36); SI=0x1572;        */
/* tail jmp 9580.                                                          */
void f_017E_081B(void)
{
    f_017E_940F(0, 0, 0);               /* 081B */
    f_017E_94A7(0x36, 0, 0);             /* 081E/0821: AX=0x36 */
    f_017E_9580(0x1572, 0, 0);           /* 0824/0827: SI=0x1572, tail jmp */
}

/* 017E:082A-0846 - scene helper: 940F; 94A7(0x36); 10-iteration draw */
/* loop (Ghidra label 0835 = loop head): BX=2, DX=0x6C, push counter,  */
/* call 9594, pop, inc, cmp 10, jb. The push/pop preserves the counter  */
/* across the call; in C the loop variable simply persists.               */
void f_017E_082A(void)
{
    int i;
    f_017E_940F(0, 0, 0);               /* 082A */
    f_017E_94A7(0x36, 0, 0);             /* 082D/0830: AX=0x36 */
    for (i = 0; i < 10; ++i) {           /* 0833-0844: AX=0..9 */
        /* 0835: target BX=2, DX=0x6C; push AX; call 9594; pop AX */
        f_017E_9594(i, 2, 0x6C);
    }
}

/* 017E:0847-084D - scene helper: 940F; SI=0x14B4; jmp short 0858. */
void f_017E_0847(void)
{
    f_017E_940F(0, 0, 0);               /* 0847 */
    scene_0858_tail(0x14B4);              /* 084A: SI=0x14B4 */
}

/* 017E:084F-0857 - scene helper: 83C7; 940F; SI=0x14C2; falls into 0858. */
void f_017E_084F(void)
{
    f_017E_83C7(0, 0, 0);               /* 084F */
    f_017E_940F(0, 0, 0);               /* 0852 */
    scene_0858_tail(0x14C2);              /* 0855: SI=0x14C2 */
}

/* 017E:0861-086C - scene helper: AX=0x2D; call 94A7; SI=0x14A0;      */
/* tail jmp 9580. Same shape as 0858 but sets SI itself, after the call. */
void f_017E_0861(void)
{
    f_017E_94A7(0x2D, 0, 0);             /* 0861/0864 */
    f_017E_9580(0x14A0, 0, 0);           /* 0867/086A: SI=0x14A0, tail jmp */
}

/* 017E:086D-0895 - scene setup + register the countdown handler.      */
/*   086D AX=0x2D; call 94A7; BX=02A6; CX=0C; call far [44A4];        */
/*   SI=0896; BP=0C; call A590; [51E1]=0x1E; DX=0; BX=0x32; AX=5;    */
/*   tail jmp 9594.                                                       */
void f_017E_086D(void)
{
    f_017E_94A7(0x2D, 0, 0);             /* 086D/0870 */
    /* 0873/0876: BX=0x02A6, CX=0x000C before the far call (convention) */
    fp_44A4();                            /* 0879 */
    /* 087D/0880: target SI=0x0896 (callback address), BP=0x000C */
    f_017E_A590((int)CSOFF(f_017E_0896), 0x000C, 0);
    g_51E1 = 0x1E;                        /* 0886 */
    /* 088B-0890: target DX=0, BX=0x32, AX=5; tail jmp 9594 */
    f_017E_9594(5, 0x32, 0);             /* 0893 */
}

/* 017E:0896-08AB - countdown tick. THE byte-identity experiment         */
/* function: target bytes are mov BX,02A6 / mov CX,000C / mov AL,[51E1] / */
/* or AL,AL / jle / call far [44A0] / dec byte [51E1] / ret. The BX/CX  */
/* stores are dead in the target (never read before being overwritten);  */
/* OWCC cannot be made to emit them - see memmap.h.                      */
void f_017E_0896(void)
{
    /* 0896/0899: mov BX,02A6; mov CX,000C - dead stores in target */
    /* 089C-08A1: or AL,AL; jle - signed test of [51E1] */
    if (g_51E1 > 0) {
        fp_44A0();                      /* 08A3: target BX=02A6,CX=0C */
        --g_51E1;                        /* 08A7: dec byte [51E1] */
    }
}

/* 017E:08AC-08BB - wait-for-key outer loop.                           */
/*   08AC AX=0xC; call A8D6; jb 08AB (early return - shares 0896's ret); */
/*   loop while [51E1] > 0 (signed); else tail jmp 400E.                  */
void f_017E_08AC(void)
{
    for (;;) {
        /* 08AC/08AF: target AX=0x000C; call A8D6; tests CF (jb). */
        if (f_017E_A8D6(0x000C, 0, 0))
            return;                      /* 08B2: jb short 08AB = 0896's ret */
        /* 08B4/08B9: cmp byte [51E1],0; jg - loop while > 0 (signed) */
        if (g_51E1 <= 0)
            break;
    }
    f_017E_400E(0, 0, 0);              /* 08BB: tail jmp */
}

/* 017E:08BE-08D2 - 9C83 + 099E scene + tail jmp 0913.                  */
void f_017E_08BE(void)
{
    f_017E_9C83(0, 0, 0);              /* 08BE */
    /* 08C1-08CA: target AX=0x112, BX=0xAA, DX=0xDC, CX=8 - these flow
     * through 099E into its first callee 2AA3 (register convention).
     * Finalise signatures when 2AA3 is ported. */
    f_017E_099E();                       /* 08CD */
    f_017E_0913();                        /* 08D0: tail jmp */
}

/* 017E:08D3-0912 - 33x callback dispatch + 6x 9BDC loop.                */
/*   08D3: xor CX,CX (Ghidra label 08D5 = loop head).                     */
/*   Loop 08D5: push CX; BP=0x0915 (callback address); AX=0x10; call     */
/*   AFA0; pop CX; jb 0912 (CF exits); inc CX; cmp CL,0x21; jb 08D5.    */
/*   Then: AX=0x10; call A8D6; jb 0912; [5FFC]=0x10;                     */
/*   BP=1; DX=0xA0; BX=0x4F; loop 08FE: push BP; call 9BDC; pop BP;     */
/*   inc BP; cmp BP,7; jb 08FE (6 iterations, BP=1..6);                    */
/*   [5FFC]=1; call 9BDC; clc; ret.                                        */
void f_017E_08D3(void)
{
    unsigned char cx;
    for (cx = 0; cx < 0x21; ++cx) {  /* 08D3/08E2/08E3/08E6 */
        /* 08D6: target BP=0x0915 (callback address), AX=0x10; AFA0 sets
         * CF -> loop exits (jb 0912). */
        if (f_017E_AFA0((int)CSOFF(f_017E_0915), 0x10, 0))
            return;                   /* 08E0: jb short 0912 (ret) */
    }
    /* 08E8: target AX=0x10; call A8D6; jb 0912 */
    if (f_017E_A8D6(0x10, 0, 0))
        return;                       /* 08EE */
    g_5FFC = 0x10;                    /* 08F0 */
    /* 08F5-0907: target BP=1..6 loop; push BP/call 9BDC/pop BP preserves
     * BP across the call; BX=0x4F, DX=0xA0 set once before the loop and
     * live for every call (register convention). */
    for (cx = 1; cx < 7; ++cx) {       /* 08F5/0903/0904/0907 */
        f_017E_9BDC((int)cx, 0x4F, 0xA0);  /* 08FF */
    }
    g_5FFC = 1;                        /* 0909 */
    /* 090E: call 9BDC - target register state at this point: BP=7 (loop
     * exit), BX=0x4F, DX=0xA0. */
    f_017E_9BDC(7, 0x4F, 0xA0);
    /* 0911: clc; 0912: ret - no C equivalent needed. */
}

/* ------------------------------------------------------------------ */
/* 017E:0913/0915 - projection/positioning math body.                   */
/*                                                                      */
/* The body (0915-099B) is entered two ways in the target:               */
/*  - 0913: xor CX,CX then fall through (entry from 08BE/08D0 tail jmps); */
/*  - 0915: entered directly as a callback (BP=0x0915 passed to AFA0 at */
/*    08D6) - CX at entry is then the callback caller's value.           */
/* The CX-at-entry contract is resolved when f_017E_AFA0 is ported;      */
/* until then both entries pass 0.                                       */
/*                                                                      */
/* The target's push/pop stack dance (P1..P7 below) is balanced within    */
/* the body and collapses to local variables in C.                       */
/* ------------------------------------------------------------------ */
static void body_0915(unsigned cx_entry)
{
    unsigned cx;   /* CX at entry (P1/P2/P6/P7 traffic) */
    unsigned ax;   /* mul result>>1 (P2) */
    unsigned neg;  /* -ax (P3/P4/P7) */

    f_017E_94A7(0x2C, 0, 0);          /* 0915/0918: AX=0x2C */
    f_017E_509A(0, 0, 0);              /* 091B */
    f_017E_93E7(0, 0, 0);              /* 091E */

    /* 0921-0960 stack dance == locals:
     *   P1 push CX (entry)    -> pop AX @0925
     *   P2 push AX (=cx)      -> pop AX @0960
     *   P3 push DX (=-ax)     -> pop DX @094B
     *   P4 push DX (=-ax)     -> pop CX @095F
     *   P5 push DX (=neg*2)   -> pop DX @095E          */
    cx = cx_entry;                                  /* CX at entry */
    /* 0927: mul AL -> AX = cx * (cx & 0xFF) (mod 2^16); 0929: shr AX,1 */
    ax = (cx * (cx & 0xFFu)) >> 1;
    /* 092B/092D: mov DX,AX; neg DX */
    neg = (unsigned)(0 - (int)ax);

    /* 0930/0932: xor BX,BX; xor AX,AX - then three register-convention
     * draw calls; stub args record (AX,BX,DX) at each call: */
    f_017E_9665(0, 0, (int)neg);                    /* 0934: AX=0,BX=0,DX=neg */
    /* 0937: mov AX,1; 093A: add DX,0x130 */
    f_017E_9665(1, 0, (int)(neg + 0x130u));         /* 093E: AX=1,DX=neg+0x130 */
    /* 0941: mov AX,2; 0944: add DX,0x130 (again -> neg+0x260) */
    f_017E_966D(2, 0, (int)(neg + 0x260u));         /* 0948: AX=2,DX=neg+0x260 */

    /* 094B-0952: pop DX (=neg); push; shl 1; push; shl 1; add 0x45.
     * The 095B call sees DX = neg*4 + 0x45; AX=0x24, BX=0x4E. */
    {
        unsigned dx = (neg * 4u) + 0x45u;        /* 0950/0952 */
        f_017E_96A5(0x24, 0x4E, (int)dx);       /* 0955-095B */
    }
    /* 095E-0960 pops: DX=neg*2 (P5), CX=neg (P4), AX=cx (P2) - all
     * already held in locals (neg, cx). */
    /* 0961/0962: push AX(cx), push CX(neg) == locals for the next block */
    /* 0963: add DX,0x3E2 -> DX = neg*2 + 0x3E2 */
    {
        unsigned dx = (neg * 2u) + 0x3E2u;       /* 0963 */
        /* 0967: cmp AX,0x14; ja 0976 - unsigned test of cx */
        if (cx <= 0x14u)
            /* 096C-0972: mov DX,AX; shl 1; shl 1; add 0xF2 -> cx*4+0xF2 */
            dx = (cx * 4u) + 0xF2u;
        /* 0976-097A: shr AX,1; shr AX,1; add AX,0x25 -> (cx>>2)+0x25 */
        {
            unsigned ax2 = ((cx >> 1) >> 1) + 0x25u;
            /* 097D: mov BX,0x67 */
            f_017E_96A5((int)ax2, 0x67, (int)dx); /* 0980 */
        }
    }
    /* 0983-0984 pops: DX=neg (P7), AX=cx (P6) - in locals. */
    /* 0985: neg DX -> -neg = ax; 0987-098B: shr DX,1 x4 -> ax>>4;
     * 098F: add DX,0x80. */
    {
        unsigned dx = ((ax >> 4) + 0x80u);       /* 0985-098F */
        /* 0993: add AL,3 -> AL=(cx+3)&0xFF, AH unchanged (AX=cx) */
        unsigned ax3 = (cx & 0xFF00u) | ((cx + 3u) & 0xFFu);
        /* 0995: mov BX,0x4F */
        f_017E_96A5((int)ax3, 0x4F, (int)dx);   /* 0998 */
    }
    f_017E_9836(0, 0, 0);                      /* 099B: tail jmp */
}

/* 017E:0913 - xor CX,CX entry into the body (fall-through). */
void f_017E_0913(void)
{
    body_0915(0);
}

/* 017E:0915 - body entry. The target also enters here directly as a
 * callback (BP=0x0915 -> AFA0); CX at entry is then the callback
 * caller's value, not necessarily 0 (see body_0915 note). */
void f_017E_0915(void)
{
    body_0915(0);
}

/* 017E:099E-09B9 - scene: [00CF]=2; 2AA3; 94A7(0x2D); 9594(AX=0,
 * BX=0x38,DX=0); tail jmp 97CD. The AX/BX/CX/DX values set by the
 * caller 08BE flow through here into 2AA3 (register convention). */
void f_017E_099E(void)
{
    g_00CF = 2;                       /* 099E */
    f_017E_2AA3(0, 0, 0);              /* 09A4 */
    f_017E_94A7(0x2D, 0, 0);           /* 09A7/09AA */
    /* 09AD-09B1: target AX=0, DX=0, BX=0x38 */
    f_017E_9594(0, 0x38, 0);           /* 09B4 */
    f_017E_97CD(0, 0, 0);              /* 09B7: tail jmp */
}

/* 017E:09BA-09D1 - scene: 94A7(0x30); SI=0x1516; call 9580 (NOT tail -
 * 09C6 follows); 94A7(0x2F); SI=0x14D6; tail jmp 9580. */
void f_017E_09BA(void)
{
    f_017E_94A7(0x30, 0, 0);           /* 09BA/09BD */
    f_017E_9580(0x1516, 0, 0);         /* 09C0/09C3: SI=0x1516 (call) */
    f_017E_94A7(0x2F, 0, 0);           /* 09C6/09C9 */
    f_017E_9580(0x14D6, 0, 0);         /* 09CC/09CF: SI=0x14D6, tail jmp */
}

/* 017E:09D2-09DE - fall-through chain; Ghidra lists entries at 09D2,
 * 09D4 and 09DF (09D4 is referenced as a callback address somewhere -
 * modelled as its own function). */
void f_017E_09D2(void)
{
    /* 09D2: mov BL,8 - BL=8 live for the callee (register convention) */
    f_017E_09D4();                      /* 09D4 falls through */
}

void f_017E_09D4(void)
{
    f_017E_09EB();                       /* 09D4 */
    f_017E_2BAB(0, 0, 0);                /* 09D7 */
    g_51E1 = 0;                           /* 09DA */
    f_017E_09DF();                        /* 09DF falls through */
}

/* 017E:09DF-09DE - scene: 94A7(0x2E); SI=0x14F0; tail jmp 9580. */
void f_017E_09DF(void)
{
    f_017E_94A7(0x2E, 0, 0);             /* 09DF/09E2 */
    f_017E_9580(0x14F0, 0, 0);           /* 09E5/09E8: SI=0x14F0, tail jmp */
}

/* 017E:09EB-09EE - AX=0x2E; tail jmp 2B97. */
void f_017E_09EB(void)
{
    f_017E_2B97(0x2E, 0, 0);             /* 09EB/09EE */
}

/* 017E:09F1-0A21 - countdown refresh / scene picker.
 *   09F1: cmp [51E1],0; jne 0A18 (-> call 2B48; ret)
 *   09F8: AL=[51E0]+1; ==0x0B -> 0A1C (AX=9; tail jmp 94A7)
 *         ==0x0E -> ret; AH=0x0A if AL==0x0D else 0x1E; [51E1]=AH;
 *   0A10: BL=AL (scene index, register convention); call 09EB; call 2BCB;
 *   fall into 0A18: call 2B48; ret.
 */
void f_017E_09F1(void)
{
    unsigned al;
    unsigned char ah;

    if (g_51E1 != 0) {                    /* 09F1/09F6: jne 0A18 */
        f_017E_2B48(0, 0, 0);              /* 0A18 */
        return;                             /* 0A1B: ret */
    }
    /* 09F8/09FB: mov AL,[51E0]; inc AX - AH=0 first, so AX=g_51E0+1
     * (AL wraps to 0 if g_51E0 was 0xFF; only AL is compared below). */
    al = (unsigned)g_51E0 + 1u;
    if ((al & 0xFFu) == 0x0Bu) {            /* 09FC/09FE */
        f_017E_94A7(9, 0, 0);               /* 0A1C/0A1F: AX=9; tail jmp */
        return;
    }
    if ((al & 0xFFu) == 0x0Eu)              /* 0A00/0A02 */
        return;                              /* -> 0A1B ret */
    ah = 0x0A;                                /* 0A04 */
    if ((al & 0xFFu) != 0x0Du)                /* 0A06-0A0A */
        ah = 0x1E;
    g_51E1 = (signed char)ah;                  /* 0A0C */
    /* 0A10: mov BL,AL - BL=scene index live for the callee (convention) */
    f_017E_09EB();                             /* 0A12 */
    f_017E_2BCB(0, 0, 0);                        /* 0A15 */
    f_017E_2B48(0, 0, 0);                        /* 0A18 (fall-through) */
}

/* 017E:0A22-0A2C - register the f_017E_09F1 callback with priority
 * BP=0x000D via A590; clc; ret. */
void f_017E_0A22(void)
{
    /* target: SI=0x09F1 (callback address), BP=0x000D */
    f_017E_A590((int)CSOFF(f_017E_09F1), 0x000D, 0);  /* 0A28 */
    /* 0A2B: clc; 0A2C: ret - no C equivalent needed. */
}
