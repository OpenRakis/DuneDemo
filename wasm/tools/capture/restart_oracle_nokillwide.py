"""Targeted oracle restart: kills ONLY processes running Spice86\Spice86.dll (not other
users' dotnet test runs), strips the stale native-SkiaSharp PATH dir, launches, waits for
/health, resumes via MCP, and verifies IP actually moves (paused-oracle gate)."""
import subprocess, time, os, sys, json, urllib.request

PS = ["powershell", "-NoProfile", "-Command"]

def ps(cmd):
    r = subprocess.run(PS + [cmd], capture_output=True, text=True)
    return r.stdout.strip()

# Targeted kill: only the oracle launcher (Spice86\Spice86.dll), never 'Spice86.Tests' etc.
pids = ps("Get-CimInstance Win32_Process | Where-Object { $_.Name -eq 'dotnet.exe' -and $_.CommandLine -match 'Spice86.Spice86.dll|Spice86\\\\Spice86.dll' } | ForEach-Object { $_.ProcessId }")
for p in [x for x in pids.splitlines() if x.strip().isdigit()]:
    subprocess.run(["taskkill", "/PID", p.strip(), "/F"], capture_output=True)
    print("killed oracle pid", p.strip())
time.sleep(2)

repo = r'C:\Users\noalm\source\repos\DuneDemo'
env = os.environ.copy()
# C:\Jeux\Outils on PATH holds a stale libSkiaSharp (native 151) incompatible with SkiaSharp 4.159
env["PATH"] = ";".join(x for x in env.get("PATH", "").split(";") if x and os.path.normcase(x) != r"c:\jeux\outils")
proc = subprocess.Popen(
    ['dotnet', r'Spice86\Spice86.dll', '-e', r'dunedemo\DUNEDEM.EXE',
     '-a', 'FRA VGA ADL', '-c', 'dunedemo', '--Debug',
     '--Cycles', '3000',
     '--McpHttpPort', '3778', '--HttpApiPort', '0', '--GdbPort', '0'],
    cwd=repo, env=env)
print('oracle new pid:', proc.pid)

ok = False
for i in range(240):
    time.sleep(0.5)
    try:
        with urllib.request.urlopen('http://localhost:3778/health', timeout=2) as r:
            if r.status == 200:
                ok = True
                break
    except Exception:
        pass
print('mcp health:', ok, 'after', i + 1, 'tries')
if not ok:
    sys.exit(1)

sys.path.insert(0, os.path.join(repo, 'wasm', 'tools'))
import mcp_oracle
o = mcp_oracle.Oracle()
print('resume:', o.call('resume_emulator', {}))
time.sleep(3)

# Paused-oracle gate: sample IP twice, verify it moves
def sample():
    out = os.path.join(os.environ.get('TEMP', '.'), 'oracle_ip_gate.jsonl')
    r = subprocess.run(['python', '-X', 'utf8', os.path.join(repo, 'wasm', 'tools', 'capture', 'sample_ip_poll.py'),
                        '3778', '6', out, '2', '0'], capture_output=True, text=True)
    ips = []
    with open(out, encoding='utf-8') as f:
        for line in f:
            try:
                d = json.loads(line)
                if 'ip' in d:
                    ips.append((d['cs'], d['ip']))
            except Exception:
                pass
    return ips

ips1 = sample()
time.sleep(2)
ips2 = sample()
print('ip samples run1:', ips1[:3], '... distinct:', len(set(ips1)))
print('ip samples run2:', ips2[:3], '... distinct:', len(set(ips2)))
moving = len(set(ips1)) > 1 or len(set(ips2)) > 1
print('IP MOVING:', moving)
sys.exit(0 if moving else 2)