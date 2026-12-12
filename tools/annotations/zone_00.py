# zone_00.py - annotation spec for asm-re\zone_00.asm
#
# File range: 0x00000..0x00FFF  (the first 4 KiB of DUNEDEM.EXE)
#
# This 4 KiB tile contains, in file order:
#   0x00000..0x001FF  MS-DOS MZ header + relocation table + header padding
#   0x00200..0x00FFF  runtime code segment 017E, offsets 0x0000..0x0DFF
#                      (the head of the demo's main code segment)
#
# Runtime-segment mapping: file 0x00200 == 017E:0000, and in general
# file offset F (>= 0x200) == 017E segment offset (F - 0x200). The 017E
# segment is 64 KiB and tiles file 0x00200..0x101FF; the MZ header occupies
# the 0x200 bytes before it (e_cparhdr = 0x20 paragraphs = 0x200 bytes).
#
# Naming convention used here (see README): semantic name + address comment,
# e.g. `demoMainEventLoop:  ; 017E:0749 (file 0x949)`. Low-confidence names
# carry `??` and a TODO stating the evidence.

OUT = '00_mz_header_entry.asm'

HEADER = [
    '00_mz_header_entry.asm - DUNEDEM.EXE file offsets 0x00000..0x00FFF',
    '',
    'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
    '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
    '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
    'the result is byte-identical to build\\unpacked.exe.',
    '',
    'Contents of this 4 KiB tile:',
    '  0x00000..0x001FF  MS-DOS MZ header, relocation table, header padding',
    '  0x00200..0x00FFF  code segment 017E offsets 0x0000..0x0DFF',
    '',
    'Evidence sources: Spice86 dump listing (spice86dumpListing.asm), Ghidra',
    'symbol import (spice86dumpGhidraSymbols.txt), execution-flow JSON, and the',
    'C reconstruction in c-re\\src (code017e.c / funcs.h).',
]

# ---------------------------------------------------------------------------
# Tranche-1 function group: 017E:0749 .. 017E:0A21 (file 0x949 .. 0xC22).
# Purposes taken from c-re\src\funcs.h. Each entry: file offset -> semantic name.
# ---------------------------------------------------------------------------
TRANCHED1 = [
    (0x949, '017E:0749', 'demoMainEventLoop',
     'Main demo event loop. Dispatches the animated scenes; Esc resets the loop.'),
    (0x9E7, '017E:07E7', 'subsystemUpdate',
     'Per-frame subsystem update; registers its callback for the next tick.'),
    (0xA0A, '017E:080A', 'tableFetchWord',
     'Fetch a word from the current data table and advance the table cursor.'),
    (0xA10, '017E:0810', 'tableSetCursor',
     'Set the data-table cursor (target loads SI = offset).'),
    (0xA1B, '017E:081B', 'sceneHelper081B',
     'Scene helper: calls 940F / 94A7(0x36) / 9580. ?? exact scene TBD.'),
    (0xA2A, '017E:082A', 'sceneDrawLoop',
     'Scene helper: a 10x draw loop. ?? loop bound / target TBD.'),
    (0xA47, '017E:0847', 'sceneHelper0847',
     'Scene helper: loads SI = 0x14B4. ?? purpose TBD.'),
    (0xA4F, '017E:084F', 'sceneHelper084F',
     'Scene helper: calls 83C7, loads SI = 0x14C2. ?? purpose TBD.'),
    (0xA61, '017E:0861', 'sceneHelper0861',
     'Scene helper: loads SI = 0x14A0. ?? purpose TBD.'),
    (0xA6D, '017E:086D', 'sceneSetupCountdown',
     'Scene setup: initialises the countdown and registers the 0x0896 handler.'),
    (0xA96, '017E:0896', 'countdownTick',
     'Countdown tick handler (the Spice86 codegen experiment target).'),
    (0xAAC, '017E:08AC', 'waitFor_key',
     'Wait-for-key outer loop (pauses the demo until a key is pressed).'),
    (0xABE, '017E:08BE', 'sceneHelper08BE',
     'Scene helper: calls 9C83 + 099E, tails into 0913. ?? purpose TBD.'),
    (0xAD3, '017E:08D3', 'projectionHelper08D3',
     'Projection helper: 33x AFA0 (BP=0x0915) + 9BDC loop. ?? purpose TBD.'),
    (0xB13, '017E:0913', 'projectionEntry',
     'CX = 0 entry into the 0915 projection-math body.'),
    (0xB15, '017E:0915', 'projectionMath',
     'Projection math body (shared by 0913 / 08D3 callers).'),
    (0xB9E, '017E:099E', 'sceneHelper099E',
     'Scene helper: sets 00CF = 2, calls 2AA3 + 94A7(0x2D). ?? scene TBD.'),
    (0xBBA, '017E:09BA', 'sceneHelper09BA',
     'Scene helper: 94A7(0x30) / 94A7(0x2F). ?? scene TBD.'),
    (0xBD2, '017E:09D2', 'sceneHelper09D2',
     'Scene helper: BL = 8; calls 09EB; 2BAB; clears 51E1. ?? scene TBD.'),
    (0xBD4, '017E:09D4', 'sceneHelper09D4',
     'Scene helper: 09EB; 2BAB; clears 51E1 (fall-through chain from 09D2).'),
    (0xBDF, '017E:09DF', 'sceneHelper09DF',
     'Scene helper: 94A7(0x2E), loads SI = 0x14F0. ?? scene TBD.'),
    (0xBEB, '017E:09EB', 'tailJump2B97',
     'Tail jump into 0x2B97 (shared scene tail).'),
    (0xBF1, '017E:09F1', 'countdownRefresh',
     'Countdown refresh / scene picker.'),
    (0xC22, '017E:0A22', 'registerCountdownCallback',
     'Registers the 09F1 countdown callback (BP = 0x000D).'),
]

