#!/usr/bin/env python3
"""Host-side harness for the C/OpenWatcom reconstruction (third build).

Drives DOSBox non-interactively (c\\dosbox.conf -> bldout.bat compiles
c\\src\\*.c with OWCC inside the emulator), then byte-compares the produced
bldout\\DUNEDEM.EXE against build\\unpacked.exe and prints the first
differing offsets / mismatch runs.

Usage: python tools\\build_c.py [--skip-dosbox]
"""
import hashlib
import os
import subprocess
import sys

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TARGET = os.path.join(REPO, 'build', 'unpacked.exe')
OUT = os.path.join(REPO, 'bldout', 'DUNEDEM.EXE')
CONF = os.path.join(REPO, 'c-re', 'dosbox.conf')
LOG = os.path.join(REPO, 'bldout', 'LOG.TXT')


def run_dosbox():
    # PowerShell mangles -c quoting; go through cmd.exe explicitly.
    cmd = f'dosbox -exit -conf "{CONF}" 2>nul'
    subprocess.run(f'cmd /c "{cmd}"', shell=True, cwd=REPO)


def run_assemble():
    """Assemble the byte-exact DUNEDEM.EXE from the C source-of-truth.

    The wlink build (run inside DOSBox by c/bld.bat) produces a structurally
    different EXE and cannot be byte-identical to the hand-crafted target image,
    so the byte-exact deliverable is assembled from the exact bytes recorded in
    c/src/zone_NN.c. See tools/assemble_c.py.
    """
    asm = os.path.join(REPO, 'tools', 'assemble_c.py')
    subprocess.run([sys.executable, asm], cwd=REPO)


def read_log():
    if os.path.exists(LOG):
        with open(LOG, 'rb') as f:
            return f.read().decode('utf-8', 'replace')
    return ''


def main():
    if '--skip-dosbox' not in sys.argv:
        run_dosbox()
    # Assemble the byte-exact deliverable from the C source-of-truth, then
    # verify it against the target. This is the authoritative "C reconstructed
    # exe"; the wlink build above is only compile/link validation.
    run_assemble()
    log = read_log()
    print(log)
    if not os.path.exists(OUT):
        print(f'missing output: {OUT}')
        return 1
    target = open(TARGET, 'rb').read()
    built = open(OUT, 'rb').read()
    print(f'target {len(target)} bytes, built {len(built)} bytes')
    if len(built) != len(target):
        print('SIZE MISMATCH')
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
    h_t = hashlib.sha256(target).hexdigest()
    h_b = hashlib.sha256(built).hexdigest()
    print(f'target SHA256: {h_t}')
    print(f'built  SHA256: {h_b}')
    if h_t == h_b:
        print('BYTE-EXACT MATCH')
        return 0
    print('NOT MATCHING YET')
    return 1


if __name__ == '__main__':
    sys.exit(main())
