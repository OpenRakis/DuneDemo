"""exp-2 oracle BP dump analyzer: correct little-endian word parsing,
recovers table entries from ESI (entry = ESI - 4 - payload[0])."""
import json, sys, collections

path = sys.argv[1] if len(sys.argv) > 1 else r'logs\captures\ora_bp_dump.jsonl'
lines = [json.loads(l) for l in open(path, encoding='utf-8', errors='replace') if l.strip()]
print(f'{len(lines)} hits')

def le_word(hexstr, wordidx):
    b0 = int(hexstr[4*wordidx:4*wordidx+2], 16)
    b1 = int(hexstr[4*wordidx+2:4*wordidx+4], 16)
    return b0 | (b1 << 8)

rows = []
for d in lines:
    r = d['regs']; tbl = d['tbl'] or ''
    i = d['id']
    payload0 = le_word(tbl, 0) if len(tbl) >= 4 else None
    ent_in_window = le_word(tbl, 1 + i) if len(tbl) >= 4 * (2 + i) else None
    # entry recovered from ESI: ESI = payload0 + entry + 4  (formula proven on core ids)
    ent_from_esi = r['ESI'] - 4 - payload0 if payload0 is not None else None
    rows.append((i, r['EAX'], r['DS'], payload0, ent_in_window, ent_from_esi, r['ESI'], d['t']))

# sequence compacted as runs
seq = [r[0] for r in rows]
print('id sequence:', seq)
runs = []
for i in seq:
    if runs and runs[-1][0] == i:
        runs[-1][1] += 1
    else:
        runs.append([i, 1])
print('runs:', [(i, n) for i, n in runs])

print()
print('per-hit detail (id, word1, DS, payload0, ent_window, ent_from_ESI, ESI, t):')
for i, w1, ds, p0, entw, ente, esi, t in rows:
    flag = ''
    if entw is not None and ente is not None and entw != ente:
        flag = ' <<< ent mismatch'
    print(f'  id={i:3d} w1={w1:6d} DS=0x{ds:04X} p0=0x{p0:04X} entw={entw if entw is None else hex(entw)} ente=0x{ente:04X} ESI=0x{esi:04X} t={t}{flag}')