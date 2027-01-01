"""Kill oracle (dotnet Spice86) and chrome, restart oracle fresh, resume. Prints pids."""
import subprocess, time, sys, os

def ps(cmd):
    return subprocess.run(['powershell', '-NoProfile', '-Command', cmd],
                          capture_output=True, text=True).stdout

# find oracle pid
out = ps("Get-CimInstance Win32_Process | Where-Object { $_.Name -eq 'dotnet.exe' -and $_.CommandLine -match 'Spice86' } | ForEach-Object { $_.ProcessId }")
pids = [int(x) for x in out.split()]
print('oracle pids:', pids)
for p in pids:
    subprocess.run(['taskkill', '/PID', str(p), '/F'], capture_output=True)

out = ps("Get-Process chrome -ErrorAction SilentlyContinue | ForEach-Object { $_.Id }")
cpids = [int(x) for x in out.split()]
print('chrome pids:', len(cpids))
for p in cpids:
    subprocess.run(['taskkill', '/PID', str(p), '/F'], capture_output=True)

time.sleep(2)
repo = r'C:\Users\noalm\source\repos\DuneDemo'
proc = subprocess.Popen(
    ['dotnet', r'Spice86\Spice86.dll', '-e', r'dunedemo\DUNEDEM.EXE',
     '-a', 'FRA VGA ADL', '-c', 'dunedemo', '--Debug',
     '--Cycles', '3000',
     '--McpHttpPort', '3778', '--HttpApiPort', '0', '--GdbPort', '0'],
    cwd=repo)
print('oracle new pid:', proc.pid)

import urllib.request, json
ok = False
for i in range(120):
    time.sleep(0.5)
    try:
        with urllib.request.urlopen('http://localhost:3778/health', timeout=2) as r:
            if r.status == 200:
                ok = True
                break
    except Exception:
        pass
print('mcp health:', ok, 'after', i, 'tries')
sys.path.insert(0, os.path.join(repo, 'wasm', 'tools'))
import mcp_oracle
o = mcp_oracle.Oracle()
print('resume:', o.call('resume_emulator', {}))