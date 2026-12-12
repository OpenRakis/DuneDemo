OUT = '08_tile.asm'

HEADER = [
    '08 tile - DUNEDEM.EXE file offsets 0x08000..0x08FFF',
    '',
    'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
    '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
    '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
    'the result is byte-identical to build\\unpacked.exe.',
    '',
    'Tile contents: file 0x08000..0x08FFF',
    '  = code segment 017E offsets 0x7E00..0x8DFF',
    '  (1138 instruction lines, 92 db lines in the raw generated tile).',
    '',
    'Naming: function entries use the f_017E_<offset> convention from',
    'c-re\\src\\funcs.h; semantic renames are layered on as each function is',
    'understood. Offsets in comments are FILE offsets (the byte authority).',
]

# Ghidra-listed function entries in this tile (file offset -> label).
LABELS = {
    0x0800B: 'f_017E_7E0B',
    0x08010: 'f_017E_7E10',
    0x0804E: 'f_017E_7E4E',
    0x08091: 'f_017E_7E91',
    0x080BC: 'f_017E_7EBC',
    0x080E2: 'f_017E_7EE2',
    0x08132: 'f_017E_7F32',
    0x0825A: 'f_017E_805A',
    0x0843B: 'f_017E_823B',
    0x084B6: 'f_017E_82B6',
    0x08582: 'f_017E_8382',
    0x085C7: 'f_017E_83C7',
    0x0865D: 'f_017E_845D',
    0x08672: 'f_017E_8472',
    0x08699: 'f_017E_8499',
    0x086A8: 'f_017E_84A8',
    0x088BB: 'f_017E_86BB',
    0x08B04: 'f_017E_8904',
    0x08B0D: 'f_017E_890D',
    0x08B3E: 'f_017E_893E',
    0x08B5D: 'f_017E_895D',
    0x08B72: 'f_017E_8972',
    0x08B97: 'f_017E_8997',
    0x08F11: 'f_017E_8D11',
}

# Section banners: (start_offset, title, [lines]).
BANNERS = [
]

# Block comments per function: {offset: [lines]} - fill in as understood.
FUNCS = {}

# Inline comments appended to a record: {offset: text}.
INLINE = {}
