param(
    [int]$Port = 3777,
    [double]$DurationSeconds = 15,
    [string]$OutFile = "",
    [int]$MaxHits = 400000
)
# Captures the AdLib OPL port-write stream (0x388 index / 0x389 value) from a live
# Spice86 MCP instance by setting IO_WRITE breakpoints on the two ports and polling
# pause_emulator: "Already paused" == a breakpoint fired since the last resume.
$ErrorActionPreference = "Stop"
$url = "http://localhost:$Port/mcp"
$client = New-Object System.Net.Http.HttpClient
$client.Timeout = [TimeSpan]::FromSeconds(30)
$client.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json, text/event-stream") | Out-Null

function Send-Rpc($body) {
    $content = New-Object System.Net.Http.StringContent($body, [System.Text.Encoding]::UTF8, "application/json")
    $resp = $client.PostAsync($url, $content).GetAwaiter().GetResult()
    $text = $resp.Content.ReadAsStringAsync().GetAwaiter().GetResult()
    if (-not $resp.IsSuccessStatusCode) { throw "HTTP $([int]$resp.StatusCode) : $text" }
    $payload = ($text -split "`r?`n" | Where-Object { $_ -match '^data:\s?' } | ForEach-Object { $_ -replace '^data:\s*', '' }) -join ''
    if (-not $payload) { return $null }
    return ($payload | ConvertFrom-Json)
}

function Mcp-Call($name, $argsObj) {
    $send = @{ jsonrpc="2.0"; id=1; method="tools/call";
              params=@{ name=$name; arguments=$argsObj } } | ConvertTo-Json -Depth 16 -Compress
    $r = Send-Rpc $send
    if ($null -ne $r.error) { throw "MCP error: $($r.error | ConvertTo-Json -Depth 5 -Compress)" }
    return $r.result
}

function Structured($res) { if ($null -ne $res.structuredContent) { $res.structuredContent } else { $null } }

# Handshake
Send-Rpc '{"jsonrpc":"2.0","id":0,"method":"initialize","params":{"protocolVersion":"2025-03-26","capabilities":{},"clientInfo":{"name":"mcpcompare","version":"1.0"}}}' | Out-Null
Send-Rpc '{"jsonrpc":"2.0","method":"notifications/initialized"}' | Out-Null

# IO_WRITE breakpoints: address == port number.
$bpIndex = Mcp-Call "add_breakpoint" @{ address = 904; type = "IO_WRITE"; condition = $null }
$bpValue = Mcp-Call "add_breakpoint" @{ address = 905; type = "IO_WRITE"; condition = $null }
Write-Host ("breakpoints: index={0} value={1}" -f ($bpIndex | ConvertTo-Json -Compress), ($bpValue | ConvertTo-Json -Compress))

# Make sure we start from running.
$null = Mcp-Call "resume_emulator" $null

$hits = New-Object System.Collections.ArrayList
$polls = 0
$selfPaused = 0
$hitByPort = @{ 904 = 0; 905 = 0 }
$sw = [System.Diagnostics.Stopwatch]::StartNew()
$lastCycles = -1
$cycleAdvance = 0

while ($sw.Elapsed.TotalSeconds -lt $DurationSeconds) {
    $polls++
    $r = Mcp-Call "pause_emulator" $null
    $msg = (Structured $r).Message
    if ($msg -eq "Already paused") {
        # A breakpoint fired since the last resume.
        $state = Structured (Mcp-Call "read_cpu_state" $null)
        $port = [int]($state.EDX -band 0xFFFF)
        $val  = [int]($state.EAX -band 0xFF)
        $ip   = [int]$state.IP
        $cs   = [int]$state.CS
        $cyc  = [int64]$state.Cycles
        if ($hitByPort.ContainsKey($port)) { $hitByPort[$port]++ } else { $hitByPort[$port] = 1 }
        if ($hits.Count -lt $MaxHits) { [void]$hits.Add(("{0:X4}:{1:X2}:{2}:{3:X4}:{4:X4}" -f $port, $val, $cyc, $cs, $ip)) }
        if ($lastCycles -ge 0) { $cycleAdvance += ($cyc - $lastCycles) }
        $lastCycles = $cyc
        $null = Mcp-Call "resume_emulator" $null
    } else {
        # "Paused" == we initiated a pause on a running emulator => no hit this poll.
        $selfPaused++
        $null = Mcp-Call "resume_emulator" $null
        Start-Sleep -Milliseconds 2
    }
}
$sw.Stop()

# Clean up breakpoints so we don't leave the oracle throttled.
$null = Mcp-Call "clear_breakpoints" $null
$null = Mcp-Call "resume_emulator" $null

$elapsed = $sw.Elapsed.TotalSeconds
$total = $hits.Count
Write-Host ("elapsed={0:N2}s polls={1} selfPaused={2} hits={3} rate={4:N1}/s cycleAdvance~{5}" -f $elapsed, $polls, $selfPaused, $total, ($total / [Math]::Max($elapsed,0.001)), $cycleAdvance)
Write-Host ("hits by port: 388={0} 389={1} other={2}" -f $hitByPort[904], $hitByPort[905], (($hitByPort.Keys | Where-Object { $_ -ne 904 -and $_ -ne 905 } | ForEach-Object { "$_=$($hitByPort[$_])" }) -join ','))

if ($OutFile) {
    $hits | Set-Content -Path $OutFile -Encoding UTF8
    Write-Host "wrote $($hits.Count) hits to $OutFile"
}

# Show the first 40 hits to inspect the (index,value) pairing pattern.
Write-Host "first hits (port:value:cycles):"
$hits | Select-Object -First 40 | ForEach-Object { Write-Host "  $_" }