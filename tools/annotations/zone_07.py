OUT = '07_tile.asm'

HEADER = [
    '07 tile - DUNEDEM.EXE file offsets 0x07000..0x07FFF',
    '',
    'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
    '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
    '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
    'the result is byte-identical to build\\unpacked.exe.',
    '',
    'Tile contents: file 0x07000..0x07FFF',
    '  = code segment 017E offsets 0x6E00..0x7DFF',
    '  (1342 instruction lines, 39 db lines in the raw generated tile).',
    '',
    'Naming: function entries use the f_017E_<offset> convention from',
    'c-re\\src\\funcs.h; semantic renames are layered on as each function is',
    'understood. Offsets in comments are FILE offsets (the byte authority).',
]

# Ghidra-listed function entries in this tile (file offset -> label).
LABELS = {
    0x078AC: 'f_017E_76AC',
    0x078F8: 'f_017E_76F8',
    0x078FB: 'f_017E_76FB',
    0x07960: 'f_017E_7760',
    0x07BB9: 'f_017E_79B9',
    0x07CD2: 'f_017E_7AD2',
    0x07E6E: 'f_017E_7C6E',
    0x07E9B: 'f_017E_7C9B',
    0x07EB9: 'f_017E_7CB9',
    0x07F00: 'f_017E_7D00',
    0x07F1D: 'f_017E_7D1D',
    0x07F37: 'f_017E_7D37',
}

# Section banners: (start_offset, title, [lines]).
BANNERS = [
]

# Block comments per function: {offset: [lines]} - fill in as understood.
FUNCS = {}

# Inline comments appended to a record: {offset: text}.
INLINE = {}
