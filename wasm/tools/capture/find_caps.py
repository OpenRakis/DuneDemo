import os, glob, time
from collections import Counter
repo = r'C:\Users\noalm\source\repos\DuneDemo'
now = time.time()
for pat in ['t00*.png', '*.jsonl']:
    files = glob.glob(os.path.join(repo, '**', pat), recursive=True)
    recent = [f for f in files if now - os.path.getmtime(f) < 3600]
    dirs = Counter(os.path.dirname(f) for f in recent)
    print(f'=== {pat}: {len(files)} total, {len(recent)} modified<1h ===')
    for d, c in dirs.most_common(12):
        print(f'{c:4d}  {d}')
    # newest 5 files overall
    for f in sorted(recent, key=os.path.getmtime, reverse=True)[:6]:
        print(f'      {os.path.getsize(f):>9}  {time.ctime(os.path.getmtime(f))}  {f}')
print('\n=== logs\\captures tree ===')
lc = os.path.join(repo, r'logs\captures')
if os.path.isdir(lc):
    for root, ds, fs in os.walk(lc):
        depth = root[len(lc):].count(os.sep)
        if depth <= 1:
            print(root, '->', len(fs), 'files')
            for f in sorted(fs)[:6]:
                print('     ', f, os.path.getsize(os.path.join(root, f)))