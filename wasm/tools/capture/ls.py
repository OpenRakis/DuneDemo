import os, time, sys
for d in sys.argv[1:]:
    if os.path.isdir(d):
        for f in sorted(os.listdir(d)):
            p = os.path.join(d, f)
            if os.path.isfile(p):
                st = os.stat(p)
                mt = time.strftime("%m-%d %H:%M", time.localtime(st.st_mtime))
                print("%s %10d %s" % (mt, st.st_size, p))
            else:
                print("     <dir> %s" % p)