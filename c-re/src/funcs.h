/* funcs.h - declarations for target functions referenced by the C reconstruction.
 *
 * Naming: f_<seg>_<offset>[_<desc>] where <offset> is the target's offset in
 * segment <seg> (from the Spice86 Ghidra symbol list). Functions still unported
 * are defined as reporting stubs in stubs.c; when a function is ported its stub
 * is deleted and the real definition lives in the code_*.c file for its region.
 * Stub signature is deliberately uniform: int f_XXXX(int,int,int) - the three
 * int args carry whatever the target had in AX/BX/CX/DX/SI/BP at the call site
 * (recorded in comments); real ports will give true signatures.
 */
#ifndef FUNCS_H
#define FUNCS_H

/* ---- Ported (tranche 1: region 017E:0749-0x0A21) ---- */
void f_017E_0749(void);          /* main event loop                      */
void f_017E_07E7(void);          /* subsystem update + callback register  */
int  f_017E_080A(void);          /* fetch word from table, advance cursor */
void f_017E_0810(int off);       /* set table cursor (target: SI=off)     */
void f_017E_081B(void);          /* scene helper: 940F/94A7(0x36)/9580   */
void f_017E_082A(void);          /* scene helper: 10x draw loop           */
void f_017E_0847(void);          /* scene helper: SI=0x14B4               */
void f_017E_084F(void);          /* scene helper: 83C7 + SI=0x14C2        */
void f_017E_0861(void);          /* scene helper: SI=0x14A0               */
void f_017E_086D(void);          /* scene setup + register 0x0896 handler */
void f_017E_0896(void);          /* countdown tick (the codegen experiment)*/
void f_017E_08AC(void);          /* wait-for-key outer loop                */
void f_017E_08BE(void);          /* 9C83 + 099E + tail 0913              */
void f_017E_08D3(void);          /* 33x AFA0(BP=0x0915) + 9BDC loop      */
void f_017E_0913(void);          /* CX=0 entry into 0915 body             */
void f_017E_0915(void);          /* projection math body                   */
void f_017E_099E(void);          /* scene: 00CF=2, 2AA3, 94A7(0x2D)      */
void f_017E_09BA(void);          /* scene: 94A7(0x30)/94A7(0x2F)         */
void f_017E_09D2(void);          /* BL=8; 09EB; 2BAB; 51E1=0             */
void f_017E_09D4(void);          /* 09EB; 2BAB; 51E1=0 (fall-thru chain) */
void f_017E_09DF(void);          /* scene: 94A7(0x2E), SI=0x14F0         */
void f_017E_09EB(void);          /* tail jmp 0x2B97                       */
void f_017E_09F1(void);          /* countdown refresh / scene picker       */
void f_017E_0A22(void);          /* register 09F1 callback, BP=0x000D     */

/* ---- Unported callees (stubs in stubs.c) ---- */
int f_017E_A989(int a1, int a2, int a3);
int f_017E_8499(int a1, int a2, int a3);
int f_017E_A92D(int a1, int a2, int a3);
int f_017E_93F9(int a1, int a2, int a3);
int f_017E_2BEB(int a1, int a2, int a3);
int f_017E_944D(int a1, int a2, int a3);
int f_017E_9439(int a1, int a2, int a3);
int f_017E_2C7E(int a1, int a2, int a3);
int f_017E_93E7(int a1, int a2, int a3);
int f_017E_A924(int a1, int a2, int a3);
int f_017E_8D11(int a1, int a2, int a3);
int f_017E_0D47(int a1, int a2, int a3);
int f_017E_7C9B(int a1, int a2, int a3);
int f_017E_A5CA(int a1, int a2, int a3);
int f_017E_A590(int a1, int a2, int a3);
int f_017E_940F(int a1, int a2, int a3);
int f_017E_94A7(int a1, int a2, int a3);
int f_017E_9580(int a1, int a2, int a3);
int f_017E_9594(int a1, int a2, int a3);
int f_017E_9665(int a1, int a2, int a3);
int f_017E_966D(int a1, int a2, int a3);
int f_017E_96A5(int a1, int a2, int a3);
int f_017E_9836(int a1, int a2, int a3);
int f_017E_2AA3(int a1, int a2, int a3);
int f_017E_97CD(int a1, int a2, int a3);
int f_017E_509A(int a1, int a2, int a3);
int f_017E_9796(int a1, int a2, int a3);
int f_017E_2BAB(int a1, int a2, int a3);
int f_017E_2B97(int a1, int a2, int a3);
int f_017E_9C83(int a1, int a2, int a3);
int f_017E_A8D6(int a1, int a2, int a3);
int f_017E_AFA0(int a1, int a2, int a3);
int f_017E_9BDC(int a1, int a2, int a3);
int f_017E_400E(int a1, int a2, int a3);
int f_017E_83C7(int a1, int a2, int a3);
int f_017E_2BCB(int a1, int a2, int a3);
int f_017E_2B48(int a1, int a2, int a3);
int f_017E_0C4F(int a1, int a2, int a3); /* callback address only in tranche 1 */

/* ---- Dispatch-slot reporting stubs (target: far ptrs in DS:44xx tables) ---- */
void stub_slot_4488(void);
void stub_slot_4424(void);
void stub_slot_44A0(void);
void stub_slot_44A4(void);
void stub_slot_44A8(void);

#endif /* FUNCS_H */
