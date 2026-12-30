import subprocess

ps = (
    "Get-CimInstance Win32_Process | "
    "ForEach-Object { \"$($_.ProcessId)|$($_.CommandLine)\" }"
)
out = subprocess.run(
    ["powershell", "-NoProfile", "-Command", ps],
    capture_output=True,
)
txt = out.stdout.decode("utf-8", "replace")
for line in txt.splitlines():
    low = line.lower()
    if any(k in low for k in ("spice86", "dunedem", "dunedemo", "chrome", "node ", "dotnet")):
        print(line[:700])