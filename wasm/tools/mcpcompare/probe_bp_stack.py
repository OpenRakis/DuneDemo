"""Breakpoint + caller-stack probe for the Spice86 oracle (python per standing rules).

Reuses wasm\\tools\\mcp_oracle.py (Oracle client, handshake handled). Sets a
CPU_EXECUTION_ADDRESS breakpoint at a LINEAR address, resumes, and on each hit
captures CS:IP, SS:SP and the first stack words (the words a callee sees right
after a CALL/CALL FAR pushed them). Prints one line per hit so caller-stack
dependence (e.g. 017E:96D4 reading [BP+0xe]/[BP+0x10]/[BP+0x12]) can be
checked for determinism across hits.

Usage:
  python probe_bp_stack.py [linear_hex] [hits] [port] [max_wait_sec]
Defaults: linear 0x0AEB4 (= 017E:96D4), 8 hits, port 3778, 240 s per hit.
"""
import sys, os, time, json

sys.path.insert(0, os.path.join(os.path.dirname(__file__), ".."))
from mcp_oracle import Oracle  # noqa: E402

linear = int(sys.argv[1], 16) if len(sys.argv) > 1 else 0x0AEB4
want_hits = int(sys.argv[2]) if len(sys.argv) > 2 else 8
port = sys.argv[3] if len(sys.argv) > 3 else "3778"
per_hit_wait = float(sys.argv[4]) if len(sys.argv) > 4 else 240.0

o = Oracle(f"http://localhost:{port}/mcp")
bp = o.call("add_breakpoint", {"address": linear, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
print("breakpoint:", json.dumps(bp))
print("resume:", o.call("resume_emulator", {}))

hits = 0
t_start = time.time()
last_poll = t_start
while hits < want_hits and time.time() - t_start < per_hit_wait * max(want_hits, 1):
    time.sleep(0.5)
    r = o.call("pause_emulator", {})
    rtext = r if isinstance(r, str) else json.dumps(r)
    if "Already paused" not in rtext:
        # We may have caught it running and just paused it ourselves -> resume.
        if "ause" in rtext and "Already" not in rtext:
            print("self-paused; resuming")
            o.call("resume_emulator", {})
        continue
    hits += 1
    st = o.call("read_cpu_state", {})
    if isinstance(st, dict):
        def g(k):
            v = st.get(k)
            return v
        # Spice86 read_cpu_state uses 386-style names: EAX..EDI, ESP, EBP, CS/DS/ES/SS, IP.
        cs, ip = g("CS"), g("IP")
        ss, sp = g("SS"), g("ESP")
        ax, bx, cx, dx = g("EAX"), g("EBX"), g("ECX"), g("EDX")
        si, di, bp_ = g("ESI"), g("EDI"), g("EBP")
        print(f"\n== hit {hits} @ t={time.time()-t_start:.1f}s  CS={cs}:({ip}) SS={ss}:({sp}) "
              f"AX={ax} BX={bx} CX={cx} DX={dx} SI={si} DI={di} BP={bp_}")
        mem = o.call("read_memory", {"segment": int(ss, 16) if isinstance(ss, str) else ss,
                                      "offset": int(sp, 16) if isinstance(sp, str) else sp,
                                      "length": 32})
        data = mem.get("Data") if isinstance(mem, dict) else None
        if data:
            raw = bytes.fromhex(data)
            words = [int.from_bytes(raw[i:i+2], "little") for i in range(0, len(raw) - 1, 2)]
            print("   stack words:", " ".join(f"[{i*2:04X}]={w:04X}" for i, w in enumerate(words)))
        else:
            print("   read_memory failed:", json.dumps(mem)[:200])
        # Also dump the caller word list at DS:SI (96D4 reads 4 words there).
        ds = g("DS")
        ds = int(ds, 16) if isinstance(ds, str) else ds
        mem2 = o.call("read_memory", {"segment": ds, "offset": si, "length": 16})
        data2 = mem2.get("Data") if isinstance(mem2, dict) else None
        if data2:
            raw2 = bytes.fromhex(data2)
            words2 = [int.from_bytes(raw2[i:i+2], "little") for i in range(0, len(raw2) - 1, 2)]
            print(f"   DS:[SI] words:", " ".join(f"[{i*2:04X}]={w:04X}" for i, w in enumerate(words2)))
        else:
            print("   DS:SI read failed:", json.dumps(mem2)[:200])
    else:
        print("read_cpu_state failed:", json.dumps(st)[:200])
    o.call("resume_emulator", {})
    last_poll = time.time()

print(f"\ndone: {hits}/{want_hits} hits in {time.time()-t_start:.1f}s")
o.call("remove_breakpoint", {"id": bp.get("Id") if isinstance(bp, dict) else None}) if isinstance(bp, dict) and bp.get("Id") else None
o.call("resume_emulator", {})