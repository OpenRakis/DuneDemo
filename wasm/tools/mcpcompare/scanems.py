"""Scan all EMS pages for WORMINTR signatures."""
import json
import mcpcall

PATS = {
    "decoded-header": "1C6232000518",
    "compressed-header": "6465006619 63".replace(" ", ""),
}

def call(tool, args):
    body = json.dumps({
        "jsonrpc": "2.0", "id": 1, "method": "tools/call",
        "params": {"name": tool, "arguments": args},
    })
    out = json.loads(mcpcall.post(body))
    if "error" in out:
        raise SystemExit("MCP error: " + json.dumps(out["error"]))
    return out["result"].get("structuredContent", {})


state = call("read_ems_state", {})
hits = 0
for h in state["Handles"]:
    hid = h["HandleId"]
    npages = h["AllocatedPages"]
    for pname, pat in PATS.items():
        for page in range(npages):
            sc = call("search_ems_memory", {
                "handle": hid, "logicalPage": page, "pattern": pat,
                "startOffset": 0, "length": 16384, "limit": 4})
            matches = sc.get("Matches", [])
            if matches:
                hits += 1
                print(f"HIT handle={hid} page={page} pat={pname}: {matches}")
print(f"scan done, {hits} hits")