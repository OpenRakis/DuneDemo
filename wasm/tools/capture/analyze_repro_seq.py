"""Analyze repro_hi_console.txt hdr sequence: full id structure.

Groups consecutive equal ids into runs; prints the run-length-encoded
sequence of the whole capture so we can see cycle structure, bursts,
and where divergent ids appear.
"""
import re
import collections
import sys

PATH = r'logs\captures\repro_hi_console.txt'


def main():
    ids = []
    cx_by_id = collections.defaultdict(collections.Counter)
    pat = re.compile(r'hdr id=([0-9A-Fa-f]+) si=([0-9A-Fa-f]+) cx=([0-9A-Fa-f]+) di=([0-9A-Fa-f]+) es=([0-9A-Fa-f]+) base=([0-9A-Fa-f]+) ent=([0-9A-Fa-f]+)')
    with open(PATH, encoding='utf-8', errors='replace') as f:
        for line in f:
            m = pat.search(line)
            if m:
                idv = int(m.group(1), 16)
                ids.append(idv)
                cx_by_id[idv][int(m.group(3), 16)] += 1
    print(f'{len(ids)} hdr hits')

    # run-length encode
    runs = []
    for v in ids:
        if runs and runs[-1][0] == v:
            runs[-1][1] += 1
        else:
            runs.append([v, 1])
    print(f'{len(runs)} runs')
    # compact run-length string: id x count
    rle = ' '.join(f'{v}*{c}' for v, c in runs)
    print('RLE:', rle[:4000])
    if len(rle) > 4000:
        print('...')
        print(rle[-2000:])

    print('\ncx values per id (top 5):')
    for i in sorted(cx_by_id):
        top = cx_by_id[i].most_common(5)
        print(f'  id {i}: {top}')


if __name__ == '__main__':
    main()