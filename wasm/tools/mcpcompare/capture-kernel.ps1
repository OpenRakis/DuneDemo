param(
    [int]$Port = 3777,
    [double]$DurationSeconds = 15,
    [string]$OutFile = "",
    [int]$MaxHits = 2000000,
    [int]$KernelLinear = 135932   # 0x20A2:0x08DC -- OPL write kernel entry (runtime base 0x20A2; the demo relocates the player +4 paragraphs above the 0x209E image address)
)
# Windows PowerShell 5.1 does not auto-load System.Net.Http; load it explicitly so
# the script works under both 5.1 and 7+.
if (-not ("System.Net.Http.HttpClient" -as [type])) {
    Add-Type -AssemblyName System.Net.Http | Out-Null
}
# Captures the AdLib OPL register-write stream from a live Spice86 MCP instance by placing
# ONE CPU_EXECUTION_ADDRESS breakpoint at the music player's write-kernel entry (0x209E:08DC).
#
# Why this works (verified against Spice86 source):
#  * An enabled execution breakpoint makes EmulatorBreakpointsManager.HasActiveBreakpoints true,
#    so CfgCpu.ExecuteOneNode runs CheckExecutionBreakPointsAt + WaitIfPaused per instruction
#    (even inside hot blocks, via ExecuteBlock -> ExecuteOneNode). That yields instruction-granular
#    pauses with EDX/EAX still holding the values the kernel was entered with.
#  * The kernel writes AL -> port 0x388 (index) then AH -> port 0x389 (value). At entry
#    EAX == (value<<8)|index, so one pause == one (index,value) OPL register write.
#
# poll pause_emulator: "Already paused" == the breakpoint fired since the last resume.
$ErrorActionPreference = "Stop"
$url = "http://localhost:$Port/mcp"
$client = New-Object System.Net.Http.HttpClient
$client.Timeout = [TimeSpan]::FromSeconds(30)
$client.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json, text/event-stream") | Out-Null

function Send-Rpc($body) {
    # 2-arg form: the 3-arg (string, Encoding, mediaType) constructor throws on PS 5.1.
    $content = New-Object System.Net.Http.StringContent($body, "application/json")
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

# Handshake (must precede the first tools/call on this connection).
Send-Rpc '{"jsonrpc":"2.0","id":0,"method":"initialize","params":{"protocolVersion":"2025-03-26","capabilities":{},"clientInfo":{"name":"mcpcompare","version":"1.0"}}}' | Out-Null
Send-Rpc '{"jsonrpc":"2.0","method":"notifications/initialized"}' | Out-Null

# The single execution breakpoint at the kernel entry.
$bp = Mcp-Call "add_breakpoint" @{ address = $KernelLinear; type = "CPU_EXECUTION_ADDRESS"; condition = $null }
Write-Host ("kernel breakpoint: {0}" -f ($bp | ConvertTo-Json -Compress))

$null = Mcp-Call "resume_emulator" $null

$hits = New-Object System.Collections.ArrayList
$polls = 0
$selfPaused = 0
$dsValues = @{}
$sw = [System.Diagnostics.Stopwatch]::StartNew()
$lastCycles = -1
$cycleAdvance = 0

while ($sw.Elapsed.TotalSeconds -lt $DurationSeconds) {
    $polls++
    $r = Mcp-Call "pause_emulator" $null
    $msg = (Structured $r).Message
    if ($msg -eq "Already paused") {
        # Breakpoint fired since the last resume.
        $state = Structured (Mcp-Call "read_cpu_state" $null)
        $eax = [uint32]$state.EAX
        $edx = [uint32]$state.EDX
        $index = [int]($eax -band 0xFF)
        $value = [int](($eax -band 0xFF00) -shr 8)
        $ds   = [int]$state.DS
        $ip   = [int]$state.IP
        $cs   = [int]$state.CS
        $cyc  = [int64]$state.Cycles
        if ($dsValues.ContainsKey($ds)) { $dsValues[$ds]++ } else { $dsValues[$ds] = 1 }
        if ($hits.Count -lt $MaxHits) {
            [void]$hits.Add(("{0:X2}:{1:X2}:{2}:{3:X4}:{4:X4}" -f $index, $value, $cyc, $cs, $ip))
        }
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

$null = Mcp-Call "clear_breakpoints" $null
$null = Mcp-Call "resume_emulator" $null

$elapsed = $sw.Elapsed.TotalSeconds
$total = $hits.Count
Write-Host ("elapsed={0:N2}s polls={1} selfPaused={2} hits={3} rate={4:N1}/s cycleAdvance~{5}" -f $elapsed, $polls, $selfPaused, $total, ($total / [Math]::Max($elapsed,0.001)), $cycleAdvance)
Write-Host ("DS values seen at kernel entry: {0}" -f (($dsValues.GetEnumerator() | Sort-Object Value -Descending | ForEach-Object { "0x{0:X4}x{1}" -f $_.Key, $_.Value }) -join ', '))

if ($OutFile) {
    $hits | Set-Content -Path $OutFile -Encoding UTF8
    Write-Host "wrote $($hits.Count) hits to $OutFile"
}

Write-Host "first 48 hits (index:value:cycles:cs:ip):"
$hits | Select-Object -First 48 | ForEach-Object { Write-Host "  $_" }