LABELS = {off: name for (off, _seg, name, _doc) in TRANCHED1}
LABELS[0x200] = 'demo_entry'  # 017E:0000 - traced entry point

# Block comments for the best-understood functions (purposes from funcs.h /
# code017e.c). Keyed by FILE offset; semanticize merges them into the listing.
FUNCS = {}

FUNCS[0x200] = [
    'demo_entry  (017E:0000, file 0x200)',
    'Traced program entry. Spice86 begins execution here (017E:0000). Sets up',
    'the initial state and tails into demoMainEventLoop (017E:0749). NOTE: the',
    'MZ header e_ip/e_cs read 0x0000; the real entry is 017E:0000 per Spice86.',
]
FUNCS[0x949] = [
    'demoMainEventLoop  (017E:0749, file 0x949)',
    'Main demo event loop. Drives the animated scenes in sequence; Esc resets the',
    'loop, Ctrl-C exits (the demo is non-interactive otherwise).',
]
FUNCS[0x9E7] = [
    'subsystemUpdate  (017E:07E7, file 0x9E7)',
    'Per-frame subsystem update; registers its own callback so the next frame can',
    're-enter it. Called from the main event loop.',
]
FUNCS[0xA96] = [
    'countdownTick  (017E:0896, file 0xA96)',
    'Countdown tick handler. This is the function Spice86 was used to generate C#',
    'overrides for (the codegen experiment); see the generated override for 0896.',
]
FUNCS[0xAAC] = [
    'waitFor_key  (017E:08AC, file 0xAAC)',
    'Wait-for-key outer loop: pauses demo progression until a key is available.',
]
FUNCS[0xB15] = [
    'projectionMath  (017E:0915, file 0xB15)',
    'Projection math body. Entered directly here and via the CX = 0 entry at',
    '017E:0913 (projectionEntry). Shared by the scene-projection callers.',
]

BANNERS = [
    (0x00000, 'MS-DOS MZ header + relocation table (file 0x00000..0x001FF)', [
        'e_cblp=0x0164 e_cp=0x0082 e_crlc=0x0016(22 relocs) e_cparhdr=0x0020',
        'e_minalloc=0x0B88 e_maxalloc=0xFFFF e_ss=0x1B8E e_sp=0x0100',
        'e_ip=0x0000 e_cs=0x0000 e_lfarlc=0x0000 (vestigial; real entry 017E:0000)',
        'Relocation table words begin at 0x01C (22 x 4-byte entries, ..0x073);',
        '0x074..0x1FF is header padding (zeros) up to the 0x200 code start.',
    ]),
    (0x00200, 'Traced entry point - code segment 017E:0000 (file 0x00200)', [
        'Spice86 execution begins at 017E:0000 = file 0x200.',
    ]),
    (0x00232, 'Untraced exit / cleanup code (file 0x00232..0x0027A)  ??', [
        'Code present in the image but NOT on the traced execution path:',
        'call 0x679; int 0x33; call far [44B4]; mov ax,3; int 0x10;',
        'mov ax,0xC06; int 0x21; jmp far 0:0. Likely terminate/reset paths.',
        'Kept verbatim (bytes are payload); semantics ?? - evidence only.',
    ]),
    (0x0027B, 'Stray byte pair + zero padding (file 0x0027B..0x00666)', [
        '0x27B: 7F 00 (jg short +0) - orphaned byte, not reached in the trace.',
        '0x27D..0x666: 0x3EA zero bytes (emitted as a `times` run).',
    ]),
    (0x00667, 'Untraced code fragment (file 0x00667..0x006E2)  ??', [
        'A short loop (jbe back to 0x67F) calling 9647 / AB89 /AAD6 / 09E7.',
        'Present in the image but not on the traced path; kept verbatim, ?? .',
    ]),
    (0x006E3, '017E:04E3 function cluster (file 0x006E3..0x00948)', [
        'Code cluster executed per the listing (017E:04E3 .. 017E:0748).',
        'Mostly anonymous (no Ghidra symbols); helper routines for the demo.',
    ]),
    (0x00949, 'Tranche-1 function group (file 0x00949..0x00C2C)', [
        '017E:0749 .. 017E:0A21 - the 24 functions ported in c-re (tranche 1).',
        'Semantic labels applied per TRANCHED1 above; purposes from funcs.h.',
    ]),
    (0x00C2D, 'Indirect-dispatch code (file 0x00C2D..0x00FFF)  ??', [
        '017E:0A2D .. 017E:0DFF - code reached via indirect dispatch.',
        'Now decoded as instructions after listing-seeded reachability seeding.',
    ]),
]