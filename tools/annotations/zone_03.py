OUT = '03_tile.asm'

HEADER = [
    '03 tile - DUNEDEM.EXE file offsets 0x03000..0x03FFF',
    '',
    'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
    '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
    '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
    'the result is byte-identical to build\\unpacked.exe.',
    '',
    'Tile contents: file 0x03000..0x03FFF',
    '  = code segment 017E offsets 0x2E00..0x3DFF',
    '  (855 instruction lines, 125 db lines in the raw generated tile).',
    '',
    'Naming: function entries use the f_017E_<offset> convention from',
    'c-re\\src\\funcs.h; semantic renames are layered on as each function is',
    'understood. Offsets in comments are FILE offsets (the byte authority).',
]

# Ghidra-listed function entries in this tile (file offset -> label).
LABELS = {
    0x03126: 'f_017E_2F26',
    0x0316D: 'f_017E_2F6D',
    0x031DE: 'f_017E_2FDE',
    0x031FD: 'f_017E_2FFD',
    0x0326A: 'f_017E_306A',
    0x032E8: 'f_017E_30E8',
    0x0341E: 'f_017E_321E',
    0x0343A: 'f_017E_323A',
    0x03569: 'f_017E_3369',
}

# Section banners: (start_offset, title, [lines]).
BANNERS = [
]

# Block comments per function: {offset: [lines]} - fill in as understood.
FUNCS = {}

# Inline comments appended to a record: {offset: text}.
INLINE = {}
