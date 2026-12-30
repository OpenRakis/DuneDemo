import importlib.util, json, time
spec = importlib.util.spec_from_file_location("mcpcli", r"wasm\tools\capture\mcpcli.py")
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)
m.handshake(3778)

def call(name, args=None):
    return m.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                   "params": {"name": name, "arguments": args or {}}}, port=3778)

def cpu():
    c = (call("read_cpu_state") or {}).get("result", {}).get("structuredContent") or {}
    return {k: c.get(k) for k in ("CS","IP","DS","ES","SS","ECX","EAX","EBX","EDX","ESI","EDI","EBP","Cycles")}

# ensure running
print("resume:", json.dumps(call("resume_emulator"))[:100])
time.sleep(0.5)
print("bp:", json.dumps(call("add_breakpoint", {"address": 0x1DCB7, "type": "CPU_EXECUTION_ADDRESS", "condition": None}))[:150])

# poll until paused
t0 = time.time()
paused = False
while time.time() - t0 < 30:
    r = call("pause_emulator")
    msg = json.dumps(r)
    if "Already paused" in msg:
        paused = True
        break
    time.sleep(0.05)
print("paused:", paused, "after", round(time.time()-t0, 2), "s")

if paused:
    for i in range(3):
        print("state", i, cpu())
        time.sleep(0.4)
    # does read_cpu_state keep it paused?
    time.sleep(1.0)
    print("state after 1s idle:", cpu())
call("clear_breakpoints")
print("resume:", json.dumps(call("resume_emulator"))[:100])