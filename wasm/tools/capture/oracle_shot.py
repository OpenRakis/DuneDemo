import http.client, json, base64, sys, time

PORT = 3778

conn = http.client.HTTPConnection("localhost", PORT, timeout=30)


def post(body):
    headers = {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"}
    conn.request("POST", "/mcp", body, headers)
    r = conn.getresponse()
    text = r.read().decode("utf-8", errors="replace")
    for line in text.splitlines():
        if line.startswith("data:"):
            return json.loads(line[5:].strip())
    if text.strip():
        return json.loads(text)
    return None


post(json.dumps({"jsonrpc": "2.0", "id": 0, "method": "initialize",
                 "params": {"protocolVersion": "2025-03-26", "clientInfo": {"name": "cli", "version": "1.0"}}}))
post(json.dumps({"jsonrpc": "2.0", "method": "notifications/initialized"}))

name = sys.argv[1] if len(sys.argv) > 1 else "screenshot"
args = json.loads(sys.argv[2]) if len(sys.argv) > 2 else {}
resp = post(json.dumps({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                        "params": {"name": name, "arguments": args}}))
if "error" in resp:
    print("ERROR:", json.dumps(resp["error"]))
    sys.exit(1)
res = resp.get("result", {})
sc = res.get("structuredContent")
if sc:
    print(json.dumps(sc)[:2000])
for c in res.get("content", []):
    if c.get("type") == "image" or "data" in c:
        data = c.get("data")
        if data:
            out = f"logs/captures/oracle_{name}.png"
            with open(out, "wb") as f:
                f.write(base64.b64decode(data))
            print("saved", out, len(data))
        else:
            print(c.get("text", "")[:500])
    else:
        print(c.get("text", "")[:2000])