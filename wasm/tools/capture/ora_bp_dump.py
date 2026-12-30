"""exp-2 oracle ground truth: full register + memory dump at every 017E:95B3 hit.

Per hit records:
  regs  - EAX..ESI/EDI/EBP/ESP, CS/DS/ES/SS, IP (DS at BP = block segment,
          loaded by 9598 'lds si,[5FD7]')
  tbl   - DS:0..256 (128 words): the block-base pointer-table region
  ctx   - DS:(ESI-16)..+48: the two header words (word0->DI, word1->CX/AX)
          plus surrounding payload
  wide  - DS:(ESI-512)..+512 for ids 0/6/8/9/32 (payload shape check)

Race-free: only record when pause_emulator reports 'Already paused' (the BP
paused it); when WE pause (result 'Paused') resume immediately, record nothing.
Usage: python ora_bp_dump.py [TIME_BUDGET_S] [N_HITS]
"""
import sys, time, json
sys.path.insert(0, r'wasm\tools\capture')
import mcpclient as m

BP_LINEAR = 0x17E * 16 + 0x95B3  # 44435
TIME_BUDGET = float(sys.argv[1]) if len(sys.argv) > 1 else 1800.0
N_HITS = int(sys.argv[2]) if len(sys.argv) > 2 else 400
OUT = r'logs\captures\ora_bp_dump.jsonl'
WIDE_IDS = (0, 6, 8, 9, 32)


def as_hex(x):
    """read_memory result -> hex text, robust to str/dict shapes."""
    if x is None:
        return ''
    if isinstance(x, str):
        return x
    if isinstance(x, dict):
        for k in ('HexBytes', 'hexBytes', 'Data', 'data', 'Bytes', 'bytes',
                  'Hex', 'hex', 'Result', 'result'):
            v = x.get(k)
            if isinstance(v, str):
                return v
        vals = [v for v in x.values() if isinstance(v, str)]
        if vals:
            return ''.join(vals)
        return json.dumps(x)[:400]
    return str(x)


m.handshake()
print('clear:', m.call('clear_breakpoints'), flush=True)
print('resume:', m.call('resume_emulator'), flush=True)
bp = m.call('add_breakpoint', {'address': BP_LINEAR, 'type': 'CPU_EXECUTION_ADDRESS', 'condition': None})
print('bp:', bp, flush=True)

f = open(OUT, 'w', encoding='utf-8')
hits = 0
t0 = time.time()
while hits < N_HITS and time.time() - t0 < TIME_BUDGET:
    p = m.call('pause_emulator')
    s = str(p).lower()
    if 'already' in s:
        st = m.call('read_cpu_state')
        if isinstance(st, dict):
            regs = {}
            for k in ('EAX', 'EBX', 'ECX', 'EDX', 'ESI', 'EDI', 'EBP', 'ESP',
                      'CS', 'DS', 'ES', 'SS', 'IP', 'EIP'):
                if k in st:
                    regs[k] = st[k]
            ds, esi, ebp = regs.get('DS'), regs.get('ESI'), regs.get('EBP')
            rec = {'t': round(time.time() - t0, 1), 'regs': regs}
            if ds is not None and esi is not None and ebp is not None:
                idv = (ebp & 0xFFFF) >> 1
                rec['id'] = idv
                rec['tbl'] = as_hex(m.call('read_memory', {'segment': ds, 'offset': 0, 'length': 256}))
                rec['ctx'] = as_hex(m.call('read_memory', {'segment': ds, 'offset': (esi - 16) & 0xFFFF, 'length': 64}))
                if idv in WIDE_IDS:
                    rec['wide'] = as_hex(m.call('read_memory', {'segment': ds, 'offset': max(0, (esi - 512) & 0xFFFF), 'length': 1024}))
                hits += 1
                f.write(json.dumps(rec) + '\n')
                f.flush()
                if hits % 10 == 0:
                    print(hits, 'hits,', f'{time.time()-t0:.0f}s', flush=True)
        m.call('resume_emulator')
    else:
        m.call('resume_emulator')
        time.sleep(0.05)

f.close()
bp_id = bp.get('Id') if isinstance(bp, dict) else None
if bp_id:
    print('clear bp:', m.call('remove_breakpoint', {'id': str(bp_id)}), flush=True)
print('done:', hits, 'hits in', f'{time.time()-t0:.0f}s ->', OUT, flush=True)