#!/usr/bin/env python3
"""Map build\\unpacked.exe: classify each 4KB zone as data-heavy or code-heavy
by counting printable-ASCII string density and zero padding, and cross-reference
asm\\zone_NN.asm line kinds (db vs mnemonics)."""
import glob
import os
import re
import sys

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TARGET = os.path.join(REPO, 'build', 'unpacked.exe')
data = open(TARGET, 'rb').read()
print(f'target: {len(data)} bytes')

# entropy / zero runs per 4K zone
for base in range(0, len(data), 0x1000):
    chunk = data[base:base + 0x1000]
    zeros = sum(1 for b in chunk if b == 0)
    printable = sum(1 for b in chunk if 0x20 <= b < 0x7F)
    print(f'zone {base >> 12:02d} file 0x{base:05X}: {len(chunk):5d} bytes, '
          f'zeros {zeros:5d}, printable {printable:5d}')

# find long printable runs (strings)
print('\nstring runs >= 8 bytes:')
run = b''
start = 0
for i, b in enumerate(data + b'\0'):
    if 0x20 <= b < 0x7F or b == 0x0A or b == 0x0D or b == 0x09:
        if not run:
            start = i
        run += bytes([b])
    else:
        if len(run) >= 8:
            print(f'  0x{start:05X} ({len(run):3d}): {run[:60]!r}')
        run = b''
    if i > len(data):
        break