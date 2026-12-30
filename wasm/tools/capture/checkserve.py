import os, socket, time, glob

def port_open(p):
    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as s:
        s.settimeout(0.5)
        return s.connect_ex(("127.0.0.1", p)) == 0

for p in (5235, 56967, 3778):
    print(f"port {p}: {'OPEN' if port_open(p) else 'closed'}")

for d in (r"C:\Users\noalm\source\repos\DuneDemo\bldout\browserpub\wwwroot",
          r"C:\Users\noalm\source\repos\DuneDemo\bldout\browserpub-fresh\wwwroot"):
    if os.path.isdir(d):
        print(f"\n{d}:")
        for f in glob.glob(os.path.join(d, "_framework", "DuneRepro*.wasm")) + glob.glob(os.path.join(d, "*.html")):
            st = os.stat(f)
            print(f"  {os.path.basename(f):50} {st.st_size:>9} mtime={time.strftime('%H:%M:%S', time.localtime(st.st_mtime))}")
print("\nnow:", time.strftime('%H:%M:%S'))