import sys, json
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli

PORT = 3778
mcpcli.handshake(PORT)

def call(name, **args):
    return mcpcli.post({"jsonrpc":"2.0","id":1,"method":"tools/call",
                        "params":{"name":name,"arguments":args}}, port=PORT)

# 1. CPU state
st = call("read_cpu_state")
sc = st.get("result",{}).get("structuredContent", st)
print("=== CPU STATE ===")
if isinstance(sc, dict):
    for k in ("CS","DS","ES","SS","IP","SP","AX","BX","CX","DX","SI","DI","BP","Cycles"):
        if k in sc: print(f"  {k} = {sc[k]}")
else:
    print("  raw:", json.dumps(sc)[:400])

DS = sc.get("DS", 0xD48) if isinstance(sc, dict) else 0xD48
print("DS =", DS, hex(DS))

# 2. Key variables (DS-relative)
def rdmem(off, ln):
    r = call("read_memory", segment=DS, offset=off, length=ln)
    rc = r.get("result",{}).get("structuredContent", r)
    # try common shapes
    if isinstance(rc, dict):
        for key in ("bytes","data","hex","memory","content"):
            if key in rc: return rc[key]
        return json.dumps(rc)[:200]
    return rc

for name, off, ln in [("[54BD] cur id",0x54BD,2), ("[53E2] score",0x53E2,2),
                      ("[54B6] gate",0x54B6,1), ("[54BB]",0x54BB,1), ("[54BC]",0x54BC,1),
                      ("[3A98]",0x3A98,2), ("[540F]",0x540F,1), ("[5407]",0x5407,2),
                      ("[539D]",0x539D,2), ("[53B2]",0x53B2,1), ("[1017]",0x1017,2),
                      ("[10BE]",0x10BE,2)]:
    print(f"  {name} @ DS:{off:04X} = {rdmem(off, ln)}")

# 3. Disasm 004D (give-up tail)
print("\n=== DISASM 017E:004D (40) ===")
d = call("read_disassembly", segment=0x17E, offset=0x4D, instructionCount=40)
dc = d.get("result",{}).get("structuredContent", d)
print(json.dumps(dc)[:2000])

# 4. Disasm glyph mapping 76AC
print("\n=== DISASM 017E:76AC (36) ===")
d = call("read_disassembly", segment=0x17E, offset=0x76AC, instructionCount=36)
print(json.dumps(d.get("result",{}).get("structuredContent", d))[:2500])