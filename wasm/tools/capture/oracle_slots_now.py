"""Oracle ground truth: what does the target stage at [5FD7]/[5FD9], and is
there compressed data at the staged segment? Pauses, reads, resumes."""
import json, sys
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import mcpcli

PORT = 3778
mcpcli.handshake(PORT)

def call(tool, args=None):
    r = mcpcli.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                     "params": {"name": tool, "arguments": args or {}}}, port=PORT)
    if r is None:
        return None
    if "error" in r:
        return {"ERROR": r["error"]}
    return r.get("result", {}).get("structuredContent")

cpu = call("read_cpu_state")
ds = cpu.get("DS")
cs = cpu.get("CS")
print(f"cpu: CS={cs} DS={ds} IP={cpu.get('IP')} cycles={cpu.get('Cycles')}")

def rd_word(seg, off):
    m = call("read_memory", {"segment": seg, "offset": off, "length": 4})
    data = bytes.fromhex(m["Data"])
    return data[0] | (data[1] << 8), data[2] | (data[3] << 8)

o57, s59 = rd_word(ds, 0x5FD7)
print(f"[5FD7]=0x{o57:04X} (offset->SI)  [5FD9]=0x{s59:04X} (segment->DS)")
oEC, vEC = rd_word(ds, 0x5FEC)
print(f"[5FEC]=0x{vEC:04X} [5FEE via +2]=0x{oEC:04X}")

# read 64 bytes at the staged segment (DS base = [5FD9])
m = call("read_memory", {"segment": s59, "offset": o57, "length": 64})
data = bytes.fromhex(m["Data"])
nz = sum(1 for b in data if b != 0)
print(f"mem at seg 0x{s59:04X}:0x{o57:04X} (linear 0x{(s59*16+o57)&0xFFFFF:05X}): nz={nz}/64")
print(" ".join(f"{b:02X}" for b in data[:32]))

# also read 64 bytes at segment 0xA8BC equivalent? oracle won't have that; skip.
# check the window slots family
for off in (0x5FEC, 0x5FEE, 0x5FF0, 0x5FF4):
    w, _ = rd_word(ds, off)
    print(f"[{off:04X}]=0x{w:04X}")

call("resume_emulator")
print("resumed")