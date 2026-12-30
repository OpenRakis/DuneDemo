import glob, os, time
d = r'A43A6F7F6F825801A1C6A27DE142F7EFB2B9CF4D1D2DA568D9E9999FC4D31A89'
files = [f for f in glob.glob(d + r'\*') if os.path.isfile(f)]
files.sort(key=os.path.getmtime, reverse=True)
for f in files:
    print(f'{os.path.getsize(f):>12,}  {time.strftime("%m-%d %H:%M", time.localtime(os.path.getmtime(f)))}  {os.path.basename(f)}')