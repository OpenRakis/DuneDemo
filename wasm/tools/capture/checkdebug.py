import os, glob, time, urllib.request

d = r"C:\Users\noalm\source\repos\DuneDemo\wasm\DuneRepro\DuneRepro.Browser\bin\Debug\net11.0-browser"
for sub in ("", "wwwroot"):
    p = os.path.join(d, sub, "_framework") if sub else os.path.join(d, "_framework")
    if os.path.isdir(p):
        fs = sorted(glob.glob(os.path.join(p, "DuneRepro.*.wasm")), key=os.path.getmtime)
        if fs:
            newest = max(fs, key=os.path.getmtime)
            st = os.stat(newest)
            print(f"{p}: newest={os.path.basename(newest)} size={st.st_size} mtime={time.strftime('%H:%M:%S', time.localtime(st.st_mtime))}")
            print("  marker:", b"OnRle11DE" in open(newest, "rb").read())

# what does the server serve for the app bundle? try the boot manifest the app uses
for u in ("_framework/DuneRepro.Browser.staticwebassets.endpoints.json",):
    try:
        with urllib.request.urlopen("http://127.0.0.1:5235/" + u, timeout=8) as r:
            s = r.read().decode("utf-8", "replace")
        import re
        wm = sorted(set(re.findall(r"DuneRepro\.[a-z0-9]+\.wasm", s)))
        print(u, "->", len(s), "bytes; wasm names:", wm[:6])
    except Exception as e:
        print(u, "->", e)