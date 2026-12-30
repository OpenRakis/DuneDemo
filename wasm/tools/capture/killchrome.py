import subprocess, re

out = subprocess.run(
    ['tasklist', '/FI', 'IMAGENAME eq chrome.exe', '/FO', 'CSV', '/NH'],
    capture_output=True).stdout.decode('latin-1')
pids = sorted(set(re.findall(r'"chrome\.exe","(\d+)"', out)))
print('chrome pids:', len(pids))
for p in pids:
    subprocess.run(['taskkill', '/PID', p, '/F'], capture_output=True)
print('killed')