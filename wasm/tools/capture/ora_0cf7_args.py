import importlib.util, json, time, sys
spec = importlib.util.spec_from_file_location("mcpcli", r"wasm\tools\capture\mcpcli.py")
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)
m.handshake(3778)

def call(name, args=None):
    return m.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                   "params": {"name": name, "arguments": args or {}}}, port=3778)

# linear of 1CFC:0CF7 = 0x1CFC*16 + 0xCF7
addr = 0x1CFC * 16 + 0x0CF7
r = call("add_breakpoint", {"address": addr, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
print("bp:", json.dumps(r)[:200])

hits = 0
t0 = time.time()
while time.time() - t0 < 90 and hits < 8:
    r = call("pause_emulator")
    txt = json.dumps(r)
    if "Already paused" in txt or "Paused" in txt:
        cpu = call("read_cpu_state")
        c = (cpu or {}).get("result", {}).get("structuredContent") or {}
        # flatten: find register fields
        def g(k):
            v = c.get(k)
            return v
        print("HIT", hits, json.dumps(c)[:600])
        # read source at DS:SI
        ds = c.get("DS") or c.get("ds")
        si = c.get("SI") or c.get("si")
        if isinstance(ds, int) and isinstance(si, int):
            mem = call("read_memory", {"segment": ds, "offset": si, "length": 64})
            sc = (mem or {}).get("result", {}).get("structuredContent", {})
            print("  src:", str(sc.get("Data"))[:200])
        hits += 1
        call("resume_emulator")
        time.sleep(0.3)
    else:
        time.sleep(1)
r = call("clear_breakpoints")
print("cleared:", json.dumps(r)[:100], "hits:", hits)