# Split ov_dump output into per-function files under wasm-probe-tmp\ovfuncs\.
import io, os, re, sys

src = sys.argv[1]
outdir = r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture\wasm-probe-tmp\ovfuncs'
os.makedirs(outdir, exist_ok=True)
t = io.open(src, encoding='utf-8', errors='replace').read()
parts = re.split(r'===== (\S+) =====\r?\n', t)
# parts: [pre, name1, body1, name2, body2, ...]
for i in range(1, len(parts), 2):
    name = parts[i]
    body = parts[i + 1] if i + 1 < len(parts) else ''
    safe = name.replace('/', '_')
    io.open(os.path.join(outdir, safe + '.cs.txt'), 'w', encoding='utf-8').write(body)
print('wrote', (len(parts) - 1) // 2, 'function files to', outdir)