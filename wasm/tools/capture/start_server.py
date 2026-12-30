"""Start the wasm browser server (5235) detached, wait for HTTP 200.

Usage: start_server.py
"""
import subprocess, time, urllib.request, os, sys

ROOT = r"C:\Users\noalm\source\repos\DuneDemo"
err = open(os.path.join(ROOT, "logs", "server5235.err"), "w")
DETACHED_PROCESS = 0x00000008
CREATE_NEW_PROCESS_GROUP = 0x00000200
p = subprocess.Popen(
    ["dotnet", "run", "--project", r"wasm\DuneRepro\DuneRepro.Browser", "-c", "Debug", "--no-build"],
    cwd=ROOT, stdout=subprocess.DEVNULL, stderr=err,
    creationflags=DETACHED_PROCESS | CREATE_NEW_PROCESS_GROUP,
)
print("server pid", p.pid)
for i in range(60):
    time.sleep(2)
    try:
        with urllib.request.urlopen("http://localhost:5235/", timeout=2) as r:
            print("HTTP", r.status, "after", (i + 1) * 2, "s")
            sys.exit(0)
    except Exception:
        pass
print("TIMEOUT waiting for 5235")
sys.exit(1)