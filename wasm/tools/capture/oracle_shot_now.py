"""Pause the oracle, screenshot its VGA window, save + report size.

Usage: python oracle_shot_now.py [out.png]
"""
import sys, os, shutil, glob, time
sys.path.insert(0, os.path.join(os.path.dirname(__file__), ".."))
import mcp_oracle

out = sys.argv[1] if len(sys.argv) > 1 else os.path.join(
    os.path.dirname(__file__), "..", "..", "..", "logs", "captures", "oracle-now.png")
o = mcp_oracle.Oracle()
print("pause:", o.call("pause_emulator", {}))
tmpdir = os.path.expandvars(r"%LOCALAPPDATA%\Temp\spice86-mcp-screenshots")
before = set(glob.glob(os.path.join(tmpdir, "*.png"))) if os.path.isdir(tmpdir) else set()
res = o.call("screenshot", {})
sc = res.get("structuredContent", res) if isinstance(res, dict) else {}
fp = sc.get("FilePath") if isinstance(sc, dict) else None
print("screenshot FilePath:", fp, "size:", sc.get("FileSizeBytes") if isinstance(sc, dict) else "?")
if fp and os.path.exists(fp):
    shutil.copyfile(fp, out)
    print("saved:", out, os.path.getsize(out), "bytes")
else:
    # fall back: newest file in tmpdir
    after = set(glob.glob(os.path.join(tmpdir, "*.png"))) if os.path.isdir(tmpdir) else set()
    new = after - before
    if new:
        newest = max(new, key=os.path.getmtime)
        shutil.copyfile(newest, out)
        print("saved (fallback):", out, os.path.getsize(out), "bytes")
    else:
        print("no png found")