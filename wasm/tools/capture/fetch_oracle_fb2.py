import json, sys, time
sys.path.insert(0, 'wasm/tools')
import mcp_oracle

o = mcp_oracle.Oracle()
st = o.call('read_cpu_state')
print('cpu keys:', list(st) if isinstance(st, dict) else type(st))
ds = st.get('DS') if isinstance(st, dict) else None
print('DS=', ds)
try:
    fb = b''
    CH = 4096
    for off in range(0, 64000, CH):
        fb += mcp_oracle.read_mem(o, 0xA000, off, min(CH, 64000 - off))
    open('wasm/tools/capture/oracle_fb.bin', 'wb').write(fb)
    print('fb bytes:', len(fb))
    import collections
    c = collections.Counter(fb)
    print('top indices:', c.most_common(12))
except Exception as e:
    print('read_mem ERR:', e)
shot = o.call('screenshot')
print('screenshot type:', type(shot), (list(shot) if isinstance(shot, dict) else str(shot)[:120]))