import urllib.request, subprocess, json

base = "http://127.0.0.1:5235/"
def code(path):
    try:
        with urllib.request.urlopen(base + path, timeout=8) as r:
            return r.status
    except urllib.error.HTTPError as e:
        return e.code
    except Exception as e:
        return str(e)

for p in ("index.html", "main.js", "app.css", "_framework/dotnet.js",
          "_framework/DuneRepro.dkekuwuzm7.wasm", "_framework/DuneRepro.6quhjdzzok.wasm",
          "wwwroot/index.html", "_framework/blazor.boot.json"):
    print(f"{p}: {code(p)}")

# what python processes are listening / what command lines?
out = subprocess.run(["wmic", "process", "where", "name='python.exe'", "get", "processid,commandline", "/format:csv"],
                     capture_output=True, text=True).stdout
print(out[:2000])