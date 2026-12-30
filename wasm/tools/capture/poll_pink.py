"""Poll the oracle MCP; save screenshots whose mean color is pink-dominant.

usage: python poll_pink.py [port] [seconds] [intervalSec] [outdir]
"""
import sys, time, json, base64, os, urllib.request, io

port = sys.argv[1] if len(sys.argv) > 1 else "3778"
seconds = int(sys.argv[2]) if len(sys.argv) > 2 else 120
interval = float(sys.argv[3]) if len(sys.argv) > 3 else 2.0
outdir = sys.argv[4] if len(sys.argv) > 4 else r"logs\captures\pink"
os.makedirs(outdir, exist_ok=True)
URL = f"http://localhost:{port}/mcp"
HDRS = {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"}


def post(body):
    req = urllib.request.Request(URL, data=json.dumps(body).encode(), headers=HDRS)
    try:
        with urllib.request.urlopen(req, timeout=60) as r:
            text = r.read().decode("utf-8", "replace")
    except urllib.error.HTTPError as e:
        text = e.read().decode("utf-8", "replace") if e.fp else ""
    if "data:" in text:
        text = "\n".join(l[5:].lstrip() for l in text.splitlines() if l.startswith("data:"))
    try:
        return json.loads(text) if text.strip() else None
    except json.JSONDecodeError:
        return None


post({"jsonrpc": "2.0", "id": 0, "method": "initialize",
      "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}})
post({"jsonrpc": "2.0", "method": "notifications/initialized"})


def call(name, args=None):
    r = post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
              "params": {"name": name, "arguments": args or {}}})
    return (r or {}).get("result")


def png_mean(path_bytes):
    # minimal PNG decode via zlib
    import zlib, struct
    d = path_bytes
    pos = 8
    idat = b""
    w = h = 0
    while pos < len(d):
        ln = struct.unpack(">I", d[pos:pos + 4])[0]
        typ = d[pos + 4:pos + 8]
        data = d[pos + 8:pos + 8 + ln]
        if typ == b"IHDR":
            w, h, bd, ct = struct.unpack(">IIBB", data[:10])
        elif typ == b"IDAT":
            idat += data
        pos += 12 + ln
    raw = zlib.decompress(idat)
    # assume 8-bit RGB or RGBA
    ch = 3 if bd == 8 and ct == 2 else 4
    stride = w * ch
    out = bytearray(w * h * 3)
    prev = bytearray(stride)
    p = 0
    for y in range(h):
        f = raw[p]; p += 1
        line = bytearray(raw[p:p + stride]); p += stride
        if f == 1:
            for i in range(ch, stride):
                line[i] = (line[i] + line[i - ch]) & 255
        elif f == 2:
            for i in range(stride):
                line[i] = (line[i] + prev[i]) & 255
        elif f == 3:
            for i in range(stride):
                a = line[i - ch] if i >= ch else 0
                line[i] = (line[i] + ((a + prev[i]) >> 1)) & 255
        elif f == 4:
            for i in range(stride):
                a = line[i - ch] if i >= ch else 0
                b = prev[i]
                c = prev[i - ch] if i >= ch else 0
                pp = a + b - c
                pa, pb, pc = abs(pp - a), abs(pp - b), abs(pp - c)
                pr = a if (pa <= pb and pa <= pc) else (b if pb <= pc else c)
                line[i] = (line[i] + pr) & 255
        for x in range(w):
            out[(y * w + x) * 3] = line[x * ch]
            out[(y * w + x) * 3 + 1] = line[x * ch + 1]
            out[(y * w + x) * 3 + 2] = line[x * ch + 2]
        prev = line
    # mean of border strip (top area) + overall
    rs = gs = bs = 0
    n = 0
    for i in range(0, len(out), 3 * 7):
        rs += out[i]; gs += out[i + 1]; bs += out[i + 2]; n += 1
    return (rs / n, gs / n, bs / n)


t0 = time.time()
i = 0
while time.time() - t0 < seconds:
    t = time.time() - t0
    r = call("screenshot")
    data = None
    if r:
        for c in r.get("content") or []:
            if c.get("data"):
                data = c["data"]
    if data:
        raw = base64.b64decode(data)
        m = png_mean(raw)
        # pink scene signature: R high, G mid-low, B mid (pink ~ (230,170,200))
        R, G, B = m
        if R > 150 and R - G > 40 and B > G:
            fn = os.path.join(outdir, f"pink_{int(t):04d}.png")
            open(fn, "wb").write(raw)
            print(f"t={t:.1f} mean=({R:.0f},{G:.0f},{B:.0f}) -> {fn}")
    time.sleep(max(0.0, interval - (time.time() - t0)))
print("done")