"""Probe oracle at 017E:7E10 (ComputeBbox entry) and 017E:7E13 (post-runlist).

Dump: SI at entry, engine word [5FD9] (glyph window segment), bytes at the
glyph-window descriptor stream, and the [5112] count after DecodeRunList.
"""
import sys, time, json
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle, read_mem

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3782
o = Oracle(f"http://localhost:{PORT}/mcp")

BP_ENTRY = 0x017E * 16 + 0x7E10   # ComputeBbox7E10 entry (file 8010)
BP_POST = 0x017E * 16 + 0x7E13    # after DecodeRunList call (file 8013)

def seg(v):
    if isinstance(v, str):
        return int(v, 16) if v.lower().startswith("0x") else int(v, 16)
    return int(v) if v is not None else 0

def tobytes(v):
    if isinstance(v, str):
        s = v.strip()
        if s.lower().startswith("0x"):
            s = s[2:]
        try:
            return bytes.fromhex(s)
        except ValueError:
            return s.encode("latin-1", errors="replace")
    return bytes(v)

def readw(ds, off):
    try:
        b = read_mem(o, ds, off, 2)
        return hex(b[0] | (b[1] << 8))
    except Exception as e:
        return f"err:{e}"

def readdump(ds, off, n):
    try:
        return read_mem(o, ds, off, n).hex()
    except Exception as e:
        return f"err:{e}"

try:
    o.call("clear_breakpoints")
except Exception:
    pass
for bp in (BP_ENTRY, BP_POST):
    r = o.call("add_breakpoint", {"address": bp, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
    print(f"bp {bp:X}: {json.dumps(r)[:100]}")
print("resume:", str(o.call("resume_emulator"))[:60])

t0 = time.time()
DUR = float(sys.argv[2]) if len(sys.argv) > 2 else 330
while time.time() - t0 < DUR:
    time.sleep(0.3)
    r = o.call("pause_emulator")
    msg = r.get("Message") if isinstance(r, dict) else str(r)
    if msg and "already" in str(msg).lower():
        cpu = o.call("read_cpu_state")
        ip = seg(cpu.get("IP")); cs = seg(cpu.get("CS")); ds = seg(cpu.get("DS"))
        si = seg(cpu.get("ESI"))
        df = cpu.get("DirectionFlag")
        el = time.time() - t0
        if cs == 0x017E and ip == 0x7E10:
            w5fd9 = readw(ds, 0x5FD9)
            dump = readdump(ds, si & 0xFFFF, 32)
            w5409 = readw(ds, 0x5409)
            w5405 = readw(ds, 0x5405)
            w5407 = readw(ds, 0x5407)
            w5fd7 = readw(ds, 0x5FD7)
            w64 = readdump(ds, 0x6400, 32)
            # window-segment reads: [5FD9] holds the window segment value
            wseg = int(str(w5fd9 and readw(ds, 0x5FD9)), 16) if False else None
            try:
                wseg = int(w5fd9, 16)
                chain_off = int(w5fd7, 16)
                wchain = readdump(wseg, chain_off, 160)
                w64w = readdump(wseg, 0x6400, 32)
            except Exception as e:
                wchain = w64w = f"err:{e}"
            print(f"[{el:6.1f}s] ENTRY DF={df} ds={ds:04X} si={si:04X} [5FD9]={w5fd9} w5FD7={w5fd7} w5409={w5409} w5405={w5405} w5407={w5407} w64={w64} wchain={wchain} w64w={w64w} desc={dump}", flush=True)
        elif cs == 0x017E and ip == 0x7E13:
            cnt = readw(ds, 0x5112)
            w504a = readw(ds, 0x504A)
            print(f"[{el:6.1f}s] POST  si={si:04X} [5112]={cnt} [504A]={w504a}", flush=True)
        o.call("resume_emulator")
    else:
        try:
            o.call("resume_emulator")
        except Exception:
            pass
print("done", time.time() - t0)
o.call("clear_breakpoints")
o.call("resume_emulator")