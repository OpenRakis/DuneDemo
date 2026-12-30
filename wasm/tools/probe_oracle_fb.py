"""Read the oracle's live VGA FB (A000:0000) and histogram it (python, per rules)."""
import sys, collections
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()
# CPU state to see where the emulator is
try:
    st = o.call("read_cpu_state")
    print("CPU:", {k: st[k] for k in list(st)[:12]})
except Exception as e:
    print("cpu err", e)

total = 0
hist = collections.Counter()
CH = 16000
for off in range(0, 0xFA00, CH):
    n = min(CH, 0xFA00 - off)
    try:
        b = o.call("read_memory", {"segment": 0xA000, "offset": off, "length": n})
        # read_memory returns dict with hex/base64
        if isinstance(b, dict):
            for k in ("Data", "data", "bytes", "hex", "content"):
                if k in b:
                    v = b[k]
                    bb = bytes.fromhex(v) if isinstance(v, str) else bytes(v)
                    break
            else:
                print("shape", list(b.keys())); continue
        else:
            bb = bytes(b)
        total += len(bb)
        hist.update(bb)
    except Exception as e:
        print(f"read off={off:#x} err {e}")

print(f"total bytes read: {total}")
print(f"distinct values: {len(hist)}")
print("top 20:", " ".join(f"{v:02X}:{c}" for v, c in hist.most_common(20)))