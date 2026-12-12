/* stubs.c - reporting stubs for every target function not yet ported.
 *
 * Strategy (same as the Spice86 generator's FailAsUntested): each stub
 * prints its target address and exits, so a run of the reconstruction
 * walks the call tree and reports exactly which functions are still
 * unported. When a function is ported, its stub here is deleted and the
 * real definition moves into the code_*.c file for its region; call sites
 * keep their names (f_017E_<offset>) and only change argument lists when
 * the real signature is known.
 *
 * Stub args (a1,a2,a3) carry the target's register values at the call
 * site (AX/BX/CX/DX/SI/BP per the register convention - see the comment
 * at each call site in the code files). They are ignored here.
 */
#include <stdio.h>
#include <stdlib.h>
#include "funcs.h"

static int stub_hit(int off)
{
    printf("DUNEDEM-C: unported target function 017E:%04X - aborting.\r\n", off);
    exit(1);
    /* not reached */
}

static void stub_slot_hit(int off)
{
    printf("DUNEDEM-C: unported dispatch slot DS:%04X - aborting.\r\n", off);
    exit(1);
}

/* One-liner stub generator: STUB(A989) defines f_017E_A989 reporting 0xA989. */
#define STUB(off) \
    int f_017E_##off(int a1, int a2, int a3) \
    { (void)a1; (void)a2; (void)a3; return stub_hit(0x##off); }

/* Callees of the tranche-1 cluster (017E:0749-0x0A2C). Offsets verified
 * against the Spice86 Ghidra symbol list (unknown_017E_* / label entries). */
STUB(A989)  /* keyboard/quit poll - called at 0750, 07B4               */
STUB(8499)  /* called at 0759                                           */
STUB(A92D)  /* keyboard poll (CF test at 0776, 0797)                     */
STUB(93F9)  /* called at 0784                                              */
STUB(2BEB)  /* called at 078C, 07E7                                         */
STUB(944D)  /* called at 07A3 (BP=0x121C in target)                          */
STUB(9439)  /* called at 07A6                                                     */
STUB(2C7E)  /* called at 07A9                                                      */
STUB(93E7)  /* called at 07AC, 091E                                                   */
STUB(A924)  /* called at 07C8 (CF test at 07CB)                                        */
STUB(8D11)  /* called at 07EA                                                            */
STUB(0D47)  /* called at 07ED                                                                 */
STUB(7C9B)  /* called at 07F0                                                                      */
STUB(A5CA)  /* callback registrar - called at 07FB, 0801, 0807 (tail)                    */
STUB(A590)  /* callback registrar - called at 0883, 0A28                                   */
STUB(940F)  /* scene helper - called at 081B, 082A, 0847, 084F, 0852                     */
STUB(94A7)  /* scene helper - called at 0821, 0830, 0858, 0861, 086D, 0915, 09AA,
               09BD, 09C6, 09DF, 0A1F (tail)                                              */
STUB(9580)  /* scene helper - tail-jmp/call target with SI=data-offset argument */
STUB(9594)  /* draw-helper - called at 083C (loop), 0893 (tail), 09B4      */
STUB(9665)  /* register-convention draw call (AX,BX,DX)                          */
STUB(966D)  /* register-convention draw call (AX,BX,DX)                          */
STUB(96A5)  /* register-convention draw call (AX,BX,DX)                          */
STUB(9836)  /* tail-jmp target of the 0915 body                                 */
STUB(2AA3)  /* called at 09A4                                                          */
STUB(97CD)  /* tail-jmp target of 099E (Ghidra label entry)                    */
STUB(509A)  /* called at 091B                                                             */
STUB(9796)  /* called at 0922 (returns AX)                                    */
STUB(2BAB)  /* called at 09D7                                              */
STUB(2B97)  /* tail-jmp target of 09EB (Ghidra label entry)                */
STUB(9C83)  /* called at 08BE                                                  */
STUB(A8D6)  /* wait/poll - CF test at 08B2, 08EE                          */
STUB(AFA0)  /* callback dispatcher - CF test at 08E0                       */
STUB(9BDC)  /* called at 08FF (loop), 090E                                   */
STUB(400E)  /* tail-jmp target of 08AC (Ghidra label entry)               */
STUB(83C7)  /* called at 084F                                                      */
STUB(2BCB)  /* called at 0A15                                                         */
STUB(2B48)  /* called at 0A18 (also 0A15 fall-through)                          */
STUB(0C4F)  /* callback address registered at 07FE (never called in tranche 1) */

/* Dispatch-slot reporting stubs (target: far pointers in DS:44xx tables). */
void stub_slot_4488(void) { stub_slot_hit(0x4488); }
void stub_slot_4424(void) { stub_slot_hit(0x4424); }
void stub_slot_44A0(void) { stub_slot_hit(0x44A0); }
void stub_slot_44A4(void) { stub_slot_hit(0x44A4); }
void stub_slot_44A8(void) { stub_slot_hit(0x44A8); }
