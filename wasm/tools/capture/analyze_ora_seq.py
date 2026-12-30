"""Analyze ora_bp_dump.jsonl: id sequence, DS/SS/ESP, cx per id.

Key questions:
  1. Is DS == SS at the BP? (asm 95CD 'mov ax,ss; mov ds,ax' implies the demo
     runs DS==SS; the block segments at [5FD9] are separate.)
  2. What is the true id sequence / phase structure?
  3. cx (RLE header word1) per id — stable per id?
"""
import json
import collections

PATH = r'logs\captures\ora_bp_dump.jsonl'


def main():
    recs = []
    with open(PATH, encoding='utf-8') as f:
        for line in f:
            line = line.strip()
            if not line:
                continue
            try:
                recs.append(json.loads(line))
            except json.JSONDecodeError:
                pass
    print(f'{len(recs)} records')

    ds_eq_ss = sum(1 for r in recs if r['regs'].get('DS') == r['regs'].get('SS'))
    print(f'DS==SS: {ds_eq_ss}/{len(recs)}')

    dss = collections.Counter(r['regs'].get('DS') for r in recs)
    sss = collections.Counter(r['regs'].get('SS') for r in recs)
    ess = collections.Counter(r['regs'].get('ES') for r in recs)
    print('DS values:', dict(dss))
    print('SS values:', dict(sss))
    print('ES values:', dict(ess))

    sps = collections.Counter(r['regs'].get('ESP') for r in recs)
    print('ESP values:', dict(list(sps.items())[:12]))

    ip = collections.Counter(r['regs'].get('IP') for r in recs)
    print('IP values:', dict(ip))

    # id sequence
    ids = [r.get('id') for r in recs]
    print('id sequence:', ids)

    # cx per id
    cx_by_id = collections.defaultdict(collections.Counter)
    for r in recs:
        cx_by_id[r.get('id')][r['regs'].get('ECX')] += 1
    for i in sorted(cx_by_id, key=lambda x: (x is None, x)):
        print(f'id {i}: cx values {dict(cx_by_id[i])}')

    # ESI (block cursor) per id
    esi_by_id = collections.defaultdict(set)
    for r in recs:
        esi_by_id[r.get('id')].add(r['regs'].get('ESI'))
    for i in sorted(esi_by_id, key=lambda x: (x is None, x)):
        vals = sorted(v for v in esi_by_id[i] if v is not None)
        print(f'id {i}: ESI {vals[:8]}{"..." if len(vals) > 8 else ""}')

    # t deltas
    ts = [r['t'] for r in recs]
    deltas = [round(b - a, 1) for a, b in zip(ts, ts[1:])]
    print('t deltas:', deltas)


if __name__ == '__main__':
    main()