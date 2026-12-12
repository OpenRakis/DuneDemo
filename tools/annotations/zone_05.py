OUT = '05_tile.asm'

HEADER = [
    '05 tile - DUNEDEM.EXE file offsets 0x05000..0x05FFF',
    '',
    'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
    '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
    '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
    'the result is byte-identical to build\\unpacked.exe.',
    '',
    'Tile contents: file 0x05000..0x05FFF',
    '  = code segment 017E offsets 0x4E00..0x5DFF',
    '  (1166 instruction lines, 85 db lines in the raw generated tile).',
    '',
    'Naming: function entries use the f_017E_<offset> convention from',
    'c-re\\src\\funcs.h; semantic renames are layered on as each function is',
    'understood. Offsets in comments are FILE offsets (the byte authority).',
]

# Ghidra-listed function entries in this tile (file offset -> label).
LABELS = {
    0x05292: 'f_017E_5092',
    0x0529A: 'f_017E_509A',
    0x054AF: 'f_017E_52AF',
    0x05AF7: 'f_017E_58F7',
    0x05D88: 'f_017E_5B88',
}

# Section banners: (start_offset, title, [lines]).
BANNERS = [
    (0x05000, 'zero padding', [
     'file 0x05000..0x05000 (017E:4E00..4E00) is 1 zero bytes - unused/padding region.',
     ]),
]

# Block comments per function: {offset: [lines]} - fill in as understood.
FUNCS = {}

# Inline comments appended to a record: {offset: text}.
INLINE = {}
