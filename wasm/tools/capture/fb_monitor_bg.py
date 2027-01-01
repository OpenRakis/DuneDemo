"""Background fbNZ monitor: logs engine t, ES, IP, fbNZ to nz_monitor_bg.jsonl."""
import json, urllib.request, time, sys, os

BASE = "http://localhost:3778"
OUT = os.path.join(os.path.dirname(__file__), "..", "..", "..", "logs", "nz_monitor_bg.jsonl")

def rpc(method, params, id=1):
    body = json.dumps({"jsonrpc":"2.0","id":id,"method":method,"params":params or {}}).encode()
    req = urllib.request.Request(BASE + "/mcp", data=body,
        headers={"Content-Type":"application/json","Accept":"application/json, text/event-stream"})
    try:
        with urllib.request.urlopen(req, timeout=30) as r:
            text = r.read().decode()
    except urllib.error.HTTPError:
        return None
    for line in text.splitlines():
        if line.startswith("data:"):
            return json.loads(line[5:].strip())
    return json.loads(text)

def fb_nz():
    total = 0
    off = 0
    while off < 64000:
        ln = min(4096, 64000 - off)
        r = rpc("tools/call", {"name": "read_memory", "arguments": {"segment": 0xA000, "offset": off, "length": ln}})
        sc = r.get("result", {}).get("structuredContent", {}) if r else {}
        hexs = None
        if sc:
            for k in sc:
                if k.lower() in ("data", "bytes", "hex", "hexbytes"):
                    hexs = sc[k]; break
        if hexs is None:
            return None
        b = bytes.fromhex(hexs) if isinstance(hexs, str) else bytes(hexs)
        total += sum(1 for x in b if x)
        off += ln
    return total

while True:
    try:
        r = rpc("tools/call", {"name": "read_cpu_state", "arguments": {}})
        sc = r.get("result", {}).get("structuredContent", {}) if r else {}
        t = sc.get("Cycles", 0) / 3000000
        nz = fb_nz()
        rec = {"t": round(t, 1), "es": sc.get("ES", 0), "ip": sc.get("IP", 0), "nz": nz}
        with open(OUT, "a") as f:
            f.write(json.dumps(rec) + "\n")
        print(json.dumps(rec), flush=True)
    except Exception as e:
        print("err", e, flush=True)
    time.sleep(2.0)