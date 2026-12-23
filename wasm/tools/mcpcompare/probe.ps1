param(
    [int]$Port = 3777,
    [string]$CallsFile = "",
    [string]$Calls = ""
)
$ErrorActionPreference = "Stop"
$url = "http://localhost:$Port/mcp"
$client = New-Object System.Net.Http.HttpClient
$client.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json, text/event-stream") | Out-Null

function Send-Rpc($body) {
    $content = New-Object System.Net.Http.StringContent($body, [System.Text.Encoding]::UTF8, "application/json")
    $resp = $client.PostAsync($url, $content).GetAwaiter().GetResult()
    $text = $resp.Content.ReadAsStringAsync().GetAwaiter().GetResult()
    if (-not $resp.IsSuccessStatusCode) { throw "HTTP $([int]$resp.StatusCode) : $text" }
    # SSE framing: keep only the payload lines ("data: {...}"), strip event:/id: lines.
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

Send-Rpc '{"jsonrpc":"2.0","id":0,"method":"initialize","params":{"protocolVersion":"2025-03-26","capabilities":{},"clientInfo":{"name":"cli","version":"1.0"}}}' | Out-Null
Send-Rpc '{"jsonrpc":"2.0","method":"notifications/initialized"}' | Out-Null

$callList = @()
if ($CallsFile) {
    $callList = @(Get-Content $CallsFile -Raw | ConvertFrom-Json)
} elseif ($Calls) {
    foreach ($line in ($Calls -split "`n")) {
        $line = $line.Trim()
        if (-not $line) { continue }
        $callList += ,($line | ConvertFrom-Json)
    }
}

foreach ($call in $callList) {
    $name = $call.name
    $argsObj = $call.arguments
    Write-Host "=== $name ==="
    try {
        $res = Mcp-Call $name $argsObj
        if ($null -ne $res.structuredContent) { $res.structuredContent | ConvertTo-Json -Depth 12 -Compress }
        elseif ($null -ne $res.content) { $res.content | ForEach-Object { if ($_.type -eq 'text') { $_.text } else { $_ | ConvertTo-Json -Depth 8 -Compress } } }
        else { $res | ConvertTo-Json -Depth 12 -Compress }
    } catch {
        Write-Host "ERROR: $_"
    }
}