import sys, time, json
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli

PORT = 3778
mcpcli.handshake(PORT)

def call(name, **args):
    return mcpcli.post({"jsonrpc":"2.0","id":1,"method":"tools/call",
                        "params":{"name":name,"arguments":args}}, port=PORT)

def text_of(r):
    if not isinstance(r, dict): return str(r)
    res = r.get("result")
    if isinstance(res, dict):
        c = res.get("content")
        if isinstance(c, list) and c:
            t = c[0].get("text","")
            if t: return t
        sc = res.get("structuredContent")
        if sc is not None: return json.dumps(sc)
    if "error" in r: return "ERR:"+json.dumps(r["error"])
    return json.dumps(r)[:200]

# linear address of [54BD]: DS=0xD48 -> 0xD48*16+0x54BD = 76093
LINEAR_54BD = 0xD48*16 + 0x54BD
print("write-BP linear [54BD] =", LINEAR_54BD, hex(LINEAR_54BD))

print("clear:", text_of(call("clear_breakpoints")))
bp = call("add_breakpoint", address=LINEAR_54BD, type="MEMORY_WRITE", condition=None)
print("add BP:", text_of(bp)[:200])
print("resume:", text_of(call("resume_emulator")))

DURATION = float(sys.argv[1]) if len(sys.argv)>1 else 400.0
start = time.time()
ids = []          # (elapsed_s, id_value)
last = None
polls = 0
hits = 0
while time.time() - start < DURATION:
    polls += 1
    st = text_of(call("pause_emulator"))
    if "Already paused" in st:
        # breakpoint hit (target paused by BP)
        hits += 1
        r = call("read_memory", segment=0xD48, offset=0x54BD, length=2)
        sc = r.get("result",{}).get("structuredContent", {}) if isinstance(r,dict) else {}
        data = sc.get("Data","") if isinstance(sc,dict) else ""
        try:
            idv = int.from_bytes(bytes.fromhex(data), "little") if data else None
        except Exception:
            idv = None
        el = round(time.time()-start, 2)
        ids.append((el, idv))
        # resume so the next store can fire
        call("resume_emulator")
    else:
        # "Paused" means we paused a running target (BP hasn't fired yet) -> resume
        if "Paused" in st and "Already" not in st:
            call("resume_emulator")
    time.sleep(0.05)

print("\n=== RESULT ===")
print("polls:", polls, "bp hits:", hits, "elapsed:", round(time.time()-start,1))
print("id sequence (elapsed, id):")
for el, idv in ids:
    print(f"  t={el:8.2f}  id={idv if idv is None else hex(idv)}")
uniq = sorted({i for _,i in ids if i is not None})
print("distinct ids:", [hex(u) for u in uniq])
print("0x10 present:", any(i==0x10 for _,i in ids))
print("0x11 present:", any(i==0x11 for _,i in ids))
print("0x12 present:", any(i==0x12 for _,i in ids))