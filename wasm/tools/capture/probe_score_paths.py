import sys, json
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli
PORT = 3778
mcpcli.handshake(PORT)

def call(name, **args):
    return mcpcli.post({"jsonrpc":"22.0".replace("22","2"),"id":1,"method":"tools/call",
                        "params":{"name":name,"arguments":args}}, port=PORT)

def disasm(seg, off, count):
    r = call("read_disassembly", segment=seg, offset=off, instructionCount=count)
    sc = r.get("result",{}).get("structuredContent",{}) if isinstance(r,dict) else {}
    instrs = sc.get("Instructions",[]) if isinstance(sc,dict) else []
    out=[]
    for it in instrs:
        a=it.get("Address",{})
        out.append(f"  {a.get('Segment',0):04X}:{a.get('Offset',0):04X}  {it.get('Bytes',''):<10} {it.get('Assembly','')}")
    return "\n".join(out) if out else "  (no result: "+json.dumps(r)[:200]+")"

# RefreshSceneContent7B9E region (the 76FB call at 7BA9)
print("=== 017E:7B9E (RefreshSceneContent7B9E, 24) ===")
print(disasm(0x17E, 0x7B9E, 24))
# ScoreEntry7E0B (caller of 76F8)
print("=== 017E:7E0B (ScoreEntry7E0B, 16) ===")
print(disasm(0x17E, 0x7E0B, 16))
# 76F8 entry
print("=== 017E:76F8 (CursorScoreUpdate76F8, 6) ===")
print(disasm(0x17E, 0x76F8, 6))
# the 7D37 timer call site region
print("=== 017E:7D20 (timer region, 16) ===")
print(disasm(0x17E, 0x7D20, 16))