OUT = '09_tile.asm'

HEADER = [
    '09 tile - DUNEDEM.EXE file offsets 0x09000..0x09FFF',
    '',
    'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
    '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
    '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
    'the result is byte-identical to build\\unpacked.exe.',
    '',
    'Tile contents: file 0x09000..0x09FFF',
    '  = code segment 017E offsets 0x8E00..0x9DFF',
    '  (1534 instruction lines, 42 db lines in the raw generated tile).',
    '',
    'Naming: function entries use the f_017E_<offset> convention from',
    'c-re\\src\\funcs.h; semantic renames are layered on as each function is',
    'understood. Offsets in comments are FILE offsets (the byte authority).',
]

# Ghidra-listed function entries in this tile (file offset -> label).
LABELS = {
    0x095E7: 'f_017E_93E7',
    0x095F0: 'f_017E_93F0',
    0x095F9: 'f_017E_93F9',
    0x0960F: 'f_017E_940F',
    0x09618: 'f_017E_9418',
    0x09639: 'f_017E_9439',
    0x0964D: 'f_017E_944D',
    0x096A4: 'f_017E_94A4',
    0x096A7: 'f_017E_94A7',
    0x0970F: 'f_017E_950F',
    0x09759: 'f_017E_9559',
    0x09767: 'f_017E_9567',
    0x09780: 'f_017E_9580',
    0x09794: 'f_017E_9594',
    0x0980A: 'f_017E_960A',
    0x0985D: 'f_017E_965D',
    0x09865: 'f_017E_9665',
    0x0986D: 'f_017E_966D',
    0x09891: 'f_017E_9691',
    0x098A5: 'f_017E_96A5',
    0x098D4: 'f_017E_96D4',
    0x09976: 'f_017E_9776',
    0x09996: 'f_017E_9796',
    0x099A2: 'f_017E_97A2',
    0x099A7: 'f_017E_97A7',
    0x099AA: 'f_017E_97AA',
    0x09A26: 'f_017E_9826',
    0x09A36: 'f_017E_9836',
    0x09A46: 'f_017E_9846',
    0x09A49: 'f_017E_9849',
    0x09AD8: 'f_017E_98D8',
    0x09B59: 'f_017E_9959',
    0x09BAF: 'f_017E_99AF',
    0x09BFB: 'f_017E_99FB',
    0x09D47: 'f_017E_9B47',
    0x09D7B: 'f_017E_9B7B',
    0x09D88: 'f_017E_9B88',
    0x09DDC: 'f_017E_9BDC',
    0x09E83: 'f_017E_9C83',
}

# Section banners: (start_offset, title, [lines]).
BANNERS = [
    (0x0977F, 'zero padding', [
     'file 0x0977F..0x0977F (017E:957F..957F) is 1 zero bytes - unused/padding region.',
     ]),
]

# Block comments per function: {offset: [lines]} - fill in as understood.
FUNCS = {}

# Inline comments appended to a record: {offset: text}.
INLINE = {}
