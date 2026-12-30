import sys
import numpy as np
from PIL import Image

f = sys.argv[1]
im = np.asarray(Image.open(f).convert('RGB')).reshape(-1, 3)
cols, counts = np.unique(im, axis=0, return_counts=True)
order = np.argsort(-counts)
print('distinct colors:', len(cols))
for i in order[:20]:
    print('   rgb=', tuple(cols[i]), 'count=', counts[i])