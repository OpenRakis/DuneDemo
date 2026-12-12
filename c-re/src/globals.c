/* globals.c - definitions for the DS-segment globals, the dispatch slots and
 * the placeholder code-segment tables of the C reconstruction.
 *
 * Target DS base was 0x0D48 (set by the original startup at 017E:0000);
 * the offsets in the names are the target's DS: offsets. In this
 * reconstruction they are ordinary C globals - OWCC's CRT sets up its own
 * DS/SS, and the values live wherever the linker puts them.
 */
#include "memmap.h"
#include "funcs.h"

signed char    g_51E1 = 0;    /* DS:51E1 demo countdown / mode byte        */
unsigned char  g_51E0 = 0;    /* DS:51E0 adjacent byte (scene index?)      */
unsigned char  g_5410 = 0;    /* DS:5410 flags byte (bit7 toggled)         */
unsigned short g_547D = 0;    /* DS:547D cursor into the action table       */
unsigned char  g_3EBF = 0;    /* DS:3EBF flag byte (bit 6 tested at 076A)  */
unsigned short g_5FEE = 0;    /* DS:5FEE ES value loaded at 017E:07CD      */
unsigned short g_00CF = 0;    /* DS:00CF word set to 2 at 017E:099E        */
unsigned char  g_5FFC = 0;    /* DS:5FFC state byte (0x10 / 1 at 08F0/0909)*/

/* Dispatch slots. Target: far pointers in DS:44xx tables, invoked with
 * `call far [44xx]` and arguments in AX/BX/CX/DX (register convention -
 * see memmap.h). Here they are plain C function pointers, initialised to
 * reporting stubs; the data-wiring tranche repoints them at the real
 * secondary-segment functions once those are ported. */
slot_fn fp_4488 = stub_slot_4488;  /* DS:4488 */
slot_fn fp_44A0 = stub_slot_44A0;  /* DS:44A0 */
slot_fn fp_44A4 = stub_slot_44A4;  /* DS:44A4 */
slot_fn fp_44A8 = stub_slot_44A8;  /* DS:44A8 */
slot_fn fp_4424 = stub_slot_4424;  /* DS:4424 */

/* Placeholder for the target's action/handler table at CS:0567 (fetched by
 * f_017E_080A). The real table contains near code offsets and MUST be
 * rebuilt from ported function addresses in the data-wiring tranche -
 * copying the target bytes would point into the wrong program. Size unknown
 * until that tranche runs; 128 words is a safe placeholder (never read:
 * the first dispatch-slot stub aborts before the table is touched). */
const unsigned short tbl_017E_0567[128] = { 0 };
