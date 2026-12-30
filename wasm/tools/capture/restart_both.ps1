$ErrorActionPreference = 'Continue'
$repo = 'C:\Users\noalm\source\repos\DuneDemo'

# 1. kill oracle (dotnet Spice86) — find by command line
$oraclePids = Get-CimInstance Win32_Process | Where-Object { $_.CommandLine -match 'Spice86\.dll' -and $_.Name -eq 'dotnet.exe' } | ForEach-Object { $_.ProcessId }
foreach ($p in $oraclePids) { Write-Host "killing oracle pid $p"; Stop-Process -Id $p -Force -ErrorAction SilentlyContinue }
Start-Sleep -Seconds 2

# 2. kill chrome
Get-Process chrome -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2

# 3. launch oracle fresh (same args as before)
$orci = Start-Process -FilePath 'dotnet' -ArgumentList 'Spice86\Spice86.dll','-e','dunedemo\DUNEDEM.EXE','-a','"FRA VGA ADL"','-c','dunedemo','--Debug','--McpHttpPort','3778','--HttpApiPort','0','--GdbPort','0' -WorkingDirectory $repo -PassThru
Write-Host "oracle pid: $($orci.Id)"

# 4. wait for MCP health on 3778
$ok = $false
for ($i = 0; $i -lt 60; $i++) {
  Start-Sleep -Milliseconds 500
  try {
    $r = Invoke-WebRequest -Uri 'http://localhost:3778/health' -UseBasicParsing -TimeoutSec 2
    if ($r.StatusCode -eq 200) { $ok = $true; break }
  } catch { }
}
Write-Host "mcp health: $ok after $i tries"

# 5. resume oracle (it starts paused with --Debug)
Push-Location "$repo\wasm\tools\capture"
python -X utf8 -c "import sys; sys.path.insert(0,'..'); import mcp_oracle; o=mcp_oracle.Oracle(); print('resume:', o.call('resume_emulator', {}))"
Pop-Location

# 6. launch visible chrome fresh
Start-Process chrome -ArgumentList '--remote-debugging-port=9334','--user-data-dir=C:\Users\noalm\AppData\Local\Temp\dunedemo-chrome','--no-first-run','--no-default-browser-check','--window-size=1280,900','http://localhost:5235/'
Write-Host "chrome launched at $(Get-Date -Format HH:mm:ss.fff)"
Start-Sleep -Seconds 3
Write-Host "done"