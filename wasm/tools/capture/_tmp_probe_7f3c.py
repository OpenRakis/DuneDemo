"""Probe oracle at 017E:7F3C (pre-movsb) and 017E:7F4E (post-movsb, count in CX).

Goal: does the ORIGINAL also see engine[5112]=0xFD12 after the overlapping
rep movsb inside RenderSetRows7F32, and what is the pre-copy value? Also
record whether the CPU state exposes DF/flags.
"""
import sys, time, json
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3782
o = Oracle(f"http://localhost:{PORT}/mcp")

BP_PRE = 0x017E * 16 + 0x7F3C   # mov cx,[si]  -> CX=[5112] pre-copy
BP_POST = 0x017E * 16 + 0x7F4E  # record-loop head -> CX = post-copy count

def seg(v):
    if isinstance(v, str):
        return int(v, 16) if v.lower().startswith("0x") else int(v, 16)
    return int(v) if v is not None else 0

def memwords(segval, off, count):
    try:
        b = o.call("read_memory", {"segment": segval, "offset": off, "length": count * 2})
        if isinstance(b, dict):
            for k in ("Data", "data", "bytes", "hex", "content"):
                if k in b:
                    v = b[k]
                    b = bytes.fromhex(v) if isinstance(v, str) and all(c in "0123456789abcdefABCDEF" for c in str(v)) else bytes(v)
                    break
        b = bytes(b)
        return [b[i] | (b[i+1] << 8) for i in range(0, len(b) - 1, 2)]
    except Exception as e:
        return [f"err:{e}"]

try:
    o.call("clear_breakpoints")
except Exception:
    pass
for bp in (BP_PRE, BP_POST):
    r = o.call("add_breakpoint", {"address": bp, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
    print(f"bp {bp:X}: {json.dumps(r)[:120]}")
print("resume:", str(o.call("resume_emulator"))[:80])

hits = {"pre": 0, "post": 0}
last_ip = None
t0 = time.time()
DUR = float(sys.argv[2]) if len(sys.argv) > 2 else 90
while time.time() - t0 < DUR:
    time.sleep(0.4)
    st = o.call("pause_emulator")
    msg = st.get("Message") if isinstance(st, dict) else str(st)
    if msg and "already" in msg.lower():
        cpu = o.call("read_cpu_state")
        ip = seg(cpu.get("IP", cpu.get("ip")))
        cs = seg(cpu.get("CS", cpu.get("cs")))
        ds = seg(cpu.get("DS", cpu.get("ds")))
        cx = seg(cpu.get("CX", cpu.get("cx")))
        df = cpu.get("DirectionFlag")
        if cs == 0x017E and ip == 0x7F3C:
            hits["pre"] += 1
            pre = memwords(ds, 0x5112, 8)
            w51da = memwords(ds, 0x51DA, 1)
            w52a2 = memwords(ds, 0x52A2, 1)
            print(f"[{time.time()-t0:6.1f}s] PRE  DF={df} cx={cx:04X} mem5112={[hex(w) for w in pre]} [51DA]={w51da} [52A2]={w52a2}", flush=True)
        elif cs == 0x017E and ip == 0x7F4E:
            hits["post"] += 1
            post = memwords(ds, 0x5112, 8)
            print(f"[{time.time()-t0:6.1f}s] POST DF={df} cx={cx:04X} mem5112={[hex(w) for w in post]}", flush=True)
        else:
            print(f"[{time.time()-t0:6.1f}s] other BP cs={cs:04X} ip={ip:04X}", flush=True)
        o.call("resume_emulator")
    else:
        # our pause call paused a running emulator
        try:
            o.call("resume_emulator")
        except Exception:
            pass
print("hits:", hits, "elapsed:", time.time() - t0)
o.call("clear_breakpoints")
o.call("resume_emulator")