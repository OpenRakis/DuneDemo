OUT = '10_tile.asm'

HEADER = [
    '10 tile - DUNEDEM.EXE file offsets 0x0A000..0x0AFFF',
    '',
    'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
    '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
    '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
    'the result is byte-identical to build\\unpacked.exe.',
    '',
    'Tile contents: file 0x0A000..0x0AFFF',
    '  = code segment 017E offsets 0x9E00..0xADFF',
    '  (1520 instruction lines, 24 db lines in the raw generated tile).',
    '',
    'Naming: function entries use the f_017E_<offset> convention from',
    'c-re\\src\\funcs.h; semantic renames are layered on as each function is',
    'understood. Offsets in comments are FILE offsets (the byte authority).',
]

# Ghidra-listed function entries in this tile (file offset -> label).
LABELS = {
    0x0A73F: 'f_017E_A53F',
    0x0A790: 'f_017E_A590',
    0x0A7BE: 'f_017E_A5BE',
    0x0A7CA: 'f_017E_A5CA',
    0x0A84E: 'f_017E_A64E',
    0x0A86E: 'f_017E_A66E',
    0x0A87F: 'f_017E_A67F',
    0x0A8AF: 'f_017E_A6AF',
    0x0A8E2: 'f_017E_A6E2',
    0x0A920: 'f_017E_A720',
    0x0AA8D: 'f_017E_A88D',
    0x0AAD6: 'f_017E_A8D6',
    0x0AB24: 'f_017E_A924',
    0x0AB2D: 'f_017E_A92D',
    0x0AB83: 'f_017E_A983',
    0x0AB89: 'f_017E_A989',
    0x0AEFD: 'f_017E_ACFD',
}

# Section banners: (start_offset, title, [lines]).
BANNERS = [
    (0x0A9FE, 'zero padding', [
     'file 0x0A9FE..0x0AA05 (017E:A7FE..A805) is 8 zero bytes - unused/padding region.',
     ]),
    (0x0AEF1, 'zero padding', [
     'file 0x0AEF1..0x0AEFC (017E:ACF1..ACFC) is 12 zero bytes - unused/padding region.',
     ]),
]

# Block comments per function: {offset: [lines]} - fill in as understood.
FUNCS = {}

# Inline comments appended to a record: {offset: text}.
INLINE = {}
