"""Clean probe: establish pause semantics, then catch 1CFC:0D99 (linear 0x1DD59)."""
import sys, time, json
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools")
from mcp_oracle import Oracle

o = Oracle()

def pause_msg():
    r = o.call("pause_emulator")
    return r.get("Message") if isinstance(r, dict) else str(r)

print("pause1:", pause_msg())
print("pause2:", pause_msg())
print("bps:", json.dumps(o.call("list_breakpoints")))
o.call("clear_breakpoints")
print("bps after clear:", json.dumps(o.call("list_breakpoints")))

BP = 0x1CFC * 16 + 0x0D99
print("add bp:", json.dumps(o.call("add_breakpoint", {"address": BP, "type": "CPU_EXECUTION_ADDRESS", "condition": None})))
print("resume:", o.call("resume_emulator"))

# Poll: if resume worked, emulator runs; pause_emulator returns 'Paused' first time we
# call it (we pause it ourselves) -> then 'Already paused'. To detect a BP hit we must
# NOT rely on pause_emulator alone: instead check CPU state IP after each poll-pause.
hit = False
for i in range(60):
    time.sleep(0.5)
    m = pause_msg()
    if m and "already paused" in m.lower():
        # Either we paused it ourselves on a previous iteration (then it stays paused
        # and every subsequent call says 'Already paused'), or a BP hit.
        # Distinguish: resume and see if it runs; if BP hits again it re-pauses quickly.
        st = o.call("read_cpu_state")
        ip = st.get("IP", st.get("ip"))
        cs = st.get("CS", st.get("cs"))
        print(f"poll {i}: paused; state CS={cs} IP={ip}")
        # If IP is stable across two reads while running->pause->running cycles, it's a BP.
        o.call("resume_emulator")
        time.sleep(0.3)
        m2 = pause_msg()
        st2 = o.call("read_cpu_state")
        ip2 = st2.get("IP", st2.get("ip"))
        if ip == ip2:
            print(f"poll {i}: IP stable at {ip} across resume+repause -> BREAKPOINT HIT")
            hit = True
            break
        else:
            print(f"poll {i}: IP moved {ip} -> {ip2} (just running)")
            o.call("resume_emulator")
    else:
        # 'Paused' means our call paused a running emulator; resume and keep polling
        o.call("resume_emulator")
print("hit:", hit)
if hit:
    st = o.call("read_cpu_state")
    print("FINAL CPU:", json.dumps(st))
    o.call("clear_breakpoints")
    o.call("resume_emulator")
    print("cleaned")