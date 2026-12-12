OUT = '04_tile.asm'

HEADER = [
    '04 tile - DUNEDEM.EXE file offsets 0x04000..0x04FFF',
    '',
    'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
    '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
    '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
    'the result is byte-identical to build\\unpacked.exe.',
    '',
    'Tile contents: file 0x04000..0x04FFF',
    '  = code segment 017E offsets 0x3E00..0x4DFF',
    '  (1272 instruction lines, 61 db lines in the raw generated tile).',
    '',
    'Naming: function entries use the f_017E_<offset> convention from',
    'c-re\\src\\funcs.h; semantic renames are layered on as each function is',
    'understood. Offsets in comments are FILE offsets (the byte authority).',
]

# Ghidra-listed function entries in this tile (file offset -> label).
LABELS = {
    0x0418B: 'f_017E_3F8B',
    0x0425A: 'f_017E_405A',
    0x04275: 'f_017E_4075',
    0x0429E: 'f_017E_409E',
    0x04432: 'f_017E_4232',
    0x04665: 'f_017E_4465',
    0x0466B: 'f_017E_446B',
    0x04730: 'f_017E_4530',
    0x04753: 'f_017E_4553',
    0x04763: 'f_017E_4563',
    0x0481E: 'f_017E_461E',
    0x0483D: 'f_017E_463D',
    0x04906: 'f_017E_4706',
    0x04933: 'f_017E_4733',
    0x0499D: 'f_017E_479D',
    0x04AAB: 'f_017E_48AB',
    0x04ABA: 'f_017E_48BA',
    0x04AE2: 'f_017E_48E2',
    0x04C84: 'f_017E_4A84',
    0x04C93: 'f_017E_4A93',
    0x04CF8: 'f_017E_4AF8',
    0x04D2B: 'f_017E_4B2B',
    0x04D66: 'f_017E_4B66',
}

# Section banners: (start_offset, title, [lines]).
BANNERS = [
]

# Block comments per function: {offset: [lines]} - fill in as understood.
FUNCS = {}

# Inline comments appended to a record: {offset: text}.
INLINE = {}
