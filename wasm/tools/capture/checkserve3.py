import urllib.request, os, glob, re

base = "http://127.0.0.1:5235/"
def get(path):
    try:
        with urllib.request.urlopen(base + path, timeout=10) as r:
            return r.read()
    except Exception as e:
        return None

# fingerprint: bundles unique to each dir
pub = r"C:\Users\noalm\source\repos\DuneDemo\bldout\browserpub\wwwroot"
fresh = r"C:\Users\noalm\source\repos\DuneDemo\bldout\browserpub-fresh\wwwroot"
for d, label in ((pub, "browserpub"), (fresh, "browserpub-fresh")):
    names = {os.path.basename(f) for f in glob.glob(os.path.join(d, "_framework", "DuneRepro.*.wasm"))}
    uniq = []
    other = fresh if d == pub else pub
    onames = {os.path.basename(f) for f in glob.glob(os.path.join(other, "_framework", "DuneRepro.*.wasm"))}
    uniq = sorted(names - onames)
    ok = 0
    for n in uniq[:3]:
        if get("_framework/" + n) is not None:
            ok += 1
    print(f"{label}: unique bundles={len(uniq)}, served-ok={ok}/{min(len(uniq),3)}")

# main.js content: how does it find the app bundle?
mj = get("main.js")
if mj:
    s = mj.decode("utf-8", "replace")
    print("main.js len:", len(s))
    for m in re.findall(r'["\']([^"\']*\.wasm[^"\']*)["\']', s)[:10]:
        print("  wasm ref:", m)
    print(s[:600])