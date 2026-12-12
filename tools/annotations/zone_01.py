OUT = '01_tile.asm'

HEADER = [
    '01 tile - DUNEDEM.EXE file offsets 0x01000..0x01FFF',
    '',
    'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
    '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
    '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
    'the result is byte-identical to build\\unpacked.exe.',
    '',
    'Tile contents: file 0x01000..0x01FFF',
    '  = code segment 017E offsets 0x0E00..0x1DFF',
    '  (905 instruction lines, 116 db lines in the raw generated tile).',
    '',
    'Naming: function entries use the f_017E_<offset> convention from',
    'c-re\\src\\funcs.h; semantic renames are layered on as each function is',
    'understood. Offsets in comments are FILE offsets (the byte authority).',
]

# Ghidra-listed function entries in this tile (file offset -> label).
LABELS = {
    0x01047: 'f_017E_0E47',
    0x010ED: 'f_017E_0EED',
    0x01127: 'f_017E_0F27',
    0x01151: 'f_017E_0F51',
    0x0118E: 'f_017E_0F8E',
    0x0122B: 'f_017E_102B',
    0x012A6: 'f_017E_10A6',
    0x012D2: 'f_017E_10D2',
    0x012E2: 'f_017E_10E2',
    0x0141C: 'f_017E_121C',
    0x0149B: 'f_017E_129B',
    0x015C4: 'f_017E_13C4',
}

# Section banners: (start_offset, title, [lines]).
BANNERS = [
    (0x01000, 'zero padding', [
     'file 0x01000..0x01000 (017E:0E00..0E00) is 1 zero bytes - unused/padding region.',
     ]),
]

# Block comments per function: {offset: [lines]} - fill in as understood.
FUNCS = {}

# Inline comments appended to a record: {offset: text}.
INLINE = {}
