OUT = '14_tile.asm'

HEADER = [
    '14 tile - DUNEDEM.EXE file offsets 0x0E000..0x0EFFF',
    '',
    'Part of the byte-exact NASM reconstruction of dunedemo\\DUNEDEM.EXE',
    '(SHA256 5acf35ec9ca478783f7e3a8278140082cb2060d83473dba2b3810ea922e50293,',
    '66,404 bytes). Concatenated in asm-re\\order.txt order; build.bat verifies',
    'the result is byte-identical to build\\unpacked.exe.',
    '',
    'Tile contents: file 0x0E000..0x0EFFF',
    '  = code segment 017E offsets 0xDE00..0xEDFF',
    '  (0 instruction lines, 256 db lines in the raw generated tile).',
    '',
    'Naming: function entries use the f_017E_<offset> convention from',
    'c-re\\src\\funcs.h; semantic renames are layered on as each function is',
    'understood. Offsets in comments are FILE offsets (the byte authority).',
]

# Ghidra-listed function entries in this tile (file offset -> label).
LABELS = {
}

# Section banners: (start_offset, title, [lines]).
BANNERS = [
]

# Block comments per function: {offset: [lines]} - fill in as understood.
FUNCS = {}

# Inline comments appended to a record: {offset: text}.
INLINE = {}
