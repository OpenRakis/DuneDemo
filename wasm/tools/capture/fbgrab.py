"""Grab the oracle's VGA framebuffer (A000:0000, 64000 bytes) in 4K chunks.

usage: python fbgrab.py <out.png> [--port 3778]
"""
import json
import os
import shutil
import sys

sys.path.insert(0, r"wasm\tools\capture")
import mcpcli  # noqa: E402

from PIL import Image  # noqa: E402


def call(tool, args, port):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": tool, "arguments": args}}, port=port)
    if r is None:
        raise SystemExit(f"{tool} returned nothing")
    if "error" in r:
        raise SystemExit(f"{tool} error: {r['error']}")
    return r.get("result", {}).get("structuredContent") or {}


def grab_fb(port):
    out = bytearray(64000)
    for off in range(0, 64000, 4096):
        sc = call("read_memory", {"segment": 40960, "offset": off, "length": 4096}, port)
        if not sc.get("success", True):
            raise SystemExit(f"read_memory failed: {sc}")
        out[off:off + 4096] = bytes.fromhex(sc["Data"])
    return bytes(out)


if __name__ == "__main__":
    port = "3778"
    if "--port" in sys.argv:
        port = sys.argv[sys.argv.index("--port") + 1]
    out_png = sys.argv[1]
    mcpcli.handshake(port)
    shot = call("screenshot", {}, port)
    fp = shot.get("FilePath")
    if fp and os.path.exists(fp):
        shutil.copy(fp, out_png.replace(".png", "-shot.png"))
    b = grab_fb(port)
    call("resume_emulator", {}, port)
    print("fb len", len(b), "nonzero", sum(1 for x in b if x))
    im = Image.frombytes("L", (320, 200), b)
    im.resize((640, 400), Image.NEAREST).save(out_png)