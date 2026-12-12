OUT = '11_tile.asm'

HEADER = [
    '11 tile - DUNEDEM.EXE file offsets 0x0B000..0x0BFFF',
    '',
    'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
    '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
    '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
    'the result is byte-identical to build\\unpacked.exe.',
    '',
    'Tile contents: file 0x0B000..0x0BFFF',
    '  = code segment 017E offsets 0xAE00..0xBDFF',
    '  (1414 instruction lines, 65 db lines in the raw generated tile).',
    '',
    'Naming: function entries use the f_017E_<offset> convention from',
    'c-re\\src\\funcs.h; semantic renames are layered on as each function is',
    'understood. Offsets in comments are FILE offsets (the byte authority).',
]

# Ghidra-listed function entries in this tile (file offset -> label).
LABELS = {
    0x0B077: 'f_017E_AE77',
    0x0B08A: 'f_017E_AE8A',
    0x0B1A0: 'f_017E_AFA0',
    0x0B1C4: 'f_017E_AFC4',
    0x0B1DD: 'f_017E_AFDD',
    0x0B1F2: 'f_017E_AFF2',
    0x0B2A5: 'f_017E_B0A5',
    0x0B336: 'f_017E_B136',
    0x0B346: 'f_017E_B146',
    0x0B35F: 'f_017E_B15F',
    0x0B429: 'f_017E_B229',
    0x0B485: 'f_017E_B285',
    0x0B4CE: 'f_017E_B2CE',
    0x0B537: 'f_017E_B337',
    0x0B63D: 'f_017E_B43D',
    0x0B67A: 'f_017E_B47A',
    0x0B75D: 'f_017E_B55D',
    0x0B7C1: 'f_017E_B5C1',
    0x0B7D4: 'f_017E_B5D4',
    0x0B8BB: 'f_017E_B6BB',
    0x0B8C0: 'f_017E_B6C0',
    0x0B8C7: 'f_017E_B6C7',
    0x0B92F: 'f_017E_B72F',
    0x0B976: 'f_017E_B776',
    0x0B9BA: 'f_017E_B7BA',
    0x0BADF: 'f_017E_B8DF',
    0x0BB2C: 'f_017E_B92C',
    0x0BC15: 'f_017E_BA15',
    0x0BC32: 'f_017E_BA32',
    0x0BC52: 'f_017E_BA52',
    0x0BC5B: 'f_017E_BA5B',
    0x0BC7B: 'f_017E_BA7B',
    0x0BC8F: 'f_017E_BA8F',
    0x0BD58: 'f_017E_BB58',
    0x0BDB9: 'f_017E_BBB9',
}

# Section banners: (start_offset, title, [lines]).
BANNERS = [
    (0x0B9FE, 'zero padding', [
     'file 0x0B9FE..0x0BA13 (017E:B7FE..B813) is 22 zero bytes - unused/padding region.',
     ]),
]

# Block comments per function: {offset: [lines]} - fill in as understood.
FUNCS = {}

# Inline comments appended to a record: {offset: text}.
INLINE = {}
