# Dump live chrome.exe command lines (unique flag sets) via wmic.
import subprocess, re
out = subprocess.run(
    ['wmic', 'process', 'where', 'name="chrome.exe"', 'get', 'ProcessId,CommandLine', '/format:csv'],
    capture_output=True).stdout.decode('latin-1')
lines = [l for l in out.splitlines() if 'chrome.exe' in l]
print('chrome procs:', len(lines))
flagsets = set()
for l in lines:
    m = tuple(sorted(set(re.findall(r'--[\w-]+', l))))
    flagsets.add(m)
for f in flagsets:
    print(f)