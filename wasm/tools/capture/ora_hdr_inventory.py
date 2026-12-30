"""Plan §4.3 exp-1 oracle side: inventory dispatch ids at 017E:95B3 (linear 44435).

Race-free measurement: the breakpoint pauses the emulator and it STAYS paused
until resumed. We therefore poll pause_emulator; only when it reports
'Already paused' (i.e. the BP paused it, nothing else resumes) do we read
cpu state — that snapshot is guaranteed to be the BP-moment state. When WE
pause it (result 'Paused'), we resume immediately and record nothing.

Records per hit: id = EBP>>1 (BP holds id<<1 per 959C 'mov bp,ax; and
bp,0x1FF; shl bp,1'), AX (= header word1, loaded by the 95B2 lodsw),
SI, ES. Saves logs/captures/ora_ids.json + ora_hdr_inv.json.
"""
import sys, time, json, collections
sys.path.insert(0, r'wasm\tools\capture')
import mcpclient as m

BP_LINEAR = 0x17E * 16 + 0x95B3  # 44435
N_HITS = int(sys.argv[1]) if len(sys.argv) > 1 else 120
TIME_BUDGET = float(sys.argv[2]) if len(sys.argv) > 2 else 240.0

m.handshake()
print('clear:', m.call('clear_breakpoints'), flush=True)
print('resume:', m.call('resume_emulator'), flush=True)

bp = m.call('add_breakpoint', {'address': BP_LINEAR, 'type': 'CPU_EXECUTION_ADDRESS', 'condition': None})
print('breakpoint:', bp, flush=True)

hits = []
t0 = time.time()
while len(hits) < N_HITS and time.time() - t0 < TIME_BUDGET:
    p = m.call('pause_emulator')
    s = str(p).lower()
    if 'already' in s:
        # BP-paused: snapshot is the BP-moment state. read_cpu_state may
        # resume it; we resume explicitly right after either way.
        st = m.call('read_cpu_state')
        ebp = st.get('EBP') if isinstance(st, dict) else None
        ax = st.get('EAX') if isinstance(st, dict) else None
        esi = st.get('ESI') if isinstance(st, dict) else None
        es = st.get('ES') if isinstance(st, dict) else None
        if ebp is not None:
            hits.append((ebp >> 1, ax, esi, es))
        m.call('resume_emulator')
        if len(hits) % 20 == 0:
            print(f'{len(hits)} hits, {time.time()-t0:.0f}s', flush=True)
    else:
        # We paused it at an arbitrary point — discard, resume, retry.
        m.call('resume_emulator')
        time.sleep(0.05)

bp_id = bp.get('Id') if isinstance(bp, dict) else None
print('collected', len(hits), 'hits in', f'{time.time()-t0:.0f}s', flush=True)
if bp_id:
    print('clear:', m.call('remove_breakpoint', {'id': str(bp_id)}), flush=True)

ids = collections.Counter(h[0] for h in hits)
print('id (BP>>1) multiset:', dict(sorted(ids.items())), flush=True)
axs = collections.Counter(h[1] for h in hits if h[1] is not None)
print('AX (word1) multiset:', dict(sorted(axs.items())), flush=True)
print('AX >= 0x7F count:', sum(c for v, c in axs.items() if v >= 0x7F), '/', sum(axs.values()), flush=True)
open(r'logs\captures\ora_ids.json', 'w').write(json.dumps(dict(sorted(ids.items()))))
open(r'logs\captures\ora_hdr_inv.json', 'w').write(json.dumps(
    [[h[0], h[1], h[2], h[3]] for h in hits]))
print('saved logs/captures/ora_ids.json + ora_hdr_inv.json', flush=True)