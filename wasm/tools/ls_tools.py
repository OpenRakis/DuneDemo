import os, sys
rows = []
for root, dirs, files in os.walk(sys.argv[1] if len(sys.argv) > 1 else r'wasm'):
    dirs[:] = [d for d in dirs if d not in ('bin', 'obj', 'node_modules', '.git', 'bldout', 'wasm-probe-tmp')]
    for f in files:
        if f.endswith(('.py', '.mjs', '.md', '.csproj')):
            p = os.path.join(root, f)
            rows.append((os.path.getsize(p), p))
rows.sort(reverse=True)
for s, p in rows[:60]:
    print(s, p)