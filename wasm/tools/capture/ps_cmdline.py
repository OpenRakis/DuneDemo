import subprocess
ps = 'Get-CimInstance Win32_Process | Where-Object { $_.Name -match "dotnet|Spice86" } | ForEach-Object { "$($_.ProcessId) :: $($_.CommandLine)" }'
out = subprocess.run(["powershell", "-NoProfile", "-Command", ps], capture_output=True, text=True).stdout
print(out[:3000])