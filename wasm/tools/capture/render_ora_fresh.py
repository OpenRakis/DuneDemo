import os, re, collections
import numpy as np
from PIL import Image

od = 'wasm/tools/capture/oraFB_fresh'
files = sorted(os.listdir(od))
print(files)
for f in files:
    b = open(os.path.join(od, f), 'rb').read()[:64000]
    a = np.frombuffer(b, dtype=np.uint8).reshape(200, 320)
    c = collections.Counter(b)
    print(f, 'distinct', len(c), 'top', c.most_common(4))
    Image.fromarray(a.astype(np.uint8).reshape(200, 320), 'L').resize((640, 400), Image.NEAREST).save(f'logs/captures/oraF_{f[:-4]}.png')