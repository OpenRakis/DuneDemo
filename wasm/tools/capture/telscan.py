import os, re, sys, json

d = r'logs\captures\repro-tel'
log = r'logs\captures\repro-tel-console.log'

if os.path.isdir(d):
    for f in sorted(os.listdir(d)):
        p = os.path.join(d, f)
        try:
            sz = os.path.getsize(p)
        except OSError:
            sz = -1
        print(f"{sz:>12} {f}")
else:
    print("NO DIR", d)
print("console log size:", os.path.getsize(log) if os.path.exists(log) else "MISSING")

telem = []
dbg = []
fbprof = []
fbdump = []
other = 0
with open(log, encoding='utf-8', errors='replace') as fh:
    for line in fh:
        s = line.strip()
        if '[BrowserPump] telem' in s:
            telem.append(s)
        elif '[dbg]' in s:
            dbg.append(s)
        elif '[fbprof]' in s:
            fbprof.append(s)
        elif '[fbdump]' in s or '[fbpal]' in s:
            fbdump.append(s)
        else:
            other += 1
print(f"telem={len(telem)} dbg={len(dbg)} fbprof={len(fbprof)} fbdump={len(fbdump)} other={other}")
if telem:
    print("FIRST TELEM:", telem[0][:500])
    print("LAST  TELEM:", telem[-1][:800])
if dbg:
    print("FIRST DBG:", dbg[0][:300])
    print("LAST  DBG:", dbg[-1][:300])