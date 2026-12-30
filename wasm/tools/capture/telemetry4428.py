"""Parse vis4428c stdout capture: BrowserPump telemetry lines, focused on decoder-input fields."""
import re, sys, pathlib, collections

src = sys.argv[1] if len(sys.argv) > 1 else r'logs\captures\vis4428c_stdout.txt'
lines = pathlib.Path(src).read_text(encoding='utf-8', errors='replace').splitlines()

telem = [l for l in lines if 'ds5FD9=' in l]
print(f'telem lines: {len(telem)}')
if not telem:
    kinds = collections.Counter()
    for l in lines:
        m = re.search(r'\[([\w .]+)\]', l)
        kinds[m.group(1) if m else l[:70]] += 1
    for k, c in kinds.most_common(25):
        print(f'{c:6d}  {k}')
    sys.exit(0)

def g(l, k):
    m = re.search(r'\b' + k + r'=([0-9A-Fa-f]+)', l)
    return m.group(1) if m else '-'

def between(l, a, b):
    i = l.find(a)
    if i < 0: return ''
    i += len(a)
    j = l.find(b, i)
    return l[i:j] if j >= 0 else l[i:]

for i, l in enumerate(telem):
    rle = between(l, 'rleSrc=[', '] heapTrace=')
    print(f'[{i:3d}] ds5FD7={g(l,"ds5FD7"):>6} ds5FD9={g(l,"ds5FD9"):>6} heapEs={g(l,"heapEs"):>6} '
          f'fb={g(l,"fb"):>6} pal={g(l,"pal"):>5} scanRuns={g(l,"scanRuns"):>6} dac={g(l,"dac"):>6} '
          f'rleDisp={g(l,"rleDisp"):>4} walk={g(l,"walkWordList"):>4} load={g(l,"load"):>4} heapNZ={g(l,"heapNZ"):>7}')
    if rle:
        print(f'      rleSrc: {rle[:400]}')