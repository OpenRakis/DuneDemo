/* unity.c - single-translation-unit build of the C reconstruction.
 *
 * WHY THIS FILE EXISTS
 * -------------------
 * The OpenWatcom 2.0 beta DOS linker (wlink, BINW) running inside DOSBox
 * crashes deterministically whenever it is asked to link two or more object
 * files: a one-object link runs to completion, but adding a second object
 * makes wlink die right after its banner (verified with increasing object
 * subsets - this is a toolchain bug in the 2.0 beta, not in the sources).
 *
 * Combining every translation unit into one object file lets the
 * reconstruction link as a SINGLE object (+ clibs.lib), which wlink handles
 * correctly, so c-re\bld.bat can still produce DUNEDEM_.EXE (the 8.3-truncated
 * wlink output name) inside DOSBox.
 *
 * The individual *.c files remain the readable, commented source of truth;
 * this file only pulls them together for the link step. Order matters only
 * for readability - all cross-TU symbols are declared in funcs.h, which every
 * unit includes (and which is include-guarded).
 */
#include "stubs.c"           /* reporting stubs for unported target functions */
#include "globals.c"         /* DS-segment globals + dispatch-slot pointers   */
#include "code017e.c"         /* ported region 017E:0749-0x0A21 code          */
#include "main.c"            /* int main(void) - the reconstruction entry     */
