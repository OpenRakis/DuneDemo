"""Controlled A/B: restart oracle fresh, capture oracle + wasm timelines together.

usage: python syncAB.py [durationSec] [intervalSec]
"""
import json, subprocess, sys, time, os, urllib.request

DUR = int(sys.argv[1]) if len(sys.argv) > 1 else 280
IVL = float(sys.argv[2]) if len(sys.argv) > 2 else 1.0
REPO = r"C:\Users\noalm\source\repos\DuneDemo"
ORACLE_LOG = os.path.join(REPO, "logs", "oracle_restart.log")
WASM_OUT = os.path.join(REPO, r"logs\captures\sync-wasm")
ORACLE_OUT = os.path.join(REPO, r"logs\captures\sync-oracle")
MCP = "http://localhost:3778/mcp"
HDRS = {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"}


def post(body, timeout=30):
    req = urllib.request.Request(MCP, data=json.dumps(body).encode(), headers=HDRS)
    try:
        with urllib.request.urlopen(req, timeout=timeout) as r:
            text = r.read().decode("utf-8", "replace")
    except urllib.error.HTTPError as e:
        text = e.read().decode("utf-8", "replace") if e.fp else ""
    if "data:" in text:
        text = "\n".join(l[5:].lstrip() for l in text.splitlines() if l.startswith("data:"))
    try:
        return json.loads(text) if text.strip() else None
    except json.JSONDecodeError:
        return None


def call(name, args=None):
    return post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                 "params": {"name": name, "arguments": args or {}}})


# 1. kill old oracle on 3778
subprocess.run([sys.executable, os.path.join(REPO, r"wasm\tools\capture\killport.py"), "3778"],
               capture_output=True)
time.sleep(1)

# 2. relaunch oracle with the exact previous command line
cmd = (r'"C:\Program Files\dotnet\dotnet.exe" Spice86\Spice86.dll -e dunedemo\DUNEDEM.EXE '
       r'-a "FRA VGA ADL" -c dunedemo --McpHttpPort 3778 --HttpApiPort 0 --GdbPort 0 '
       r'--ReloadCfgGraph false --Debug')
logf = open(ORACLE_LOG, "w", encoding="utf-8", errors="replace")
proc = subprocess.Popen(cmd, cwd=REPO, shell=True, stdout=logf, stderr=subprocess.STDOUT)
print("oracle pid", proc.pid)

# 3. wait for MCP up
t0 = time.time()
up = False
while time.time() - t0 < 90:
    try:
        with urllib.request.urlopen("http://localhost:3778/health", timeout=2) as r:
            if r.status == 200:
                up = True
                break
    except Exception:
        time.sleep(1)
if not up:
    print("oracle MCP never came up"); sys.exit(1)
print("oracle MCP up after %.1fs" % (time.time() - t0))

# 4. handshake + resume (--Debug pauses at startup)
post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}})
post({"jsonrpc": "2.0", "method": "notifications/initialized"})
r = call("resume_emulator")
print("resume:", json.dumps(r)[:200] if r else None)
t_oracle0 = time.time()
print("ORACLE T0 =", t_oracle0)

# 5. launch both captures concurrently
wasmsnap = subprocess.Popen(
    ["node", os.path.join(REPO, r"wasm\tools\capture\wasmsnap.mjs"),
     "http://127.0.0.1:5235/", str(IVL), str(DUR), WASM_OUT, "9341"],
    cwd=REPO, stdout=open(os.path.join(REPO, r"logs\captures\sync-wasm-console.log"), "w", encoding="utf-8", errors="replace"),
    stderr=subprocess.STDOUT)
oracle_watch = subprocess.Popen(
    [sys.executable, os.path.join(REPO, r"wasm\tools\capture\oracle_watch.py"),
     "3778", str(DUR), ORACLE_OUT, str(IVL)],
    cwd=REPO, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
print("captures launched; waiting", DUR, "s")
wasmsnap.wait()
oracle_watch.wait()
print("both captures done")