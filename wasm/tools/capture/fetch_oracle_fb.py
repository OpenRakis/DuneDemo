import json, sys, time
import urllib.request

sys.path.insert(0, 'wasm/tools/capture')
import mcp_oracle

orc = mcp_oracle.Oracle()
# read the VGA FB: linear A000:0000 = segment 0xA000 offset 0, 64000 bytes, in chunks
chunks = []
CH = 8192
for off in range(0, 64000, CH):
    r = orc.call('read_memory', {'segment': 0xA000, 'offset': off, 'length': min(CH, 64000 - off)})
    sc = r.get('structuredContent', r) if isinstance(r, dict) else r
    # figure out payload shape
    chunks.append(sc)
    if off == 0:
        print('first call keys/type:', type(sc), (list(sc)[:8] if isinstance(sc, dict) else str(sc)[:200]))
with open('wasm/tools/capture/oracle_fb_probe.json', 'w') as f:
    json.dump(chunks, f)
print('chunks:', len(chunks))