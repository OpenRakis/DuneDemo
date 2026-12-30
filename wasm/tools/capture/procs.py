"""List processes by image name filter. Usage: procs.py [filter...]"""
import subprocess, sys
f = sys.argv[1] if len(sys.argv) > 1 else ""
cmd = ["tasklist", "/FO", "CSV", "/NH"]
if f:
    cmd += [f"/FI", f"IMAGENAME eq {f}"]
out = subprocess.run(cmd, capture_output=True, encoding="utf-8", errors="replace").stdout
rows = [r for r in out.splitlines() if r.strip()]
if f:
    print(f"{f}: {len(rows)} running")
for r in rows[:40]:
    print(r)