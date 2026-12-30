"""Kill the process listening on a TCP port (Windows)."""
import subprocess, sys, time

port = sys.argv[1] if len(sys.argv) > 1 else "5235"

def run(cmd):
    return subprocess.run(cmd, capture_output=True, encoding="utf-8", errors="replace")

out = run(["netstat", "-ano", "-p", "TCP"]).stdout
pids = set()
for line in out.splitlines():
    if f":{port}" in line and "LISTENING" in line:
        pids.add(line.split()[-1])
print("killing", pids or "(none)")
for p in pids:
    run(["taskkill", "/PID", p, "/F", "/T"])
time.sleep(2)
out = run(["netstat", "-ano", "-p", "TCP"]).stdout
still = [l for l in out.splitlines() if f":{port}" in l and "LISTENING" in l]
print("still listening:", len(still))