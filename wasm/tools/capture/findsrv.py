import subprocess, re

out = subprocess.run(["netstat", "-ano", "-p", "TCP"], capture_output=True).stdout.decode("latin-1")
pids = set()
for line in out.splitlines():
    if ":5235" in line and "LISTENING" in line:
        pids.add(line.split()[-1])
print("listening pids:", pids)

for pid in pids:
    r = subprocess.run(["powershell", "-NoProfile", "-Command",
                        f"(Get-CimInstance Win32_Process -Filter 'ProcessId={pid}').CommandLine"],
                       capture_output=True, text=True)
    print(pid, "->", r.stdout.strip()[:300])