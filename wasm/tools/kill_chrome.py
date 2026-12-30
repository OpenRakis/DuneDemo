# Terminate every chrome.exe process (fresh-restart rule after wasm rebuilds).
import subprocess, re, os, signal, sys

out = subprocess.run(["tasklist", "/FI", "IMAGENAME eq chrome.exe", "/FO", "CSV", "/NH"],
                     capture_output=True, text=True).stdout
pids = sorted({int(m.group(1)) for m in re.finditer(r'"chrome\.exe","(\d+)"', out)})
print("chrome pids:", pids)
for p in pids:
    try:
        os.kill(p, signal.SIGTERM)
    except ProcessLookupError:
        pass
print("killed:", len(pids))