# Usage: python wasm\tools\show_repro.py [--url http://localhost:5235]
# Starts the DuneRepro.Browser app (if not already listening) and ALWAYS opens Chrome on it,
# so the user can watch the repro live (user preference: never run the browser repro headless).
import subprocess, sys, time, urllib.request, webbrowser, os

URL = "http://localhost:5235"
args = sys.argv[1:]
if "--url" in args:
    URL = args[args.index("--url") + 1]

repo = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))

def alive():
    try:
        urllib.request.urlopen(URL, timeout=2)
        return True
    except Exception:
        return False

if not alive():
    print(f"starting DuneRepro.Browser on {URL} ...")
    subprocess.Popen(
        ["dotnet", "run", "--project", os.path.join(repo, "wasm", "DuneRepro", "DuneRepro.Browser"), "-c", "Debug"],
        cwd=repo,
    )
    for _ in range(120):
        time.sleep(2)
        if alive():
            break
    else:
        print("app did not come up; opening anyway")

print("opening Chrome:", URL)
webbrowser.get("windows").open_new_tab(URL) if False else subprocess.Popen(["chrome", URL])