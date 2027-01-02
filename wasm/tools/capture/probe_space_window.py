#!/usr/bin/env python3
# Probe the live oracle for the space/starfield window: poll framebuffer nz,
# pause when a sparse window appears, capture screenshot + FB + heap + CPU state.
# Usage: python -X utf8 probe_space_window.py [port] [max_engine_sec]
import http.client, json, sys, time, os

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 3778
MAX_ENGINE = float(sys.argv[2]) if len(sys.argv) > 2 else 2100.0
OUT = os.path.join(os.path.dirname(__file__), '..', '..', '..', 'logs', 'captures', 'space_probe')
os.makedirs(OUT, exist_ok=True)

conn = http.client.HTTPConnection('localhost', PORT, timeout=120)

def post(body):
    conn.request('POST', '/mcp', json.dumps(body).encode(),
                 {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"})
    r = conn.getresponse(); txt = r.read().decode()
    if txt.lstrip().startswith("event:"):
        for line in txt.splitlines():
            if line.startswith("data:"):
                txt = line[5:].strip(); break
    try: return json.loads(txt)
    except Exception: return {'ERR': 1}

post({"jsonrpc":"2.0","id":0,"method":"initialize","params":{"protocolVersion":"2025-03-26","clientInfo":{"name":"cli","version":"1.0"}}})
conn.request('POST','/mcp',json.dumps({"jsonrpc":"2.0","method":"notifications/initialized","params":{}}).encode(),
             {"Content-Type":"application/json","Accept":"application/json, text/event-stream"})
conn.getresponse().read()

def call(name, args):
    r = post({"jsonrpc":"2.0","id":1,"method":"tools/call","params":{"name":name,"arguments":args}})
    if isinstance(r, dict) and 'error' in r: return {'ERR': r['error']}
    return r.get("result", {})

def structured(name, args):
    r = call(name, args)
    if isinstance(r, dict) and 'result' in r:
        return r['result'].get('structuredContent', {})
    return r if isinstance(r, dict) else {}

def fb_bytes():
    """Return the full 64000-byte framebuffer (A000:0000..FC00) as bytes."""
    out = bytearray()
    for o in range(0, 0xFC00, 4096):
        d = structured("read_memory", {"segment": 0xA000, "offset": o, "length": 4096})
        hx = d.get("Data", "") if isinstance(d, dict) else ""
        if isinstance(hx, str):
            try: chunk = bytes.fromhex(hx.replace(" ", ""))
            except Exception: chunk = b""
        else: chunk = bytes(hx) if hx else b""
        out += chunk
    return bytes(out[:0xFC00])

def nz_count(b):
    return sum(1 for x in b if x)

def engine_sec():
    s = structured("read_cpu_state", {})
    if isinstance(s, dict) and 'Cycles' in s:
        return s['Cycles'] / 3000.0 / 1000.0, s
    return 0.0, {}

t_start = time.time()
caught = 0
log = []
last_print = 0
while time.time() - t_start < 1200:
    t, st = engine_sec()
    if t > MAX_ENGINE: break
    fb = fb_bytes()
    nz = nz_count(fb)
    log.append((round(t,1), nz))
    if time.time() - last_print > 5:
        print('t=%.1f fbNZ=%d' % (t, nz), flush=True)
        last_print = time.time()
    # sparse window detection: nz in the star band, and NOT the dense scene
    if 200 <= nz <= 6000:
        print('*** SPARSE WINDOW at engine t=%.1f nz=%d — pausing' % (t, nz), flush=True)
        call("pause_emulator", {})
        time.sleep(0.3)
        # screenshot (visual ground truth)
        shot = call("screenshot", {})
        if isinstance(shot, dict):
            content = shot.get('result', {}).get('content', []) if isinstance(shot.get('result'), dict) else []
            for c in (content or []):
                if isinstance(c, dict) and c.get('type') == 'image' and c.get('data'):
                    import base64
                    fn = os.path.join(OUT, 'space_window_t%d.png' % int(t))
                    open(fn, 'wb').write(base64.b64decode(c['data']))
                    print('  screenshot ->', fn, flush=True)
                    break
        # CPU state
        st2 = structured("read_cpu_state", {})
        print('  CPU: ES=%s CS=%s IP=%s DS=%s SS=%s ECX=%s EDI=%s EAX=%s ESI=%s' % (
            st2.get('ES'), st2.get('CS'), st2.get('IP'), st2.get('DS'), st2.get('SS'),
            st2.get('ECX'), st2.get('EDI'), st2.get('EAX'), st2.get('ESI')), flush=True)
        # FB dump (first 16KB) + heap dump
        fb2 = fb_bytes()
        open(os.path.join(OUT, 'fb_t%d.bin' % int(t)), 'wb').write(fb2)
        print('  fbNZ(pause)=%d  distinct=%s' % (nz_count(fb2), sorted(set(fb2))[:16]), flush=True)
        es = int(st2.get('ES', 0) or 0)
        if es:
            heap = bytearray()
            for o in range(0, 0x4000, 4096):
                d = structured("read_memory", {"segment": es, "offset": o, "length": 4096})
                hx = d.get("Data", "") if isinstance(d, dict) else ""
                if isinstance(hx, str):
                    try: heap += bytes.fromhex(hx.replace(" ", ""))
                    except Exception: pass
                else:
                    if hx: heap += bytes(hx)
            open(os.path.join(OUT, 'heap_es%04X_t%d.bin' % (es, int(t))), 'wb').write(bytes(heap))
            print('  heap ES=%04X nz=%d' % (es, nz_count(bytes(heap))), flush=True)
        # video state
        try:
            vs = structured("read_video_state_detailed", {})
            open(os.path.join(OUT, 'videostate_t%d.json' % int(t)), 'w').write(json.dumps(vs)[:4000])
        except Exception: pass
        call("resume_emulator", {})
        caught += 1
        if caught >= 3: break
        time.sleep(3)

open(os.path.join(OUT, 'nz_timeline.json'), 'w').write(json.dumps(log))
print('caught %d sparse windows; timeline samples=%d' % (caught, len(log)), flush=True)