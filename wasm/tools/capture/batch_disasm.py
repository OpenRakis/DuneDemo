"""Batch-disassemble a list of 017E segment-offset ranges from the live oracle.

Usage: python batch_disasm.py <port> <seg_dec> <out.txt> then lines of "start count" hex.
Reads ranges from a companion file or argv pairs: start_hex count start_hex count ...
"""
import subprocess, sys

port = sys.argv[1]
seg = sys.argv[2]
out = sys.argv[3]
ranges = sys.argv[4:]

lines = []
for i in range(0, len(ranges), 2):
    ip = ranges[i]
    n = ranges[i + 1]
    r = subprocess.run(['python', r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture\disasm_at.py', port, seg, ip, n],
                       capture_output=True, text=True)
    lines.append(f'===== {ip} =====')
    lines.append(r.stdout.strip())
    if r.stderr.strip():
        lines.append('STDERR: ' + r.stderr.strip())

with open(out, 'w', encoding='utf-8') as f:
    f.write('\n'.join(lines) + '\n')
print('wrote', out, len(lines), 'lines')