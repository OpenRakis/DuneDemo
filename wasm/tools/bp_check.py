import sys, json, time
sys.path.insert(0, r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools')
from mcp_oracle import Oracle

o = Oracle()
print('pause:', o.call('pause_emulator'))
# Is the BP still armed?
print('bps:', o.call('list_breakpoints'))

# Check freeze: cycles stable across a sleep?
a = o.call('read_cpu_state'); ca = a.get('Cycles') if isinstance(a, dict) else None
time.sleep(2)
b = o.call('read_cpu_state'); cb = b.get('Cycles') if isinstance(b, dict) else None
print('cycles:', ca, '->', cb, 'frozen' if ca == cb else 'RUNNING')

def regs(cpu):
    return {k: cpu[k] for k in ('EAX','EBX','ECX','EDX','ESI','EDI','ESP','EBP','CS','DS','ES','SS','IP','Cycles') if k in cpu}

print('cpu1:', json.dumps(regs(b) if isinstance(b, dict) else b))