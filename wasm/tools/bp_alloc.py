import sys, json, time
sys.path.insert(0, r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools')
from mcp_oracle import Oracle

o = Oracle()
# 94E5 alloc-path check: linear = 0x17E*16 + 0x94E5 = 0xACC5
r = o.call('add_breakpoint', {'address': 0x17E0 + 0x94E5, 'type': 'CPU_EXECUTION_ADDRESS', 'condition': None})
print('bp:', json.dumps(r))
print('resume:', o.call('resume_emulator'))

deadline = time.time() + 90
hit = False
while time.time() < deadline:
    time.sleep(2)
    st = o.call('pause_emulator')
    msg = st.get('Message', '') if isinstance(st, dict) else str(st)
    if 'Already paused' in msg:
        hit = True
        break
print('bp hit:', hit)
if hit:
    cpu = o.call('read_cpu_state')
    sc = cpu.get('structuredContent', cpu) if isinstance(cpu, dict) else cpu
    print('cpu:', json.dumps(sc)[:600])