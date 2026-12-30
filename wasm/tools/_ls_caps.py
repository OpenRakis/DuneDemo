import os,glob,time
for d in [r'logs\captures\oracle-now',r'logs\captures\oracle1',r'logs\captures\oracle2',r'logs\captures\wasm-dihist',r'logs\captures\wasm-now',r'logs\captures\wasm-telem']:
    print('==',d)
    if not os.path.isdir(d):
        print('  (missing)'); continue
    for f in sorted(glob.glob(d+r'\*')):
        st=os.stat(f)
        mt=time.strftime("%m-%d %H:%M",time.localtime(st.st_mtime))
        print("  %10s  %s  %s" % (f"{st.st_size:,}", mt, os.path.basename(f)))