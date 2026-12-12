/* main.c - entry point for the C reconstruction of DUNEDEM.EXE.
 *
 * Target startup (017E:0000-0031) runs before the demo loop:
 *   mov DS,0x0D48; mov SS,DS; mov SP,0x47C4
 *   call B0A5; call B15F; call ACFD; call 0F51   ; setup routines
 *   call 0749                                       ; main demo loop
 * The B0A5/B15F/ACFD/0F51 setup calls are not yet ported - add them to
 * main() here once their regions are ported (they initialise the
 * environment the loop depends on). The OWCC CRT startup (initialising
 * DS/SS/SP for the 16-bit real-mode image) plays the role of the target's
 * segment setup.
 */
#include "funcs.h"

int main(void)
{
    f_017E_0749();     /* target: call 0749 at 017E:0031 */
    return 0;
}
