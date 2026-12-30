import urllib.request, os, hashlib, re

base = "http://127.0.0.1:5235/"
def get(path):
    with urllib.request.urlopen(base + path, timeout=10) as r:
        return r.read()

html_local = open(r"C:\Users\noalm\source\repos\DuneDemo\bldout\browserpub\wwwroot\index.html", "rb").read()
html_served = get("index.html")
print("index.html served==local:", html_served == html_local, len(html_served))

# find script/link refs in served html
text = html_served.decode("utf-8", "replace")
for m in re.findall(r'(?:src|href)="([^"]+)"', text):
    print("ref:", m)

# try boot json candidates
for cand in ("_framework/blazor.boot.json", "blazor.boot.json", "_framework/DuneRepro.Browser.boot.json"):
    try:
        data = get(cand)
        print(f"{cand}: {len(data)} bytes")
        s = data.decode("utf-8", "replace")
        wm = re.findall(r'"([^"]*\.wasm)"', s)
        print("  wasm entries:", wm[:10])
        break
    except Exception as e:
        print(f"{cand}: {e}")

# verify the fresh bundle is fetchable and matches local bytes
w = get("_framework/DuneRepro.6quhjdzzok.wasm")
local = open(r"C:\Users\noalm\source\repos\DuneDemo\bldout\browserpub\wwwroot\_framework\DuneRepro.6quhjdzzok.wasm", "rb").read()
print("fresh bundle served==local:", w == local, len(w))
print("marker in served:", b"OnRle11DE" in w)