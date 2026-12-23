$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Net.Http
$url = "http://localhost:3777/mcp"
$client = New-Object System.Net.Http.HttpClient
$client.DefaultRequestHeaders.Accept.Add([System.Net.Http.HttpMediaTypeWithQualityHeaderValue]::new("application/json"))
$client.DefaultRequestHeaders.Accept.Add([System.Net.Http.HttpMediaTypeWithQualityHeaderValue]::new("text/event-stream"))

function Send-Rpc($body, $wantResponse) {
  $content = New-Object System.Net.Http.StringContent($body, "application/json")
  $resp = $client.PostAsync($url, $content).GetAwaiter().GetResult()
  $text = $resp.Content.ReadAsStringAsync().GetAwaiter().GetResult()
  if ($text -like "data: *") { $text = $text -replace '^data:\s*', '' }
  if (-not $resp.IsSuccessStatusCode) { throw "$($resp.StatusCode) : $text" }
  if ($wantResponse) { $text | ConvertFrom-Json } else { $text }
}

Send-Rpc '{"jsonrpc":"2.0","id":0,"method":"initialize","params":{"protocolVersion":"2025-03-26","clientInfo":{"name":"cli","version":"1.0"}}}' $true | Out-Null
Send-Rpc '{"jsonrpc":"2.0","method":"notifications/initialized"}' $false | Out-Null

function Mcp-Call($name, $argsObj) {
  $argsJson = if ($argsObj) { $argsObj | ConvertTo-Json -Depth 8 -Compress } else { "{}" }
  $send = @{ jsonrpc="2.0"; id=1; method="tools/call"; params=@{ name=$name; arguments=(@{} + $argsObj) } } | ConvertTo-Json -Depth 8 -Compress
  $r = Send-Rpc $send $true
  if ($r.error) { throw "MCP error: $($r.error | ConvertTo-Json -Depth 5)" }
  $r.result
}

$cpu = (Mcp-Call "read_cpu_state" $null).structuredContent
"DS = 0x{0:X4}  CS = 0x{1:X4}  IP = 0x{2:X4}  SP = 0x{3:X4}" -f $cpu.DS, $cpu.CS, $cpu.IP, $cpu.SP
"AX=0x{0:X4} BX=0x{1:X4} CX=0x{2:X4} DX=0x{3:X4} SI=0x{4:X4} DI=0x{5:X4}" -f $cpu.AX,$cpu.BX,$cpu.CX,$cpu.DX,$cpu.SI,$cpu.DI

# Dump workspace region DS:0x100..0x1FF (tables at 0x132..0x1A3)
$mem = (Mcp-Call "read_memory" @{ segment = $cpu.DS; offset = 0x100; length = 0x100 }).structuredContent
$hex = $mem.HexBytes
if (-not $hex) { $hex = $mem.hex }
if (-not $hex) { $hex = ($mem.PSObject.Properties | ForEach-Object { $mem.$($_.Name) }) -join '' }
"raw type: $($hex.GetType().Name)"
$bytes = @()
if ($hex -is [byte[]]) { $bytes = $hex } else {
  $s = [string]$hex
  # could be "XX XX .." or raw chars
  $clean = ($s -replace '[^0-9a-fA-F]', '')
  for ($i = 0; $i -lt $clean.Length; $i += 2) { $bytes += [Convert]::ToByte($clean.Substring($i,2),16) }
}
"read $($bytes.Count) bytes"
for ($off = 0x100; $off -lt 0x200; $off += 16) {
  $line = ($bytes[($off-0x100)..($off-0x100+15)] | ForEach-Object { $_.ToString("x2") }) -join ' '
  "DS:{0:X4}  {1}" -f $off, $line
}