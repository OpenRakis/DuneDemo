import importlib.util, json, time, sys
spec = importlib.util.spec_from_file_location("mcpcli", r"wasm\tools\capture\mcpcli.py")
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)
m.handshake(3778)

def call(name, args=None):
    return m.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                   "params": {"name": name, "arguments": args or {}}}, port=3778)

BP_LINEAR = 0x1DCB7  # 1CFC:0CF7
BP_CS, BP_IP = 0x1CFC, 0x0CF7

print("bp:", json.dumps(call("add_breakpoint", {"address": BP_LINEAR, "type": "CPU_EXECUTION_ADDRESS", "condition": None}))[:160])

def read_state():
    c = (call("read_cpu_state") or {}).get("result", {}).get("structuredContent") or {}
    return c

hits = 0
samples = []
t0 = time.time()
while time.time() - t0 < 60 and hits < 6:
    call("resume_emulator")
    time.sleep(0.4)
    call("pause_emulator")  # pauses wherever it is (or BP already paused it)
    c = read_state()
    cs, ip = c.get("CS"), c.get("IP")
    atbp = (cs == BP_CS and ip == BP_IP)
    if atbp:
        hits += 1
        samples.append({k: c.get(k) for k in ("CS","IP","DS","ES","SS","ECX","EAX","EBX","EDX","ESI","EDI","EBP")})
        print("BP HIT", hits, json.dumps(samples[-1]))
    time.sleep(0.05)

print("real BP hits:", hits, "of", round(time.time()-t0,1), "s")
call("clear_breakpoints")
call("resume_emulator")
if samples:
    # also grab source bytes at DS:SI for first sample
    s = samples[0]
    ds, si = s.get("DS"), s.get("ESI")
    if isinstance(ds,int) and isinstance(si,int):
        mem = call("read_memory", {"segment": ds, "offset": si, "length": 64})
        print("src@DS:SI:", str((mem or {}).get("result",{}).get("structuredContent",{}))[:300])