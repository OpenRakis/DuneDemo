import os, re, glob, time

root = r"C:\Users\noalm\source\repos\DuneDemo\bldout\browserpub\wwwroot"
html = open(os.path.join(root, "index.html"), encoding="utf-8", errors="replace").read()
refs = sorted(set(re.findall(r"DuneRepro[\w.]*-[A-Z0-9]+\.wasm|DuneRepro\.[a-z0-9]+\.wasm", html)))
print("index.html wasm refs:", refs)

# find which bundle names appear in html (blazor.boot.json style or direct)
m = re.findall(r'"([^"]*\.wasm)"', html)
print("quoted wasm names:", sorted(set(m)))

for f in glob.glob(os.path.join(root, "_framework", "DuneRepro.*.wasm")):
    name = os.path.basename(f)
    if not any(r in name for r in refs) and refs:
        continue
    data = open(f, "rb").read()
    marker8 = b"OnRle11DE"
    marker16 = "OnRle11DE".encode("utf-16-le")
    print(f"{name}: size={len(data)} utf8-marker={marker8 in data} utf16-marker={marker16 in data}")

# also check blazor.boot.json if present
for j in glob.glob(os.path.join(root, "*.json")) + glob.glob(os.path.join(root, "_framework", "*.json")):
    print("json:", os.path.basename(j), time.strftime('%H:%M:%S', time.localtime(os.stat(j).st_mtime)))