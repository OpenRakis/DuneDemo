"""Oracle BP probe: ora_bp_dump + stack + list-region recording.

At BP 017E:95B3 the stack is (push order): [SS:ESP]=id word, +2=ret 0x9590,
+4=list SI cursor (pushed by 958D 'push si'), +6..=caller frames.
WalkWordListToDriver LODSWs DS:SI with DS=SS=0x0D48 (demo DGROUP), so the
walked word list lives at SS:listSI. This probe records, per hit:
  regs      - full register file (as ora_bp_dump)
  tbl       - DS(block seg):0..256
  ctx       - DS(block seg):(ESI-16)..+48
  stack     - SS:(ESP-8)..+24  (16 words: id, ret, listSI, callers)
  listwin   - SS:(listSI-64)..(listSI+128)  the walked list around cursor
  static    - SS:0x1400..0x15C0  the EXE-image list region (rewrite check)
Usage: python ora_bp_probe.py [TIME_BUDGET_S] [N_HITS] [OUT]
"""
import sys, time, json
sys.path.insert(0, r'wasm\tools\capture')
import mcpclient as m

BP_LINEAR = 0x17E * 16 + 0x95B3  # 44435
TIME_BUDGET = float(sys.argv[1]) if len(sys.argv) > 1 else 600.0
N_HITS = int(sys.argv[2]) if len(sys.argv) > 2 else 400
OUT = sys.argv[3] if len(sys.argv) > 3 else r'logs\captures\ora_bp_probe.jsonl'


def as_hex(x):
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
            ds, esi, ebp, esp, ss = (regs.get('DS'), regs.get('ESI'),
                                      regs.get('EBP'), regs.get('ESP'), regs.get('SS'))
            rec = {'t': round(time.time() - t0, 1), 'regs': regs}
            if ds is not None and esi is not None and ebp is not None:
                rec['id'] = (ebp & 0xFFFF) >> 1
                rec['tbl'] = as_hex(m.call('read_memory', {'segment': ds, 'offset': 0, 'length': 256}))
                rec['ctx'] = as_hex(m.call('read_memory', {'segment': ds, 'offset': (esi - 16) & 0xFFFF, 'length': 64}))
                if ss is not None and esp is not None:
                    sp = esp & 0xFFFF
                    rec['stack'] = as_hex(m.call('read_memory', {'segment': ss, 'offset': (sp - 8) & 0xFFFF, 'length': 32}))
                    # stack words start at ESP-8: lw[8:10]=ESP+0(id), lw[10:12]=ESP+2(ret),
                    # lw[12:14]=ESP+4(list cursor pushed by 958D 'push si')
                    try:
                        lw = bytes.fromhex(rec['stack'])
                    except ValueError:
                        lw = b''
                    if len(lw) >= 14:
                        list_si = lw[12] | (lw[13] << 8)
                        rec['listSI'] = list_si
                        rec['listwin'] = as_hex(m.call('read_memory', {'segment': ss, 'offset': (list_si - 64) & 0xFFFF, 'length': 192}))
                    rec['static'] = as_hex(m.call('read_memory', {'segment': ss, 'offset': 0x1400, 'length': 0x1C0}))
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