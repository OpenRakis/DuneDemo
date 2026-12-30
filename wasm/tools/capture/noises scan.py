import json
import numpy as np

oracle = {}
for l in open(r'C:\Users\noalm\source\repos\DuneDemo\logs\captures\oracle_tl441c.jsonl'):
    j = json.loads(l)
    oracle[int(j['t'])] = np.frombuffer(bytes.fromhex(j['fb'])[:64000], dtype=np.uint8).reshape(200, 320)

# noise metric per frame: fraction of pixels differing from median-of-3-neighbors (vertical),
# plus count of rows with >50% adjacent-pixel alternation
print('oracle t : noiseRowFrac')
for t in sorted(oracle):
    a = oracle[t].astype(int)
    # horizontal high-frequency: pixel differs from both neighbors
    hf = ((a[:, 1:-1] != a[:, :-2]) & (a[:, 1:-1] != a[:, 2:])).mean()
    print(f'{t:4d} : {hf:.4f}')