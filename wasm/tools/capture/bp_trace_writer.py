import sys, time, collections, json
sys.path.insert(0, '..')
from mcp_oracle import Oracle

# Loose-poll trace of MEMORY_WRITE BP hits on 0x1E28 (linear 663080).
# Logs (CS:IP writer, ES) per pause-episode; measures progress rate.
o = Oracle()
bp = o.call('add_breakpoint', {'address': 663080, 'type': 'MEMORY_WRITE'})
bp_id = str(bp.get('Id', bp.get('id')))
print('BP id:', bp_id, flush=True)

DUR = float(sys.argv[1]) if len(sys.argv) > 1 else 30.0
INTERVAL = float(sys.argv[2]) if len(sys.argv) > 2 else 0.1
start = time.time()
episodes = 0
writers = collections.Counter()
es_at = collections.Counter()
try:
    while time.time() - start < DUR:
        o.call('resume_emulator')
        time.sleep(INTERVAL)
        st = str(o.call('pause_emulator'))
        if 'Already paused' in st:
            episodes += 1
            cpu = o.call('read_cpu_state')
            def reg(n):
                v = cpu.get(n)
                return v.get('Value') if isinstance(v, dict) else v
            cs = reg('CS'); ip = reg('IP'); es = reg('ES')
            def hx(v):
                try: return f'{int(v)&0xFFFF:04X}'
                except: return str(v)
            writers[(hx(cs), hx(ip))] += 1
            es_at[hx(es)] += 1
finally:
    o.call('resume_emulator')
    print('remove BP:', str(o.call('remove_breakpoint', {'id': bp_id}))[:60], flush=True)

el = time.time() - start
print(f'\n=== {DUR}s: {episodes} pause-episodes ({episodes/el:.1f}/s) ===', flush=True)
print('Writers:', flush=True)
for (c, i), n in writers.most_common(15):
    print(f'  {c}:{i}  x{n}', flush=True)
print('ES:', {k: v for k, v in es_at.items()}, flush=True)