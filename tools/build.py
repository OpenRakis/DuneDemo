#!/usr/bin/env python3
"""Assemble asm-re\\zone_NN.asm with NASM, concatenate, compare vs build\\unpacked.exe.

Usage: python tools\\build.py
Writes build\\DUNEDEM.EXE on success; build\\mismatches.json lists differing
byte offsets (fed into build\\pins.json to force db emission).
"""
import glob
import hashlib
import json
import os
import subprocess
import sys

ASM_DIR = 'asm-re'
TARGET = os.path.join('build', 'unpacked.exe')
OUT = os.path.join('build', 'DUNEDEM.EXE')
ZONE_SIZE = 0x1000

target = open(TARGET, 'rb').read()
zones = sorted(glob.glob(os.path.join(ASM_DIR, 'zone_*.asm')))
if not zones:
    sys.exit('no zone files found; run tools\\nasmgen.py first')

parts = []
ok = True
for z in zones:
    out = z + '.bin'
    r = subprocess.run(['nasm', '-f', 'bin', z, '-o', out],
                       capture_output=True, text=True)
    if r.returncode != 0:
        print(f'--- nasm failed: {z}')
        seen = {}
        for line in (r.stdout + r.stderr).splitlines():
            key = line.split('error:')[-1].strip() if 'error:' in line else line
            seen[key] = seen.get(key, 0) + 1
        for key, cnt in sorted(seen.items(), key=lambda kv: -kv[1])[:20]:
            print(f'  [{cnt}x] {key}')
        ok = False
        continue
    blob = open(out, 'rb').read()
    base = int(os.path.basename(z)[5:7]) * ZONE_SIZE
    expect = min(ZONE_SIZE, len(target) - base)
    if len(blob) != expect:
        print(f'--- {z}: produced {len(blob)} bytes, expected {expect} '
              f'(0x{len(blob):X} vs 0x{expect:X})')
        ok = False
    parts.append(blob)

built = b''.join(parts)
print(f'zones: {len(zones)}, built {len(built)} bytes (0x{len(built):X}), '
      f'target {len(target)} bytes (0x{len(target):X})')

if len(built) != len(target):
    print('SIZE MISMATCH')
    ok = False

n = min(len(built), len(target))
mism = [i for i in range(n) if built[i] != target[i]]
print(f'mismatched bytes: {len(mism)}')

if mism:
    runs = []
    s = p = mism[0]
    for i in mism[1:]:
        if i == p + 1:
            p = i
        else:
            runs.append((s, p + 1))
            s = p = i
    runs.append((s, p + 1))
    print(f'mismatch runs: {len(runs)}')
    for a, b in runs[:50]:
        print(f'  0x{a:05X}..0x{b - 1:05X} ({b - a} bytes)')
    if len(runs) > 50:
        print(f'  ... and {len(runs) - 50} more')
    with open(os.path.join('build', 'mismatches.json'), 'w') as f:
        json.dump(mism, f)
else:
    if os.path.exists(os.path.join('build', 'mismatches.json')):
        os.remove(os.path.join('build', 'mismatches.json'))

h_t = hashlib.sha256(target).hexdigest()
h_b = hashlib.sha256(built).hexdigest()
print(f'target SHA256: {h_t}')
print(f'built  SHA256: {h_b}')
if h_t == h_b and ok:
    with open(OUT, 'wb') as f:
        f.write(built)
    print('BYTE-EXACT MATCH')
else:
    print('NOT MATCHING YET')
    sys.exit(1)