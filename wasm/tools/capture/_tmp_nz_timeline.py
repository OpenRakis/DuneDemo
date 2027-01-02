"""TEMP: poll oracle framebuffer nz every few seconds, map scene timeline, catch the
space window (nz spike ~2906). Cleanup before commit."""
import time, sys, base64
sys.path.insert(0, r"C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture")
import _tmp_mcp

DUR = float(sys.argv[1]) if len(sys.argv) > 1 else 340.0
INT = float(sys.argv[2]) if len(sys.argv) > 2 else 4.0

def fb_nz():
    nz = 0
    for off in range(0, 64000, 4096):
        r = _tmp_mcp.call('read_memory', {'segment': 0xA000, 'offset': off, 'length': 4096})
        sc = r.get('result', {}).get('structuredContent', {}) if isinstance(r, dict) else {}
        data = sc.get('Data') or sc.get('data') or ''
        if isinstance(data, str):
            try:
                b = bytes.fromhex(data)
            except ValueError:
                b = data.encode('latin1', 'ignore')
            nz += sum(1 for x in b if x)
    return nz

t0 = time.time()
log = []
caught = 0
while time.time() - t0 < DUR:
    el = time.time() - t0
    try:
        nz = fb_nz()
    except Exception as e:
        nz = -1
    log.append((round(el, 1), nz))
    tag = ''
    if 1500 <= nz <= 5000:
        tag = '  <<< SPACE WINDOW?'
        caught += 1
    print('t=%6.1f nz=%6d%s' % (el, nz, tag), flush=True)
    time.sleep(INT)

print('caught space-window samples:', caught)
# summary: print nz ranges
nzvals = [n for _, n in log if n >= 0]
if nzvals:
    print('nz min/max/mean: %d/%d/%d' % (min(nzvals), max(nzvals), sum(nzvals) // len(nzvals)))