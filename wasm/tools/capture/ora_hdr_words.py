"""Capture the oracle's RLE header words at 017E:95B3 (mov cx,ax).

At the BP (before the instruction executes): AX = header word 1 (the value the
repro logs as `cx`), SI = past both lodsws, DI = word0-derived, ES = set-block
segment. Robust hit detection: only count a pause when read_cpu_state shows
CS=0x17E and IP=0x95B3 exactly. Also counts hits at 1CFC:0CF7 (linear 122039)
to resolve whether the oracle's current phase uses the 0CF7 decoder variant.
"""
import importlib.util, time, collections, sys
spec = importlib.util.spec_from_file_location("mcpcli", r"wasm\tools\capture\mcpcli.py")
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)
PORT = 3778
m.handshake(PORT)

def call(name, args=None):
    return m.post({"jsonrpc": "2.0", "id": 1, "method": "tools/call",
                   "params": {"name": name, "arguments": args or {}}}, port=PORT)

BP_ENGINE = 0x17E * 16 + 0x95B3   # 44435
BP_BLITTER = 0x1CFC * 16 + 0x0CF7  # 122039
call("clear_breakpoints")

ids = {}
for nm, addr in (("engine95B3", BP_ENGINE), ("blitter0CF7", BP_BLITTER)):
    r = call("add_breakpoint", {"address": addr, "type": "CPU_EXECUTION_ADDRESS", "condition": None})
    sc = (r or {}).get("result", {}).get("structuredContent") or {}
    ids[nm] = sc.get("Id")
    print(f"BP {nm} @ {addr} -> id={sc.get('Id')}")

MAX_HITS = 60
DURATION = 100
t0 = time.time()
hdr = []          # (si, di, ax) triples at 95B3
cf7_hits = 0
polls = 0
while time.time() - t0 < DURATION and len(hdr) < MAX_HITS:
    r = call("pause_emulator")
    txt = ((r or {}).get("result", {}) or {}).get("content", [{}])
    txt = txt[0].get("text", "") if txt else ""
    st = call("read_cpu_state")
    sc = (st or {}).get("result", {}).get("structuredContent") or {}
    cs, ip = sc.get("CS"), sc.get("IP")
    polls += 1
    if cs == 0x17E and ip == 0x95B3:
        hdr.append((sc.get("ESI"), sc.get("EDI"), sc.get("EAX"), sc.get("ES")))
        call("resume_emulator")
    elif cs == 0x1CFC and ip == 0x0CF7:
        cf7_hits += 1
        call("resume_emulator")
    else:
        call("resume_emulator")

print(f"polls={polls} engine_hits={len(hdr)} blitter_cf7_hits={cf7_hits} elapsed={time.time()-t0:.1f}s")
print("--- oracle 9594 hdr triples (si, di, ax=word1, es) ---")
for h in hdr[:MAX_HITS]:
    print("  si=%04X di=%04X ax=%04X es=%04X" % h)
cxvals = collections.Counter(h[2] for h in hdr)
print("--- oracle word1 (cx) histogram ---")
for v, c in cxvals.most_common(20):
    print(f"  {v:04X}: {c}")
chvals = collections.Counter((h[2] >> 8) & 0xFF for h in hdr)
print("--- oracle word1 CH (addend) histogram ---")
for v, c in sorted(chvals.items()):
    print(f"  CH={v:02X}: {c}")
# leave breakpoints in place? clear them, leave oracle running.
for nm, bid in ids.items():
    if bid:
        call("remove_breakpoint", {"id": str(bid)})
call("resume_emulator")
print("breakpoints cleared; oracle resumed")