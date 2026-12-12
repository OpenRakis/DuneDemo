OUT = '02_tile.asm'

HEADER = [
    '02 tile - DUNEDEM.EXE file offsets 0x02000..0x02FFF',
    '',
    'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
    '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
    '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
    'the result is byte-identical to build\\unpacked.exe.',
    '',
    'Tile contents: file 0x02000..0x02FFF',
    '  = code segment 017E offsets 0x1E00..0x2DFF',
    '  (1356 instruction lines, 36 db lines in the raw generated tile).',
    '',
    'Naming: function entries use the f_017E_<offset> convention from',
    'c-re\\src\\funcs.h; semantic renames are layered on as each function is',
    'understood. Offsets in comments are FILE offsets (the byte authority).',
]

# Ghidra-listed function entries in this tile (file offset -> label).
LABELS = {
    0x022D3: 'f_017E_20D3',
    0x02BF9: 'f_017E_29F9',
    0x02C2C: 'f_017E_2A2C',
    0x02C48: 'f_017E_2A48',
    0x02C74: 'f_017E_2A74',
    0x02CA3: 'f_017E_2AA3',
    0x02D48: 'f_017E_2B48',
    0x02D7F: 'f_017E_2B7F',
    0x02D94: 'f_017E_2B94',
    0x02DAB: 'f_017E_2BAB',
    0x02DCB: 'f_017E_2BCB',
    0x02DEB: 'f_017E_2BEB',
    0x02E7E: 'f_017E_2C7E',
    0x02E97: 'f_017E_2C97',
    0x02EAB: 'f_017E_2CAB',
    0x02EEB: 'f_017E_2CEB',
    0x02EFB: 'f_017E_2CFB',
    0x02F51: 'f_017E_2D51',
    0x02FE0: 'f_017E_2DE0',
}

# Section banners: (start_offset, title, [lines]).
BANNERS = [
]

# Block comments per function: {offset: [lines]} - fill in as understood.
FUNCS = {}

# Inline comments appended to a record: {offset: text}.
INLINE = {}
