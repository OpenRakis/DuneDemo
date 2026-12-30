"""Launch a fresh oracle, catch a target scene by color signature, dump FB indices.

usage: python oracle_fb_dump.py <port> <outPrefix> <mode> [waitSec]
  mode: logo -> frame has orange-ish pixels and is mostly black
"""
import json, subprocess, sys, time, os, urllib.request, base64

PORT = sys.argv[1] if len(sys.argv) > 1 else "3779"
OUT = sys.argv[2] if len(sys.argv) > 2 else r"logs\captures\oraclefb"
MODE = sys.argv[3] if len(sys.argv) > 3 else "logo"
WAIT = float(sys.argv[4]) if len(sys.argv) > 4 else 60
REPO = r"C:\Users\noalm\source\repos\DuneDemo"
MCP = f"http://localhost:{PORT}/mcp"
HDRS = {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"}


def post(body, timeout=60):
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


def call(name, args=None, timeout=120):
    return post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                 "params": {"name": name, "arguments": args or {}}}, timeout=timeout)


sys.path.insert(0, os.path.join(REPO, r"wasm\tools\capture"))
from pnganalyze import read_png, px

subprocess.run([sys.executable, os.path.join(REPO, r"wasm\tools\capture\killport.py"), PORT],
               capture_output=True)
time.sleep(1)
cmd = (f'"C:\\Program Files\\dotnet\\dotnet.exe" Spice86\\Spice86.dll -e dunedemo\\DUNEDEM.EXE '
       f'-a "FRA VGA ADL" -c dunedemo --McpHttpPort {PORT} --HttpApiPort 0 --GdbPort 0 '
       f'--ReloadCfgGraph false --Debug')
logf = open(os.path.join(REPO, "logs", f"oracle_fb_{PORT}.log"), "w", encoding="utf-8", errors="replace")
proc = subprocess.Popen(cmd, cwd=REPO, shell=True, stdout=logf, stderr=subprocess.STDOUT)
print("oracle pid", proc.pid)

t0 = time.time()
up = False
while time.time() - t0 < 90:
    try:
        with urllib.request.urlopen(f"http://localhost:{PORT}/health", timeout=2) as r:
            if r.status == 200:
                up = True
                break
    except Exception:
        time.sleep(1)
if not up:
    print("oracle never came up"); sys.exit(1)

post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}})
post({"jsonrpc": "2.0", "method": "notifications/initialized"})
call("resume_emulator")
print("resumed at", time.time())

# poll screenshots for the scene signature
t0 = time.time()
shot_path = os.path.join(REPO, "logs", "captures", "_shot.png")
found = False
while time.time() - t0 < WAIT and not found:
    r = call("screenshot", {}, timeout=60)
    try:
        data = None
        res = r["result"]
        for c in res.get("content", []):
            if c.get("type") == "image" or "data" in c:
                data = c.get("data")
                break
        fp = res.get("structuredContent", {}).get("FilePath")
        if data:
            open(shot_path, "wb").write(base64.b64decode(data))
        elif fp:
            import shutil; shutil.copyfile(fp, shot_path)
        if os.path.exists(shot_path):
            w, h, nch, out, plte, ct = read_png(shot_path)
            orange = black = 0
            for y in range(0, h, 3):
                for x in range(0, w, 3):
                    rr, gg, bb = px(out, w, nch, x, y, plte, ct)
                    if rr > 120 and 40 < gg < 200 and bb < 80: orange += 1
                    elif rr < 40 and gg < 40 and bb < 40: black += 1
            print(f"t={time.time()-t0:.1f} orange={orange} black={black}")
            if MODE == "logo" and orange > 20 and black > orange * 5:
                found = True
    except Exception as e:
        print("poll err", repr(e)[:120])
    time.sleep(0.4)

if not found:
    print("scene not caught"); sys.exit(2)

print("SCENE CAUGHT at t=%.1f; pausing" % (time.time() - t0))
call("pause_emulator")
time.sleep(0.5)

# dump FB A000:0 .. 0xF9FF in 4096-byte chunks (read_memory cap)
raw = bytearray()
for off in range(0, 64000, 4096):
    r = call("read_memory", {"segment": 0xA000, "offset": off, "length": 4096}, timeout=300)
    sc = r.get("result", {}).get("structuredContent", {}) if r else {}
    hexs = sc.get("Data") if isinstance(sc, dict) else None
    if not hexs:
        print("FB dump failed at", off, json.dumps(r)[:200]); break
    raw.extend(bytes.fromhex(hexs))
if len(raw) == 64000:
    open(OUT + "_fb.bin", "wb").write(bytes(raw))
    print("FB bytes:", len(raw), "->", OUT + "_fb.bin")

# palette: read_video_state_detailed
r = call("read_video_state_detailed", {}, timeout=60)
open(OUT + "_videostate.json", "w").write(json.dumps(r)[:200000])
print("video state keys:", json.dumps(r)[:400])

call("resume_emulator")
print("done")