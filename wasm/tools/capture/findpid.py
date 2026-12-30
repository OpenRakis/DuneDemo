"""Find the PID listening on a TCP port and print its command line."""
import subprocess, sys

port = sys.argv[1] if len(sys.argv) > 1 else "3778"
out = subprocess.run(["netstat", "-ano", "-p", "TCP"], capture_output=True, text=True,
                     errors="replace").stdout
pids = []
for line in out.splitlines():
    if f":{port}" in line and "LISTENING" in line:
        pids.append(line.split()[-1])
print("pids", pids)
for p in pids:
    ps = f"(Get-CimInstance Win32_Process -Filter 'ProcessId={p}').CommandLine"
    o = subprocess.run(["powershell", "-NoProfile", "-Command", ps],
                       capture_output=True, text=True).stdout
    print(p, o.strip()[:600])