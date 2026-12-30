import importlib.util, json, time
spec = importlib.util.spec_from_file_location("mcpcli", r"wasm\tools\capture\mcpcli.py")
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)
m.handshake(3778)

def call(name, args=None):
    return m.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                   "params": {"name": name, "arguments": args or {}}}, port=3778)

def read_state():
    c = (call("read_cpu_state") or {}).get("result", {}).get("structuredContent") or {}
    return c

# control BP: 017E:B300 (TimerIrqHandler) -> linear 0x17E0+0xB300 = 0xCBE0
CTRL = 0x17E * 16 + 0xB300
print("ctrl bp:", json.dumps(call("add_breakpoint", {"address": CTRL, "type": "CPU_EXECUTION_ADDRESS", "condition": None}))[:160])

hits = 0
states = set()
t0 = time.time()
while time.time() - t0 < 30 and hits < 20:
    call("resume_emulator")
    time.sleep(0.3)
    call("pause_emulator")
    c = read_state()
    key = (c.get("CS"), c.get("IP"))
    states.add(key)
    if c.get("CS") == 0x17E and c.get("IP") == 0xB300:
        hits += 1
    time.sleep(0.05)
print("ctrl hits:", hits, "distinct states seen:", len(states))
print("sample states:", list(states)[:10])
call("clear_breakpoints")
call("resume_emulator")
time.sleep(1)
c1 = read_state().get("Cycles")
time.sleep(2)
c2 = read_state().get("Cycles")
print("cycles advancing:", c1, "->", c2, "delta", (c2 or 0) - (c1 or 0))