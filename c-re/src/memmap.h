/* memmap.h - memory-map conventions for the C reconstruction of DUNEDEM.EXE.
 *
 * Target: build\unpacked.exe (uncompressed dunedemo\DUNEDEM.EXE), 66,404 bytes,
 * SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293.
 * Ground truth: asm-re\zone_*.asm, Spice86 dump (A43A6F7F..._ORIG).
 *
 * WHY THIS RECONSTRUCTION IS NOT BYTE-IDENTICAL (measured, not assumed)
 * --------------------------------------------------------------------
 * A controlled experiment compiled the C equivalent of target function
 * 017E:0896 with OpenWatcom 2.0 (DOS edition, inside DOSBox Staging) and
 * compared the bytes with the target:
 *
 *   target 017E:0896 : bb a6 02 b9 0c 00 a0 e1 51 0a c0 7e 08 ff 1e a0 44 ...
 *                       mov BX,02A6 / mov CX,000C / mov AL,[51E1] / or AL,AL /
 *                       jle / call far [44A0] / dec byte [51E1] / ret
 *   OWCC 2.0 output  : 80 3e e1 51 00 7e ..   (cmp byte ptr [g],0 / jle)
 *
 * OWCC selects `cmp byte ptr [m],imm8` where the original compiler emitted
 * `mov AL,[m]; or AL,AL` (and the original contains dead register stores that
 * no C source can produce). The original was built by a different compiler, so
 * byte-for-byte identity is impossible from pure C with OWCC 2.0. This tree is
 * therefore a FUNCTIONAL reconstruction: behaviour-faithful, fully commented C.
 * The byte-exact NASM pipeline (asm-re\zone_*.asm + build.bat) remains the
 * byte-identical deliverable and is untouched.
 *
 * NAMING
 * ------
 * Every ported target function is named f_<seg>_<offset>[_<desc>]; the target
 * address is always in the function's comment block. Unported callees are
 * stubs in stubs.c that print their target address and exit (the same
 * incremental strategy as the Spice86 generator's FailAsUntested).
 *
 * REGISTER CONVENTIONS
 * -------------------
 * The target calls through far-pointer tables (DS:44xx) with arguments in
 * AX/BX/CX/DX (a register convention no C compiler produces). In this all-C
 * reconstruction those become ordinary C calls; register state at each call is
 * recorded in comments. DOS/BIOS interrupt calls (if any) keep their hardware
 * conventions via OWCC's dos.h intrinsics when ported.
 */
#ifndef MEMMAP_H
#define MEMMAP_H

/* ---- DS-segment globals (target DS base was 0x0D48, set by original startup
 * 017E:0000-0031). Offsets are the target's DS: offsets. ---- */
extern signed char   g_51E1;  /* DS:51E1 demo countdown / mode byte        */
extern unsigned char g_51E0;  /* DS:51E0 adjacent byte (scene index?)      */
extern unsigned char g_5410;  /* DS:5410 flags byte (bit7 toggled)         */
extern unsigned short g_547D; /* DS:547D cursor into a code-seg table      */
extern unsigned char g_3EBF;  /* DS:3EBF flag byte (bit 6 tested, set by
                                 original startup 017E:0016)               */
extern unsigned short g_5FEE; /* DS:5FEE ES value loaded at 017E:07CD      */
extern unsigned short g_00CF; /* DS:00CF word set to 2 at 017E:099E        */
extern unsigned char g_5FFC;  /* DS:5FFC state byte (0x10 / 1 at 08F0/0909)*/

/* ---- Dispatch slots. Target: far pointers stored in DS:44xx tables, called
 * with `call far [44xx]`. The tables hold far pointers into segment 1CFC
 * (3-byte `jmp near` thunk arrays at 1CFC:0100+) and 209E; those thunks jump
 * to the real secondary-segment functions. In this reconstruction the slots
 * are plain C function pointers; each currently points at a reporting stub. ---- */
typedef void (*slot_fn)(void);
extern slot_fn fp_4488;   /* DS:4488 - called with AX=0x18 at 017E:074C   */
extern slot_fn fp_44A0;   /* DS:44A0 - called with BX=02A6,CX=0C at 0896  */
extern slot_fn fp_44A4;   /* DS:44A4 - called with BX=02A6,CX=0C at 086D  */
extern slot_fn fp_44A8;   /* DS:44A8 - called with no register setup       */
extern slot_fn fp_4424;   /* DS:4424 - called after ES=[5FEE] at 017E:07D1*/

/* ---- Table cursors / code-segment data tables (target CS: offsets).
 * The target keeps tables of near code offsets and data inside its code
 * segment (e.g. the action table at CS:0567 fetched by f_017E_080A). Those
 * tables contain target addresses and must be REBUILT (not copied) when the
 * data wiring tranche runs; until then they are placeholders. ---- */
extern const unsigned short tbl_017E_0567[]; /* action/handler table base */

/* The target passes callback addresses as bare 16-bit CS offsets in SI/BP
 * (register convention). In this reconstruction they are real C function
 * pointers; CSOFF converts one to the target's integer form for stub args
 * and for the tables that must be rebuilt in the data-wiring tranche. */
#define CSOFF(fp) ((unsigned)(void *)(fp))

#endif /* MEMMAP_H */
