import sys, io, re
sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf8', errors='replace')

path = r'C:\Users\noalm\source\repos\DuneDemo\wasm\tools\capture\logs_console4.txt'
lines = open(path, encoding='utf8', errors='replace').read().splitlines()
print('total lines:', len(lines))

fb_lines = [l for l in lines if 'fb=' in l]
fbw_lines = [l for l in lines if 'fbw=' in l]
frame_lines = [l for l in lines if '[frame]' in l]
print('fb= lines:', len(fb_lines), ' fbw= lines:', len(fbw_lines), ' [frame] lines:', len(frame_lines))

def show(tag, arr, n=6):
    print(f'--- {tag} (first {min(n,len(arr))}) ---')
    for l in arr[:n]:
        print(l[:220])
    if len(arr) > n:
        print(f'--- {tag} (last {min(n,len(arr))}) ---')
        for l in arr[-n:]:
            print(l[:220])

show('fb=', fb_lines)
show('fbw=', fbw_lines)
show('[frame]', frame_lines, 4)
# any errors?
errs = [l for l in lines if 'error' in l.lower() or 'exception' in l.lower() or 'unhandled' in l.lower()]
print('--- error-ish lines:', len(errs))
for l in errs[:8]:
    print(l[:200])